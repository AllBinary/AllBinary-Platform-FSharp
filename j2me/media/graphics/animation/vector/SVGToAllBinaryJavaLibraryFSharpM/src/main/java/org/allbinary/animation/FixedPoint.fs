namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type FixedPoint =
    [<DefaultValue(false)>] val mutable ONE : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : FixedPoint
    static member instance with get() : FixedPoint = (FixedPoint.jclinit(); FixedPoint.jcell_instance) and set (jvalue: FixedPoint) = (FixedPoint.jclinit(); FixedPoint.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not FixedPoint.jclinitDone then
            FixedPoint.jclinitDone <- true
            FixedPoint.jclinitBody()
    static member private jclinitBody() : unit =
        FixedPoint.jcell_instance <- (new FixedPoint())
        ()
    new () as this =
        {  }
        then
            this.jfields_FixedPoint()
    member this.jfields_FixedPoint() : unit =
        this.ONE <- 1 <<< 16
        ()
    
    static member getInstance() : FixedPoint =
        FixedPoint.instance
    
    abstract toFixed : val_: float -> int
    default this.toFixed(val_: float) : int =
        JR.d2i(float ((val_ * 65536.0)))
    
    abstract toFixed : val_: float32 -> int
    default this.toFixed(val_: float32) : int =
        JR.d2i(float ((val_ * 65536.0f)))
    
    abstract mul : a: int * b: int -> int
    default this.mul(a: int, b: int) : int =
        int (((int64 (a) * int64 (int64 (b))) >>> 16))
    
    abstract div : a: int * b: int -> int
    default this.div(a: int, b: int) : int =
        int ((((int64 (a)) <<< 16) / int64 (int64 (b))))
    
    abstract toInt : fixed_: int -> int
    default this.toInt(fixed_: int) : int =
        fixed_ >>> 16


