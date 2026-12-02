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
type WaypointInfoHudPaintable =
    inherit SelectionHudPaintable
    [<DefaultValue(false)>] val mutable keyvalueDrawString : KeyValueDrawString
    [<DefaultValue(false)>] val mutable rtsLayerP : PathFindingLayerInterface
    [<DefaultValue(false)>] val mutable textLine2Y : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointInfoHudPaintable.jclinitDone then
            WaypointInfoHudPaintable.jclinitDone <- true
            WaypointInfoHudPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_WaypointInfoHudPaintable() : unit =
        this.rtsLayerP <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        ()
    
    new () as this =
        { inherit SelectionHudPaintable() }
        then
            this.jfields_WaypointInfoHudPaintable()
            this.jctor1()
    member this.jctor1() : unit =
        this.keyvalueDrawString <- (new KeyValueDrawString("Owner: ", this.textX))
        ()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        base.updateMeasurement(graphics)
        let mutable font : Font = graphics.getFont()
        this.textLine2Y <- (this.y + font.getHeight())
    
    override this.updateSelectionInfo() : unit =
        let mutable rtsLayer : RTSLayer = (box (this.rtsLayerP) :?> RTSLayer)
        this.setName(rtsLayer.getName())
        this.setAnimationInterface(rtsLayer.getVerticleBuildAnimationInterface())
        this.keyvalueDrawString.update(rtsLayer.getParentLayer().getName())
        ()
    
    abstract setRtsLayer : rtsLayer: RTSLayer -> unit
    default this.setRtsLayer(rtsLayer: RTSLayer) : unit =
        this.rtsLayerP <- rtsLayer
    
    abstract getRtsLayer : unit -> PathFindingLayerInterface
    default this.getRtsLayer() : PathFindingLayerInterface =
        this.rtsLayerP
    
    override this.paint(graphics: Graphics) : unit =
        base.paint(graphics)
        this.keyvalueDrawString.paint(graphics, this.textLine2Y)
        this.getAnimationInterface().paintXY(graphics, this.imageX, this.y)
        ()


