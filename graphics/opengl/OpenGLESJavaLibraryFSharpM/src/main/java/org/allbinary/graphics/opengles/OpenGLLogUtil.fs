namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLLogUtil =
    [<DefaultValue(false)>] val mutable MAX_TEXTURE : string
    [<DefaultValue(false)>] val mutable LOG_ERROR : string
    [<DefaultValue(false)>] val mutable IMAGE : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLLogUtil
    static member instance with get() : OpenGLLogUtil = (OpenGLLogUtil.jclinit(); OpenGLLogUtil.jcell_instance) and set (jvalue: OpenGLLogUtil) = (OpenGLLogUtil.jclinit(); OpenGLLogUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLLogUtil.jclinitDone then
            OpenGLLogUtil.jclinitDone <- true
            OpenGLLogUtil.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLLogUtil.jcell_instance <- (new OpenGLLogUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_OpenGLLogUtil()
    member this.jfields_OpenGLLogUtil() : unit =
        this.MAX_TEXTURE <- " Max Texture Size: "
        this.LOG_ERROR <- "logError"
        this.IMAGE <- " Image: "
        ()
    
    static member getInstance() : OpenGLLogUtil =
        OpenGLLogUtil.instance
    
    abstract logError : gl: GL10 -> unit
    default this.logError(gl: GL10) : unit =
        let mutable error : int = gl.glGetError()
        if error <> GL10.GL_NO_ERROR then
            let mutable stringBuffer : StringMaker = (new StringMaker())
            ignore (stringBuffer.append(OpenGLStrings.getInstance().GL_ERROR_LABEL))
            ignore (stringBuffer.appendint(error))
            if error = 1281 then
                ignore (stringBuffer.append(this.MAX_TEXTURE))
                let mutable maxTextureSize : int[] = (Array.zeroCreate<int> (1))
                gl.glGetIntegerv(GL10.GL_MAX_TEXTURE_SIZE, maxTextureSize, 0)
                ignore (stringBuffer.appendint(maxTextureSize.[0]))
            if error = 1280 then
                PreLogUtil.put(stringBuffer.ToString(), this, OpenGLStrings.getInstance().SET)
            else
                ForcedLogUtil.log(stringBuffer.ToString(), this)
    
    abstract logError : gl: GL10 * image: Image -> unit
    default this.logError(gl: GL10, image: Image) : unit =
        let mutable error : int = gl.glGetError()
        if error <> GL10.GL_NO_ERROR then
            let mutable stringBuffer : StringMaker = (new StringMaker())
            ignore (stringBuffer.append(OpenGLStrings.getInstance().GL_ERROR_LABEL))
            ignore (stringBuffer.appendint(error))
            if error = 1281 then
                ignore (stringBuffer.append(this.MAX_TEXTURE))
                let mutable maxTextureSize : int[] = (Array.zeroCreate<int> (1))
                gl.glGetIntegerv(GL10.GL_MAX_TEXTURE_SIZE, maxTextureSize, 0)
                ignore (stringBuffer.appendint(maxTextureSize.[0]))
            ignore (stringBuffer.append(this.IMAGE))
            ignore (stringBuffer.append(image.ToString()))
            PreLogUtil.put(stringBuffer.ToString(), this, this.LOG_ERROR)


