#!/usr/bin/env bash
# Usage: scripts/new-day.sh <day>
# Creates an empty dayNN.fsx and, if AOC_SESSION is set, downloads your puzzle input.
set -euo pipefail

day=${1:?usage: scripts/new-day.sh <day>}
nn=$(printf "%02d" "$day")
root=$(cd "$(dirname "$0")/.." && pwd)

[[ -f "$root/day$nn.fsx" ]] || { touch "$root/day$nn.fsx"; echo "created day$nn.fsx"; }

input="$root/inputs/day$nn.txt"
if [[ -f "$input" ]]; then
  echo "input already exists: inputs/day$nn.txt"
elif [[ -n "${AOC_SESSION:-}" ]]; then
  curl -fsS "https://adventofcode.com/2026/day/$day/input" \
    -H "Cookie: session=$AOC_SESSION" \
    -A "${AOC_USER_AGENT:-advent-of-code-2026 input fetcher (personal use)}" \
    -o "$input"
  echo "downloaded inputs/day$nn.txt"
else
  echo "AOC_SESSION not set; paste your input into inputs/day$nn.txt"
fi
