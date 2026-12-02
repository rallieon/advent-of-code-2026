# Advent of Code 2026

My solutions to [Advent of Code 2026](https://adventofcode.com/2026), written as F# scripts.

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) 11+ (`brew install dotnet` on macOS)

## Usage

Each day is a standalone script, `dayNN.fsx`, that reads its input from `inputs/dayNN.txt`.

```sh
scripts/new-day.sh 1     # create day01.fsx (and download input if AOC_SESSION is set)
dotnet fsi day01.fsx     # run it
```

To have `new-day.sh` download your input automatically, set `AOC_SESSION` to the value of the
`session` cookie from adventofcode.com.

## Inputs

Puzzle inputs are not committed: the Advent of Code author
[asks that they not be redistributed](https://adventofcode.com/2026/about#faq_copying).
