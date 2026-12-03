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
type TrueTypeFontUtil =
    inherit TrueTypeFontUtilBase
    [<DefaultValue(false)>] val mutable preResourceImageUtil : PreResourceImageUtil
    [<DefaultValue(false)>] val mutable widthFloatArray : float32[]
    [<DefaultValue(false)>] val mutable fontImage : OpenGLESImage
    [<DefaultValue(false)>] val mutable widthScale : float32
    [<DefaultValue(false)>] static val mutable private jcell_instance : TrueTypeFontUtil
    static member instance with get() : TrueTypeFontUtil = (TrueTypeFontUtil.jclinit(); TrueTypeFontUtil.jcell_instance) and set (jvalue: TrueTypeFontUtil) = (TrueTypeFontUtil.jclinit(); TrueTypeFontUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TrueTypeFontUtil.jclinitDone then
            TrueTypeFontUtil.jclinitDone <- true
            TrueTypeFontUtil.jclinitBody()
    static member private jclinitBody() : unit =
        TrueTypeFontUtil.jcell_instance <- (new TrueTypeFontUtil())
        ()
    member this.jfields_TrueTypeFontUtil() : unit =
        this.preResourceImageUtil <- PreResourceImageUtil.getInstance()
        this.fontImage <- OpenGLESImage.NULL_OPENGL_IMAGE
        ()
    
    static member getInstance() : TrueTypeFontUtil =
        TrueTypeFontUtil.instance
    
    new () as this =
        { inherit TrueTypeFontUtilBase(2) }
        then
            this.jfields_TrueTypeFontUtil()
            this.jctor1()
    member this.jctor1() : unit =
        ()
        if AvianUtil.isAvian() then
            this.widthFloatArray <- ([| 1504.0f; 967.0f; 527.0f; 961.0f; 957.0f; 1087.0f; 920.0f; 954.0f; 973.0f; 961.0f; 955.0f; 1296.0f; 1013.0f; 1106.0f; 1167.0f; 815.0f; 815.0f; 1216.0f; 1110.0f; 170.0f; 520.0f; 1056.0f; 815.0f; 1448.0f; 1142.0f; 1345.0f; 927.0f; 1345.0f; 1030.0f; 920.0f; 1096.0f; 1119.0f; 1219.0f; 1841.0f; 1166.0f; 1147.0f; 1005.0f; 879.0f; 965.0f; 792.0f; 964.0f; 927.0f; 753.0f; 1034.0f; 916.0f; 196.0f; 469.0f; 877.0f; 166.0f; 1563.0f; 916.0f; 1007.0f; 965.0f; 964.0f; 631.0f; 777.0f; 649.0f; 917.0f; 1026.0f; 1548.0f; 993.0f; 1028.0f; 795.0f; 241.0f; 798.0f; 241.0f; 905.0f; 1477.0f; 393.0f; 961.0f; 961.0f; 961.0f; 961.0f; 555.0f; 1029.0f; 1010.0f; 1378.0f; 952.0f; 952.0f; 952.0f; 952.0f; 463.0f; 463.0f; 926.0f; 961.0f; 491.0f; 930.0f; 457.0f; 457.0f; 644.0f; 643.0f; 326.0f; 186.0f; 1219.0f; 241.0f; 1599.0f; 961.0f; 302.0f; 711.0f; 961.0f; 961.0f; 710.0f; 141.0f; 1504.0f; 1504.0f; 1504.0f; 1504.0f; 1504.0f; 1504.0f; 1504.0f; 1504.0f |] : float32[])
        else
            this.widthFloatArray <- ([| 1504.0f; 967.0f; 527.0f; 961.0f; 957.0f; 1087.0f; 920.0f; 954.0f; 973.0f; 961.0f; 955.0f; 1296.0f; 1013.0f; 1106.0f; 1167.0f; 815.0f; 815.0f; 1216.0f; 1110.0f; 170.0f; 520.0f; 1056.0f; 815.0f; 1448.0f; 1142.0f; 1345.0f; 927.0f; 1345.0f; 1030.0f; 920.0f; 1096.0f; 1119.0f; 1219.0f; 1841.0f; 1166.0f; 1147.0f; 1005.0f; 879.0f; 965.0f; 792.0f; 964.0f; 927.0f; 753.0f; 1034.0f; 916.0f; 196.0f; 469.0f; 877.0f; 166.0f; 1563.0f; 916.0f; 1007.0f; 965.0f; 964.0f; 631.0f; 777.0f; 649.0f; 917.0f; 1026.0f; 1548.0f; 993.0f; 1028.0f; 795.0f; 241.0f; 798.0f; 241.0f; 905.0f; 1477.0f; 393.0f; 961.0f; 555.0f; 1029.0f; 1010.0f; 1378.0f; 952.0f; 463.0f; 463.0f; 926.0f; 961.0f; 491.0f; 930.0f; 457.0f; 457.0f; 644.0f; 643.0f; 326.0f; 186.0f; 1219.0f; 241.0f; 1599.0f; 961.0f; 302.0f; 711.0f; 961.0f; 961.0f; 710.0f; 141.0f; 1504.0f; 1504.0f |] : float32[])
        this.widthScale <- (if (this.scale = 2) then 1.2f else 1.0f)
        ()
    
    abstract getFontBitmapGL : gl: GL10 * filename: string * cellSize: int * basicColor: BasicColor -> Image
    default this.getFontBitmapGL(gl: GL10, filename: string, cellSize: int, basicColor: BasicColor) : Image =
        let mutable jflow = 0
        let mutable jret : Image = Unchecked.defaultof<Image>
        try
            if (JR.same(this.fontImage, OpenGLESImage.NULL_OPENGL_IMAGE)) then
                let mutable canvasStrings : CanvasStrings = CanvasStrings.getInstance()
                let mutable openGLCapabilities : OpenGLCapabilities = OpenGLCapabilities.getInstance()
                if openGLCapabilities.isTextureSizeValid(1024) && (this.scale = 2) then
                    let mutable FONT_ATLAS_1024 : string = "/font_1024.png"
                    let mutable image : Image = Image.createImageFromInputStream(ResourceUtil.getInstance().getResourceAsStream(FONT_ATLAS_1024))
                    image.setName(canvasStrings.FONT_ATLAS)
                    this.fontImage <- (box (this.preResourceImageUtil.encapsulate(image)) :?> OpenGLESImage)
                elif openGLCapabilities.isTextureSizeValid(512) then
                    let mutable FONT_ATLAS_512 : string = "/font_512.png"
                    let mutable image : Image = Image.createImageFromInputStream(ResourceUtil.getInstance().getResourceAsStream(FONT_ATLAS_512))
                    image.setName(canvasStrings.FONT_ATLAS)
                    this.fontImage <- (box (this.preResourceImageUtil.encapsulate(image)) :?> OpenGLESImage)
                else
                    let mutable FONT_ATLAS_512 : string = "/font_512.png"
                    let mutable image : Image = Image.createImageFromInputStream(ResourceUtil.getInstance().getResourceAsStream(FONT_ATLAS_512))
                    image.setName(canvasStrings.FONT_ATLAS)
                    this.fontImage <- (box (this.preResourceImageUtil.encapsulate(image)) :?> OpenGLESImage)
                jret <- this.fontImage
                jflow <- 1
            else
                jret <- this.fontImage
                jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                PreLogUtil.putOE(commonStrings.EXCEPTION, this, commonStrings.EXCEPTION, e)
                raise ((new JRuntimeException()))
            | _ -> reraise ()
        jret
    
    abstract saveFontAtlasAsFile : unit -> unit
    default this.saveFontAtlasAsFile() : unit =
        let mutable image : Image = this.getFontBitmap(null, this.cellSize, BasicColorFactory.getInstance().WHITE)
        let mutable imageLoader : ImageLoader = (new ImageLoader())
        let mutable width : int = image.getWidth()
        let mutable height : int = image.getHeight()
        let mutable pixels : int[] = (Array.zeroCreate<int> (width * height))
        image.getRGB(pixels, 0, width, 0, 0, width, height)
        let mutable imageData : ImageData = (new ImageData(width, height, 32, (new PaletteData(0xFF0000, 0xFF00, 0xFF))))
        let mutable index : int = 0
        while index < pixels.Length do
            pixels.[index] <- pixels.[index] &&& 0xFFFFFF
            index <- index + 1
        let mutable row : int = 0
        while row < height do
            ignore (imageData.setPixels(0, row, width, pixels, (row * width)))
            row <- row + 1
        imageData.transparentPixel <- imageData.getPixel(0, 0)
        imageLoader.data <- ([| imageData |] : ImageData[])
        ignore (imageLoader.save((JR.nn(CommonSeps.getInstance().PERIOD) + JR.nn(CanvasStrings.getInstance().FONT_ATLAS)), SWT.IMAGE_PNG))
        ()
    
    abstract getFontBitmap : filename: string * cellSize: int * basicColor: BasicColor -> Image
    default this.getFontBitmap(filename: string, cellSize: int, basicColor: BasicColor) : Image =
        let mutable cellsPerRow2 : int = this.CELLS_PER_ROW * 2
        let mutable cellsPerRow3 : int = this.CELLS_PER_ROW * 3
        let mutable cellsPerRow4 : int = this.CELLS_PER_ROW * 4
        let mutable cellsPerRow5 : int = this.CELLS_PER_ROW * 5
        let mutable cellsPerRow6 : int = this.CELLS_PER_ROW * 6
        let mutable cellsPerRow7 : int = this.CELLS_PER_ROW * 7
        let mutable image : Image = Image.createImageWH(this.textureSize, this.textureSize)
        let mutable graphics : Graphics = image.getGraphics()
        graphics.setColor(basicColor.intValue())
        let mutable biggestHeight : int = 0
        let mutable bounds : Rectangle = (new Rectangle(PointFactory.getInstance().createXY(0, 0), cellSize, cellSize))
        let mutable x : int = 0
        let mutable y : int = 0
        let mutable index : int = 0
        while index < this.size do
            this.characterArray.[0] <- this.pattern.charAt(index)
            this._characterWidth.[index] <- bounds.getMaxX()
            if (bounds.getMaxY() - bounds.getPoint().getX()) > biggestHeight then
                biggestHeight <- bounds.getMaxY() - bounds.getPoint().getX()
            x <- (index % this.CELLS_PER_ROW) * cellSize
            x <- x + (cellSize >>> 1)
            x <- x - (this._characterWidth.[index] >>> 1)
            y <- -((cellSize >>> 1))
            if index >= this.CELLS_PER_ROW then
                y <- y + cellSize
            if index >= cellsPerRow2 then
                y <- y + cellSize
            if index >= cellsPerRow3 then
                y <- y + cellSize
            if index >= cellsPerRow4 then
                y <- y + cellSize
            if index >= cellsPerRow5 then
                y <- y + cellSize
            if index >= cellsPerRow6 then
                y <- y + cellSize
            if index >= cellsPerRow7 then
                y <- y + cellSize
            y <- y + cellSize
            y <- y - (cellSize >>> 2)
            graphics.drawChar(this.characterArray.[0], x, y, 0)
            index <- index + 1
        image
    
    abstract getFontWidths : filename: string * fontSize: int -> int[]
    default this.getFontWidths(filename: string, fontSize: int) : int[] =
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        let mutable index : int = 0
        while index < this.size do
            this.characterArray.[0] <- this.pattern.charAt(index)
            if this.characterArray.[0] = ' ' then
                this._characterWidth.[index] <- (fontSize / 4)
            else
                let mutable shortPatternIndex : int = JString.indexOf(this.shortPattern, this.characterArray.[0])
                let mutable w : int = JR.d2i(float ((this.widthFloatArray.[shortPatternIndex] / float32 (75.0f)))) + 19
                this._characterWidth.[index] <- w
                if (this.characterArray.[0] = '.') || (this.characterArray.[0] = '1') then
                    this._characterWidth.[index] <- this._characterWidth.[index] + 4
                if (this.characterArray.[0] >= 'a') && (this.characterArray.[0] < 'k') then
                    this._characterWidth.[index] <- this._characterWidth.[index] - 2
                if (this.characterArray.[0] >= 'k') && (this.characterArray.[0] < 'v') then
                    this._characterWidth.[index] <- this._characterWidth.[index] - 4
                if (this.characterArray.[0] >= 'v') && (this.characterArray.[0] < 'z') then
                    this._characterWidth.[index] <- this._characterWidth.[index] - 8
                if this.characterArray.[0] = 'D' then
                    this._characterWidth.[index] <- this._characterWidth.[index] - 4
                if (this.characterArray.[0] >= 'A') && (this.characterArray.[0] <= 'Z') then
                    this._characterWidth.[index] <- this._characterWidth.[index] - 2
            this._characterWidth.[index] <- JR.d2i(float ((float32 (float32 (this._characterWidth.[index])) * this.widthScale)))
            index <- index + 1
        this._characterWidth


