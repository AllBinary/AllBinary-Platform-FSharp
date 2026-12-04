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
type ImageCopyUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable gameFeatureFactory : GameFeatureFactory
    [<DefaultValue(false)>] val mutable features : Features
    [<DefaultValue(false)>] val mutable openGLFeatureFactory : OpenGLFeatureFactory
    [<DefaultValue(false)>] val mutable openGLUtil : OpenGLUtil
    [<DefaultValue(false)>] val mutable openGLESImageExclusionUtil : OpenGLESImageExclusionUtil
    [<DefaultValue(false)>] val mutable NO_COPY : string
    [<DefaultValue(false)>] val mutable UNABLE : string
    [<DefaultValue(false)>] val mutable INFORMATION : string
    [<DefaultValue(false)>] val mutable LEADERBOARD : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageCopyUtil
    static member instance with get() : ImageCopyUtil = (ImageCopyUtil.jclinit(); ImageCopyUtil.jcell_instance) and set (jvalue: ImageCopyUtil) = (ImageCopyUtil.jclinit(); ImageCopyUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageCopyUtil.jclinitDone then
            ImageCopyUtil.jclinitDone <- true
            ImageCopyUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageCopyUtil.jcell_instance <- (new ImageCopyUtil())
        ()
    member this.jfields_ImageCopyUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonStrings <- CommonStrings.getInstance()
        this.gameFeatureFactory <- GameFeatureFactory.getInstance()
        this.features <- Features.getInstance()
        this.openGLFeatureFactory <- OpenGLFeatureFactory.getInstance()
        this.openGLUtil <- OpenGLUtil.getInstance()
        this.openGLESImageExclusionUtil <- OpenGLESImageExclusionUtil.getInstance()
        this.NO_COPY <- "SWT should not copy images after initial loading as the alpha is not honored"
        this.UNABLE <- "Unable to scale image without dimensions"
        this.INFORMATION <- "about_"
        this.LEADERBOARD <- "leaderboard"
        ()
    
    static member getInstance() : ImageCopyUtil =
        ImageCopyUtil.instance
    
    new () as this =
        {  }
        then
            this.jfields_ImageCopyUtil()
    
    abstract createImageForRotation : originalImage: MidpImage -> MidpImage
    default this.createImageForRotation(originalImage: MidpImage) : MidpImage =
        let mutable jflow = 0
        let mutable jret : MidpImage = Unchecked.defaultof<MidpImage>
        if this.features.isFeature(this.openGLFeatureFactory.OPENGL) then
            let mutable image : MidpImage = originalImage
            image <- SwtOpenGLESImageBridge.addImage(this.openGLUtil, image)
            jret <- image
            jflow <- 1
        else
            jret <- this.createImage(originalImage)
            jflow <- 1
        jret
    
    abstract createImage : originalImage: MidpImage -> MidpImage
    default this.createImage(originalImage: MidpImage) : MidpImage =
        let mutable jflow = 0
        let mutable jret : MidpImage = Unchecked.defaultof<MidpImage>
        if not (this.features.isFeature(this.gameFeatureFactory.POST_IMAGE_LOADING_MODIFICATION)) then
            this.logUtil.putF(this.NO_COPY, this, this.commonStrings.CONSTRUCTOR)
            jret <- originalImage
            jflow <- 1
        if jflow = 0 then
            let mutable originalImage2 : MidpImage = originalImage
            if this.features.isFeature(this.openGLFeatureFactory.OPENGL) then
                if originalImage.getType() >= OpenGLESImage.TYPE then
                    let mutable openGLESImage : OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(originalImage)
                    originalImage2 <- SwtOpenGLESImageBridge.getBitmapImage(openGLESImage)
            let mutable image : MidpImage = null
            if originalImage2.isMutable() then
                let mutable originalMutableImage : SwtMutableImage = (box (originalImage2) :?> SwtMutableImage)
                image <- (new SwtMutableImage(SwtDeviceComponent.createImage(originalMutableImage.image.getImageData())))
            else
                let mutable originalImmutableImage : SwtImmutableImage = (box (originalImage2) :?> SwtImmutableImage)
                image <- (new SwtMutableImage(SwtDeviceComponent.createImage(originalImmutableImage.image.getImageData())))
            image <- SwtOpenGLESImageBridge.addImage(this.openGLUtil, image)
            jret <- image
            jflow <- 1
        jret
    
    abstract createImageWH : originalImage: MidpImage * width: int * height: int * mutable_: bool -> MidpImage
    default this.createImageWH(originalImage: MidpImage, width: int, height: int, mutable_: bool) : MidpImage =
        let mutable jflow = 0
        let mutable jret : MidpImage = Unchecked.defaultof<MidpImage>
        let mutable originalImage2 : MidpImage = originalImage
        if not (this.features.isFeature(this.gameFeatureFactory.POST_IMAGE_LOADING_MODIFICATION)) then
            this.logUtil.putF(this.NO_COPY, this, this.commonStrings.CONSTRUCTOR)
            jret <- originalImage
            jflow <- 1
        if jflow = 0 then
            if this.features.isFeature(this.openGLFeatureFactory.OPENGL) then
                if SwtOpenGLESImageBridge.isCustomScaling(this.openGLESImageExclusionUtil, originalImage) then
                    jret <- this.createImage2(originalImage, width, height, mutable_)
                    jflow <- 1
                if jflow = 0 then
                    if originalImage.getType() >= OpenGLESImage.TYPE then
                        let mutable openGLESImage : OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(originalImage)
                        originalImage2 <- SwtOpenGLESImageBridge.getBitmapImage(openGLESImage)
            if jflow = 0 then
                let mutable image : MidpImage = null
                if originalImage2.isMutable() && mutable_ then
                    let mutable originalMutableImage : SwtMutableImage = (box (originalImage2) :?> SwtMutableImage)
                    if not (JR.same(originalMutableImage.getImage(), null)) then
                        let mutable imageData2 : ImageData = originalMutableImage.image.getImageData()
                        let mutable imageData : ImageData = imageData2.scaledTo(width, height)
                        image <- (new SwtMutableImage(SwtDeviceComponent.createImage(imageData)))
                    else
                        image <- (new SwtMutableImage(originalMutableImage.getName(), (new PostLoadSwtMutableImageProcessor(originalMutableImage))))
                else
                    let mutable originalImmutableImage : SwtImmutableImage = (box (originalImage2) :?> SwtImmutableImage)
                    if not (JR.same(originalImmutableImage.getImage(), null)) then
                        let mutable imageData2 : ImageData = originalImmutableImage.image.getImageData()
                        if (width > 0) && (height > 0) then
                            let mutable imageData : ImageData = imageData2.scaledTo(width, height)
                            image <- (new SwtImmutableImage(originalImage.getName(), SwtDeviceComponent.createImage(imageData)))
                        else
                            this.logUtil.putF(this.UNABLE, this, this.commonStrings.CONSTRUCTOR)
                            image <- (new SwtImmutableImage(originalImmutableImage.getName(), (new PostLoadSwtImmutableImageProcessor(originalImmutableImage))))
                    else
                        image <- (new SwtImmutableImage(originalImmutableImage.getName(), (new PostLoadSwtImmutableImageProcessor(originalImmutableImage))))
                image <- SwtOpenGLESImageBridge.addImage(this.openGLUtil, image)
                jret <- image
                jflow <- 1
        jret
    
    abstract createImage2 : originalImage: MidpImage * width: int * height: int * mutable_: bool -> MidpImage
    default this.createImage2(originalImage: MidpImage, width: int, height: int, mutable_: bool) : MidpImage =
        let mutable jflow = 0
        let mutable jret : MidpImage = Unchecked.defaultof<MidpImage>
        let mutable originalImage2 : MidpImage = originalImage
        if not (this.features.isFeature(this.gameFeatureFactory.POST_IMAGE_LOADING_MODIFICATION)) then
            this.logUtil.putF(this.NO_COPY, this, this.commonStrings.CONSTRUCTOR)
            jret <- originalImage
            jflow <- 1
        if jflow = 0 then
            let mutable image : MidpImage = null
            if this.features.isFeature(this.openGLFeatureFactory.OPENGL) then
                let mutable displayInfoSingleton : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
                if originalImage.getType() >= OpenGLESImage.TYPE then
                    let mutable openGLESImage : OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(originalImage)
                    let mutable openGLESImageProperties : OpenGLESImageProperties = openGLESImage.openGLESImageProperties
                    let mutable openGLWidth : int = openGLESImage.openGLBitmap.getWidth()
                    let mutable openGLHeight : int = openGLESImage.openGLBitmap.getHeight()
                    openGLESImageProperties.scaleX2 <- ((float32 (width)) / float32 (float32 (openGLWidth)))
                    openGLESImageProperties.scaleX <- openGLESImageProperties.scaleX2
                    openGLESImageProperties.scaleY2 <- ((float32 (height)) / float32 (float32 (openGLHeight)))
                    openGLESImageProperties.scaleY <- openGLESImageProperties.scaleY2
                    openGLESImageProperties.scaleX <- openGLESImageProperties.scaleX * 0.75f
                    openGLESImageProperties.scaleY <- openGLESImageProperties.scaleY * 0.75f
                    if (originalImage.getHeight() % 2) <> 0 then
                        openGLESImageProperties.scaleX2 <- openGLESImageProperties.scaleX2 + (1.0f / float32 (float32 (openGLWidth)))
                        openGLESImageProperties.scaleY2 <- openGLESImageProperties.scaleY2 + (1.0f / float32 (float32 (openGLHeight)))
                    image <- SwtOpenGLESImageBridge.asImage(openGLESImage)
                else
                    image <- originalImage
                    let mutable openGLESImage : OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(SwtOpenGLESImageBridge.addImage(this.openGLUtil, image))
                    let mutable openGLESImageProperties : OpenGLESImageProperties = openGLESImage.openGLESImageProperties
                    openGLESImageProperties.scaleX2 <- ((float32 (width)) / float32 (float32 (openGLESImage.getWidth())))
                    openGLESImageProperties.scaleX <- openGLESImageProperties.scaleX2
                    openGLESImageProperties.scaleY2 <- ((float32 (height)) / float32 (float32 (openGLESImage.getHeight())))
                    openGLESImageProperties.scaleY <- openGLESImageProperties.scaleY2
                    if JString.startsWith(image.getName(), this.INFORMATION) then
                        openGLESImage.openGLESImageTranslate <- (new OpenGLESDeviceImageTranslate())
                        let mutable openGLESDeviceImageTranslate : OpenGLESDeviceImageTranslate = (box (openGLESImage.openGLESImageTranslate) :?> OpenGLESDeviceImageTranslate)
                        openGLESDeviceImageTranslate.translateX <- (float32 (float32 (displayInfoSingleton.getLastWidth())) / 1.4f) / openGLESImageProperties.scaleX
                        openGLESDeviceImageTranslate.translateY <- float32 (float32 (displayInfoSingleton.getLastHeight() / 4)) / openGLESImageProperties.scaleY
                        openGLESImageProperties.scaleX <- openGLESImageProperties.scaleX * 0.25f
                        openGLESImageProperties.scaleY <- openGLESImageProperties.scaleY * 0.25f
                    else
                        openGLESImageProperties.scaleX <- openGLESImageProperties.scaleX * 0.75f
                        openGLESImageProperties.scaleY <- openGLESImageProperties.scaleY * 0.75f
                        if JString.startsWith(image.getName(), this.LEADERBOARD) then
                            openGLESImage.openGLESImageTranslate <- (new OpenGLESDeviceImageTranslate())
                            let mutable openGLESDeviceImageTranslate : OpenGLESDeviceImageTranslate = (box (openGLESImage.openGLESImageTranslate) :?> OpenGLESDeviceImageTranslate)
                            openGLESDeviceImageTranslate.translateX <- float32 (float32 ((-(displayInfoSingleton.getLastWidth())) / 40)) / openGLESImageProperties.scaleX
                        if JString.startsWith(image.getName(), this.LEADERBOARD) then
                            ()
                        else
                            openGLESImageProperties.scaleX <- 1.0f
                            openGLESImageProperties.scaleY <- 1.0f
                    image <- SwtOpenGLESImageBridge.asImage(openGLESImage)
            else
                if originalImage2.isMutable() && mutable_ then
                    let mutable originalMutableImage : SwtMutableImage = (box (originalImage2) :?> SwtMutableImage)
                    if not (JR.same(originalMutableImage.getImage(), null)) then
                        let mutable imageData2 : ImageData = originalMutableImage.image.getImageData()
                        let mutable imageData : ImageData = imageData2.scaledTo(width, height)
                        image <- (new SwtMutableImage(SwtDeviceComponent.createImage(imageData)))
                    else
                        image <- (new SwtMutableImage(originalMutableImage.getName(), (new PostLoadSwtMutableImageProcessor(originalMutableImage))))
                else
                    let mutable originalImmutableImage : SwtImmutableImage = (box (originalImage2) :?> SwtImmutableImage)
                    if not (JR.same(originalImmutableImage.getImage(), null)) then
                        let mutable imageData2 : ImageData = originalImmutableImage.image.getImageData()
                        let mutable imageData : ImageData = imageData2.scaledTo(width, height)
                        image <- (new SwtImmutableImage(originalImage.getName(), SwtDeviceComponent.createImage(imageData)))
                    else
                        image <- (new SwtImmutableImage(originalImmutableImage.getName(), (new PostLoadSwtImmutableImageProcessor(originalImmutableImage))))
                image <- SwtOpenGLESImageBridge.addImage(this.openGLUtil, image)
            jret <- image
            jflow <- 1
        jret
    
    abstract createImageScale : originalImage: MidpImage * canvasScale: float32 * resize: bool -> MidpImage
    default this.createImageScale(originalImage: MidpImage, canvasScale: float32, resize: bool) : MidpImage =
        let mutable jflow = 0
        let mutable jret : MidpImage = Unchecked.defaultof<MidpImage>
        if not (this.features.isFeature(this.gameFeatureFactory.POST_IMAGE_LOADING_MODIFICATION)) then
            this.logUtil.putF(this.NO_COPY, this, this.commonStrings.CONSTRUCTOR)
            jret <- originalImage
            jflow <- 1
        if jflow = 0 then
            let mutable newWidth : int = JR.d2i(float ((float32 (float32 (originalImage.getWidth())) * canvasScale)))
            let mutable newHeight : int = JR.d2i(float ((float32 (float32 (originalImage.getHeight())) * canvasScale)))
            if resize then
                if newWidth < newHeight then
                    newWidth <- newHeight
                if newHeight < newWidth then
                    newHeight <- newWidth
            let mutable image : MidpImage = this.createImageWH(originalImage, newWidth, newHeight, true)
            if image.isMutable() then
                let mutable originalImageData : ImageData = ((box (originalImage.getImage()) :?> Image)).getImageData()
                let mutable mutableImage2 : SwtMutableImage = (box (image) :?> SwtMutableImage)
                let mutable halfWidthDelta : int = (newWidth - originalImage.getWidth()) / 2
                let mutable halfHeightDelta : int = (newHeight - originalImage.getHeight()) / 2
                let mutable originalPixelArray : int[] = (Array.zeroCreate<int> (originalImage.getWidth() * originalImage.getHeight()))
                let mutable newPixelArray : int[] = (Array.zeroCreate<int> (image.getWidth() * image.getHeight()))
                let mutable width : int = originalImage.getWidth()
                let mutable height : int = originalImage.getHeight()
                let mutable i : int = 0
                while i < height do
                    originalImageData.getPixels(0, i, width, originalPixelArray, (i * width))
                    i <- i + 1
                let mutable index : int = halfWidthDelta
                while index < width do
                    let mutable index2 : int = halfHeightDelta
                    while index2 < height do
                        newPixelArray.[index + (index2 * width)] <- originalPixelArray.[(index - halfWidthDelta) + ((index2 - halfHeightDelta) * width)]
                        index2 <- index2 + 1
                    index <- index + 1
                ((box (mutableImage2.getImage()) :?> Image)).getImageData().setPixels(0, 0, image.getWidth(), newPixelArray, 0)
                jret <- image
                jflow <- 1
            else
                let mutable originalImmutableImage : SwtImmutableImage = (box (image) :?> SwtImmutableImage)
                let mutable originalImageData : ImageData = ((box (originalImage.getImage()) :?> Image)).getImageData()
                let mutable halfWidthDelta : int = (newWidth - originalImage.getWidth()) / 2
                let mutable halfHeightDelta : int = (newHeight - originalImage.getHeight()) / 2
                let mutable originalPixelArray : int[] = (Array.zeroCreate<int> (originalImage.getWidth() * originalImage.getHeight()))
                let mutable newPixelArray : int[] = (Array.zeroCreate<int> (image.getWidth() * image.getHeight()))
                let mutable width : int = originalImage.getWidth()
                let mutable height : int = originalImage.getHeight()
                let mutable i : int = 0
                while i < height do
                    originalImageData.getPixels(0, i, width, originalPixelArray, (i * width))
                    i <- i + 1
                let mutable index : int = halfWidthDelta
                while index < width do
                    let mutable index2 : int = halfHeightDelta
                    while index2 < height do
                        newPixelArray.[index + (index2 * width)] <- originalPixelArray.[(index - halfWidthDelta) + ((index2 - halfHeightDelta) * width)]
                        index2 <- index2 + 1
                    index <- index + 1
                ((box (originalImmutableImage.getImage()) :?> Image)).getImageData().setPixels(0, 0, image.getWidth(), newPixelArray, 0)
                jret <- image
                jflow <- 1
        jret


