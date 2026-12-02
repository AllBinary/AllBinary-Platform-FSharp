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
type AssignWaypointsUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable WAYPOINT_EVENT : RTSLayerEvent
    [<DefaultValue(false)>] static val mutable private jcell_instance : AssignWaypointsUtil
    static member instance with get() : AssignWaypointsUtil = (AssignWaypointsUtil.jclinit(); AssignWaypointsUtil.jcell_instance) and set (jvalue: AssignWaypointsUtil) = (AssignWaypointsUtil.jclinit(); AssignWaypointsUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AssignWaypointsUtil.jclinitDone then
            AssignWaypointsUtil.jclinitDone <- true
            AssignWaypointsUtil.jclinitBody()
    static member private jclinitBody() : unit =
        AssignWaypointsUtil.jcell_instance <- (new AssignWaypointsUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_AssignWaypointsUtil()
    member this.jfields_AssignWaypointsUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.WAYPOINT_EVENT <- (new RTSLayerEvent(NullPathFindingLayer.NULL_PATH_FINDING_LAYER))
        ()
    
    static member getInstance() : AssignWaypointsUtil =
        AssignWaypointsUtil.instance
    
    abstract set : unitLayer: UnitLayer * ownerAdvancedRTSGameLayer: AdvancedRTSGameLayer -> unit
    default this.set(unitLayer: UnitLayer, ownerAdvancedRTSGameLayer: AdvancedRTSGameLayer) : unit =
        try
            let mutable list_ : BasicArrayList = ownerAdvancedRTSGameLayer.getWaypointBehavior().getOwnedWaypointList()
            let mutable unitWaypointBehavior : UnitWaypointBehavior = (box (unitLayer.getWaypointBehavior()) :?> UnitWaypointBehavior)
            let mutable index : int = list_.size() - 1
            while index >= 0 do
                let mutable ownedWaypointLayer : RTSLayer = (box (list_.get(index)) :?> RTSLayer)
                this.WAYPOINT_EVENT.setRtsLayer(ownedWaypointLayer)
                unitWaypointBehavior.onWaypointEvent(this.WAYPOINT_EVENT)
                index <- index - 1
            let mutable waypointLayer : PathFindingLayerInterface = PrimaryWaypointHelper.getInstance().getWaypointLayer()
            if not (JR.same(waypointLayer, NullPathFindingLayer.NULL_PATH_FINDING_LAYER)) then
                this.WAYPOINT_EVENT.setRtsLayer(waypointLayer)
                unitWaypointBehavior.onWaypointEvent(this.WAYPOINT_EVENT)
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, "set", e)
            | _ -> reraise ()


