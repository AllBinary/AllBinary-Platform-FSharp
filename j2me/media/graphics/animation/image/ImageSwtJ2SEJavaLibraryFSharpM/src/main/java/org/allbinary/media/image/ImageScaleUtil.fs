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
type ImageScaleUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable imageCopyUtil : ImageCopyUtil
    [<DefaultValue(false)>] val mutable gameFeatureFactory : GameFeatureFactory
    [<DefaultValue(false)>] val mutable features : Features
    [<DefaultValue(false)>] val mutable NO_COPY : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageScaleUtil
    static member instance with get() : ImageScaleUtil = (ImageScaleUtil.jclinit(); ImageScaleUtil.jcell_instance) and set (jvalue: ImageScaleUtil) = (ImageScaleUtil.jclinit(); ImageScaleUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageScaleUtil.jclinitDone then
            ImageScaleUtil.jclinitDone <- true
            ImageScaleUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageScaleUtil.jcell_instance <- (new ImageScaleUtil())
        ()
    member this.jfields_ImageScaleUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonStrings <- CommonStrings.getInstance()
        this.imageCopyUtil <- ImageCopyUtil.getInstance()
        this.gameFeatureFactory <- GameFeatureFactory.getInstance()
        this.features <- Features.getInstance()
        this.NO_COPY <- "SWT should not copy images after initial loading as the alpha is not honored"
        ()
    
    static member getInstance() : ImageScaleUtil =
        ImageScaleUtil.instance
    
    new () as this =
        {  }
        then
            this.jfields_ImageScaleUtil()
    
    abstract createImage2 : imageCache: ImageCache * originalImage: MidpImage * scaleNominatorX: float32 * scaleDenominatorX: float32 * scaleNominatorY: float32 * scaleDenominatorY: float32 * cached: bool -> MidpImage
    default this.createImage2(imageCache: ImageCache, originalImage: MidpImage, scaleNominatorX: float32, scaleDenominatorX: float32, scaleNominatorY: float32, scaleDenominatorY: float32, cached: bool) : MidpImage =
        this.createImage3(imageCache, originalImage, scaleNominatorX, scaleDenominatorX, scaleNominatorY, scaleDenominatorY, cached, true)
    
    abstract createImage3 : imageCache: ImageCache * originalImage: MidpImage * scaleNominatorX: float32 * scaleDenominatorX: float32 * scaleNominatorY: float32 * scaleDenominatorY: float32 * cached: bool * mutable_: bool -> MidpImage
    default this.createImage3(imageCache: ImageCache, originalImage: MidpImage, scaleNominatorX: float32, scaleDenominatorX: float32, scaleNominatorY: float32, scaleDenominatorY: float32, cached: bool, mutable_: bool) : MidpImage =
        let mutable jflow = 0
        let mutable jret : MidpImage = Unchecked.defaultof<MidpImage>
        if not (this.features.isFeature(this.gameFeatureFactory.POST_IMAGE_LOADING_MODIFICATION)) then
            this.logUtil.putF(this.NO_COPY, this, this.commonStrings.CONSTRUCTOR)
            jret <- originalImage
            jflow <- 1
        if jflow = 0 then
            let mutable width : int = originalImage.getWidth()
            let mutable height : int = originalImage.getHeight()
            let mutable scaleX : float32 = scaleNominatorX / scaleDenominatorX
            let mutable scaleY : float32 = scaleNominatorY / scaleDenominatorY
            let mutable scaledImage : MidpImage = this.imageCopyUtil.createImageWH(originalImage, JR.d2i(float ((scaleX * float32 (float32 (width))))), JR.d2i(float ((scaleY * float32 (float32 (height))))), mutable_)
            jret <- scaledImage
            jflow <- 1
        jret
    
    abstract scale2 : originalImage: MidpImage * originalImageArray: MidpImage[] * ximageToShowArray: MidpImage[] * unused: int * scaleX: float32 * scaleY: float32 * maxScaleX: float32 * maxScaleY: float32 -> unit
    default this.scale2(originalImage: MidpImage, originalImageArray: MidpImage[], ximageToShowArray: MidpImage[], unused: int, scaleX: float32, scaleY: float32, maxScaleX: float32, maxScaleY: float32) : unit =
        this.scale(originalImage, originalImageArray, ximageToShowArray, unused, scaleX, scaleY, maxScaleX, maxScaleY, true)
        ()
    
    abstract scale : originalImage: MidpImage * originalImageArray: MidpImage[] * ximageToShowArray: MidpImage[] * unused: int * scaleX: float32 * scaleY: float32 * maxScaleX: float32 * maxScaleY: float32 * mutable_: bool -> unit
    default this.scale(originalImage: MidpImage, originalImageArray: MidpImage[], ximageToShowArray: MidpImage[], unused: int, scaleX: float32, scaleY: float32, maxScaleX: float32, maxScaleY: float32, mutable_: bool) : unit =
        let mutable width : int = originalImage.getWidth()
        let mutable height : int = originalImage.getHeight()
        let mutable scaledImage : MidpImage = this.imageCopyUtil.createImageWH(originalImage, JR.d2i(float ((scaleX * float32 (float32 (width))))), JR.d2i(float ((scaleY * float32 (float32 (height))))), mutable_)
        originalImageArray.[0] <- scaledImage


