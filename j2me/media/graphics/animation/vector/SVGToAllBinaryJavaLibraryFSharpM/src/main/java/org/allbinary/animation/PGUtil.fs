namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type PGUtil =
    [<DefaultValue(false)>] static val mutable private jcell_instance : PGUtil
    static member instance with get() : PGUtil = (PGUtil.jclinit(); PGUtil.jcell_instance) and set (jvalue: PGUtil) = (PGUtil.jclinit(); PGUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PGUtil.jclinitDone then
            PGUtil.jclinitDone <- true
            PGUtil.jclinitBody()
    static member private jclinitBody() : unit =
        PGUtil.jcell_instance <- (new PGUtil())
        ()
    new () =
        {  }
    
    static member getInstance() : PGUtil =
        PGUtil.instance
    
    abstract flattenCubicBezier : x0: int * y0: int * x1: int * y1: int * x2: int * y2: int * x3: int * y3: int * outX: int[] * outY: int[] * count: int[] * maxPoints: int -> unit
    default this.flattenCubicBezier(x0: int, y0: int, x1: int, y1: int, x2: int, y2: int, x3: int, y3: int, outX: int[], outY: int[], count: int[], maxPoints: int) : unit =
        let mutable fixedPoint : FixedPoint = FixedPoint.getInstance()
        let mutable steps : int = 10
        let mutable i : int = 1
        while i <= steps do
            let mutable t : int = fixedPoint.div(fixedPoint.toFixed(float (i)), fixedPoint.toFixed(steps))
            let mutable mt : int = fixedPoint.ONE - t
            let mutable mt3 : int = fixedPoint.mul(fixedPoint.mul(mt, mt), mt)
            let mutable mt2t3 : int = 3 * fixedPoint.mul(fixedPoint.mul(mt, mt), t)
            let mutable mtt23 : int = 3 * fixedPoint.mul(fixedPoint.mul(mt, t), t)
            let mutable t3 : int = fixedPoint.mul(fixedPoint.mul(t, t), t)
            let mutable x : int = ((fixedPoint.mul(mt3, x0) + fixedPoint.mul(mt2t3, x1)) + fixedPoint.mul(mtt23, x2)) + fixedPoint.mul(t3, x3)
            let mutable y : int = ((fixedPoint.mul(mt3, y0) + fixedPoint.mul(mt2t3, y1)) + fixedPoint.mul(mtt23, y2)) + fixedPoint.mul(t3, y3)
            if count.[0] < maxPoints then
                outX.[count.[0]] <- x
                outY.[count.[0]] <- y
                count.[0] <- count.[0] + 1
            i <- i + 1


