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
type ImageUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable commonSeps : CommonSeps
    [<DefaultValue(false)>] val mutable IIOIMAGE_POOL_NAME : string
    [<DefaultValue(false)>] val mutable CREATE_BUFFERED_IMAGE : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageUtil
    static member instance with get() : ImageUtil = (ImageUtil.jclinit(); ImageUtil.jcell_instance) and set (jvalue: ImageUtil) = (ImageUtil.jclinit(); ImageUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageUtil.jclinitDone then
            ImageUtil.jclinitDone <- true
            ImageUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageUtil.jcell_instance <- (new ImageUtil())
        ()
    member this.jfields_ImageUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonStrings <- CommonStrings.getInstance()
        this.commonSeps <- CommonSeps.getInstance()
        this.IIOIMAGE_POOL_NAME <- "IIOIMAGE_POOL_NAME"
        this.CREATE_BUFFERED_IMAGE <- "createBufferedImage"
        ()
    
    static member getInstance() : ImageUtil =
        ImageUtil.instance
    
    new () as this =
        {  }
        then
            this.jfields_ImageUtil()
            this.jctor1()
    member this.jctor1() : unit =
        try
            this.logUtil.putF(this.commonStrings.START, this, this.commonStrings.CONSTRUCTOR)
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.commonStrings.CONSTRUCTOR, e)
            | _ -> reraise ()
        ()
    
    abstract create : width: int * height: int -> Image
    default this.create(width: int, height: int) : Image =
        let mutable display : EclipseDisplay = BareMain.shell.getDisplay()
        (new Image(display, width, height))
    
    abstract createBufferedImage : bufferedImageArray: Image[] * percent: int * scale: bool -> Image[]
    default this.createBufferedImage(bufferedImageArray: Image[], percent: int, scale: bool) : Image[] =
        let mutable size : int = bufferedImageArray.Length
        let mutable scaledBufferedImageArray : Image[] = (Array.zeroCreate<Image> (size))
        let mutable bufferedImage : Image = null
        let mutable imageData : ImageData = null
        let mutable index : int = 0
        while index < size do
            bufferedImage <- bufferedImageArray.[index]
            imageData <- bufferedImage.getImageData()
            let mutable newWidth : int = ((imageData.width * percent) / 100)
            let mutable newHeight : int = ((imageData.height * percent) / 100)
            scaledBufferedImageArray.[index] <- this.createBufferedImage5(bufferedImage, newWidth, newHeight, scale)
            index <- index + 1
        scaledBufferedImageArray
    
    abstract createBufferedImage2 : bufferedImageArray: Image[] * percent: float32 * scale: bool -> Image[]
    default this.createBufferedImage2(bufferedImageArray: Image[], percent: float32, scale: bool) : Image[] =
        let mutable size : int = bufferedImageArray.Length
        let mutable scaledBufferedImageArray : Image[] = (Array.zeroCreate<Image> (size))
        let mutable bufferedImage : Image = null
        let mutable imageData : ImageData = null
        let mutable index : int = 0
        while index < size do
            bufferedImage <- bufferedImageArray.[index]
            imageData <- bufferedImage.getImageData()
            let mutable newWidth : int = JR.d2i(float ((float32 (float32 (imageData.width)) * percent)))
            let mutable newHeight : int = JR.d2i(float ((float32 (float32 (imageData.height)) * percent)))
            scaledBufferedImageArray.[index] <- this.createBufferedImage5(bufferedImage, newWidth, newHeight, scale)
            index <- index + 1
        scaledBufferedImageArray
    
    abstract createBufferedImage3 : bufferedImageArray: Image[] * width: int * height: int * scale: bool -> Image[]
    default this.createBufferedImage3(bufferedImageArray: Image[], width: int, height: int, scale: bool) : Image[] =
        let mutable size : int = bufferedImageArray.Length
        let mutable scaledBufferedImageArray : Image[] = (Array.zeroCreate<Image> (size))
        let mutable index : int = 0
        while index < size do
            scaledBufferedImageArray.[index] <- this.createBufferedImage5(bufferedImageArray.[index], width, height, scale)
            index <- index + 1
        scaledBufferedImageArray
    
    abstract createBufferedImage4 : bufferedImage: Image * newWidth: int * newHeight: int -> Image
    default this.createBufferedImage4(bufferedImage: Image, newWidth: int, newHeight: int) : Image =
        this.createBufferedImage5(bufferedImage, newWidth, newHeight, true)
    
    abstract createBufferedImage5 : bufferedImage: Image * newWidth: int * newHeight: int * scale: bool -> Image
    default this.createBufferedImage5(bufferedImage: Image, newWidth: int, newHeight: int, scale: bool) : Image =
        this.createBufferedImage6(bufferedImage, newWidth, newHeight, scale, false)
    
    abstract createBufferedImage6 : bufferedImage: Image * newWidth: int * newHeight: int * scale: bool * allowTranslate: bool -> Image
    default this.createBufferedImage6(bufferedImage: Image, newWidth: int, newHeight: int, scale: bool, allowTranslate: bool) : Image =
        let mutable imageData : ImageData = bufferedImage.getImageData()
        let mutable width : float32 = float32 (imageData.width)
        let mutable height : float32 = float32 (imageData.height)
        let mutable d_newWidth : float32 = float32 (newWidth)
        let mutable d_newHeight : float32 = float32 (newHeight)
        let mutable widthRatio : float32 = d_newWidth / width
        let mutable heightRatio : float32 = d_newHeight / height
        let mutable ratioX : float32 = 1.0f
        let mutable ratioY : float32 = 1.0f
        if scale then
            ratioX <- widthRatio
            ratioY <- heightRatio
        this.logUtil.putF((new StringMaker()).appendfloat(width).append(this.commonSeps.FORWARD_SLASH).appendfloat(height).append(this.commonSeps.COLON).appendint(newWidth).append(this.commonSeps.FORWARD_SLASH).appendint(newHeight).append(this.commonSeps.COLON).appendfloat(widthRatio).append(this.commonSeps.FORWARD_SLASH).appendfloat(heightRatio).ToString(), this, this.CREATE_BUFFERED_IMAGE)
        let mutable dx : float32 = 0.0f
        let mutable dy : float32 = 0.0f
        if (not (scale)) && allowTranslate then
            dx <- (float32 (float32 (newWidth)) - width) / float32 (2.0f)
            dy <- (float32 (float32 (newHeight)) - height) / float32 (2.0f)
            this.logUtil.putF((new StringMaker()).append("Translate dx: ").appendfloat(dx).append(" dy: ").appendfloat(dy).ToString(), this, this.CREATE_BUFFERED_IMAGE)
        let mutable newBufferedImage : Image = (new Image(BareMain.shell.getDisplay(), newWidth, newHeight))
        let mutable gc : GC = (new GC(newBufferedImage))
        let mutable affineTransform : Transform = (new Transform(gc.getDevice()))
        affineTransform.scale(ratioX, ratioY)
        affineTransform.translate(dx, dy)
        gc.setTransform(affineTransform)
        gc.setAntialias(SWT.ON)
        gc.setInterpolation(SWT.HIGH)
        gc.drawImage(bufferedImage, 0, 0, bufferedImage.getBounds().width, bufferedImage.getBounds().height, 0, 0, newWidth, newHeight)
        gc.dispose()
        newBufferedImage
    
    abstract drawTransformedImage : image: Image * parent: Composite * dx: int * dy: int * width: int * height: int -> Canvas
    default this.drawTransformedImage(image: Image, parent: Composite, dx: int, dy: int, width: int, height: int) : Canvas =
        let mutable imageCanvas : Canvas = (new Canvas(parent, SWT.NONE))
        imageCanvas.addPaintListener((new ImageUtil_jAnon1(this, dx, dy, image, width, height)))
        imageCanvas
    
    abstract toString : bufferedImage: Image -> string
    default this.toString(bufferedImage: Image) : string =
        let mutable commonLabels : CommonLabels = CommonLabels.getInstance()
        let mutable stringBuffer : StringMaker = (new StringMaker())
        let mutable imageData : ImageData = bufferedImage.getImageData()
        ignore (stringBuffer.append(" org.eclipse.swt.graphics.Image: "))
        ignore (stringBuffer.append(commonLabels.WIDTH_LABEL))
        ignore (stringBuffer.appendint(imageData.width))
        ignore (stringBuffer.append(commonLabels.HEIGHT_LABEL))
        ignore (stringBuffer.appendint(imageData.height))
        ignore (stringBuffer.append(" Type: "))
        ignore (stringBuffer.appendint(imageData.type_))
        stringBuffer.ToString()


[<AllowNullLiteral>]
type ImageUtil_jAnon1 =
    [<DefaultValue(false)>] val mutable jouter : ImageUtil
    [<DefaultValue(false)>] val mutable jc_dx : int
    [<DefaultValue(false)>] val mutable jc_dy : int
    [<DefaultValue(false)>] val mutable jc_image : Image
    [<DefaultValue(false)>] val mutable jc_width : int
    [<DefaultValue(false)>] val mutable jc_height : int
    new (jouter: ImageUtil, jc_dx: int, jc_dy: int, jc_image: Image, jc_width: int, jc_height: int) as this =
        {  }
        then
            this.jouter <- jouter
            this.jc_dx <- jc_dx
            this.jc_dy <- jc_dy
            this.jc_image <- jc_image
            this.jc_width <- jc_width
            this.jc_height <- jc_height
            ()
    member this.paintControl(event_: PaintEvent) : unit =
        let mutable gc : GC = event_.gc
        let mutable affineTransform : Transform = (new Transform(gc.getDevice()))
        affineTransform.translate(float32 (this.jc_dx), float32 (this.jc_dy))
        gc.setAntialias(SWT.ON)
        gc.setInterpolation(SWT.HIGH)
        gc.drawImage(this.jc_image, 0, 0, this.jc_image.getBounds().width, this.jc_image.getBounds().height, 0, 0, this.jc_width, this.jc_height)
        ()
    interface PaintListener with
        member this.paintControl(jp0: PaintEvent) : unit = this.paintControl(jp0)
    interface SWTEventListener
    interface EventListener


