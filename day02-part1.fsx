open System.IO

type Move =
    | R
    | O
    | Y
    | G
    | B
    | V

type Program = seq<Move>

let readInput = File.ReadAllText("./inputs/day02.txt").Trim()

let buildWaypoint i =
    let result =
        match i with
        | i when i % 6 = 0 -> R
        | i when i % 6 = 1 -> O
        | i when i % 6 = 2 -> Y
        | i when i % 6 = 3 -> G
        | i when i % 6 = 4 -> B
        | i when i % 6 = 5 -> V
        | _ -> R

    result

let waypoints = Seq.initInfinite buildWaypoint

let describeMove =
    function
    | 'r' -> R
    | 'o' -> O
    | 'y' -> Y
    | 'g' -> G
    | 'b' -> B
    | 'v' -> V
    | _ -> R

let convertStringToProgram (input) : Program = input |> Seq.map describeMove

let calcDistance (startPos: Move) (endPos: Move) : int =
    let startIndex = waypoints |> Seq.findIndex (fun x -> x = startPos)

    let endIndex =
        waypoints |> Seq.skip (startIndex + 1) |> Seq.findIndex (fun x -> x = endPos)

    endIndex + 1



let input = readInput
let program = input |> convertStringToProgram

let totalDistance =
    program
    |> Seq.fold (fun (total, prevMove) nextMove -> (total + (calcDistance prevMove nextMove), nextMove)) (0, R)

printfn "Total Distance is %d" (totalDistance |> fst)
