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
type WaypointBehaviorBase =
    [<DefaultValue(false)>] val mutable ownedWaypointList : BasicArrayList
    [<DefaultValue(false)>] val mutable waypointOverridesAttacking : bool
    [<DefaultValue(false)>] val mutable waypoint : WaypointBase
    [<DefaultValue(false)>] val mutable steeringVisitorList : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointBehaviorBase.jclinitDone then
            WaypointBehaviorBase.jclinitDone <- true
            WaypointBehaviorBase.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_WaypointBehaviorBase() : unit =
        this.waypointOverridesAttacking <- true
        this.waypoint <- WaypointBase.NULL_WAYPOINT_BASE
        this.steeringVisitorList <- (new BasicArrayListD())
        ()
    
    new () as this =
        {  }
        then
            this.jfields_WaypointBehaviorBase()
            this.jctor1()
    member this.jctor1() : unit =
        this.ownedWaypointList <- (new BasicArrayListS(1))
        ()
    
    abstract getName : unit -> string
    default this.getName() : string =
        JR.getClass(this)
    
    abstract isRunning : unit -> bool
    default this.isRunning() : bool =
        false
    
    abstract processTick : allBinaryLayerManager: AllBinaryLayerManager -> unit
    default this.processTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        ()
    
    abstract getOwnedWaypointList : unit -> BasicArrayList
    default this.getOwnedWaypointList() : BasicArrayList =
        this.ownedWaypointList
    
    abstract getWaypoint : unit -> WaypointBase
    default this.getWaypoint() : WaypointBase =
        this.waypoint
    
    abstract setWaypoint : waypoint: WaypointBase -> unit
    default this.setWaypoint(waypoint: WaypointBase) : unit =
        this.waypoint <- waypoint
    
    abstract getSteeringVisitorList : unit -> BasicArrayList
    default this.getSteeringVisitorList() : BasicArrayList =
        this.steeringVisitorList
    
    abstract getMovementLogicAsString : unit -> string
    default this.getMovementLogicAsString() : string =
        raise ((new JRuntimeException()))
    
    abstract isWaypointListEmptyOrOnlyTargets : unit -> bool
    default this.isWaypointListEmptyOrOnlyTargets() : bool =
        raise ((new JRuntimeException()))
    
    abstract isInSensorRange : layerInterface: CollidableDestroyableDamageableLayer * targetDistance: int -> bool
    default this.isInSensorRange(layerInterface: CollidableDestroyableDamageableLayer, targetDistance: int) : bool =
        raise ((new JRuntimeException()))
    
    abstract getCurrentTargetLayerInterface : unit -> CollidableDestroyableDamageableLayer
    default this.getCurrentTargetLayerInterface() : CollidableDestroyableDamageableLayer =
        raise ((new JRuntimeException()))
    
    abstract getCurrentTargetingStateString : unit -> string
    default this.getCurrentTargetingStateString() : string =
        raise ((new JRuntimeException()))
    
    abstract isTrackingWaypoint : unit -> bool
    default this.isTrackingWaypoint() : bool =
        raise ((new JRuntimeException()))
    
    abstract getCurrentPathGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getCurrentPathGeographicMapCellPosition() : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getCurrentGeographicMapCellHistory : unit -> GeographicMapCellHistory
    default this.getCurrentGeographicMapCellHistory() : GeographicMapCellHistory =
        raise ((new JRuntimeException()))
    
    abstract isWaypointOverridesAttacking : unit -> bool
    default this.isWaypointOverridesAttacking() : bool =
        this.waypointOverridesAttacking
    
    abstract getNextUnvisitedPathGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getNextUnvisitedPathGeographicMapCellPosition() : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract needToMove : unit -> bool
    default this.needToMove() : bool =
        raise ((new JRuntimeException()))
    
    abstract setWaypointPathsList : waypointPathsList: BasicArrayList -> unit
    default this.setWaypointPathsList(waypointPathsList: BasicArrayList) : unit =
        raise ((new JRuntimeException()))
    
    abstract getWaypointPathsList : unit -> BasicArrayList
    default this.getWaypointPathsList() : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract setTarget : layerInterface: PathFindingLayerInterface -> unit
    default this.setTarget(layerInterface: PathFindingLayerInterface) : unit =
        raise ((new JRuntimeException()))
    
    abstract setTargetWithDistance : layerInterface: PathFindingLayerInterface * anotherTargetDistance: int -> unit
    default this.setTargetWithDistance(layerInterface: PathFindingLayerInterface, anotherTargetDistance: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract clearTarget : unit -> unit
    default this.clearTarget() : unit =
        raise ((new JRuntimeException()))
    
    abstract updatePathOnTargetMove : reason: string -> unit
    default this.updatePathOnTargetMove(reason: string) : unit =
        ()
    interface TickableInterface with
        member this.processTick(jp0: AllBinaryLayerManager) : unit = this.processTick(jp0)
    interface NamedInterface with
        member this.getName() : string = this.getName()


