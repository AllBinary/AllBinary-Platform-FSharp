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
type UpgradableRTSLayerHudPaintable =
    inherit SelectionHudPaintable
    [<DefaultValue(false)>] val mutable PERCENT : string
    [<DefaultValue(false)>] val mutable rtsLayer : CollidableDestroyableDamageableLayer
    [<DefaultValue(false)>] val mutable costY : int
    [<DefaultValue(false)>] val mutable costY1 : int
    [<DefaultValue(false)>] val mutable percentCompleteX2 : int
    [<DefaultValue(false)>] val mutable rtsLayerCompositePaintableLateInit : RTSLayerCompositePaintable
    [<DefaultValue(false)>] val mutable charHeight : int
    [<DefaultValue(false)>] val mutable charWidth : int
    [<DefaultValue(false)>] val mutable percentComplete : int
    [<DefaultValue(false)>] val mutable percentCompleteX : int
    [<DefaultValue(false)>] val mutable percentCompleteArray : char[]
    [<DefaultValue(false)>] val mutable currentTotalDigits : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : UpgradableRTSLayerHudPaintable
    static member instance with get() : UpgradableRTSLayerHudPaintable = (UpgradableRTSLayerHudPaintable.jclinit(); UpgradableRTSLayerHudPaintable.jcell_instance) and set (jvalue: UpgradableRTSLayerHudPaintable) = (UpgradableRTSLayerHudPaintable.jclinit(); UpgradableRTSLayerHudPaintable.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UpgradableRTSLayerHudPaintable.jclinitDone then
            UpgradableRTSLayerHudPaintable.jclinitDone <- true
            UpgradableRTSLayerHudPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        UpgradableRTSLayerHudPaintable.jcell_instance <- (new UpgradableRTSLayerHudPaintable())
        ()
    member this.jfields_UpgradableRTSLayerHudPaintable() : unit =
        this.PERCENT <- "%"
        this.rtsLayer <- CollidableDestroyableDamageableLayer.getNullInstance()
        this.percentCompleteArray <- CharArrayFactory.getInstance().getZeroCharArray()
        ()
    
    static member getInstance() : UpgradableRTSLayerHudPaintable =
        UpgradableRTSLayerHudPaintable.instance
    
    new () as this =
        { inherit SelectionHudPaintable() }
        then
            this.jfields_UpgradableRTSLayerHudPaintable()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        base.updateMeasurement(graphics)
        let mutable font : Font = graphics.getFont()
        this.charHeight <- font.getHeight()
        this.charWidth <- MyFontProcessor.defaultCharWidth(font)
    
    override this.update() : unit =
        base.update()
        let mutable commonButtons : CommonButtons = CommonButtons.getInstance()
        this.costY <- (this.y + commonButtons.STANDARD_BUTTON_SIZE)
        this.costY1 <- ((this.y + commonButtons.STANDARD_BUTTON_SIZE) - this.charHeight)
        this.percentCompleteX2 <- (this.imageX + commonButtons.STANDARD_BUTTON_SIZE) - this.charWidth
        let mutable displayInfoSingleton : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        if displayInfoSingleton.getLastWidth() > 320 then
            this.rtsLayerCompositePaintableLateInit <- (new UpgradableWideRTSLayerPaintable(this))
        else
            this.rtsLayerCompositePaintableLateInit <- (new RTSLayerCompositePaintable(this))
    
    override this.updateSelectionInfo() : unit =
        let mutable rtsLayer : RTSLayer = (box (this.getRtsLayer()) :?> RTSLayer)
        this.rtsLayerCompositePaintableLateInit.update(rtsLayer)
        this.setAnimationInterface(rtsLayer.getVerticleBuildAnimationInterface())
        this.setName(rtsLayer.getName())
        ()
    
    override this.updateInfo() : unit =
        let mutable rtsLayer : RTSLayer = (box (this.getRtsLayer()) :?> RTSLayer)
        this.percentComplete <- rtsLayer.getPercentComplete()
        if this.percentComplete < 10 then
            this.percentCompleteX <- 32
        elif this.percentComplete < 100 then
            this.percentCompleteX <- 24
        else
            this.percentCompleteX <- 16
        this.percentCompleteArray <- this.getPrimitiveLongUtil().getCharArray(this.percentComplete)
        this.currentTotalDigits <- this.getPrimitiveLongUtil().getCurrentTotalDigits()
    
    override this.paint(graphics: Graphics) : unit =
        base.paint(graphics)
        this.rtsLayerCompositePaintableLateInit.paint(graphics)
        graphics.drawChars(this.percentCompleteArray, 0, this.currentTotalDigits, (this.imageX + this.percentCompleteX), this.costY, 0)
        graphics.drawString(this.PERCENT, this.percentCompleteX2, this.costY, 0)
        this.getAnimationInterface().paintXY(graphics, this.imageX, this.y)
        ()
    
    abstract setRtsLayer : rtsLayer: RTSLayer -> unit
    default this.setRtsLayer(rtsLayer: RTSLayer) : unit =
        this.rtsLayer <- rtsLayer
    
    abstract getRtsLayer : unit -> CollidableDestroyableDamageableLayer
    default this.getRtsLayer() : CollidableDestroyableDamageableLayer =
        this.rtsLayer


