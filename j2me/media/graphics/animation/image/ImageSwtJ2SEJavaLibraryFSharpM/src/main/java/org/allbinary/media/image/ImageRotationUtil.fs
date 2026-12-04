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
type ImageRotationUtil =
    [<DefaultValue(false)>] val mutable imageSwtRotationUtil : ImageSwtRotationUtil
    [<DefaultValue(false)>] val mutable features : Features
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageRotationUtil
    static member instance with get() : ImageRotationUtil = (ImageRotationUtil.jclinit(); ImageRotationUtil.jcell_instance) and set (jvalue: ImageRotationUtil) = (ImageRotationUtil.jclinit(); ImageRotationUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageRotationUtil.jclinitDone then
            ImageRotationUtil.jclinitDone <- true
            ImageRotationUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageRotationUtil.jcell_instance <- (new ImageRotationUtil())
        ()
    member this.jfields_ImageRotationUtil() : unit =
        this.imageSwtRotationUtil <- ImageSwtRotationUtil.getInstance()
        this.features <- Features.getInstance()
        ()
    
    static member getInstance() : ImageRotationUtil =
        ImageRotationUtil.instance
    
    new () as this =
        {  }
        then
            this.jfields_ImageRotationUtil()
    
    abstract rotateImage : originalImage: MidpImage * image: MidpImage * totalAngle: int -> unit
    default this.rotateImage(originalImage: MidpImage, image: MidpImage, totalAngle: int) : unit =
        let mutable jflow = 0
        let mutable originalImage2 : MidpImage = originalImage
        if this.features.isFeature(OpenGLFeatureFactory.getInstance().OPENGL) then
            if image.getType() >= OpenGLESImage.TYPE then
                let mutable openGLESImage : OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image)
                openGLESImage.openGLESImageProperties.angle <- totalAngle
                jflow <- 1
            else
                PreLogUtil.put((JR.nn(JR.nn(JR.nn("OpenGL but image is: ") + JR.str(image)) + JR.nn(" type: ")) + JR.str(image.getType())), this, "rotateImage")
        if jflow = 0 then
            let mutable originalSwtImage : Image = ((box (originalImage2.getImage()) :?> Image))
            let mutable gc : GC = null
            let mutable copySwtImage : Image = null
            if image.isMutable() then
                let mutable swtImage : SwtMutableImage = (box (image) :?> SwtMutableImage)
                copySwtImage <- (box (swtImage.getImage()) :?> Image)
                gc <- swtImage.getGc()
                ignore (this.imageSwtRotationUtil.rotateImage(originalSwtImage, copySwtImage, gc, totalAngle))
            else
                PreLogUtil.put((JR.nn("No rotation for: ") + JR.nn(image.ToString())), this, "rotateImage")
    
    abstract createRotatedImage : originalImage: MidpImage * rotationInDegrees: int -> MidpImage
    default this.createRotatedImage(originalImage: MidpImage, rotationInDegrees: int) : MidpImage =
        originalImage


