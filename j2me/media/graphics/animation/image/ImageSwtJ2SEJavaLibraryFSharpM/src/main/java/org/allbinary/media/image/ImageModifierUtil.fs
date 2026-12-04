namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type ImageModifierUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable imageCopyUtil : ImageCopyUtil
    [<DefaultValue(false)>] val mutable features : Features
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageModifierUtil
    static member instance with get() : ImageModifierUtil = (ImageModifierUtil.jclinit(); ImageModifierUtil.jcell_instance) and set (jvalue: ImageModifierUtil) = (ImageModifierUtil.jclinit(); ImageModifierUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageModifierUtil.jclinitDone then
            ImageModifierUtil.jclinitDone <- true
            ImageModifierUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageModifierUtil.jcell_instance <- (new ImageModifierUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_ImageModifierUtil()
    member this.jfields_ImageModifierUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.imageCopyUtil <- ImageCopyUtil.getInstance()
        this.features <- Features.getInstance()
        ()
    
    static member getInstanceOrCreate() : ImageModifierUtil =
        ImageModifierUtil.instance
    
    abstract setBasicColorP : basicColor: BasicColor -> unit
    default this.setBasicColorP(basicColor: BasicColor) : unit =
        ()
    
    abstract setColor : unusedOriginalImage: MidpImage * image: MidpImage * imageIndex: int * basicColor: BasicColor -> unit
    default this.setColor(unusedOriginalImage: MidpImage, image: MidpImage, imageIndex: int, basicColor: BasicColor) : unit =
        let mutable newBufferedImage : Image = null
        if image.isMutable() then
            let mutable swtImage : SwtMutableImage = (box (image) :?> SwtMutableImage)
            newBufferedImage <- (box (swtImage.getImage()) :?> Image)
        else
            let mutable swtImage : SwtImmutableImage = (box (image) :?> SwtImmutableImage)
            newBufferedImage <- (box (swtImage.getImage()) :?> Image)
        let mutable r : int16 = basicColor.red
        let mutable g : int16 = basicColor.green
        let mutable b : int16 = basicColor.blue
        let mutable width : int = image.getWidth()
        let mutable height : int = image.getHeight()
        let mutable imageData : ImageData = newBufferedImage.getImageData()
        if imageData.depth = 24 then
            let mutable rx : int = 0
            let mutable gx : int = 0
            let mutable bx : int = 0
            let mutable index3 : int = 0
            let mutable index : int = 0
            while index < width do
                let mutable index2 : int = 0
                while index2 < height do
                    index3 <- (index2 * imageData.bytesPerLine) + (index * 4)
                    rx <- (int (int (imageData.data.[index3])) &&& 0xFF) <<< 16
                    gx <- (int (int (imageData.data.[index3 + 1])) &&& 0xFF) <<< 8
                    bx <- (int (int (imageData.data.[index3 + 2])) &&& 0xFF)
                    if ((rx <> 0) || (gx <> 0)) || (bx <> 0) then
                        imageData.data.[index3] <- sbyte (r)
                        imageData.data.[index3 + 1] <- sbyte (g)
                        imageData.data.[index3 + 2] <- sbyte (b)
                    index2 <- index2 + 1
                index <- index + 1
    
    abstract changeColor : unusedOriginalImage: MidpImage * image: MidpImage * imageIndex: int * basicColor: BasicColor -> unit
    default this.changeColor(unusedOriginalImage: MidpImage, image: MidpImage, imageIndex: int, basicColor: BasicColor) : unit =
        let mutable jflow = 0
        if this.features.isFeature(OpenGLFeatureFactory.getInstance().OPENGL) then
            if image.getType() >= OpenGLESImage.TYPE then
                let mutable openGLESImage : OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image)
                openGLESImage.imageProcessor <- ModifierOpenGLESImageProcessor.getInstance()
                openGLESImage.openGLESImageProperties.redf <- basicColor.getRedComponent()
                openGLESImage.openGLESImageProperties.greenf <- basicColor.getGreenComponent()
                openGLESImage.openGLESImageProperties.bluef <- basicColor.getBlueComponent()
                jflow <- 1
        if jflow = 0 then
            let mutable newBufferedImage : Image = null
            if image.isMutable() then
                let mutable swtImage : SwtMutableImage = (box (image) :?> SwtMutableImage)
                newBufferedImage <- (box (swtImage.getImage()) :?> Image)
            else
                let mutable swtImage : SwtImmutableImage = (box (image) :?> SwtImmutableImage)
                newBufferedImage <- (box (swtImage.getImage()) :?> Image)
            let mutable MAX : float32 = 255.0f
            let mutable r : float32 = (float32 (basicColor.red)) / MAX
            let mutable g : float32 = (float32 (basicColor.green)) / MAX
            let mutable b : float32 = (float32 (basicColor.blue)) / MAX
            let mutable rx : int = 0
            let mutable gx : int = 0
            let mutable bx : int = 0
            let mutable imageData : ImageData = newBufferedImage.getImageData()
            if imageData.depth = 24 then
                let mutable size : int = imageData.data.Length
                let mutable index : int = 0
                while index < size do
                    rx <- (int (int (imageData.data.[index])) &&& 0xFF) <<< 16
                    gx <- (int (int (imageData.data.[index + 1])) &&& 0xFF) <<< 8
                    bx <- (int (int (imageData.data.[index + 2])) &&& 0xFF)
                    rx <- JR.d2i(float (float32 (rx) * r))
                    gx <- JR.d2i(float (float32 (gx) * g))
                    bx <- JR.d2i(float (float32 (bx) * b))
                    imageData.data.[index] <- sbyte (rx)
                    imageData.data.[index + 1] <- sbyte (gx)
                    imageData.data.[index + 2] <- sbyte (bx)
                    index <- index + 4
    
    abstract setAlpha : unusedOriginalImage: MidpImage * image: MidpImage * imageIndex: int * alphaInt: int -> unit
    default this.setAlpha(unusedOriginalImage: MidpImage, image: MidpImage, imageIndex: int, alphaInt: int) : unit =
        let mutable jflow = 0
        if this.features.isFeature(OpenGLFeatureFactory.getInstance().OPENGL) then
            if image.getType() >= OpenGLESImage.TYPE then
                let mutable openGLESImage : OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image)
                openGLESImage.imageProcessor <- ModifierOpenGLESImageProcessor.getInstance()
                openGLESImage.openGLESImageProperties.alphaf <- (float32 (alphaInt)) / 255.0f
                jflow <- 1
        if jflow = 0 then
            this.setAlphaSWT(image, alphaInt)
        ()
    
    abstract setAlphaSWT : image: MidpImage * alphaInt: int -> unit
    default this.setAlphaSWT(image: MidpImage, alphaInt: int) : unit =
        let mutable alpha : sbyte = sbyte (alphaInt)
        let mutable newBufferedImage : Image = null
        if image.isMutable() then
            let mutable swtImage : SwtMutableImage = (box (image) :?> SwtMutableImage)
            newBufferedImage <- (box (swtImage.getImage()) :?> Image)
        else
            let mutable swtImage : SwtImmutableImage = (box (image) :?> SwtImmutableImage)
            newBufferedImage <- (box (swtImage.getImage()) :?> Image)
        newBufferedImage.getImageData().alpha <- int (alpha)
    
    abstract getImageArray : originalImageArray: MidpImage[] -> MidpImage[]
    default this.getImageArray(originalImageArray: MidpImage[]) : MidpImage[] =
        let mutable jflow = 0
        let mutable jret : MidpImage[] = Unchecked.defaultof<MidpImage[]>
        try
            let mutable newImageArray : MidpImage[] = (Array.zeroCreate<MidpImage> (originalImageArray.Length))
            let mutable size : int = newImageArray.Length
            let mutable originalImage : MidpImage = null
            let mutable index : int = 0
            while index < size do
                originalImage <- originalImageArray.[index]
                let mutable image : MidpImage = this.imageCopyUtil.createImage(originalImage)
                newImageArray.[index] <- image
                index <- index + 1
            jret <- newImageArray
            jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                PreLogUtil.putOE(commonStrings.EXCEPTION, this, "getImageArray", e)
                jret <- originalImageArray
                jflow <- 1
            | _ -> reraise ()
        jret
    
    abstract handleImage : imageArray: MidpImage[] * index: int * image: MidpImage -> unit
    default this.handleImage(imageArray: MidpImage[], index: int, image: MidpImage) : unit =
        ()
    
    abstract reset : unit -> unit
    default this.reset() : unit =
        ()


