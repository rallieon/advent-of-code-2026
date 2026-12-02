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

// remaining:  instructions not yet placed
// newProgram: instructions placed so far, built in reverse (prepending to a list is cheap)
// currentPosition: the color the robot is standing on
let rec reconfigureProgram (remaining: list<Move>) (newProgram: list<Move>) (currentPosition: Move) : Program =
    match remaining with
    | [] -> newProgram |> List.rev |> Seq.ofList
    | _ ->
        // pick the remaining color that moves the robot the furthest from here
        let next = remaining |> List.distinct |> List.maxBy (calcDistance currentPosition)
        // remove one occurrence of it from the remaining instructions
        let remaining' = remaining |> List.removeAt (remaining |> List.findIndex ((=) next))
        reconfigureProgram remaining' (next :: newProgram) next

let input = readInput
let program = input |> convertStringToProgram

let reconfigured = reconfigureProgram (List.ofSeq program) [] R

let totalDistance =
    reconfigured
    |> Seq.fold (fun (total, prevMove) nextMove -> (total + (calcDistance prevMove nextMove), nextMove)) (0, R)

printfn "Total Distance is %d" (totalDistance |> fst)
