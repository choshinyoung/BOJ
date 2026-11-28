open System

let [| V; E |] = Console.ReadLine().Split() |> Array.map int

let adj = Array.create (V + 1) []
let adjRev = Array.create (V + 1) []

for _ in 1..E do
    let [| u; v |] = Console.ReadLine().Split() |> Array.map int
    adj[u] <- v :: adj[u]
    adjRev[v] <- u :: adjRev[v]

let order =
    let visited = Array.zeroCreate (V + 1)
    let mutable order = []

    let rec dfs u =
        if not visited[u] then
            visited[u] <- true
            adj[u] |> List.iter dfs
            order <- u :: order

    for u in 1..V do
        dfs u

    order

let scc =
    let visited = Array.zeroCreate (V + 1)
    let mutable scc = []

    let rec dfs u =
        if not visited[u] then
            visited[u] <- true
            scc <- (u :: scc.Head) :: scc.Tail
            adjRev[u] |> List.iter dfs

    for u in order do
        if not visited[u] then
            scc <- [] :: scc
            dfs u

    scc

printfn "%d" scc.Length

scc
|> List.map List.sort
|> List.sortBy List.head
|> List.iter (fun x ->
    x |> List.iter (printf "%d ")
    printfn "-1")
