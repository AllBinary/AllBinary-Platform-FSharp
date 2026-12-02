namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLStrings =
    [<DefaultValue(false)>] val mutable GL_ERROR_LABEL : string
    [<DefaultValue(false)>] val mutable SET : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLStrings
    static member instance with get() : OpenGLStrings = (OpenGLStrings.jclinit(); OpenGLStrings.jcell_instance) and set (jvalue: OpenGLStrings) = (OpenGLStrings.jclinit(); OpenGLStrings.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLStrings.jclinitDone then
            OpenGLStrings.jclinitDone <- true
            OpenGLStrings.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLStrings.jcell_instance <- (new OpenGLStrings())
        ()
    new () as this =
        {  }
        then
            this.jfields_OpenGLStrings()
    member this.jfields_OpenGLStrings() : unit =
        this.GL_ERROR_LABEL <- "GLError: "
        this.SET <- "set(GL10)"
        ()
    
    static member getInstance() : OpenGLStrings =
        OpenGLStrings.instance


