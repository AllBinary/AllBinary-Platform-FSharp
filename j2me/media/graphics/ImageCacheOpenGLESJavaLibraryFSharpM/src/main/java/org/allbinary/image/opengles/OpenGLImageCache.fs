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
type OpenGLImageCache =
    inherit ImageCache
    [<DefaultValue(false)>] val mutable imageCache : ImageCache
    [<DefaultValue(false)>] val mutable preResourceImageUtil : PreResourceImageUtil
    [<DefaultValue(false)>] val mutable gl : GL10
    [<DefaultValue(false)>] val mutable lock : SynchObject
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable renderer : AllBinaryRendererBase3
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLImageCache.jclinitDone then
            OpenGLImageCache.jclinitDone <- true
            OpenGLImageCache.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_OpenGLImageCache() : unit =
        this.imageCache <- ImageCacheFactory.getInstance()
        this.preResourceImageUtil <- PreResourceImageUtil.getInstance()
        this.gl <- NullGL10.NULL_GL10
        this.lock <- (new SynchObject())
        this.list <- (new BasicArrayListD())
        this.renderer <- (new AllBinaryRendererBase3())
        ()
    
    new () as this =
        { inherit ImageCache() }
        then
            this.jfields_OpenGLImageCache()
    
    override this.addListener(renderer: obj) : unit =
        this.renderer <- (box (renderer) :?> AllBinaryRendererBase3)
    
    abstract update : gl: GL10 -> unit
    default this.update(gl: GL10) : unit =
        this.gl <- gl
        if true then
            let mutable index : int = this.list.size() - 1
            while index >= 0 do
                let mutable openGLESImage : OpenGLESImage = ((box (this.list.objectArray.[index]) :?> OpenGLESImage))
                if not (JR.same(openGLESImage, OpenGLESImage.NULL_OPENGL_IMAGE)) then
                    openGLESImage.set(gl)
                index <- index - 1
    
    override this.createImage(caller: string, width: int, height: int) : Image =
        let mutable width = width
        let mutable height = height
        let mutable textureSize : int = width
        if height > width then
            textureSize <- height
        while (textureSize % 4) <> 0 do
            textureSize <- textureSize + 1
        width <- textureSize
        height <- textureSize
        let mutable image2 : Image = this.imageCache.get(caller, width, height)
        let mutable image : Image = this.preResourceImageUtil.encapsulate(image2)
        if true then
            if not (JR.same(image, NullImage.NULL_IMAGE)) then
                ignore (this.list.add(image))
        image
    
    override this.createImageFromInputStream(key: obj, inputStream: InputStream) : Image =
        let mutable cachedImage : Image = this.imageCache.getWithKey(key)
        let mutable image : Image = this.preResourceImageUtil.encapsulate(cachedImage)
        if true then
            if not (JR.same(image, NullImage.NULL_IMAGE)) then
                ignore (this.list.add(image))
        image
    
    abstract getGlP : unit -> GL10
    default this.getGlP() : GL10 =
        this.gl
    
    override this.init(image: Image) : unit =
        try
            if true then
                if this.list.contains(image) then
                    raise ((new JRuntimeException()))
                ignore (this.list.add(image))
            ignore (this.renderer.add(image))
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.commonStrings.INIT, e)
            | _ -> reraise ()


