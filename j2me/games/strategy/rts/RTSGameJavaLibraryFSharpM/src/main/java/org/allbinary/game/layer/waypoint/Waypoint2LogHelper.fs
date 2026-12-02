namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type Waypoint2LogHelper =
    [<DefaultValue(false)>] static val mutable private jcell_instance : Waypoint2LogHelper
    static member instance with get() : Waypoint2LogHelper = (Waypoint2LogHelper.jclinit(); Waypoint2LogHelper.jcell_instance) and set (jvalue: Waypoint2LogHelper) = (Waypoint2LogHelper.jclinit(); Waypoint2LogHelper.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not Waypoint2LogHelper.jclinitDone then
            Waypoint2LogHelper.jclinitDone <- true
            Waypoint2LogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        Waypoint2LogHelper.jcell_instance <- (new Waypoint2LogHelper())
        ()
    new () =
        {  }
    
    static member getInstance() : Waypoint2LogHelper =
        Waypoint2LogHelper.instance
    
    abstract initRange : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * closeRange: int * sensorRange: int -> unit
    default this.initRange(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, closeRange: int, sensorRange: int) : unit =
        ()
    
    abstract processPossibleTarget : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase * layerInterface: PathFindingLayerInterface * anotherTargetDistance: int * isShorterThanCurrentTargetDistance: bool * isCurrentTargetDestroyed: bool -> unit
    default this.processPossibleTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int, isShorterThanCurrentTargetDistance: bool, isCurrentTargetDestroyed: bool) : unit =
        ()
    
    abstract processSetTarget : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase * layerInterface: PathFindingLayerInterface * anotherTargetDistance: int -> unit
    default this.processSetTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int) : unit =
        ()
    
    abstract processPossibleTargetCloser : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase * layerInterface: PathFindingLayerInterface * anotherTargetDistance: int -> unit
    default this.processPossibleTargetCloser(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int) : unit =
        ()
    
    abstract setTarget : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase * layerInterface: PathFindingLayerInterface * anotherTargetDistance: int -> unit
    default this.setTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int) : unit =
        ()
    
    abstract setTargetPath : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.setTargetPath(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract setTargetPathIgnoreNewPath : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase -> unit
    default this.setTargetPathIgnoreNewPath(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase) : unit =
        ()
    
    abstract processWaypoint : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase * targetLayer: PathFindingLayerInterface * size: int -> unit
    default this.processWaypoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, targetLayer: PathFindingLayerInterface, size: int) : unit =
        ()
    
    abstract processWaypointTracked : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase -> unit
    default this.processWaypointTracked(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase) : unit =
        ()
    
    abstract processWaypointTrackedVisit : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.processWaypointTrackedVisit(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, geographicMapCellPosition: GeographicMapCellPosition) : unit =
        ()
    
    abstract processWaypointTrackedWithoutProgress : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * reason: string -> unit
    default this.processWaypointTrackedWithoutProgress(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, reason: string) : unit =
        ()
    
    abstract wander : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.wander(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract targetDestroyed : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.targetDestroyed(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract processTargeting : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * dx: int * dy: int -> unit
    default this.processTargeting(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, dx: int, dy: int) : unit =
        ()
    
    abstract processTargetingNonWayPoint : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * dx: int * dy: int -> unit
    default this.processTargetingNonWayPoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, dx: int, dy: int) : unit =
        ()
    
    abstract removeWaypoint : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase * waypointLayer: PathFindingLayerInterface * reason: string -> unit
    default this.removeWaypoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, waypointLayer: PathFindingLayerInterface, reason: string) : unit =
        ()
    
    abstract removeWaypointList : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior2: WaypointBehaviorBase * list_: BasicArrayList -> unit
    default this.removeWaypointList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, list_: BasicArrayList) : unit =
        ()
    
    abstract removeWaypointClear : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.removeWaypointClear(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract clearTarget : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.clearTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract addWaypointFromUser : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * advancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.addWaypointFromUser(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract targetMovedSoRetarget : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.targetMovedSoRetarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()


