let findLength (P: string) =
    let m = String.length P
    let pi = Array.zeroCreate m

    let mutable k = 0

    for i in 1 .. m - 1 do
        while k > 0 && P[i] <> P[k] do
            k <- pi[k - 1]

        if P[i] = P[k] then
            k <- k + 1

        pi[i] <- k

    pi |> Array.max

let s = System.Console.ReadLine()
[0..s.Length - 1]
|> Seq.map (fun i -> findLength (s[i..s.Length]))
|> Seq.max
|> printfn "%d"