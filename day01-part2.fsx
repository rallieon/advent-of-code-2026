open System.IO

let readInput = File.ReadAllLines("./inputs/day01.txt")

let boxInput input = input |> Array.map int

let buildMap input =
    let counts =
        input
        |> List.fold
            (fun acc item ->
                acc
                |> Map.change item (function
                    | Some count -> Some(count + 1)
                    | None -> Some 1))
            Map.empty

    counts

let main =
    let input = readInput |> boxInput |> Array.toList |> List.sort

    let finalList = input |> buildMap |> Map.toList |> List.sortBy snd |> List.take 3

    for num in finalList do
        printfn "%d count is %d" (fst num) (snd num)

    let answer = finalList |> List.map fst |> List.fold (*) 1

    printfn "final answer is %d" answer

main
