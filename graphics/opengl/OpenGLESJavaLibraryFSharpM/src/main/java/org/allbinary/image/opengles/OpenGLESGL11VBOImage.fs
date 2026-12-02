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
type OpenGLESGL11VBOImage =
    inherit OpenGLESImage
    [<DefaultValue(false)>] val mutable glUtil : GLUtil
    [<DefaultValue(false)>] val mutable textureVertexFloatBuffer : FloatBuffer
    [<DefaultValue(false)>] val mutable regionRectangleFloatArray : float32[]
    [<DefaultValue(false)>] val mutable regionRectangleVertexFloatBuffer : FloatBuffer
    [<DefaultValue(false)>] val mutable regionTextureRectangleFloatArray : float32[]
    [<DefaultValue(false)>] val mutable regionTextureVertexFloatBuffer : FloatBuffer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLESGL11VBOImage.jclinitDone then
            OpenGLESGL11VBOImage.jclinitDone <- true
            OpenGLESGL11VBOImage.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_OpenGLESGL11VBOImage() : unit =
        this.glUtil <- GLUtil.getInstance()
        this.textureVertexFloatBuffer <- ByteBuffer.allocateDirect(((4 * 4) * 2)).order(ByteOrder.nativeOrder()).asFloatBuffer()
        this.regionRectangleFloatArray <- ([| 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f; 0.0f |] : float32[])
        this.regionRectangleVertexFloatBuffer <- ByteBuffer.allocateDirect(((4 * 4) * 3)).order(ByteOrder.nativeOrder()).asFloatBuffer()
        this.regionTextureRectangleFloatArray <- (Array.zeroCreate<float32> (8))
        this.regionTextureVertexFloatBuffer <- ByteBuffer.allocateDirect(((4 * 4) * 2)).order(ByteOrder.nativeOrder()).asFloatBuffer()
        ()
    
    new (image: Image, bitmapFactory: PlatformBitmapBaseFactory, textureFactory: PlatformTextureBaseFactory) as this =
        { inherit OpenGLESImage(image, bitmapFactory, textureFactory) }
        then
            this.jfields_OpenGLESGL11VBOImage()
            this.jctor1(image, bitmapFactory, textureFactory)
    member this.jctor1(image: Image, bitmapFactory: PlatformBitmapBaseFactory, textureFactory: PlatformTextureBaseFactory) : unit =
        ()
        this.initVertices()
        ignore (this.regionRectangleVertexFloatBuffer.put(FloatBuffer.wrap(this.regionRectangleFloatArray)))
        ignore (this.regionTextureVertexFloatBuffer.put(FloatBuffer.wrap(this.regionTextureRectangleFloatArray)))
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
            OpenGLLogUtil.getInstance().logError(gl10, this)
    
    override this.drawRegion(gl: GL10, viewHeight: int, x_src: float32, y_src: float32, width: float32, height: float32, x: int, y: int, z: int) : unit =
        this.regionRectangleFloatArray.[0] <- float32 (float32 (x))
        this.regionRectangleFloatArray.[7] <- float32 (float32 (viewHeight - y))
        this.regionRectangleFloatArray.[1] <- this.regionRectangleFloatArray.[7] - height
        this.regionRectangleFloatArray.[3] <- float32 (float32 (x)) + width
        this.regionRectangleFloatArray.[4] <- this.regionRectangleFloatArray.[1]
        this.regionRectangleFloatArray.[6] <- float32 (float32 (x))
        this.regionRectangleFloatArray.[9] <- this.regionRectangleFloatArray.[3]
        this.regionRectangleFloatArray.[10] <- this.regionRectangleFloatArray.[7]
        this.regionTextureRectangleFloatArray.[0] <- x_src / float32 (float32 (this.getWidth()))
        this.regionTextureRectangleFloatArray.[1] <- (y_src + height) / float32 (float32 (this.getHeight()))
        this.regionTextureRectangleFloatArray.[2] <- (x_src + width) / float32 (float32 (this.getWidth()))
        this.regionTextureRectangleFloatArray.[3] <- this.regionTextureRectangleFloatArray.[1]
        this.regionTextureRectangleFloatArray.[4] <- this.regionTextureRectangleFloatArray.[0]
        this.regionTextureRectangleFloatArray.[5] <- y_src / float32 (float32 (this.getHeight()))
        this.regionTextureRectangleFloatArray.[6] <- this.regionTextureRectangleFloatArray.[2]
        this.regionTextureRectangleFloatArray.[7] <- this.regionTextureRectangleFloatArray.[5]
        ignore (this.glUtil.position(this.regionRectangleVertexFloatBuffer, 0))
        gl.glVertexPointer(3, GL10.GL_FLOAT, 0, this.regionRectangleVertexFloatBuffer)
        gl.glEnableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glEnable(GL10.GL_TEXTURE_2D)
        gl.glBindTexture(GL10.GL_TEXTURE_2D, this.openGLESImageProperties.textureID)
        gl.glEnableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        ignore (this.glUtil.position(this.regionTextureVertexFloatBuffer, 0))
        gl.glTexCoordPointer(2, GL10.GL_FLOAT, 0, this.regionTextureVertexFloatBuffer)
        gl.glDrawArrays(GL10.GL_TRIANGLE_STRIP, 0, 4)
        gl.glDisableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glDisableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        gl.glDisable(GL10.GL_TEXTURE_2D)
        ()
    
    override this.draw(gl: GL10, x: int, y: int, z: int) : unit =
        this.regionRectangleFloatArray.[0] <- float32 (float32 (x))
        this.regionRectangleFloatArray.[7] <- float32 ((DisplayInfoSingleton.getInstance().getLastHeight() - y))
        this.regionRectangleFloatArray.[1] <- this.regionRectangleFloatArray.[7] - float32 (float32 (this.getHeight()))
        this.regionRectangleFloatArray.[3] <- float32 ((x + this.getWidth()))
        this.regionRectangleFloatArray.[4] <- this.regionRectangleFloatArray.[1]
        this.regionRectangleFloatArray.[6] <- float32 (float32 (x))
        this.regionRectangleFloatArray.[9] <- this.regionRectangleFloatArray.[3]
        this.regionRectangleFloatArray.[10] <- this.regionRectangleFloatArray.[7]
        ignore (this.glUtil.position(this.regionRectangleVertexFloatBuffer, 0))
        gl.glVertexPointer(3, GL10.GL_FLOAT, 0, this.regionRectangleVertexFloatBuffer)
        gl.glEnableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glEnable(GL10.GL_TEXTURE_2D)
        gl.glBindTexture(GL10.GL_TEXTURE_2D, this.openGLESImageProperties.textureID)
        gl.glEnableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        ignore (this.glUtil.position(this.textureVertexFloatBuffer, 0))
        gl.glTexCoordPointer(2, GL10.GL_FLOAT, 0, this.textureVertexFloatBuffer)
        gl.glDrawArrays(GL10.GL_TRIANGLE_STRIP, 0, 4)
        gl.glDisableClientState(GL10.GL_VERTEX_ARRAY)
        gl.glDisableClientState(GL10.GL_TEXTURE_COORD_ARRAY)
        gl.glDisable(GL10.GL_TEXTURE_2D)
        ()


