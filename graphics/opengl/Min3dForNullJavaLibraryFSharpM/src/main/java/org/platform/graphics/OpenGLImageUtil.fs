namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLImageUtil =
    inherit OpenGLImageUtilBase
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLImageUtil
    static member instance with get() : OpenGLImageUtil = (OpenGLImageUtil.jclinit(); OpenGLImageUtil.jcell_instance) and set (jvalue: OpenGLImageUtil) = (OpenGLImageUtil.jclinit(); OpenGLImageUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLImageUtil.jclinitDone then
            OpenGLImageUtil.jclinitDone <- true
            OpenGLImageUtil.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLImageUtil.jcell_instance <- (new OpenGLImageUtil())
        ()
    new () =
        { inherit OpenGLImageUtilBase() }
    
    static member getInstance() : OpenGLImageUtil =
        OpenGLImageUtil.instance


