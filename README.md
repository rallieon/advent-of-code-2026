# Advent of Code 2026

My solutions to [Advent of Code 2026](https://adventofcode.com/2026), written in F#.

## Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) 11+ (`brew install dotnet` on macOS)

## Layout

```
src/AdventOfCode/
  Days/Day01.fs     # one module per day, exposing `part1` and `part2`
  Program.fs        # runner
inputs/             # puzzle inputs (git-ignored, see below)
scripts/new-day.sh  # scaffolds a new day
```

Each day is a module with `part1` and `part2` functions that take the raw input as a `string`
and return anything printable:

```fsharp
module AdventOfCode.Day01

let part1 (input: string) = ...
let part2 (input: string) = ...
```

Files in `Days/` are compiled automatically in alphabetical order, so there's no need to edit
the `.fsproj` when adding a day.

## Usage

```sh
scripts/new-day.sh 1                                  # create Day01.fs + input files
dotnet run --project src/AdventOfCode -- 1            # run both parts
dotnet run --project src/AdventOfCode -- 1 2          # run part 2 only
dotnet run --project src/AdventOfCode -- 1 --example  # run against inputs/day01.example.txt
```

To have `new-day.sh` download your input automatically, set `AOC_SESSION` to the value of the
`session` cookie from adventofcode.com.

## Inputs

Puzzle inputs are not committed: the Advent of Code author
[asks that they not be redistributed](https://adventofcode.com/2026/about#faq_copying).
