namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type PathParser =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathParser.jclinitDone then
            PathParser.jclinitDone <- true
            PathParser.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    static member tokenize(d: string) : string[] =
        let mutable tokens : BasicArrayList = (new BasicArrayListD())
        let mutable sb : StringBuffer = (new StringBuffer())
        let mutable i : int = 0
        while i < JString.length(d) do
            let mutable c : char = JString.charAt(d, i)
            if ((((c = ' ') || (c = ',')) || (c = '\t')) || (c = '\n')) || (c = '\r') then
                if sb.length() > 0 then
                    ignore (tokens.add(sb.ToString()))
                    ignore (sb.setLength(0))
            elif (((((((((c = 'M') || (c = 'm')) || (c = 'L')) || (c = 'l')) || (c = 'V')) || (c = 'v')) || (c = 'C')) || (c = 'c')) || (c = 'Z')) || (c = 'z') then
                if sb.length() > 0 then
                    ignore (tokens.add(sb.ToString()))
                    ignore (sb.setLength(0))
                ignore (tokens.add(JString.valueOf(c)))
            else
                ignore (sb.append(c))
            i <- i + 1
        if sb.length() > 0 then
            ignore (tokens.add(sb.ToString()))
        let mutable res : string[] = (Array.zeroCreate<string> (tokens.size()))
        ignore (tokens.toArrayType((box (res) :?> obj[])))
        res
    
    static member parsePath(d: string, outX: int[], outY: int[], maxPoints: int) : int =
        let mutable tokens : string[] = PathParser.tokenize(d)
        let mutable count : int[] = ([| 0 |] : int[])
        let mutable fixedPoint : FixedPoint = FixedPoint.getInstance()
        let mutable curX : int = 0
        let mutable curY : int = 0
        let mutable startX : int = 0
        let mutable startY : int = 0
        let mutable idx : int = 0
        while idx < tokens.Length do
            let mutable tok : string = tokens.[(let jt = idx in idx <- idx + 1; jt)]
            let mutable cmd : char = JString.charAt(tok, 0)
            if (cmd = 'M') || (cmd = 'm') then
                let mutable x : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                let mutable y : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                if cmd = 'm' then
                    x <- x + curX
                    y <- y + curY
                curX <- x
                curY <- y
                startX <- x
                startY <- y
                outX.[count.[0]] <- curX
                outY.[count.[0]] <- curY
                count.[0] <- count.[0] + 1
            elif (cmd = 'L') || (cmd = 'l') then
                let mutable x : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                let mutable y : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                if cmd = 'l' then
                    x <- x + curX
                    y <- y + curY
                curX <- x
                curY <- y
                outX.[count.[0]] <- curX
                outY.[count.[0]] <- curY
                count.[0] <- count.[0] + 1
            elif (cmd = 'V') || (cmd = 'v') then
                let mutable y : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                if cmd = 'v' then
                    y <- y + curY
                curY <- y
                outX.[count.[0]] <- curX
                outY.[count.[0]] <- curY
                count.[0] <- count.[0] + 1
            elif (cmd = 'C') || (cmd = 'c') then
                let mutable x1 : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                let mutable y1 : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                let mutable x2 : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                let mutable y2 : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                let mutable x3 : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                let mutable y3 : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                if cmd = 'c' then
                    x1 <- x1 + curX
                    y1 <- y1 + curY
                    x2 <- x2 + curX
                    y2 <- y2 + curY
                    x3 <- x3 + curX
                    y3 <- y3 + curY
                PGUtil.getInstance().flattenCubicBezier(curX, curY, x1, y1, x2, y2, x3, y3, outX, outY, count, maxPoints)
                curX <- x3
                curY <- y3
            elif (cmd = 'Z') || (cmd = 'z') then
                curX <- startX
                curY <- startY
                outX.[count.[0]] <- curX
                outY.[count.[0]] <- curY
                count.[0] <- count.[0] + 1
            while (idx < tokens.Length) && (not (PathParser.isCommand(tokens.[idx]))) do
                if (((cmd = 'M') || (cmd = 'm')) || (cmd = 'L')) || (cmd = 'l') then
                    let mutable x : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                    let mutable y : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                    if (cmd = 'm') || (cmd = 'l') then
                        x <- x + curX
                        y <- y + curY
                    curX <- x
                    curY <- y
                    outX.[count.[0]] <- curX
                    outY.[count.[0]] <- curY
                    count.[0] <- count.[0] + 1
                elif (cmd = 'V') || (cmd = 'v') then
                    let mutable y : int = fixedPoint.toFixed(Double.parseDouble(tokens.[(let jt = idx in idx <- idx + 1; jt)]))
                    if cmd = 'v' then
                        y <- y + curY
                    curY <- y
                    outX.[count.[0]] <- curX
                    outY.[count.[0]] <- curY
                    count.[0] <- count.[0] + 1
        count.[0]
    
    static member isCommand(tok: string) : bool =
        let mutable c : char = JString.charAt(tok, 0)
        JString.indexOf("MmLlVvCcZz", c) >= 0


