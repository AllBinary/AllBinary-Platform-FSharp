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
type RTSLayerCompositePaintable =
    inherit Paintable
    [<DefaultValue(false)>] val mutable upgradeCost : string
    [<DefaultValue(false)>] val mutable downGradeCost : string
    [<DefaultValue(false)>] val mutable UPGRADE : string
    [<DefaultValue(false)>] val mutable DOWNGRADE : string
    [<DefaultValue(false)>] val mutable upgradableRTSLayerHudPaintable : UpgradableRTSLayerHudPaintable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerCompositePaintable.jclinitDone then
            RTSLayerCompositePaintable.jclinitDone <- true
            RTSLayerCompositePaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSLayerCompositePaintable() : unit =
        this.upgradeCost <- StringUtil.getInstance().EMPTY_STRING
        this.downGradeCost <- StringUtil.getInstance().EMPTY_STRING
        this.UPGRADE <- "Up: $"
        this.DOWNGRADE <- "Down: $-"
        ()
    
    new (upgradableRTSLayerHudPaintable: UpgradableRTSLayerHudPaintable) as this =
        { inherit Paintable() }
        then
            this.jfields_RTSLayerCompositePaintable()
            this.jctor1(upgradableRTSLayerHudPaintable)
    member this.jctor1(upgradableRTSLayerHudPaintable: UpgradableRTSLayerHudPaintable) : unit =
        this.upgradableRTSLayerHudPaintable <- upgradableRTSLayerHudPaintable
        ()
    
    abstract update : rtsLayer: RTSLayer -> unit
    default this.update(rtsLayer: RTSLayer) : unit =
        if rtsLayer.isUpgradeable() then
            this.setUpgradeCost((new StringMaker()).append(this.UPGRADE).appendint(int (rtsLayer.getUpgradeCost())).ToString())
        else
            this.setUpgradeCost(StringUtil.getInstance().EMPTY_STRING)
        if rtsLayer.isDowngradeable() then
            this.setDownGradeCost((new StringMaker()).append(this.DOWNGRADE).appendint(rtsLayer.getDowngradeCost()).ToString())
        else
            this.setDownGradeCost(StringUtil.getInstance().EMPTY_STRING)
    
    override this.paint(graphics: Graphics) : unit =
        graphics.drawString(this.getDownGradeCost(), this.upgradableRTSLayerHudPaintable.textX, this.upgradableRTSLayerHudPaintable.costY1, 0)
        graphics.drawString(this.getUpgradeCost(), this.upgradableRTSLayerHudPaintable.textX, this.upgradableRTSLayerHudPaintable.costY, 0)
        ()
    
    abstract setUpgradeCost : upgradeCost: string -> unit
    default this.setUpgradeCost(upgradeCost: string) : unit =
        this.upgradeCost <- upgradeCost
    
    abstract getUpgradeCost : unit -> string
    default this.getUpgradeCost() : string =
        this.upgradeCost
    
    abstract setDownGradeCost : downGradeCost: string -> unit
    default this.setDownGradeCost(downGradeCost: string) : unit =
        this.downGradeCost <- downGradeCost
    
    abstract getDownGradeCost : unit -> string
    default this.getDownGradeCost() : string =
        this.downGradeCost


