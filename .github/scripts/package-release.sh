#!/usr/bin/env bash
set -euo pipefail

version="${RELEASE_VERSION:?RELEASE_VERSION is required}"

package_runtime() {
  local runtime="$1"
  local publish_dir="publish/${runtime}"
  local package_name="text-filter-${version}-${runtime}"
  local package_dir="package/${package_name}"

  rm -rf "$publish_dir" "$package_dir"
  mkdir -p "$package_dir/dlls"

  dotnet publish src/TextFilter.Console/TextFilter.Console.csproj \
    --configuration Release \
    --runtime "$runtime" \
    --self-contained true \
    --output "$publish_dir"

  shopt -s dotglob
  mv "$publish_dir"/* "$package_dir/dlls/"
  cp input.txt "$package_dir/input.txt"

  if [ "$runtime" = "win-x64" ]; then
    cat > "$package_dir/TextFilter.Console.cmd" <<'EOF'
@echo off
"%~dp0dlls\TextFilter.Console.exe" %*
EOF
  else
    cat > "$package_dir/TextFilter.Console" <<'EOF'
#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")" && pwd)"
exec "$root/dlls/TextFilter.Console" "$@"
EOF
    chmod +x "$package_dir/TextFilter.Console" "$package_dir/dlls/TextFilter.Console"
  fi

  rm -f "text-filter-${version}-${runtime}.zip"
  (cd package && zip -r "../text-filter-${version}-${runtime}.zip" "$package_name")
}

package_runtime win-x64
package_runtime linux-x64
