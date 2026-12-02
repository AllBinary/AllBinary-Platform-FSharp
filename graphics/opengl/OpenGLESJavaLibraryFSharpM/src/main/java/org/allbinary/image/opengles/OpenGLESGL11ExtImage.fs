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
type OpenGLESGL11ExtImage =
    inherit OpenGLESImage
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable a : int
    [<DefaultValue(false)>] val mutable rectangle : int[]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLESGL11ExtImage.jclinitDone then
            OpenGLESGL11ExtImage.jclinitDone <- true
            OpenGLESGL11ExtImage.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_OpenGLESGL11ExtImage() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new (image: Image, bitmapFactory: PlatformBitmapBaseFactory, textureFactory: PlatformTextureBaseFactory) as this =
        { inherit OpenGLESImage(image, bitmapFactory, textureFactory) }
        then
            this.jfields_OpenGLESGL11ExtImage()
            this.jctor1(image, bitmapFactory, textureFactory)
    member this.jctor1(image: Image, bitmapFactory: PlatformBitmapBaseFactory, textureFactory: PlatformTextureBaseFactory) : unit =
        ()
        this.onDisplayChangeEvent(DisplayInfoSingleton.getInstance().displayChangeEvent)
        this.rectangle <- ([| 0; this.getHeight(); this.getWidth(); -(this.getHeight()) |] : int[])
        ()
    
    abstract onDisplayChangeEvent : displayChangeEvent: DisplayChangeEvent -> unit
    default this.onDisplayChangeEvent(displayChangeEvent: DisplayChangeEvent) : unit =
        try
            this.logUtil.putF(this.commonStrings.START, this, "onResize")
            this.a <- DisplayInfoSingleton.getInstance().getLastHeight() - this.getHeight()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "onResize", e)
            | _ -> reraise ()
    
    override this.set(gl: GL) : unit =
        this.onDisplayChangeEvent(DisplayInfoSingleton.getInstance().displayChangeEvent)
        let mutable gl11 : GL11 = (box (gl) :?> GL11)
        if base.initTexture(gl11) then
            this.textureFactory.load(gl11, GL10.GL_TEXTURE_2D, 0, this, 0, true)
            gl11.glTexParameteriv(GL10.GL_TEXTURE_2D, GL11Ext.GL_TEXTURE_CROP_RECT_OES, this.rectangle, 0)
            gl11.glDisable(GL10.GL_TEXTURE_2D)
            OpenGLLogUtil.getInstance().logError(gl11, this)
    
    override this.draw(gl: GL10, x: int, y: int, z: int) : unit =
        gl.glEnable(GL10.GL_TEXTURE_2D)
        gl.glBindTexture(GL10.GL_TEXTURE_2D, this.openGLESImageProperties.textureID)
        let mutable gl11Ext : GL11Ext = (box (gl) :?> GL11Ext)
        gl11Ext.glDrawTexfOES(float32 (x), float32 ((this.a - y)), float32 (z), float32 (this.getWidth()), float32 (this.getHeight()))
        gl.glDisable(GL10.GL_TEXTURE_2D)
        ()


