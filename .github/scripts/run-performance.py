#!/usr/bin/env python3
"""Time the compiled text filter and fail on a regression against main."""

from __future__ import annotations

import argparse
import json
import statistics
import subprocess
import sys
import time
from pathlib import Path

SMALL_BYTES = 256 * 1024
LARGE_BYTES = 2 * 1024 * 1024
ONE_MEGABYTE = 1024 * 1024
WARMUP_RUNS = 1
TIMED_RUNS = 5
REGRESSION_LIMIT = 1.25
WORDS = (
    "Alice",
    "currently",
    "has",
    "a",
    "clean",
    "sky",
    "what",
    "rather",
    "the",
    "why",
    "cry",
    "gym",
    "fly",
    "Hello,",
    "world!",
    "Don't",
    "dry",
    "lynx",
)


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--app",
        default="src/TextFilter.Console/bin/Release/net9.0/TextFilter.Console.dll",
        help="Path to the compiled console assembly.",
    )
    parser.add_argument(
        "--work-dir",
        default=".perf",
        help="Directory for generated input files.",
    )
    parser.add_argument(
        "--baseline",
        default="",
        help="Optional path to the previous main perf-results.json.",
    )
    parser.add_argument(
        "--output",
        default="perf-results.json",
        help="Path where the current results are written.",
    )
    return parser.parse_args()


def generate_input(path: Path, target_bytes: int) -> None:
    line = (" ".join(WORDS) + "\n").encode("utf-8")
    written = 0
    with path.open("wb") as handle:
        while written < target_bytes:
            handle.write(line)
            written += len(line)


def require_file_sizes(small_path: Path, large_path: Path) -> None:
    small_size = small_path.stat().st_size
    large_size = large_path.stat().st_size
    if small_size >= ONE_MEGABYTE:
        raise RuntimeError(f"Small input is {small_size} bytes; expected under 1 MB.")
    if large_size < ONE_MEGABYTE:
        raise RuntimeError(f"Large input is {large_size} bytes; expected at least 1 MB.")


def run_once(app: Path, input_path: Path, stdout_path: Path) -> None:
    with stdout_path.open("w", encoding="utf-8") as stdout_handle:
        completed = subprocess.run(
            ["dotnet", str(app), "--path", str(input_path), "--quiet"],
            stdout=stdout_handle,
            stderr=subprocess.PIPE,
            text=True,
            check=False,
        )
    if completed.returncode != 0:
        details = completed.stderr.strip() or f"exit code {completed.returncode}"
        raise RuntimeError(f"Text filter failed for {input_path.name}: {details}")


def measure(app: Path, input_path: Path, stdout_path: Path) -> dict[str, object]:
    for _ in range(WARMUP_RUNS):
        run_once(app, input_path, stdout_path)

    runs_ms: list[float] = []
    for _ in range(TIMED_RUNS):
        started = time.perf_counter()
        run_once(app, input_path, stdout_path)
        runs_ms.append((time.perf_counter() - started) * 1000)

    return {
        "medianMs": statistics.median(runs_ms),
        "runsMs": runs_ms,
        "inputBytes": input_path.stat().st_size,
    }


def load_baseline(path: str) -> dict[str, object] | None:
    if not path:
        return None
    baseline_path = Path(path)
    if not baseline_path.is_file():
        return None
    with baseline_path.open(encoding="utf-8") as handle:
        return json.load(handle)


def compare_case(name: str, current_ms: float, baseline: dict[str, object] | None) -> bool:
    print(f"{name} median: {current_ms:.1f} ms")
    if baseline is None:
        print(f"{name}: no main baseline yet; recorded current time.")
        return True

    previous = baseline.get(name)
    if not isinstance(previous, dict) or "medianMs" not in previous:
        raise RuntimeError(f"Baseline is missing a {name} median.")

    baseline_ms = float(previous["medianMs"])
    limit_ms = baseline_ms * REGRESSION_LIMIT
    print(f"{name} main baseline: {baseline_ms:.1f} ms; limit: {limit_ms:.1f} ms")
    if current_ms > limit_ms:
        print(f"{name} is more than 25% slower than the last successful main run.")
        return False
    return True


def write_results(path: Path, results: dict[str, object]) -> None:
    with path.open("w", encoding="utf-8") as handle:
        json.dump(results, handle, indent=2)
        handle.write("\n")


def main() -> int:
    args = parse_args()
    app = Path(args.app)
    if not app.is_file():
        print(f"Compiled app not found: {app}", file=sys.stderr)
        return 1

    work_dir = Path(args.work_dir)
    work_dir.mkdir(parents=True, exist_ok=True)
    small_path = work_dir / "small.txt"
    large_path = work_dir / "large.txt"
    stdout_path = work_dir / "stdout.txt"

    generate_input(small_path, SMALL_BYTES)
    generate_input(large_path, LARGE_BYTES)
    require_file_sizes(small_path, large_path)

    results = {
        "small": measure(app, small_path, stdout_path),
        "large": measure(app, large_path, stdout_path),
    }
    write_results(Path(args.output), results)

    baseline = load_baseline(args.baseline)
    small_ok = compare_case("small", float(results["small"]["medianMs"]), baseline)
    large_ok = compare_case("large", float(results["large"]["medianMs"]), baseline)
    return 0 if small_ok and large_ok else 1


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as exception:
        print(str(exception), file=sys.stderr)
        raise SystemExit(1) from exception
