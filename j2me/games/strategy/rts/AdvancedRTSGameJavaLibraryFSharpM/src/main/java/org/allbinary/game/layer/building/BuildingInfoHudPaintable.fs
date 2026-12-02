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
type BuildingInfoHudPaintable =
    inherit SelectionHudPaintable
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable HEALTH : string
    [<DefaultValue(false)>] val mutable productivityHud : NumberStringHud
    [<DefaultValue(false)>] val mutable efficiencyHud : NumberStringHud
    [<DefaultValue(false)>] val mutable healthHud : NumberStringHud
    [<DefaultValue(false)>] val mutable maxHealthHud : NumberStringHud
    [<DefaultValue(false)>] val mutable rtsLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] val mutable currentHealth : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : BuildingInfoHudPaintable
    static member instance with get() : BuildingInfoHudPaintable = (BuildingInfoHudPaintable.jclinit(); BuildingInfoHudPaintable.jcell_instance) and set (jvalue: BuildingInfoHudPaintable) = (BuildingInfoHudPaintable.jclinit(); BuildingInfoHudPaintable.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BuildingInfoHudPaintable.jclinitDone then
            BuildingInfoHudPaintable.jclinitDone <- true
            BuildingInfoHudPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        BuildingInfoHudPaintable.jcell_instance <- (new BuildingInfoHudPaintable())
        ()
    member this.jfields_BuildingInfoHudPaintable() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.HEALTH <- "Health:"
        this.rtsLayer <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        this.currentHealth <- 0
        ()
    
    static member getInstance() : BuildingInfoHudPaintable =
        BuildingInfoHudPaintable.instance
    
    new () as this =
        { inherit SelectionHudPaintable() }
        then
            this.jfields_BuildingInfoHudPaintable()
            this.jctor1()
    member this.jctor1() : unit =
        let mutable numberStringHudFactory : NumberStringHudFactory = NumberStringHudFactory.getInstance()
        let mutable productivityHud : NumberStringHud = numberStringHudFactory.NULL_NUMBER_STRING_HUD
        let mutable efficiencyHud : NumberStringHud = numberStringHudFactory.NULL_NUMBER_STRING_HUD
        let mutable healthHud : NumberStringHud = numberStringHudFactory.NULL_NUMBER_STRING_HUD
        let mutable maxHealthHud : NumberStringHud = numberStringHudFactory.NULL_NUMBER_STRING_HUD
        try
            let mutable basicHudFactory : BasicHudFactory = BasicHudFactory.getInstance()
            let mutable basicColor : BasicColor = this.getBasicColorP()
            let mutable textX : int = this.textX
            let mutable y : int = this.y
            productivityHud <- (new BuildingNumberHud("Productivity:", 999, basicHudFactory, basicColor, textX, y, 1, 0, true))
            efficiencyHud <- (new BuildingNumberHud("Efficiency:", 999, basicHudFactory, basicColor, textX, y, 2, 0, false))
            healthHud <- (new BuildingNumberHud(this.HEALTH, 99999, basicHudFactory, basicColor, textX, y, 3, 0, true))
            maxHealthHud <- (new BuildingNumberHud("/ ", 99999, basicHudFactory, basicColor, textX, y, 3, (JString.length(this.HEALTH) + 1), false))
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, commonStrings.CONSTRUCTOR, e)
            | _ -> reraise ()
        this.productivityHud <- productivityHud
        this.efficiencyHud <- efficiencyHud
        this.healthHud <- healthHud
        this.maxHealthHud <- maxHealthHud
        ()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        let mutable font : Font = graphics.getFont()
        let mutable totalLength : int = JString.length(this.HEALTH) + MathUtil.getInstance().getTotalDigits(this.currentHealth)
        this.maxHealthHud.setX((this.textX + MyFontProcessor.defaultStringWidth(font, totalLength)))
        this.myFontProcessor <- MyFontProcessor.getInstance()
    
    override this.setBasicColorP(basicColor: BasicColor) : unit =
        base.setBasicColorP(basicColor)
        this.productivityHud.setBasicColorP(basicColor)
        this.efficiencyHud.setBasicColorP(basicColor)
        this.healthHud.setBasicColorP(basicColor)
        this.maxHealthHud.setBasicColorP(basicColor)
        ()
    
    override this.paint(graphics: Graphics) : unit =
        base.paint(graphics)
        this.myFontProcessor.process_(graphics)
        this.productivityHud.paint(graphics)
        this.efficiencyHud.paint(graphics)
        this.healthHud.paint(graphics)
        this.maxHealthHud.paint(graphics)
        this.getAnimationInterface().paintXY(graphics, this.imageX, this.y)
        ()
    
    override this.updateSelectionInfo() : unit =
        let mutable buildingLayer : BuildingLayer = (box (this.rtsLayer) :?> BuildingLayer)
        this.setName(buildingLayer.getName())
        this.setAnimationInterface(buildingLayer.getVerticleBuildAnimationInterface())
        this.productivityHud.set(buildingLayer.getProductivity())
        this.efficiencyHud.set((buildingLayer.getEfficiency() / 100))
        this.currentHealth <- buildingLayer.getHealthInterface().getHealth()
        this.healthHud.set(this.currentHealth)
        this.myFontProcessor <- this.updateMyFontProcessor
        this.maxHealthHud.set(buildingLayer.getHealthInterface().getMaxHealth())
        ()
    
    abstract setRtsLayer : rtsLayer: PathFindingLayerInterface -> unit
    default this.setRtsLayer(rtsLayer: PathFindingLayerInterface) : unit =
        this.rtsLayer <- rtsLayer


[<AllowNullLiteral>]
type BuildingNumberHud =
    inherit NumberStringHud
    [<DefaultValue(false)>] val mutable baseTextX : int
    [<DefaultValue(false)>] val mutable baseY : int
    [<DefaultValue(false)>] val mutable row : int
    [<DefaultValue(false)>] val mutable prefixLength : int
    [<DefaultValue(false)>] val mutable positionBeforeMeasurement : bool
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BuildingNumberHud.jclinitDone then
            BuildingNumberHud.jclinitDone <- true
            BuildingNumberHud.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (label: string, maximum: int, basicHudFactory: BasicHudFactory, basicColor: BasicColor, baseTextX: int, baseY: int, row: int, prefixLength: int, positionBeforeMeasurement: bool) as this =
        { inherit NumberStringHud(label, maximum, basicHudFactory.ABSOLUTE, basicHudFactory.HORIZONTAL, 0, basicColor) }
        then
            this.jctor1(label, maximum, basicHudFactory, basicColor, baseTextX, baseY, row, prefixLength, positionBeforeMeasurement)
    member this.jctor1(label: string, maximum: int, basicHudFactory: BasicHudFactory, basicColor: BasicColor, baseTextX: int, baseY: int, row: int, prefixLength: int, positionBeforeMeasurement: bool) : unit =
        ()
        this.baseTextX <- baseTextX
        this.baseY <- baseY
        this.row <- row
        this.prefixLength <- prefixLength
        this.positionBeforeMeasurement <- positionBeforeMeasurement
        ()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        if not (this.positionBeforeMeasurement) then
            base.updateMeasurement(graphics)
        let mutable font : Font = graphics.getFont()
        this.updateMaxWidth <- this.baseTextX + (this.prefixLength * font.getHeight())
        this.updateMaxHeight <- this.baseY + (this.row * font.getHeight())
        if this.positionBeforeMeasurement then
            base.updateMeasurement(graphics)


