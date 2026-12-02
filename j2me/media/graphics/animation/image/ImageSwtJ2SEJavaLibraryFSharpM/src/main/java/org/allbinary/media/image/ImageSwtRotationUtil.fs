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
type ImageSwtRotationUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable imageUtil : ImageUtil
    [<DefaultValue(false)>] val mutable gameFeatureFactory : GameFeatureFactory
    [<DefaultValue(false)>] val mutable features : Features
    [<DefaultValue(false)>] val mutable NO_COPY : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageSwtRotationUtil
    static member instance with get() : ImageSwtRotationUtil = (ImageSwtRotationUtil.jclinit(); ImageSwtRotationUtil.jcell_instance) and set (jvalue: ImageSwtRotationUtil) = (ImageSwtRotationUtil.jclinit(); ImageSwtRotationUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageSwtRotationUtil.jclinitDone then
            ImageSwtRotationUtil.jclinitDone <- true
            ImageSwtRotationUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageSwtRotationUtil.jcell_instance <- (new ImageSwtRotationUtil())
        ()
    member this.jfields_ImageSwtRotationUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonStrings <- CommonStrings.getInstance()
        this.imageUtil <- ImageUtil.getInstance()
        this.gameFeatureFactory <- GameFeatureFactory.getInstance()
        this.features <- Features.getInstance()
        this.NO_COPY <- "SWT should not copy images after initial loading as the alpha is not honored"
        ()
    
    static member getInstance() : ImageSwtRotationUtil =
        ImageSwtRotationUtil.instance
    
    new () as this =
        {  }
        then
            this.jfields_ImageSwtRotationUtil()
    
    abstract getRotatedImage : bufferedImage: Image * totalAngle: int -> Image
    default this.getRotatedImage(bufferedImage: Image, totalAngle: int) : Image =
        let mutable jflow = 0
        let mutable jret : Image = Unchecked.defaultof<Image>
        if not (this.features.isFeature(this.gameFeatureFactory.POST_IMAGE_LOADING_MODIFICATION)) then
            this.logUtil.putF(this.NO_COPY, this, this.commonStrings.CONSTRUCTOR)
            jret <- bufferedImage
            jflow <- 1
        if jflow = 0 then
            jret <- bufferedImage
            jflow <- 1
        jret
    
    member this.getRotatedImage2(bufferedImage: Image, newBufferedImage: Image, gc: GC, angle: float32) : Image =
        let mutable jflow = 0
        let mutable jret : Image = Unchecked.defaultof<Image>
        if not (this.features.isFeature(this.gameFeatureFactory.POST_IMAGE_LOADING_MODIFICATION)) then
            this.logUtil.putF(this.NO_COPY, this, this.commonStrings.CONSTRUCTOR)
            jret <- bufferedImage
            jflow <- 1
        if jflow = 0 then
            jret <- bufferedImage
            jflow <- 1
        jret
    
    abstract rotateImage : originalSwtImage: Image * newSwtImage: Image * gc: GC * totalAngle: int -> Image
    default this.rotateImage(originalSwtImage: Image, newSwtImage: Image, gc: GC, totalAngle: int) : Image =
        this.getRotatedImage2(originalSwtImage, newSwtImage, gc, float32 (totalAngle))
    
    abstract getRotatedImageSWT : bufferedImage: Image * newSwtImage: Image * gc: GC * totalAngle: int -> Image
    default this.getRotatedImageSWT(bufferedImage: Image, newSwtImage: Image, gc: GC, totalAngle: int) : Image =
        this.getRotatedImage2(bufferedImage, newSwtImage, gc, float32 (totalAngle))
    
    abstract getRotatedImages : bufferedImage: Image * numberOfFrames: int * totalAngle: int -> Image[]
    default this.getRotatedImages(bufferedImage: Image, numberOfFrames: int, totalAngle: int) : Image[] =
        let mutable bufferedImageArray : Image[] = (Array.zeroCreate<Image> (numberOfFrames))
        let mutable angle : int = 0
        let mutable size : int = bufferedImageArray.Length
        let mutable index : int = 0
        while index < size do
            angle <- (totalAngle / size) * index
            bufferedImageArray.[index] <- this.getRotatedImage(bufferedImage, angle)
            index <- index + 1
        bufferedImageArray
    
    abstract createSpriteImage : bufferedImageArray: Image[] -> Image
    default this.createSpriteImage(bufferedImageArray: Image[]) : Image =
        let mutable columns : int = 9
        let mutable rows : int = 0
        let mutable size : int = bufferedImageArray.Length
        if size < columns then
            columns <- size
        rows <- (size / columns)
        if (size % columns) <> 0 then
            rows <- rows + 1
        let mutable firstBufferedImage : Image = bufferedImageArray.[0]
        let mutable imageData : ImageData = firstBufferedImage.getImageData()
        let mutable bufferedImage : Image = this.imageUtil.create((imageData.width * columns), (imageData.height * rows))
        let mutable gc : GC = (new GC(bufferedImage))
        ignore (gc.setAntialias(SWT.ON))
        ignore (gc.setInterpolation(SWT.HIGH))
        let mutable columnIndex : int = 0
        let mutable rowIndex : int = 0
        let mutable nextBufferedImage : Image = null
        let mutable index : int = 0
        while index < size do
            if ((index / 9) <> 0) && ((index % 9) = 0) then
                rowIndex <- rowIndex + 1
                columnIndex <- 0
            nextBufferedImage <- bufferedImageArray.[index]
            imageData <- nextBufferedImage.getImageData()
            ignore (gc.drawImage(bufferedImage, 0, 0, bufferedImage.getBounds().width, bufferedImage.getBounds().height, (imageData.width * columnIndex), (imageData.height * rowIndex), imageData.width, imageData.height))
            columnIndex <- columnIndex + 1
            index <- index + 1
        ignore (gc.dispose())
        bufferedImage


