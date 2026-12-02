namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2006 AllBinary 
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
type TechnologyRTSInterfaceImageItem =
    inherit ABCustomImageItem
    [<DefaultValue(false)>] val mutable rtsInterface : RTSInterface
    [<DefaultValue(false)>] val mutable primitiveLongUtil : PrimitiveLongUtil
    [<DefaultValue(false)>] val mutable LEVEL : string
    [<DefaultValue(false)>] val mutable COST : string
    [<DefaultValue(false)>] val mutable DOLLAR : string
    [<DefaultValue(false)>] val mutable myFontProcessor : MyFontProcessor
    [<DefaultValue(false)>] val mutable costString : char[]
    [<DefaultValue(false)>] val mutable costLength : int
    [<DefaultValue(false)>] val mutable levelString : char[]
    [<DefaultValue(false)>] val mutable levelLength : int
    [<DefaultValue(false)>] val mutable adjustedCostLabelY : int
    [<DefaultValue(false)>] val mutable adjustedCostX : int
    [<DefaultValue(false)>] val mutable adjustedCostY : int
    [<DefaultValue(false)>] val mutable adjustedLevelX : int
    [<DefaultValue(false)>] val mutable adjustedLevelY : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TechnologyRTSInterfaceImageItem.jclinitDone then
            TechnologyRTSInterfaceImageItem.jclinitDone <- true
            TechnologyRTSInterfaceImageItem.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_TechnologyRTSInterfaceImageItem() : unit =
        this.primitiveLongUtil <- PrimitiveLongUtil.createPowerOfTen(10000)
        this.LEVEL <- "Level"
        this.COST <- "Cost"
        this.DOLLAR <- "$"
        this.myFontProcessor <- (new UpdateMyFontProcessor(this))
        this.costString <- CharArrayFactory.getInstance().getZeroCharArray()
        this.levelString <- CharArrayFactory.getInstance().getZeroCharArray()
        ()
    
    new (label: string, img: Image, layout: int, altText: string, basicColor: BasicColor, rtsInterface: RTSInterface) as this =
        { inherit ABCustomImageItem(label, img, layout, altText, basicColor, 0) }
        then
            this.jfields_TechnologyRTSInterfaceImageItem()
            this.jctor1(label, img, layout, altText, basicColor, rtsInterface)
    member this.jctor1(label: string, img: Image, layout: int, altText: string, basicColor: BasicColor, rtsInterface: RTSInterface) : unit =
        ()
        this.rtsInterface <- rtsInterface
        this.update()
        ()
    
    abstract updateMeasurement : graphics: Graphics -> unit
    default this.updateMeasurement(graphics: Graphics) : unit =
        let mutable font : Font = graphics.getFont()
        let mutable fontHeight : int = font.getHeight()
        let mutable imageHeight : int = 0
        let mutable image : Image = this.getImage()
        if not (JR.same(image, NullImage.NULL_IMAGE)) then
            imageHeight <- image.getHeight()
        this.adjustedCostLabelY <- ((-(this.yOffset)) + imageHeight) - (3 * fontHeight)
        this.adjustedCostY <- ((-(this.yOffset)) + imageHeight) - (2 * fontHeight)
        this.adjustedCostX <- 2 + (JString.length(this.DOLLAR) * (fontHeight - 1))
        this.adjustedLevelY <- ((-(this.yOffset)) + imageHeight) - fontHeight
        this.adjustedLevelX <- 2 + (JString.length(this.LEVEL) * (fontHeight - 1))
        this.myFontProcessor <- MyFontProcessor.getInstance()
    
    abstract getRtsInterface : unit -> RTSInterface
    default this.getRtsInterface() : RTSInterface =
        this.rtsInterface
    
    abstract update : unit -> unit
    default this.update() : unit =
        this.costString <- this.primitiveLongUtil.getCharArray(this.getRtsInterface().getUpgradeCost())
        this.levelString <- this.primitiveLongUtil.getCharArray(this.getRtsInterface().getLevel())
    
    override this.paintXY(graphics: Graphics, x: int, y: int) : unit =
        this.myFontProcessor.process_(graphics)
        base.paintXY(graphics, x, y)
        let mutable xa : int = x + 2
        graphics.drawString(this.COST, xa, (y + this.adjustedCostLabelY), 0)
        graphics.drawString(this.DOLLAR, xa, (y + this.adjustedCostY), 0)
        graphics.drawChars(this.costString, 0, this.costLength, (x + this.adjustedCostX), (y + this.adjustedCostY), 0)
        graphics.drawString(this.LEVEL, xa, (y + this.adjustedLevelY), 0)
        graphics.drawChars(this.levelString, 0, this.levelLength, (x + this.adjustedLevelX), (y + this.adjustedLevelY), 0)
        ()
    interface UpdateMyFontInterface with
        member this.updateMeasurement(jp0: Graphics) : unit = this.updateMeasurement(jp0)


