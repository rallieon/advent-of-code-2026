#!/usr/bin/env bash
# Usage: scripts/new-day.sh <day>
# Creates src/AdventOfCode/Days/DayNN.fs (empty module stub) and an empty
# inputs/dayNN.example.txt. If AOC_SESSION is set, downloads your puzzle input.
set -euo pipefail

day=${1:?usage: scripts/new-day.sh <day>}
nn=$(printf "%02d" "$day")
root=$(cd "$(dirname "$0")/.." && pwd)
src="$root/src/AdventOfCode/Days/Day$nn.fs"

if [[ ! -f "$src" ]]; then
  printf 'module AdventOfCode.Day%s\n\n' "$nn" > "$src"
  echo "created $src"
fi

touch "$root/inputs/day$nn.example.txt"

input="$root/inputs/day$nn.txt"
if [[ -f "$input" ]]; then
  echo "input already exists: $input"
elif [[ -n "${AOC_SESSION:-}" ]]; then
  curl -fsS "https://adventofcode.com/2026/day/$day/input" \
    -H "Cookie: session=$AOC_SESSION" \
    -A "${AOC_USER_AGENT:-advent-of-code-2026 input fetcher (personal use)}" \
    -o "$input"
  echo "downloaded $input"
else
  echo "AOC_SESSION not set; paste your input into $input"
fi
