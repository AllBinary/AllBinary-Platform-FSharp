namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLGLUUtils =
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLGLUUtils
    static member instance with get() : OpenGLGLUUtils = (OpenGLGLUUtils.jclinit(); OpenGLGLUUtils.jcell_instance) and set (jvalue: OpenGLGLUUtils) = (OpenGLGLUUtils.jclinit(); OpenGLGLUUtils.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLGLUUtils.jclinitDone then
            OpenGLGLUUtils.jclinitDone <- true
            OpenGLGLUUtils.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLGLUUtils.jcell_instance <- (new OpenGLGLUUtils())
        ()
    new () =
        {  }
    
    static member getInstance() : OpenGLGLUUtils =
        OpenGLGLUUtils.instance
    
    abstract makeByteBuffer : bmp: OpenGLBitmap * flip: bool -> ByteBuffer
    default this.makeByteBuffer(bmp: OpenGLBitmap, flip: bool) : ByteBuffer =
        raise ((new JRuntimeException()))
    
    abstract texImage2D : gl: GL10 * glVersion: string * target: int * level: int * generateMipMap: bool * openGLESImage: OpenGLESImage * border: int * flip: bool -> unit
    default this.texImage2D(gl: GL10, glVersion: string, target: int, level: int, generateMipMap: bool, openGLESImage: OpenGLESImage, border: int, flip: bool) : unit =
        raise ((new JRuntimeException()))
    
    abstract texImage2D : gl: GL10 * glVersion: string * target: int * level: int * generateMipMap: bool * bitmap: OpenGLBitmap * border: int * flip: bool -> unit
    default this.texImage2D(gl: GL10, glVersion: string, target: int, level: int, generateMipMap: bool, bitmap: OpenGLBitmap, border: int, flip: bool) : unit =
        raise ((new JRuntimeException()))


