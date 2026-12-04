open System.IO

type Piece =
    | T
    | G

type TreeMapRow = Piece[]
type TreeMap = TreeMapRow[]

let readInput = File.ReadAllLines("./inputs/day03.txt")

let describeMove =
    function
    | '#' -> T
    | '.' -> G
    | _ -> G

let convertInputToTreeMapRow input : TreeMapRow =
    input |> Seq.map describeMove |> Seq.toArray

let tryGetAt row col (grid: 'T[][]) =
    grid |> Array.tryItem row |> Option.bind (Array.tryItem col)

let checkCorners (treeMap: TreeMap) (startRow: int, startCol: int) (size: int) =
    let topRight = tryGetAt (startRow + size) startCol treeMap
    let bottomRight = tryGetAt (startRow + size) (startCol + size) treeMap
    let bottomLeft = tryGetAt startRow (startCol + size) treeMap

    match topRight, bottomRight, bottomLeft with
    | Some T, Some T, Some T -> true
    | _ -> false


let isTree (treeMap: TreeMap) (startRow: int, startCol: int) (size: int) =
    match tryGetAt startRow startCol treeMap with
    | Some T -> checkCorners treeMap (startRow, startCol) size
    | Some G -> false
    | None -> false

let findAllTrees (treeMap: TreeMap) : int =
    let rows = treeMap |> Array.length
    let cols = if rows = 0 then 0 else treeMap[0] |> Array.length

    // try every top-left corner, and every square size that still fits in the grid
    [
        for row in 0 .. rows - 1 do
            for col in 0 .. cols - 1 do
                for size in 1 .. (min (rows - row) (cols - col)) - 1 do
                    if isTree treeMap (row, col) size then
                        1
    ]
    |> List.sum

let input = readInput
let treeMap: TreeMap = input |> Array.map convertInputToTreeMapRow

let totalTrees = findAllTrees treeMap

printfn "total tree count is %d" totalTrees
