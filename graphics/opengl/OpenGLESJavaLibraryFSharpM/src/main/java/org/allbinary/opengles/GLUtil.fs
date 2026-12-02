namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2011 AllBinary
 * 
 * By agreeing to this license you and any business entity you represent are
 * legally bound to the AllBinary Open License Version 1 legal agreement.
 * 
 * You may obtain the AllBinary Open License Version 1 legal agreement from
 * AllBinary or the root directory of AllBinary's AllBinary Platform repository.
 * 
 * Created By: Travis Berthelot
 *   
 *)

[<AllowNullLiteral>]
type GLUtil =
    [<DefaultValue(false)>] val mutable BYTES_PER_FLOAT : int
    [<DefaultValue(false)>] val mutable NULL_FLOAT_BUFFER : FloatBuffer
    [<DefaultValue(false)>] static val mutable private jcell_instance : GLUtil
    static member instance with get() : GLUtil = (GLUtil.jclinit(); GLUtil.jcell_instance) and set (jvalue: GLUtil) = (GLUtil.jclinit(); GLUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GLUtil.jclinitDone then
            GLUtil.jclinitDone <- true
            GLUtil.jclinitBody()
    static member private jclinitBody() : unit =
        GLUtil.jcell_instance <- (new GLUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_GLUtil()
    member this.jfields_GLUtil() : unit =
        this.BYTES_PER_FLOAT <- 4
        this.NULL_FLOAT_BUFFER <- ByteBuffer.allocateDirect(0).asFloatBuffer()
        ()
    
    static member getInstance() : GLUtil =
        GLUtil.instance
    
    abstract makeFloatBuffer3 : p_a: float32 * p_b: float32 * p_c: float32 -> FloatBuffer
    default this.makeFloatBuffer3(p_a: float32, p_b: float32, p_c: float32) : FloatBuffer =
        let mutable b : ByteBuffer = ByteBuffer.allocateDirect((3 * this.BYTES_PER_FLOAT))
        ignore (b.order(ByteOrder.nativeOrder()))
        let mutable buffer : FloatBuffer = b.asFloatBuffer()
        ignore (buffer.put(p_a))
        ignore (buffer.put(p_b))
        ignore (buffer.put(p_c))
        ignore (this.position(buffer, 0))
        buffer
    
    abstract makeFloatBuffer4 : p_a: float32 * p_b: float32 * p_c: float32 * p_d: float32 -> FloatBuffer
    default this.makeFloatBuffer4(p_a: float32, p_b: float32, p_c: float32, p_d: float32) : FloatBuffer =
        let mutable b : ByteBuffer = ByteBuffer.allocateDirect((4 * this.BYTES_PER_FLOAT))
        ignore (b.order(ByteOrder.nativeOrder()))
        let mutable buffer : FloatBuffer = b.asFloatBuffer()
        ignore (buffer.put(p_a))
        ignore (buffer.put(p_b))
        ignore (buffer.put(p_c))
        ignore (buffer.put(p_d))
        ignore (this.position(buffer, 0))
        buffer
    
    abstract makeFloatBuffer : byteBuffer: ByteBuffer -> FloatBuffer
    default this.makeFloatBuffer(byteBuffer: ByteBuffer) : FloatBuffer =
        let mutable b : ByteBuffer = ByteBuffer.allocateDirect((byteBuffer.limit() * this.BYTES_PER_FLOAT))
        ignore (b.order(ByteOrder.nativeOrder()))
        let mutable buffer : FloatBuffer = b.asFloatBuffer()
        let mutable unsigned : int = 0
        let mutable v : float32 = 0.0f
        while byteBuffer.hasRemaining() do
            unsigned <- (int (byteBuffer.get())) &&& 0xFF
            v <- (float32 (unsigned)) / 255.0f
            ignore (buffer.put(v))
        ignore (this.position(buffer, 0))
        buffer
    
    abstract position : buffer: Buffer * newPosition: int -> Buffer
    default this.position(buffer: Buffer, newPosition: int) : Buffer =
        buffer.position(newPosition)
    
    abstract rotateUVs : uvs: float32[] * angleDegrees: float32 * pivotU: float32 * pivotV: float32 -> unit
    default this.rotateUVs(uvs: float32[], angleDegrees: float32, pivotU: float32, pivotV: float32) : unit =
        let mutable angleRad : float = JMath.toRadians(float (angleDegrees))
        let mutable cosA : float = JMath.cos(angleRad)
        let mutable sinA : float = JMath.sin(angleRad)
        let mutable i : int = 0
        while i < uvs.Length do
            let mutable u : float32 = uvs.[i]
            let mutable v : float32 = uvs.[i + 1]
            let mutable du : float32 = u - pivotU
            let mutable dv : float32 = v - pivotV
            let mutable ru : float32 = float32 (((float (float (du)) * cosA) - (float (float (dv)) * sinA))) + pivotU
            let mutable rv : float32 = float32 (((float (float (du)) * sinA) + (float (float (dv)) * cosA))) + pivotV
            uvs.[i] <- ru
            uvs.[i + 1] <- rv
            i <- i + 2


