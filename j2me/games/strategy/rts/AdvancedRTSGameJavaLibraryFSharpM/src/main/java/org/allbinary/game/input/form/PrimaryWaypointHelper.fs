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
type PrimaryWaypointHelper =
    [<DefaultValue(false)>] val mutable waypointLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] static val mutable private jcell_instance : PrimaryWaypointHelper
    static member instance with get() : PrimaryWaypointHelper = (PrimaryWaypointHelper.jclinit(); PrimaryWaypointHelper.jcell_instance) and set (jvalue: PrimaryWaypointHelper) = (PrimaryWaypointHelper.jclinit(); PrimaryWaypointHelper.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PrimaryWaypointHelper.jclinitDone then
            PrimaryWaypointHelper.jclinitDone <- true
            PrimaryWaypointHelper.jclinitBody()
    static member private jclinitBody() : unit =
        PrimaryWaypointHelper.jcell_instance <- (new PrimaryWaypointHelper())
        ()
    member this.jfields_PrimaryWaypointHelper() : unit =
        this.waypointLayer <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        ()
    
    static member getInstance() : PrimaryWaypointHelper =
        PrimaryWaypointHelper.instance
    
    new () as this =
        {  }
        then
            this.jfields_PrimaryWaypointHelper()
    
    abstract getWaypointLayer : unit -> PathFindingLayerInterface
    default this.getWaypointLayer() : PathFindingLayerInterface =
        this.waypointLayer
    
    abstract setWaypointLayer : waypointLayer: WaypointLayer -> unit
    default this.setWaypointLayer(waypointLayer: WaypointLayer) : unit =
        this.waypointLayer <- waypointLayer


