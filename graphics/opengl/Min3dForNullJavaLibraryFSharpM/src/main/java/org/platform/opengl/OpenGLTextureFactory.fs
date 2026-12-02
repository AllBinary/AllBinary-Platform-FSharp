namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLTextureFactory =
    inherit PlatformTextureBaseFactory
    [<DefaultValue(false)>] val mutable gluUtils : OpenGLGLUUtils
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLTextureFactory
    static member instance with get() : OpenGLTextureFactory = (OpenGLTextureFactory.jclinit(); OpenGLTextureFactory.jcell_instance) and set (jvalue: OpenGLTextureFactory) = (OpenGLTextureFactory.jclinit(); OpenGLTextureFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLTextureFactory.jclinitDone then
            OpenGLTextureFactory.jclinitDone <- true
            OpenGLTextureFactory.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLTextureFactory.jcell_instance <- (new OpenGLTextureFactory())
        ()
    member this.jfields_OpenGLTextureFactory() : unit =
        this.gluUtils <- OpenGLGLUUtils.getInstance()
        ()
    
    static member getInstance() : OpenGLTextureFactory =
        OpenGLTextureFactory.instance
    
    new () as this =
        { inherit PlatformTextureBaseFactory() }
        then
            this.jfields_OpenGLTextureFactory()
    
    override this.load(gl: GL10, target: int, level: int, image: Image, border: int, flip: bool) : unit =
        raise ((new JRuntimeException()))


