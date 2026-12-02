// Runner: finds the module `AdventOfCode.DayNN` and calls its `part1` / `part2`
// functions (each `string -> 'a`) with the puzzle input, printing results and timings.
//
//   dotnet run --project src/AdventOfCode -- 1            # both parts, real input
//   dotnet run --project src/AdventOfCode -- 1 2          # part 2 only
//   dotnet run --project src/AdventOfCode -- 1 --example  # use inputs/day01.example.txt

open System
open System.IO
open System.Diagnostics
open System.Reflection

let rec findRepoRoot (dir: DirectoryInfo) =
    if isNull dir then failwith "Could not find repo root (no inputs/ directory found)"
    elif Directory.Exists(Path.Combine(dir.FullName, "inputs")) then dir.FullName
    else findRepoRoot dir.Parent

[<EntryPoint>]
let main argv =
    let example = argv |> Array.contains "--example"
    let positional = argv |> Array.filter (fun a -> not (a.StartsWith "--")) |> Array.map int

    match positional with
    | [||] ->
        eprintfn "Usage: dotnet run --project src/AdventOfCode -- <day> [part] [--example]"
        1
    | _ ->
        let day = positional[0]
        let parts = if positional.Length > 1 then [ positional[1] ] else [ 1; 2 ]
        let root = findRepoRoot (DirectoryInfo(Directory.GetCurrentDirectory()))
        let suffix = if example then ".example" else ""
        let inputPath = Path.Combine(root, "inputs", sprintf "day%02d%s.txt" day suffix)

        let dayModule =
            Assembly.GetExecutingAssembly().GetType(sprintf "AdventOfCode.Day%02d" day)

        if isNull dayModule then
            eprintfn "No module AdventOfCode.Day%02d found (expected src/AdventOfCode/Days/Day%02d.fs)" day day
            1
        elif not (File.Exists inputPath) then
            eprintfn "Input not found: %s" inputPath
            1
        else
            let input = File.ReadAllText(inputPath).TrimEnd('\n', '\r')
            printfn "Day %d%s" day (if example then " (example)" else "")

            for part in parts do
                match dayModule.GetMethod(sprintf "part%d" part) with
                | null -> printfn "  Part %d: not implemented" part
                | m ->
                    let sw = Stopwatch.StartNew()
                    let result =
                        try m.Invoke(null, [| box input |])
                        with :? TargetInvocationException as e -> raise e.InnerException
                    sw.Stop()
                    printfn "  Part %d: %O  (%.1f ms)" part result sw.Elapsed.TotalMilliseconds

            0
