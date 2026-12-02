namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable renderStrings : RendererStrings
    [<DefaultValue(false)>] val mutable canvasStrings : CanvasStrings
    [<DefaultValue(false)>] val mutable displayInfoSingleton : DisplayInfoSingleton
    [<DefaultValue(false)>] val mutable preResourceImageUtil : PreResourceImageUtil
    [<DefaultValue(false)>] val mutable lockObject : SynchObject
    [<DefaultValue(false)>] val mutable anyType : SynchObject
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable runnableList : BasicArrayList
    [<DefaultValue(false)>] val mutable created : bool
    [<DefaultValue(false)>] val mutable surfaceCreatedAndInitialized : bool
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLUtil
    static member instance with get() : OpenGLUtil = (OpenGLUtil.jclinit(); OpenGLUtil.jcell_instance) and set (jvalue: OpenGLUtil) = (OpenGLUtil.jclinit(); OpenGLUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLUtil.jclinitDone then
            OpenGLUtil.jclinitDone <- true
            OpenGLUtil.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLUtil.jcell_instance <- (new OpenGLUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_OpenGLUtil()
    member this.jfields_OpenGLUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonStrings <- CommonStrings.getInstance()
        this.renderStrings <- RendererStrings.getInstance()
        this.canvasStrings <- CanvasStrings.getInstance()
        this.displayInfoSingleton <- DisplayInfoSingleton.getInstance()
        this.preResourceImageUtil <- PreResourceImageUtil.getInstance()
        this.lockObject <- (new SynchObject())
        this.anyType <- (new SynchObject())
        this.list <- (new BasicArrayListD())
        this.runnableList <- (new BasicArrayListD())
        this.created <- false
        this.surfaceCreatedAndInitialized <- false
        ()
    
    static member getInstance() : OpenGLUtil =
        OpenGLUtil.instance
    
    abstract onSurfaceCreated : gl: GL10 -> unit
    default this.onSurfaceCreated(gl: GL10) : unit =
        try
            if not (this.created) then
                this.created <- true
                PreLogUtil.put((JR.nn(CommonLabels.getInstance().START_LABEL) + JR.nn(OpenGLCapabilities.getInstance().ToString())), this, this.renderStrings.ON_SURFACE_CREATED)
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.renderStrings.ON_SURFACE_CREATED, e)
            | _ -> reraise ()
    
    abstract onSurfaceCreated : gl: GL10 * loadTextures: LoadTextures -> unit
    default this.onSurfaceCreated(gl: GL10, loadTextures: LoadTextures) : unit =
        try
            loadTextures.load(gl)
            OpenGLLogUtil.getInstance().logError(gl)
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.renderStrings.ON_SURFACE_CREATED, e)
            | _ -> reraise ()
    
    abstract onSurfaceChanged : gl: GL10 * graphics: OpenGLESGraphics -> unit
    default this.onSurfaceChanged(gl: GL10, graphics: OpenGLESGraphics) : unit =
        if not (this.surfaceCreatedAndInitialized) then
            graphics.init()
            this.surfaceCreatedAndInitialized <- true
        graphics.update()
        let mutable progressCanvas : ProgressCanvas = ProgressCanvasFactory.getInstance()
        progressCanvas.update(graphics)
        ((box (OpenGLImageCacheFactory.getInstance()) :?> OpenGLImageCache)).update(gl)
        this.processRunnables()
        this.set(gl)
        ()
    
    abstract addImage : image: Image -> Image
    default this.addImage(image: Image) : Image =
        let mutable jflow = 0
        let mutable jret : Image = Unchecked.defaultof<Image>
        let mutable encapsulateImage : Image = this.preResourceImageUtil.encapsulate(image)
        if not (JR.same(encapsulateImage, image)) then
            if true then
                ignore (this.list.add(encapsulateImage))
            jret <- encapsulateImage
            jflow <- 1
        if jflow = 0 then
            jret <- image
            jflow <- 1
        jret
    
    abstract clear : unit -> unit
    default this.clear() : unit =
        if true then
            this.list.clear()
    
    abstract addRunnable : runnable: Runnable -> unit
    default this.addRunnable(runnable: Runnable) : unit =
        if true then
            if not (this.runnableList.contains(runnable)) then
                ignore (this.runnableList.add(runnable))
                ignore (this.displayInfoSingleton.add(this.canvasStrings.SCALED_IMAGES))
    
    member this.processRunnables() : unit =
        if true then
            let mutable runnable : Runnable = null
            let mutable size : int = this.runnableList.size()
            let mutable index : int = 0
            while index < size do
                runnable <- (box (this.runnableList.get(index)) :?> Runnable)
                runnable.run()
                index <- index + 1
            this.runnableList.clear()
    
    member this.set(gl: GL10) : unit =
        let mutable size : int = this.list.size()
        let mutable image : OpenGLESImage = null
        let mutable index2 : int = 0
        while index2 < size do
            image <- (box (this.list.get(index2)) :?> OpenGLESImage)
            image.set(gl)
            index2 <- index2 + 1


