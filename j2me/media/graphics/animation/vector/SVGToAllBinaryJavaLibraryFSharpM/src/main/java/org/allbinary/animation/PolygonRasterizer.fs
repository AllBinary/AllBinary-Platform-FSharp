namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type PolygonRasterizer =
    [<DefaultValue(false)>] static val mutable private jcell_instance : PolygonRasterizer
    static member instance with get() : PolygonRasterizer = (PolygonRasterizer.jclinit(); PolygonRasterizer.jcell_instance) and set (jvalue: PolygonRasterizer) = (PolygonRasterizer.jclinit(); PolygonRasterizer.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PolygonRasterizer.jclinitDone then
            PolygonRasterizer.jclinitDone <- true
            PolygonRasterizer.jclinitBody()
    static member private jclinitBody() : unit =
        PolygonRasterizer.jcell_instance <- (new PolygonRasterizer())
        ()
    new () =
        {  }
    
    static member getInstance() : PolygonRasterizer =
        PolygonRasterizer.instance
    
    abstract getPixelBuffer : svgPath: string * pathX: int[] * pathY: int[] * pixelBuffer: int[] * width: int * height: int -> int[]
    default this.getPixelBuffer(svgPath: string, pathX: int[], pathY: int[], pixelBuffer: int[], width: int, height: int) : int[] =
        let mutable pointCount : int = PathParser.parsePath(svgPath, pathX, pathY, pathX.Length)
        let mutable i : int = 0
        while i < pixelBuffer.Length do
            pixelBuffer.[i] <- 0xFFFFFFFF
            i <- i + 1
        PolygonRasterizer.getInstance().fillPolygon(pathX, pathY, pointCount, pixelBuffer, width, height, 0xFFFF00FF)
        pixelBuffer
    
    abstract fillPolygon : polyX: int[] * polyY: int[] * numPoints: int * buffer: int[] * width: int * height: int * colorRGB: int -> unit
    default this.fillPolygon(polyX: int[], polyY: int[], numPoints: int, buffer: int[], width: int, height: int, colorRGB: int) : unit =
        let mutable jflow = 0
        if numPoints < 3 then
            jflow <- 1
        if jflow = 0 then
            let mutable fixedPoint : FixedPoint = FixedPoint.getInstance()
            let mutable x : int[] = (Array.zeroCreate<int> (numPoints))
            let mutable y : int[] = (Array.zeroCreate<int> (numPoints))
            let mutable minY : int = height
            let mutable maxY : int = 0
            let mutable i : int = 0
            while i < numPoints do
                x.[i] <- fixedPoint.toInt(polyX.[i])
                y.[i] <- fixedPoint.toInt(polyY.[i])
                if y.[i] < minY then
                    minY <- y.[i]
                if y.[i] > maxY then
                    maxY <- y.[i]
                i <- i + 1
            if minY < 0 then
                minY <- 0
            if maxY >= height then
                maxY <- height - 1
            let mutable scanlineX : int[] = (Array.zeroCreate<int> (numPoints))
            let mutable scanY : int = minY
            while jflow = 0 && (scanY <= maxY) do
                let mutable intersectCount : int = 0
                let mutable i : int = 0
                while i < numPoints do
                    let mutable next : int = (i + 1) % numPoints
                    let mutable x1 : int = x.[i]
                    let mutable y1 : int = y.[i]
                    let mutable x2 : int = x.[next]
                    let mutable y2 : int = y.[next]
                    if ((y1 < scanY) && (y2 >= scanY)) || ((y2 < scanY) && (y1 >= scanY)) then
                        if y2 <> y1 then
                            let mutable interX : int = x1 + (((scanY - y1) * (x2 - x1)) / (y2 - y1))
                            scanlineX.[(let jt = intersectCount in intersectCount <- intersectCount + 1; jt)] <- interX
                    i <- i + 1
                let mutable i : int = 0
                while i < (intersectCount - 1) do
                    let mutable j : int = i + 1
                    while j < intersectCount do
                        if scanlineX.[i] > scanlineX.[j] then
                            let mutable temp : int = scanlineX.[i]
                            scanlineX.[i] <- scanlineX.[j]
                            scanlineX.[j] <- temp
                        j <- j + 1
                    i <- i + 1
                let mutable i : int = 0
                while jflow = 0 && (i < intersectCount) do
                    if (i + 1) >= intersectCount then
                        jflow <- 100007
                    if jflow = 0 then
                        let mutable startX : int = scanlineX.[i]
                        let mutable endX : int = scanlineX.[i + 1]
                        if startX < 0 then
                            startX <- 0
                        if endX >= width then
                            endX <- width - 1
                        let mutable rowOffset : int = scanY * width
                        let mutable pixelX : int = startX
                        while pixelX <= endX do
                            buffer.[rowOffset + pixelX] <- colorRGB
                            pixelX <- pixelX + 1
                    if jflow = 200007 then jflow <- 0
                    if jflow = 0 then i <- i + 2
                if jflow = 100007 then jflow <- 0
                if jflow = 200003 then jflow <- 0
                if jflow = 0 then scanY <- scanY + 1
            if jflow = 100003 then jflow <- 0
    
    abstract main : args: string[] -> unit
    default this.main(args: string[]) : unit =
        let mutable width : int = 100
        let mutable height : int = 100
        let mutable pathX : int[] = (Array.zeroCreate<int> (200))
        let mutable pathY : int[] = (Array.zeroCreate<int> (200))
        let mutable pixelBuffer : int[] = (Array.zeroCreate<int> (width * height))
        let mutable svgPath : string = "M 32.139812,81.554575 14.450128,74.294372 V 50.000034 25.705697 l 17.73231,-7.268329 C 41.935209,14.439788 49.953112,11.168898 50,11.168723 c 0.04689,-1.74e-4 8.064791,3.270238 17.817562,7.267583 l 17.73231,7.267899 V 50 74.295795 l -17.73231,7.2679 c -9.752771,3.997344 -17.789855,7.264116 -17.860188,7.259492 -0.07033,-0.0046 -8.088235,-3.275499 -17.817562,-7.268612 z"
        ignore (PolygonRasterizer.getInstance().getPixelBuffer(svgPath, pathX, pathY, pixelBuffer, width, height))
        ()


