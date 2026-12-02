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
type OpenGLConfiguration =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable FILE : string
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable tsUtil : TsUtil
    [<DefaultValue(false)>] val mutable opengl : bool
    [<DefaultValue(false)>] val mutable type_ : OpenGLFeature
    [<DefaultValue(false)>] val mutable imageColor : OpenGLFeature
    [<DefaultValue(false)>] val mutable color : OpenGLFeature
    [<DefaultValue(false)>] val mutable versionSelector : OpenGLFeature
    [<DefaultValue(false)>] static val mutable private jcell_instance : obj
    static member instance with get() : obj = (OpenGLConfiguration.jclinit(); OpenGLConfiguration.jcell_instance) and set (jvalue: obj) = (OpenGLConfiguration.jclinit(); OpenGLConfiguration.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLConfiguration.jclinitDone then
            OpenGLConfiguration.jclinitDone <- true
            OpenGLConfiguration.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLConfiguration.jcell_instance <- NullUtil.getInstance().NULL_OBJECT
        ()
    member this.jfields_OpenGLConfiguration() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.FILE <- "OpenGLConfiguration.dat"
        this.commonStrings <- CommonStrings.getInstance()
        this.tsUtil <- TsUtil.getInstance()
        this.opengl <- false
        this.type_ <- OpenGLFeatureFactory.getInstance().OPENGL_AS_GAME_THREAD
        this.imageColor <- OpenGLFeatureFactory.getInstance().IMAGE_COLOR_DEPTH_4444
        this.color <- OpenGLFeatureFactory.getInstance().IMAGE_COLOR_DEPTH_4444
        this.versionSelector <- OpenGLFeatureFactory.getInstance().OPENGL_AUTO_SELECT
        ()
    
    static member getInstance() : OpenGLConfiguration =
        if (JR.same(OpenGLConfiguration.instance, NullUtil.getInstance().NULL_OBJECT)) then
            OpenGLConfiguration.instance <- (new OpenGLConfiguration())
        (box (OpenGLConfiguration.instance) :?> OpenGLConfiguration)
    
    new () as this =
        {  }
        then
            this.jfields_OpenGLConfiguration()
            this.jctor1()
    member this.jctor1() : unit =
        try
            if FileFactory.getInstance_jstatic().isFile(this.FILE) then
                this.read()
            else
                this.write()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.commonStrings.CONSTRUCTOR, e)
            | _ -> reraise ()
        ()
    
    member this.read() : unit =
        let mutable openGLFeatureFactory : OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        let mutable fileInputStreamFactory : FileStreamFactory = FileStreamFactory.getInstance()
        let mutable fileInputStream : InputStream = fileInputStreamFactory.getFileInputStreamInstance(StringUtil.getInstance().EMPTY_STRING, this.FILE)
        let mutable dataInputStream : DataInputStream = (new DataInputStream(fileInputStream))
        let mutable openGLValue : int = dataInputStream.readInt()
        if openGLValue = 0 then
            this.setOpenGL(false)
        elif openGLValue = 1 then
            this.setOpenGL(true)
        else
            raise ((new JException("Invalid OpenGL Setting")))
        let mutable version : string = dataInputStream.readUTF()
        if this.tsUtil.compareTo(version, openGLFeatureFactory.OPENGL_AUTO_SELECT.getName()) = 0 then
            this.setVersionSelector(openGLFeatureFactory.OPENGL_AUTO_SELECT)
        elif this.tsUtil.compareTo(version, openGLFeatureFactory.OPENGL_MINIMUM.getName()) = 0 then
            this.setVersionSelector(openGLFeatureFactory.OPENGL_MINIMUM)
        else
            raise ((new JException((JR.nn("OpenGLConfiguration: Error reading version selector: ") + JR.nn(version)))))
        let mutable type_ : string = dataInputStream.readUTF()
        if this.tsUtil.compareTo(type_, openGLFeatureFactory.OPENGL_AS_GAME_THREAD.getName()) = 0 then
            this.setType(openGLFeatureFactory.OPENGL_AS_GAME_THREAD)
        elif this.tsUtil.compareTo(type_, openGLFeatureFactory.OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS.getName()) = 0 then
            this.setType(openGLFeatureFactory.OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS)
        else
            raise ((new JException("OpenGLConfiguration: Error reading image color")))
        let mutable imageColor : string = dataInputStream.readUTF()
        if this.tsUtil.compareTo(imageColor, openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444.getName()) = 0 then
            this.setImageColor(openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444)
        elif this.tsUtil.compareTo(imageColor, openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444.getName()) = 0 then
            this.setImageColor(openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444)
        elif this.tsUtil.compareTo(imageColor, openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444.getName()) = 0 then
            this.setImageColor(openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444)
        else
            raise ((new JException((JR.nn("OpenGLConfiguration: Error reading image color: ") + JR.nn(imageColor)))))
        let mutable color : string = dataInputStream.readUTF()
        if this.tsUtil.compareTo(color, openGLFeatureFactory.OPENGL_COLOR_DEPTH_4444.getName()) = 0 then
            this.setColor(openGLFeatureFactory.OPENGL_COLOR_DEPTH_4444)
        elif this.tsUtil.compareTo(color, openGLFeatureFactory.OPENGL_COLOR_DEPTH_565.getName()) = 0 then
            this.setColor(openGLFeatureFactory.OPENGL_COLOR_DEPTH_565)
        elif this.tsUtil.compareTo(color, openGLFeatureFactory.OPENGL_COLOR_DEPTH_8888.getName()) = 0 then
            this.setColor(openGLFeatureFactory.OPENGL_COLOR_DEPTH_8888)
        else
            raise ((new JException((JR.nn("OpenGLConfiguration: Error reading color: ") + JR.nn(color)))))
        PreLogUtil.put((JR.nn("Read Configuration: ") + JR.nn(this.ToString())), this, "read")
        ()
    
    abstract write : unit -> unit
    default this.write() : unit =
        let mutable closeable : Closeable = NullCloseable.NULL_CLOSEABLE
        try
            try
                PreLogUtil.put((JR.nn("Write Configuration: ") + JR.nn(this.ToString())), this, "write")
                let mutable fileInputStreamFactory : FileStreamFactory = FileStreamFactory.getInstance()
                let mutable fileOutputStream : OutputStream = fileInputStreamFactory.getFileOutputStreamInstance(StringUtil.getInstance().EMPTY_STRING, this.FILE)
                let mutable dataOutputStream : AbDataOutputStream = (new AbDataOutputStream(fileOutputStream))
                closeable <- dataOutputStream
                if this.isOpenGL() then
                    ignore (dataOutputStream.writeInt(1))
                else
                    ignore (dataOutputStream.writeInt(0))
                ignore (dataOutputStream.writeUTF(this.getVersionSelector().getName()))
                ignore (dataOutputStream.writeUTF(this.getType().getName()))
                ignore (dataOutputStream.writeUTF(this.getImageColor().getName()))
                ignore (dataOutputStream.writeUTF(this.getColor().getName()))
                ignore (dataOutputStream.flush())
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    raise (e)
                | _ -> reraise ()
        finally
            ignore (StreamUtil.getInstance().close(closeable))
    
    abstract init : unit -> unit
    default this.init() : unit =
        let mutable features : Features = Features.getInstance()
        if ChangedGameFeatureListener.getInstance().isChangedFeature(MainFeatureFactory.getInstance().STATIC) then
            let mutable openGLFeatureFactory : OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            if this.isOpenGL() then
                if (features.isFeature(openGLFeatureFactory.OPENGL_2D) || features.isFeature(openGLFeatureFactory.OPENGL_3D)) || features.isFeature(openGLFeatureFactory.OPENGL_2D_AND_3D) then
                    if not (features.isDefault(OpenGLFeatureFactory.getInstance().OPENGL)) then
                        this.logUtil.putF("Turning on OpenGL as Default", this, this.commonStrings.INIT)
                        features.addDefault(OpenGLFeatureFactory.getInstance().OPENGL)
                        this.logUtil.putF((JR.nn("Using OpenGL Type Feature: ") + JR.str(this.getType())), this, this.commonStrings.INIT)
                        features.addDefault(this.getType())
                        this.logUtil.putF((JR.nn("Using OpenGL ImageColor Feature: ") + JR.str(this.getImageColor())), this, this.commonStrings.INIT)
                        features.addDefault(this.getImageColor())
                        this.logUtil.putF((JR.nn("Using OpenGL Color Feature: ") + JR.str(this.getColor())), this, this.commonStrings.INIT)
                        features.addDefault(this.getColor())
                        this.logUtil.putF((JR.nn("Using OpenGL Version Selector Feature: ") + JR.str(this.getVersionSelector())), this, this.commonStrings.INIT)
                        features.addDefault(this.getVersionSelector())
                else
                    this.logUtil.putF("OpenGL is enabled, but this game does not support OpenGL (Probably from installing with the same package name from a game that had OpenGL available)", this, this.commonStrings.INIT)
            else
                this.logUtil.putF("OpenGL is Off", this, this.commonStrings.INIT)
        else
            if this.isOpenGL() && (not (features.isDefault(OpenGLFeatureFactory.getInstance().OPENGL))) then
                PreLogUtil.put("OpenGL is set but not Enabled since statics where not cleared (Reboot or Complete exit is Required)", this, this.commonStrings.INIT)
        PreLogUtil.put(this.ToString(), this, this.commonStrings.INIT)
        ()
    
    abstract update : gameFeature: Feature * colorLocked: bool -> unit
    default this.update(gameFeature: Feature, colorLocked: bool) : unit =
        let mutable features : Features = Features.getInstance()
        let mutable openGLFeatureFactory : OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        let mutable modified : bool = false
        if (JR.same(gameFeature, openGLFeatureFactory.OPENGL)) then
            if features.isFeature(gameFeature) then
                if not (this.isOpenGL()) then
                    this.setOpenGL(true)
                    modified <- true
            else
                if this.isOpenGL() then
                    this.setOpenGL(false)
                    modified <- true
        if ((JR.same(gameFeature, openGLFeatureFactory.OPENGL_AND_GAME_HAVE_DIFFERENT_THREADS))) || ((JR.same(gameFeature, openGLFeatureFactory.OPENGL_AS_GAME_THREAD))) then
            if features.isFeature(gameFeature) then
                if not (JR.same(gameFeature, this.getType())) then
                    this.setType((box (gameFeature) :?> OpenGLFeature))
                    modified <- true
        if (((JR.same(gameFeature, openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444))) || ((JR.same(gameFeature, openGLFeatureFactory.IMAGE_COLOR_DEPTH_565)))) || ((JR.same(gameFeature, openGLFeatureFactory.IMAGE_COLOR_DEPTH_8888))) then
            if features.isFeature(gameFeature) then
                if not (JR.same(this.getImageColor(), gameFeature)) then
                    this.setImageColor((box (gameFeature) :?> OpenGLFeature))
                    if colorLocked then
                        if (JR.same(gameFeature, openGLFeatureFactory.IMAGE_COLOR_DEPTH_4444)) then
                            this.setColor(openGLFeatureFactory.OPENGL_COLOR_DEPTH_4444)
                        elif (JR.same(gameFeature, openGLFeatureFactory.IMAGE_COLOR_DEPTH_565)) then
                            this.setColor(openGLFeatureFactory.OPENGL_COLOR_DEPTH_565)
                        elif (JR.same(gameFeature, openGLFeatureFactory.IMAGE_COLOR_DEPTH_8888)) then
                            this.setColor(openGLFeatureFactory.OPENGL_COLOR_DEPTH_8888)
                    modified <- true
        if (((JR.same(gameFeature, openGLFeatureFactory.OPENGL_COLOR_DEPTH_4444))) || ((JR.same(gameFeature, openGLFeatureFactory.OPENGL_COLOR_DEPTH_565)))) || ((JR.same(gameFeature, openGLFeatureFactory.OPENGL_COLOR_DEPTH_8888))) then
            if features.isFeature(gameFeature) then
                if not (JR.same(this.getColor(), gameFeature)) then
                    this.setColor((box (gameFeature) :?> OpenGLFeature))
                    modified <- true
        if ((JR.same(gameFeature, openGLFeatureFactory.OPENGL_AUTO_SELECT))) || ((JR.same(gameFeature, openGLFeatureFactory.OPENGL_MINIMUM))) then
            if features.isFeature(gameFeature) then
                this.setVersionSelector((box (gameFeature) :?> OpenGLFeature))
            modified <- true
        if modified then
            this.write()
    
    abstract setOpenGL : opengl: bool -> unit
    default this.setOpenGL(opengl: bool) : unit =
        this.opengl <- opengl
    
    abstract isOpenGL : unit -> bool
    default this.isOpenGL() : bool =
        this.opengl
    
    abstract setImageColor : imageColor: OpenGLFeature -> unit
    default this.setImageColor(imageColor: OpenGLFeature) : unit =
        this.imageColor <- imageColor
    
    abstract getImageColor : unit -> OpenGLFeature
    default this.getImageColor() : OpenGLFeature =
        this.imageColor
    
    abstract setColor : color: OpenGLFeature -> unit
    default this.setColor(color: OpenGLFeature) : unit =
        this.color <- color
    
    abstract getColor : unit -> OpenGLFeature
    default this.getColor() : OpenGLFeature =
        this.color
    
    abstract setVersionSelector : versionSelector: OpenGLFeature -> unit
    default this.setVersionSelector(versionSelector: OpenGLFeature) : unit =
        this.versionSelector <- versionSelector
    
    abstract getVersionSelector : unit -> OpenGLFeature
    default this.getVersionSelector() : OpenGLFeature =
        this.versionSelector
    
    abstract setType : type_: OpenGLFeature -> unit
    default this.setType(type_: OpenGLFeature) : unit =
        this.type_ <- type_
    
    abstract getType : unit -> OpenGLFeature
    default this.getType() : OpenGLFeature =
        this.type_
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        let mutable stringUtil : StringUtil = StringUtil.getInstance()
        ignore (stringBuffer.append(" isOpenGL: "))
        ignore (stringBuffer.appendboolean(this.isOpenGL()))
        ignore (stringBuffer.append(" VersionSelector: "))
        ignore (stringBuffer.append(stringUtil.toString(this.getVersionSelector())))
        ignore (stringBuffer.append(" Type: "))
        ignore (stringBuffer.append(stringUtil.toString(this.getType())))
        ignore (stringBuffer.append(" Image Color: "))
        ignore (stringBuffer.append(stringUtil.toString(this.getImageColor())))
        ignore (stringBuffer.append(" Color: "))
        ignore (stringBuffer.append(stringUtil.toString(this.getColor())))
        stringBuffer.ToString()


