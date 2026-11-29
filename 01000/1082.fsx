open System

Console.ReadLine() |> ignore
let P = Console.ReadLine().Split() |> Array.map int
let M = Console.ReadLine() |> int

let dp = Array.create (M + 1) ""

for m in 1..M do
    dp[m] <-
        Seq.indexed P
        |> Seq.filter (fun (_, p) -> p <= m && dp[m - p] <> "0")
        |> Seq.map (fun (i, p) -> dp[m - p] + string i)
        |> Seq.append [ dp[m - 1] ]
        |> Seq.maxBy (fun s -> s.Length, s)

printfn "%s" dp[M]
