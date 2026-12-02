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
type SelectionHudPaintable =
    inherit InitUpdatePaintable
    [<DefaultValue(false)>] val mutable y : int
    [<DefaultValue(false)>] val mutable primitiveLongUtil : PrimitiveLongUtil
    [<DefaultValue(false)>] val mutable updateMyFontProcessor : MyFontProcessor
    [<DefaultValue(false)>] val mutable myFontProcessor : MyFontProcessor
    [<DefaultValue(false)>] val mutable x : int
    [<DefaultValue(false)>] val mutable textX : int
    [<DefaultValue(false)>] val mutable imageX : int
    [<DefaultValue(false)>] val mutable basicColor : BasicColor
    [<DefaultValue(false)>] val mutable color : int
    [<DefaultValue(false)>] val mutable width : int
    [<DefaultValue(false)>] val mutable height : int
    [<DefaultValue(false)>] val mutable name : string
    [<DefaultValue(false)>] val mutable animationInterface : Animation
    [<DefaultValue(false)>] val mutable backgroundColor : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectionHudPaintable.jclinitDone then
            SelectionHudPaintable.jclinitDone <- true
            SelectionHudPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_SelectionHudPaintable() : unit =
        this.y <- CommonButtons.getInstance().STANDARD_BUTTON_SIZE + 17
        this.updateMyFontProcessor <- (new UpdateMyFontProcessor(this))
        this.myFontProcessor <- this.updateMyFontProcessor
        this.basicColor <- BasicColorFactory.getInstance().BLACK
        this.name <- StringUtil.getInstance().EMPTY_STRING
        this.animationInterface <- NullAnimationFactory.getFactoryInstance().getInstance(0)
        this.backgroundColor <- BasicColorFactory.getInstance().GREY.intValue()
        ()
    
    new () as this =
        { inherit InitUpdatePaintable() }
        then
            this.jfields_SelectionHudPaintable()
            this.jctor1()
    member this.jctor1() : unit =
        this.update()
        this.primitiveLongUtil <- PrimitiveLongUtil.createPowerOfTen(10000)
        ()
    
    abstract updateMeasurement : graphics: Graphics -> unit
    default this.updateMeasurement(graphics: Graphics) : unit =
        let mutable commonButtons : CommonButtons = CommonButtons.getInstance()
        let mutable font : Font = graphics.getFont()
        this.setHeight((commonButtons.STANDARD_BUTTON_SIZE + font.getHeight()))
        this.myFontProcessor <- MyFontProcessor.getInstance()
    
    override this.update() : unit =
        let mutable commonButtons : CommonButtons = CommonButtons.getInstance()
        let mutable touchButtonLocationHelper : TouchButtonLocationHelper = (new TouchButtonLocationHelper())
        let mutable displayInfoSingleton : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        this.x <- commonButtons.STANDARD_BUTTON_SIZE + touchButtonLocationHelper.getColumnsRemainderHalf()
        this.textX <- this.getX() + 4
        this.width <- displayInfoSingleton.getLastWidth() - (this.getX() * 2)
        this.imageX <- (this.getWidth() + touchButtonLocationHelper.getColumnsRemainderHalf()) - 10
        this.myFontProcessor <- this.updateMyFontProcessor
    
    abstract updateSelectionInfo : unit -> unit
    default this.updateSelectionInfo() : unit =
        ()
    
    abstract updateInfo : unit -> unit
    default this.updateInfo() : unit =
        ()
    
    abstract getPrimitiveLongUtil : unit -> PrimitiveLongUtil
    default this.getPrimitiveLongUtil() : PrimitiveLongUtil =
        this.primitiveLongUtil
    
    abstract setAnimationInterface : animationInterface: Animation -> unit
    default this.setAnimationInterface(animationInterface: Animation) : unit =
        this.animationInterface <- animationInterface
    
    abstract getAnimationInterface : unit -> Animation
    default this.getAnimationInterface() : Animation =
        this.animationInterface
    
    abstract setName : name: string -> unit
    default this.setName(name: string) : unit =
        this.name <- name
    
    abstract getName : unit -> string
    default this.getName() : string =
        this.name
    
    override this.setBasicColorP(basicColor: BasicColor) : unit =
        this.basicColor <- basicColor
        this.setColor(basicColor.intValue())
        ()
    
    abstract getBasicColorP : unit -> BasicColor
    default this.getBasicColorP() : BasicColor =
        this.basicColor
    
    abstract setColor : color: int -> unit
    default this.setColor(color: int) : unit =
        this.color <- color
    
    abstract getColor : unit -> int
    default this.getColor() : int =
        this.color
    
    abstract getWidth : unit -> int
    default this.getWidth() : int =
        this.width
    
    abstract setHeight : height: int -> unit
    default this.setHeight(height: int) : unit =
        this.height <- height
    
    abstract getHeight : unit -> int
    default this.getHeight() : int =
        this.height
    
    abstract getX : unit -> int
    default this.getX() : int =
        this.x
    
    override this.paint(graphics: Graphics) : unit =
        this.myFontProcessor.process_(graphics)
        graphics.setColor(this.backgroundColor)
        graphics.drawRect(this.getX(), this.y, this.getWidth(), this.getHeight())
        graphics.setColor(this.getColor())
        graphics.drawString(this.getName(), this.textX, this.y, 0)
        ()
    interface UpdateMyFontInterface with
        member this.updateMeasurement(jp0: Graphics) : unit = this.updateMeasurement(jp0)


