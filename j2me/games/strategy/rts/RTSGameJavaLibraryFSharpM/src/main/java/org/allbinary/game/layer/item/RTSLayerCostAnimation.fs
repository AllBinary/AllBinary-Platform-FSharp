namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type RTSLayerCostAnimation =
    inherit Animation
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable primitiveLongUtil : PrimitiveLongUtil
    [<DefaultValue(false)>] val mutable DOLLAR : string
    [<DefaultValue(false)>] val mutable image : Image
    [<DefaultValue(false)>] val mutable layerInterfaceFactoryInterface : CostLayerInterfaceFactoryInterface
    [<DefaultValue(false)>] val mutable myFontProcessor : MyFontProcessor
    [<DefaultValue(false)>] val mutable costString : char[]
    [<DefaultValue(false)>] val mutable len : int
    [<DefaultValue(false)>] val mutable adjustedCostX : int
    [<DefaultValue(false)>] val mutable fontHeight : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerCostAnimation.jclinitDone then
            RTSLayerCostAnimation.jclinitDone <- true
            RTSLayerCostAnimation.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSLayerCostAnimation() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.primitiveLongUtil <- PrimitiveLongUtil.createPowerOfTen(10000)
        this.DOLLAR <- "$"
        this.myFontProcessor <- (new UpdateMyFontProcessor(this))
        this.costString <- NullUtil.getInstance().NULL_CHAR_ARRAY
        this.fontHeight <- 0
        ()
    
    new (image: Image, layerInterfaceFactoryInterface: CostLayerInterfaceFactoryInterface) as this =
        { inherit Animation() }
        then
            this.jfields_RTSLayerCostAnimation()
            this.jctor1(image, layerInterfaceFactoryInterface)
    member this.jctor1(image: Image, layerInterfaceFactoryInterface: CostLayerInterfaceFactoryInterface) : unit =
        this.image <- image
        this.layerInterfaceFactoryInterface <- layerInterfaceFactoryInterface
        this.update()
        ()
    
    abstract updateMeasurement : graphics: Graphics -> unit
    default this.updateMeasurement(graphics: Graphics) : unit =
        let mutable font : Font = graphics.getFont()
        this.fontHeight <- font.getHeight()
        this.adjustedCostX <- font.stringWidth(this.DOLLAR)
        this.myFontProcessor <- MyFontProcessor.getInstance()
    
    abstract onEvent : event_: AllBinaryEventObject -> unit
    default this.onEvent(event_: AllBinaryEventObject) : unit =
        ForcedLogUtil.log(EventStrings.getInstance().PERFORMANCE_MESSAGE, this)
        ()
    
    abstract onTechEvent : event_: AllBinaryEventObject -> unit
    default this.onTechEvent(event_: AllBinaryEventObject) : unit =
        try
            this.update()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, "onTechEvent", e)
            | _ -> reraise ()
    
    abstract update : unit -> unit
    default this.update() : unit =
        this.len <- 0
        this.costString <- this.primitiveLongUtil.getCharArray(this.layerInterfaceFactoryInterface.getCost())
        this.len <- this.primitiveLongUtil.getCurrentTotalDigits()
    
    override this.paintXY(graphics: Graphics, x: int, y: int) : unit =
        this.myFontProcessor.process_(graphics)
        base.paintXY(graphics, x, y)
        let mutable adjustedCostY : int = this.image.getHeight() - this.fontHeight
        let mutable xa : int = x + 2
        graphics.drawString(this.DOLLAR, xa, (y + adjustedCostY), 0)
        graphics.drawChars(this.costString, 0, this.len, (x + this.adjustedCostX), (y + adjustedCostY), 0)
        ()
    interface TechEventListenerInterface with
        member this.onTechEvent(jp0: AllBinaryEventObject) : unit = this.onTechEvent(jp0)
    interface UpdateMyFontInterface with
        member this.updateMeasurement(jp0: Graphics) : unit = this.updateMeasurement(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


