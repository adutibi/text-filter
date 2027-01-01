# Text Filter

This branch contains a microservice web application for the text filter. The original console application remains available.

## Web application

The web stack runs as Docker containers:

- **Orchestrator** accepts an uploaded file of up to 2 GB, streams it to disk, splits it into whitespace-aligned chunks, publishes work to RabbitMQ, scales filter workers, and joins the results. Small filtered results appear on the page. Larger results are offered as a download.
- **Filter workers** apply the active rule pipeline. The orchestrator starts extra worker containers when the chunk queue grows.
- **Logging** records worker heartbeats, failures, and throughput.
- **Angular** shows live worker counts, per-service failure stats, and a filter builder for adding filters. The web container serves the UI and forwards `/api`, `/hubs`, and `/logs` to the backend services.

RabbitMQ carries chunk jobs, chunk results, and status events. The Filters page builds a pipeline like an Excel AutoFilter: each rule can keep or remove words using AND/OR conditions on length, letters, vowels, and wildcards. Formula mode accepts expressions such as `AND(LEN(word)>=4, VOWELS(word)>=2, NOT(CONTAINS(original,"'")))`. The assignment filters remain available as the default preset. A live preview applies the unsaved pipeline to sample text.

```powershell
docker compose up --build
```

Open `http://localhost:8080`.

For the home server, run the same Compose file inside the Linux container on Proxmox. Point Cloudflare DNS at that host and let the existing Caddy service reverse-proxy HTTP to port 8080.

C# console application that reads a text file, applies three word filters, and prints the surviving words.

The processing library is `TextFilter.Core`. The console host calls that library through a facade.

## Filters

Words are split on whitespace. Leading and trailing punctuation is ignored when testing a word; inner punctuation and apostrophes are kept. Matching is case-insensitive. `y` is not treated as a vowel.

1. **Filter 1** removes a word when the centre of the word contains a vowel (`a`, `e`, `i`, `o`, `u`). Odd-length words use the centre letter (`clean` → `e`). Even-length words use the centre two letters (`what` → `ha`).
2. **Filter 2** removes words whose length is less than 3.
3. **Filter 3** removes words that contain the letter `t`.

Surviving original tokens are printed on one line, separated by a single space.

`the` and `rather` survive Filter 1, but the full pipeline still removes them because they contain `t`.

## Run

```powershell
dotnet run --project src/TextFilter.Console -- --path input.txt
```

If `--path` is omitted, the app reads `input.txt` from the current directory.

```powershell
dotnet run --project src/TextFilter.Console -- --path input.txt --sequential
dotnet run --project src/TextFilter.Console -- --path input.txt --parallel
```

## Large files

Small files are read and filtered in one pass. Files of 1 MB or more are split into chunks that always end on whitespace, then processed in rounds. By default those rounds filter chunks in parallel, and the results stay in the original order. `--sequential` keeps the chunked rounds single-threaded. `--parallel` forces the chunked parallel path even for small files.

While a file is processed, the console writes a progress bar to standard error:

```text
[##########----------]  50%
```

The filtered text stays on standard output, so redirecting the result does not hide the progress bar.

After processing, standard error also reports the start time, end time, and completion time.

`--quiet` turns off the progress bar and timing output. The performance workflow uses that option so the timed runs measure filtering rather than console progress updates.

## File errors

The app exits with a non-zero code and a short message when the path is missing, invalid, a directory, unreadable, locked, or access is denied.

Encoding: UTF-8 or UTF-16 BOM is detected automatically. Otherwise the file is read as UTF-8. Invalid UTF-8 bytes are replaced.

## Tests

```powershell
dotnet test tests/TextFilter.Tests.sln
```

GitHub Actions runs the product build and the test solution on every push and pull request. A compile error, complexity violation, or failing test fails the workflow.

## Performance

A separate GitHub Actions workflow, `Performance`, builds the console app in Release and runs the compiled assembly. It generates two deterministic input files: about 256 KB for the small-file path, and about 2 MB for the large-file path. Each file gets one warmup run and five timed runs. The workflow keeps the median.

The medians are compared with the last successful `Performance` run on `main`. The workflow fails if either median is more than 25% slower. The first run on `main` records the times and passes, because there is no earlier baseline.

## Releases

A separate GitHub Actions workflow, `Release`, runs after `CI` or `Performance` finishes on `main`. It creates a GitHub release only when both workflows have succeeded for that commit. Each release is tagged `v0.1.<commit-count>` and includes self-contained Windows and Linux packages of the console app. The zip name and the folder inside it include that version, for example `text-filter-v0.1.10-win-x64.zip`.

Each package keeps the launcher and `input.txt` at the top level. The application DLLs and runtime files are in a `dlls` folder, because the .NET host loads those files from the same directory as the executable.

```text
text-filter-v0.1.10-win-x64/
  TextFilter.Console.cmd
  input.txt
  dlls/
    TextFilter.Console.exe
    TextFilter.Core.dll
    ...
```

```powershell
.\TextFilter.Console.cmd --path input.txt
```
