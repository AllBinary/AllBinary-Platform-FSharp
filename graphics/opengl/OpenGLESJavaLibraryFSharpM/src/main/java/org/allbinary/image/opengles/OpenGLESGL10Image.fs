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
type OpenGLESGL10Image =
    inherit OpenGLESImage
    [<DefaultValue(false)>] val mutable textureVertexFloatBuffer : FloatBuffer
    [<DefaultValue(false)>] val mutable realOpenGLESImageDraw : OpenGLESImageDraw
    [<DefaultValue(false)>] val mutable openGLESImageDraw : OpenGLESImageDraw
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLESGL10Image.jclinitDone then
            OpenGLESGL10Image.jclinitDone <- true
            OpenGLESGL10Image.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_OpenGLESGL10Image() : unit =
        this.textureVertexFloatBuffer <- ByteBuffer.allocateDirect(((4 * 4) * 2)).order(ByteOrder.nativeOrder()).asFloatBuffer()
        this.realOpenGLESImageDraw <- (new OpenGLESGL10Image_jAnon1(this))
        this.openGLESImageDraw <- OpenGLESImageDraw.getInstance()
        ()
    
    new (image: Image, bitmapFactory: PlatformBitmapBaseFactory, textureFactory: PlatformTextureBaseFactory) as this =
        { inherit OpenGLESImage(image, bitmapFactory, textureFactory) }
        then
            this.jfields_OpenGLESGL10Image()
            this.jctor1(image, bitmapFactory, textureFactory)
    member this.jctor1(image: Image, bitmapFactory: PlatformBitmapBaseFactory, textureFactory: PlatformTextureBaseFactory) : unit =
        ()
        this.initVertices()
        ()
    
    abstract initVertices : unit -> unit
    default this.initVertices() : unit =
        ignore (this.textureVertexFloatBuffer.put(0.0f))
        ignore (this.textureVertexFloatBuffer.put(1.0f))
        ignore (this.textureVertexFloatBuffer.put(1.0f))
        ignore (this.textureVertexFloatBuffer.put(1.0f))
        ignore (this.textureVertexFloatBuffer.put(0.0f))
        ignore (this.textureVertexFloatBuffer.put(0.0f))
        ignore (this.textureVertexFloatBuffer.put(1.0f))
        ignore (this.textureVertexFloatBuffer.put(0.0f))
        ignore (this.textureVertexFloatBuffer.rewind())
        ()
    
    override this.set(gl: GL) : unit =
        let mutable gl10 : GL10 = (box (gl) :?> GL10)
        if base.initTexture(gl10) then
            this.textureFactory.load(gl10, GL10.GL_TEXTURE_2D, 0, this, 0, true)
            gl10.glDisable(GL10.GL_TEXTURE_2D)
            this.openGLESImageDraw <- this.realOpenGLESImageDraw
            OpenGLLogUtil.getInstance().logError(gl10, this)
    
    override this.drawRegion(gl: GL10, viewHeight: int, x_src: float32, y_src: float32, width: float32, height: float32, x: int, y: int, z: int) : unit =
        this.openGLESImageDraw.drawRegion(gl, viewHeight, x_src, y_src, width, height, x, y, z)
        ()
    
    override this.draw(gl: GL10, x: int, y: int, z: int) : unit =
        this.openGLESImageDraw.draw(gl, x, y, z)
        ()


[<AllowNullLiteral>]
type OpenGLESGL10Image_jAnon1 =
    inherit OpenGLESImageDraw
    [<DefaultValue(false)>] val mutable jouter : OpenGLESGL10Image
    [<DefaultValue(false)>] val mutable glUtil : GLUtil
    [<DefaultValue(false)>] val mutable displayInfoSingleton : DisplayInfoSingleton
    [<DefaultValue(false)>] val mutable textureVertexFloatBuffer : FloatBuffer
    [<DefaultValue(false)>] val mutable regionTextureRectangleFloatArray : float32[]
    [<DefaultValue(false)>] val mutable regionTextureVertexFloatBuffer : FloatBuffer
    [<DefaultValue(false)>] val mutable regionRectangleFloatArray : float32[]
    [<DefaultValue(false)>] val mutable regionRectangleVertexFloatBuffer : FloatBuffer
    [<DefaultValue(false)>] val mutable openGLESImageProperties : OpenGLESImageProperties
    new (jouter: OpenGLESGL10Image) as this =
        { inherit OpenGLESImageDraw() }
        then
            this.jouter <- jouter
            this.glUtil <- GLUtil.getInstance()
            this.displayInfoSingleton <- DisplayInfoSingleton.getInstance()
            this.textureVertexFloatBuffer <- this.jouter.textureVertexFloatBuffer
            this.regionTextureRectangleFloatArray <- (Array.zeroCreate<float32> (8))
            this.regionTextureVertexFloatBuffer <- ByteBuffer.allocateDirect(((4 * 4) * 2)).order(ByteOrder.nativeOrder()).asFloatBuffer()
            this.regionRectangleFloatArray <- ([| 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f |] : float32[])
            this.regionRectangleVertexFloatBuffer <- ByteBuffer.allocateDirect(((4 * 4) * 3)).order(ByteOrder.nativeOrder()).asFloatBuffer()
            this.openGLESImageProperties <- this.jouter.openGLESImageProperties
            ()
    override this.drawRegion(gl: GL10, viewHeight: int, x_src: float32, y_src: float32, width: float32, height: float32, x: int, y: int, z: int) : unit =
        let mutable imageWidth : int = this.jouter.getWidth()
        let mutable imageHeight : int = this.jouter.getHeight()
        this.regionRectangleFloatArray.[7] <- float32 (viewHeight)
        this.regionRectangleFloatArray.[1] <- this.regionRectangleFloatArray.[7] - height
        this.regionRectangleFloatArray.[3] <- width
        this.regionRectangleFloatArray.[4] <- this.regionRectangleFloatArray.[1]
        this.regionRectangleFloatArray.[9] <- this.regionRectangleFloatArray.[3]
        this.regionRectangleFloatArray.[10] <- this.regionRectangleFloatArray.[7]
        this.regionTextureRectangleFloatArray.[0] <- x_src / float32 (float32 (imageWidth))
        this.regionTextureRectangleFloatArray.[1] <- (y_src + height) / float32 (float32 (imageHeight))
        this.regionTextureRectangleFloatArray.[2] <- (x_src + width) / float32 (float32 (imageWidth))
        this.regionTextureRectangleFloatArray.[3] <- this.regionTextureRectangleFloatArray.[1]
        this.regionTextureRectangleFloatArray.[4] <- this.regionTextureRectangleFloatArray.[0]
        this.regionTextureRectangleFloatArray.[5] <- y_src / float32 (float32 (imageHeight))
        this.regionTextureRectangleFloatArray.[6] <- this.regionTextureRectangleFloatArray.[2]
        this.regionTextureRectangleFloatArray.[7] <- this.regionTextureRectangleFloatArray.[5]
        let mutable u_center : float32 = (this.regionTextureRectangleFloatArray.[0] + this.regionTextureRectangleFloatArray.[2]) / 2.0f
        let mutable v_center : float32 = (this.regionTextureRectangleFloatArray.[5] + this.regionTextureRectangleFloatArray.[1]) / 2.0f
        this.glUtil.rotateUVs(this.regionTextureRectangleFloatArray, float32 (-(this.openGLESImageProperties.angle)), u_center, v_center)
        gl.glPushMatrix()
        let mutable imageProcessor : OpenGLESImageProcessor = this.jouter.imageProcessor
        this.jouter.openGLESImageTranslate.translate(gl, this.jouter, float32 (x), float32 (-(y)))
        imageProcessor.scale(gl, this.openGLESImageProperties.scaleX, this.openGLESImageProperties.scaleY)
        imageProcessor.colorMask(gl, this.openGLESImageProperties.redf, this.openGLESImageProperties.greenf, this.openGLESImageProperties.bluef, this.openGLESImageProperties.alphaf)
        this.jouter.openGLESImageTranslate.translate2(gl, this.jouter)
        ignore (this.regionRectangleVertexFloatBuffer.put(this.regionRectangleFloatArray))
        ignore (this.glUtil.position(this.regionRectangleVertexFloatBuffer, 0))
        gl.glVertexPointer(3, GL10.GL_FLOAT, 0, this.regionRectangleVertexFloatBuffer)
        gl.glEnableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glEnable(GL10.GL_TEXTURE_2D)
        gl.glBindTexture(GL10.GL_TEXTURE_2D, this.openGLESImageProperties.textureID)
        gl.glEnableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        ignore (this.regionTextureVertexFloatBuffer.put(this.regionTextureRectangleFloatArray))
        ignore (this.glUtil.position(this.regionTextureVertexFloatBuffer, 0))
        gl.glTexCoordPointer(2, GL10.GL_FLOAT, 0, this.regionTextureVertexFloatBuffer)
        gl.glDrawArrays(GL10.GL_TRIANGLE_STRIP, 0, 4)
        gl.glDisableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glDisableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        gl.glDisable(GL10.GL_TEXTURE_2D)
        gl.glPopMatrix()
        ()
    override this.draw(gl: GL10, x: int, y: int, z: int) : unit =
        let mutable width : int = this.jouter.getWidth()
        let mutable height : int = this.jouter.getHeight()
        this.regionRectangleFloatArray.[7] <- float32 (this.displayInfoSingleton.getLastHeight())
        this.regionRectangleFloatArray.[1] <- this.regionRectangleFloatArray.[7] - float32 (float32 (height))
        this.regionRectangleFloatArray.[3] <- float32 (width)
        this.regionRectangleFloatArray.[4] <- this.regionRectangleFloatArray.[1]
        this.regionRectangleFloatArray.[9] <- this.regionRectangleFloatArray.[3]
        this.regionRectangleFloatArray.[10] <- this.regionRectangleFloatArray.[7]
        this.regionTextureRectangleFloatArray.[0] <- 0.0f
        this.regionTextureRectangleFloatArray.[1] <- 1.0f
        this.regionTextureRectangleFloatArray.[2] <- 1.0f
        this.regionTextureRectangleFloatArray.[3] <- 1.0f
        this.regionTextureRectangleFloatArray.[4] <- 0.0f
        this.regionTextureRectangleFloatArray.[5] <- 0.0f
        this.regionTextureRectangleFloatArray.[6] <- 1.0f
        this.regionTextureRectangleFloatArray.[7] <- 0.0f
        gl.glPushMatrix()
        this.jouter.openGLESImageTranslate.translate(gl, this.jouter, float32 (x), float32 (-(y)))
        let mutable imageProcessor : OpenGLESImageProcessor = this.jouter.imageProcessor
        imageProcessor.scale(gl, this.openGLESImageProperties.scaleX, this.openGLESImageProperties.scaleY)
        imageProcessor.colorMask(gl, this.openGLESImageProperties.redf, this.openGLESImageProperties.greenf, this.openGLESImageProperties.bluef, this.openGLESImageProperties.alphaf)
        this.jouter.openGLESImageTranslate.translate2(gl, this.jouter)
        ignore (this.regionRectangleVertexFloatBuffer.put(this.regionRectangleFloatArray))
        ignore (this.glUtil.position(this.regionRectangleVertexFloatBuffer, 0))
        gl.glVertexPointer(3, GL10.GL_FLOAT, 0, this.regionRectangleVertexFloatBuffer)
        gl.glEnableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glEnable(GL10.GL_TEXTURE_2D)
        gl.glBindTexture(GL10.GL_TEXTURE_2D, this.openGLESImageProperties.textureID)
        gl.glEnableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        this.glUtil.rotateUVs(this.regionTextureRectangleFloatArray, float32 (-(this.openGLESImageProperties.angle)), 0.5f, 0.5f)
        ignore (this.glUtil.position(this.textureVertexFloatBuffer, 0))
        ignore (this.textureVertexFloatBuffer.put(this.regionTextureRectangleFloatArray))
        ignore (this.glUtil.position(this.textureVertexFloatBuffer, 0))
        gl.glTexCoordPointer(2, GL10.GL_FLOAT, 0, this.textureVertexFloatBuffer)
        gl.glDrawArrays(GL10.GL_TRIANGLE_STRIP, 0, 4)
        gl.glDisableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glDisableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        gl.glDisable(GL10.GL_TEXTURE_2D)
        gl.glPopMatrix()
        ()


