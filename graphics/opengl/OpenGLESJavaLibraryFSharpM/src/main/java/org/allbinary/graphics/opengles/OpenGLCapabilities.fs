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
type OpenGLCapabilities =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable CUSTOM_GL_SURFACE_VIEW : bool
    [<DefaultValue(false)>] val mutable stringUtil : StringUtil
    [<DefaultValue(false)>] val mutable initialized : bool
    [<DefaultValue(false)>] val mutable glVersionString : string
    [<DefaultValue(false)>] val mutable glShaderVersionString : string
    [<DefaultValue(false)>] val mutable shaderVersion : int
    [<DefaultValue(false)>] val mutable glRenderer : string
    [<DefaultValue(false)>] val mutable glVendor : string
    [<DefaultValue(false)>] val mutable glExtensions : string
    [<DefaultValue(false)>] val mutable possiblyAccelerated : bool
    [<DefaultValue(false)>] val mutable acceleratedString : string
    [<DefaultValue(false)>] val mutable maxTextureSize : int
    [<DefaultValue(false)>] val mutable VERSION_1_0 : string
    [<DefaultValue(false)>] val mutable VERSION_1_1 : string
    [<DefaultValue(false)>] val mutable VERSION_2_0 : string
    [<DefaultValue(false)>] val mutable VERSION_3_0 : string
    [<DefaultValue(false)>] val mutable VERSION_3_1 : string
    [<DefaultValue(false)>] val mutable VERSION_3_2 : string
    [<DefaultValue(false)>] val mutable VERSION_HIGHER_THAN_EXISTS : string
    [<DefaultValue(false)>] val mutable VERSION_UNK : string
    [<DefaultValue(false)>] val mutable GL_EXT_GPU_SHADER_100 : string
    [<DefaultValue(false)>] val mutable GL_EXT_GPU_SHADER4 : string
    [<DefaultValue(false)>] val mutable glVersion : string
    [<DefaultValue(false)>] val mutable glInstanceVersion : string
    [<DefaultValue(false)>] val mutable glExtensionDrawTexture : bool
    [<DefaultValue(false)>] val mutable glThreedDrawTexture : bool
    [<DefaultValue(false)>] val mutable glExtensionGPUShader4 : bool
    [<DefaultValue(false)>] val mutable glExtensionGPUShader100 : bool
    [<DefaultValue(false)>] val mutable vertexBufferObjectSupport : bool
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLCapabilities
    static member instance with get() : OpenGLCapabilities = (OpenGLCapabilities.jclinit(); OpenGLCapabilities.jcell_instance) and set (jvalue: OpenGLCapabilities) = (OpenGLCapabilities.jclinit(); OpenGLCapabilities.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLCapabilities.jclinitDone then
            OpenGLCapabilities.jclinitDone <- true
            OpenGLCapabilities.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLCapabilities.jcell_instance <- (new OpenGLCapabilities())
        ()
    member this.jfields_OpenGLCapabilities() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.CUSTOM_GL_SURFACE_VIEW <- true
        this.stringUtil <- StringUtil.getInstance()
        this.initialized <- false
        this.glVersionString <- this.stringUtil.EMPTY_STRING
        this.glShaderVersionString <- this.stringUtil.EMPTY_STRING
        this.shaderVersion <- 0
        this.glRenderer <- this.stringUtil.EMPTY_STRING
        this.glVendor <- this.stringUtil.EMPTY_STRING
        this.glExtensions <- this.stringUtil.EMPTY_STRING
        this.acceleratedString <- this.stringUtil.EMPTY_STRING
        this.maxTextureSize <- 64
        this.VERSION_1_0 <- "1.0"
        this.VERSION_1_1 <- "1.1"
        this.VERSION_2_0 <- "2.0"
        this.VERSION_3_0 <- "3.0"
        this.VERSION_3_1 <- "3.1"
        this.VERSION_3_2 <- "3.2"
        this.VERSION_HIGHER_THAN_EXISTS <- "999.999"
        this.VERSION_UNK <- "Unk"
        this.GL_EXT_GPU_SHADER_100 <- "GL_ARB_shading_language_100"
        this.GL_EXT_GPU_SHADER4 <- "GL_EXT_gpu_shader4"
        this.glVersion <- this.glVersionString
        this.glInstanceVersion <- this.VERSION_UNK
        ()
    
    static member getInstance() : OpenGLCapabilities =
        OpenGLCapabilities.instance
    
    new () as this =
        {  }
        then
            this.jfields_OpenGLCapabilities()
    
    abstract isInitialized : unit -> bool
    default this.isInitialized() : bool =
        this.initialized
    
    member this.requireInitialization() : unit =
        ()
    
    abstract initCapabilities : gl: GL10 -> unit
    default this.initCapabilities(gl: GL10) : unit =
        let mutable METHOD_NAME : string = "initGLCapabilities"
        try
            let mutable features : Features = Features.getInstance()
            let mutable openGLFeatureFactory : OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            let mutable openGLImageSpecificFactory : OpenGLImageSpecificFactory = OpenGLImageSpecificFactory.getInstance()
            let mutable stringBuffer : StringMaker = (new StringMaker())
            this.glVersionString <- gl.glGetString(GL10.GL_VERSION)
            let mutable GL_SHADING_LANGUAGE_VERSION : int = 0x8b8c
            this.glShaderVersionString <- gl.glGetString(GL_SHADING_LANGUAGE_VERSION)
            if (JR.same(this.glShaderVersionString, null)) then
                this.glShaderVersionString <- this.stringUtil.EMPTY_STRING
            try
                if (not (JR.same(this.glShaderVersionString, null))) && (JString.indexOf(this.glShaderVersionString, '.') >= 0) then
                    let mutable startIndex : int = JString.lastIndexOf(this.glShaderVersionString, ' ')
                    if startIndex >= 0 then
                        this.glShaderVersionString <- JString.substring(this.glShaderVersionString, (startIndex + 1))
                    this.shaderVersion <- Integer.parseInt(JString.replace(this.glShaderVersionString, CommonSeps.getInstance().PERIOD, StringUtil.getInstance().EMPTY_STRING))
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                    this.logUtil.put(commonStrings.EXCEPTION, this, METHOD_NAME, e)
                | _ -> reraise ()
            this.glRenderer <- gl.glGetString(GL10.GL_RENDERER)
            this.glVendor <- gl.glGetString(GL10.GL_VENDOR)
            this.glExtensions <- gl.glGetString(GL10.GL_EXTENSIONS)
            if JString.indexOf(this.glExtensions, this.GL_EXT_GPU_SHADER_100) >= 0 then
                this.glExtensionGPUShader100 <- true
            else
                this.glExtensionGPUShader100 <- false
            if JString.indexOf(this.glExtensions, this.GL_EXT_GPU_SHADER4) >= 0 then
                this.glExtensionGPUShader4 <- true
            else
                this.glExtensionGPUShader4 <- false
            if (JR.same(this.glRenderer, null)) then
                this.glRenderer <- this.stringUtil.EMPTY_STRING
            if JString.indexOf(JString.toLowerCase(this.glRenderer), "pixelflinger") >= 0 then
                this.acceleratedString <- JR.nn("Probably Not for ") + JR.nn(this.glRenderer)
                this.possiblyAccelerated <- false
            else
                this.acceleratedString <- JR.nn("Probably for ") + JR.nn(this.glRenderer)
                this.possiblyAccelerated <- true
            this.glExtensionDrawTexture <- false
            if (JR.same(this.glVersionString, null)) then
                this.glVersionString <- this.stringUtil.EMPTY_STRING
                this.glVersion <- this.VERSION_UNK
            elif JString.indexOf(this.glVersionString, " 1.0") >= 0 then
                this.glVersion <- this.VERSION_1_0
            elif JString.indexOf(this.glVersionString, " 1.1") >= 0 then
                this.glVersion <- this.VERSION_1_1
            else
                this.glVersion <- this.VERSION_UNK
            if (box (gl) :? GL11) then
                this.glInstanceVersion <- this.VERSION_1_1
            elif (box (gl) :? GL10) then
                this.glInstanceVersion <- this.VERSION_1_0
            if (JR.same(this.glVendor, null)) then
                this.glVendor <- this.stringUtil.EMPTY_STRING
            if (JR.same(this.glExtensions, null)) then
                this.glExtensions <- this.stringUtil.EMPTY_STRING
            if this.possiblyAccelerated then
                PreLogUtil.put((new StringMaker()).append("VBO:?").appendboolean(((JR.sameString(this.glInstanceVersion, this.VERSION_1_1)))).append("||").appendboolean(this.isExtension(openGLFeatureFactory.OPENGL_VERTEX_BUFFER_OBJECT)).ToString(), this, METHOD_NAME)
                if (((JR.sameString(this.glInstanceVersion, this.VERSION_1_1))) || this.isExtension(openGLFeatureFactory.OPENGL_VERTEX_BUFFER_OBJECT)) then
                    if AndroidUtil.isAndroid() then
                        PreLogUtil.put("VBO implementation was detected, but disabled by default for Android", this, METHOD_NAME)
                    else
                        PreLogUtil.put("VBO implementation was detected, but disabled for now", this, METHOD_NAME)
            let mutable stringUtil : StringUtil = StringUtil.getInstance()
            if features.isDefault(openGLFeatureFactory.OPENGL_AUTO_SELECT) then
                if this.vertexBufferObjectSupport then
                    openGLImageSpecificFactory.setImageFactory((new OpenGLESGL11VBOImageFactory()))
                else
                    ignore (stringBuffer.append("OpenGL is on but "))
                    ignore (stringBuffer.append(stringUtil.toString(openGLFeatureFactory.OPENGL_DRAW_TEXTURE)))
                    ignore (stringBuffer.append(" was not available"))
                    PreLogUtil.put(stringBuffer.ToString(), this, METHOD_NAME)
                    openGLImageSpecificFactory.setImageFactory((new OpenGLESGL10ImageFactory()))
            else
                ignore (stringBuffer.append(stringUtil.toString(openGLFeatureFactory.OPENGL_AUTO_SELECT)))
                ignore (stringBuffer.append(" is not on"))
                PreLogUtil.put(stringBuffer.ToString(), this, METHOD_NAME)
                openGLImageSpecificFactory.setImageFactory((new OpenGLESGL10ImageFactory()))
            let mutable maxTextureSizeArray : int[] = (Array.zeroCreate<int> (1))
            gl.glGetIntegerv(GL10.GL_MAX_TEXTURE_SIZE, maxTextureSizeArray, 0)
            this.maxTextureSize <- maxTextureSizeArray.[0]
            this.initialized <- true
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, METHOD_NAME, e)
            | _ -> reraise ()
    
    member this.isExtension(gameFeature: OpenGLFeature) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable index : int = JString.indexOf(this.glExtensions, gameFeature.getName())
        if index >= 0 then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract isGlExtensionDrawTexture : unit -> bool
    default this.isGlExtensionDrawTexture() : bool =
        this.requireInitialization()
        this.glExtensionDrawTexture
    
    abstract isGlExtensionGPUShader100 : unit -> bool
    default this.isGlExtensionGPUShader100() : bool =
        this.glExtensionGPUShader100
    
    abstract isGlExtensionGPUShader4 : unit -> bool
    default this.isGlExtensionGPUShader4() : bool =
        this.requireInitialization()
        this.glExtensionGPUShader4
    
    abstract getGlVersion : unit -> string
    default this.getGlVersion() : string =
        this.requireInitialization()
        this.glVersion
    
    abstract getGlVersionString : unit -> string
    default this.getGlVersionString() : string =
        this.requireInitialization()
        this.glVersionString
    
    abstract getGlShaderVersion : unit -> string
    default this.getGlShaderVersion() : string =
        this.requireInitialization()
        this.glShaderVersionString
    
    abstract isGlThreedDrawTexture : unit -> bool
    default this.isGlThreedDrawTexture() : bool =
        this.requireInitialization()
        this.glThreedDrawTexture
    
    abstract getGlRenderer : unit -> string
    default this.getGlRenderer() : string =
        this.requireInitialization()
        this.glRenderer
    
    abstract isVertexBufferObjectSupport : unit -> bool
    default this.isVertexBufferObjectSupport() : bool =
        this.requireInitialization()
        this.vertexBufferObjectSupport
    
    abstract isTextureSizeValid : widthAndHeight: int -> bool
    default this.isTextureSizeValid(widthAndHeight: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        this.requireInitialization()
        if this.maxTextureSize >= widthAndHeight then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.ToString() : string =
        let mutable commonSeps : CommonSeps = CommonSeps.getInstance()
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("GL_VERSION: "))
        ignore (stringBuffer.append(this.glVersionString))
        ignore (stringBuffer.append(" GL_SHADING_LANGUAGE_VERSION: "))
        ignore (stringBuffer.append(this.glShaderVersionString))
        ignore (stringBuffer.append(" GL_RENDERER: "))
        ignore (stringBuffer.append(this.glRenderer))
        ignore (stringBuffer.append(" GL_VENDOR: "))
        ignore (stringBuffer.append(this.glVendor))
        ignore (stringBuffer.append(commonSeps.NEW_LINE))
        ignore (stringBuffer.append(" Is Accelerated: "))
        ignore (stringBuffer.append(this.acceleratedString))
        ignore (stringBuffer.append(commonSeps.NEW_LINE))
        ignore (stringBuffer.append(" VBO Support: "))
        ignore (stringBuffer.appendboolean(this.isVertexBufferObjectSupport()))
        ignore (stringBuffer.append(commonSeps.NEW_LINE))
        ignore (stringBuffer.append(" Max Texture Size: "))
        ignore (stringBuffer.appendint(this.maxTextureSize))
        ignore (stringBuffer.append(commonSeps.NEW_LINE))
        ignore (stringBuffer.append(" GL_EXTENSIONS: "))
        try
            let mutable tokenizer : Tokenizer = (new Tokenizer(commonSeps.SPACE))
            let mutable list_ : BasicArrayList = tokenizer.getTokensFromString(this.glExtensions, (new BasicArrayListD()))
            let mutable size : int = list_.size()
            let mutable index : int = 0
            while index < size do
                ignore (stringBuffer.append(commonSeps.NEW_LINE))
                ignore (stringBuffer.append(this.stringUtil.toString(list_.objectArray.[index])))
                index <- index + 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                PreLogUtil.putOE(commonStrings.EXCEPTION, this, commonStrings.TOSTRING, e)
            | _ -> reraise ()
        stringBuffer.ToString()


