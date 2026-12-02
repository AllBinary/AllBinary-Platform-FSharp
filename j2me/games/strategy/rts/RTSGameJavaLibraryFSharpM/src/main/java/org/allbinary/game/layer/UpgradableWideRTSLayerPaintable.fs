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
type UpgradableWideRTSLayerPaintable =
    inherit RTSLayerCompositePaintable
    [<DefaultValue(false)>] val mutable cost : string
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UpgradableWideRTSLayerPaintable.jclinitDone then
            UpgradableWideRTSLayerPaintable.jclinitDone <- true
            UpgradableWideRTSLayerPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_UpgradableWideRTSLayerPaintable() : unit =
        this.cost <- StringUtil.getInstance().EMPTY_STRING
        ()
    
    new (upgradableRTSLayerHudPaintable: UpgradableRTSLayerHudPaintable) as this =
        { inherit RTSLayerCompositePaintable(upgradableRTSLayerHudPaintable) }
        then
            this.jfields_UpgradableWideRTSLayerPaintable()
    
    override this.update(rtsLayer: RTSLayer) : unit =
        base.update(rtsLayer)
        this.setCost((new StringMaker()).append(this.getUpgradeCost()).append(CommonSeps.getInstance().SPACE).append(this.getDownGradeCost()).ToString())
        ()
    
    override this.paint(graphics: Graphics) : unit =
        graphics.drawString(this.getCost(), this.upgradableRTSLayerHudPaintable.textX, this.upgradableRTSLayerHudPaintable.costY, 0)
        ()
    
    abstract setCost : cost: string -> unit
    default this.setCost(cost: string) : unit =
        this.cost <- cost
    
    abstract getCost : unit -> string
    default this.getCost() : string =
        this.cost


