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
type WaypointLogHelper =
    [<DefaultValue(false)>] static val mutable private jcell_instance : WaypointLogHelper
    static member instance with get() : WaypointLogHelper = (WaypointLogHelper.jclinit(); WaypointLogHelper.jcell_instance) and set (jvalue: WaypointLogHelper) = (WaypointLogHelper.jclinit(); WaypointLogHelper.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointLogHelper.jclinitDone then
            WaypointLogHelper.jclinitDone <- true
            WaypointLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        WaypointLogHelper.jcell_instance <- (new WaypointLogHelper())
        ()
    new () =
        {  }
    
    static member getInstance() : WaypointLogHelper =
        WaypointLogHelper.instance
    
    abstract onWaypointEvent : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * advancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.onWaypointEvent(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract addWaypointFromBuilding : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * advancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.addWaypointFromBuilding(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract addWaypointFromBuildingList : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * advancedRTSGameLayer: PathFindingLayerInterface * list_: BasicArrayList -> unit
    default this.addWaypointFromBuildingList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface, list_: BasicArrayList) : unit =
        ()
    
    abstract insertWaypoint : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * index: int * rtsLayer: CollidableDestroyableDamageableLayer * waypointName: string -> unit
    default this.insertWaypoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, index: int, rtsLayer: CollidableDestroyableDamageableLayer, waypointName: string) : unit =
        ()
    
    abstract insertWaypointList : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * index: int * rtsLayer: CollidableDestroyableDamageableLayer * waypointName: string * list_: BasicArrayList -> unit
    default this.insertWaypointList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, index: int, rtsLayer: CollidableDestroyableDamageableLayer, waypointName: string, list_: BasicArrayList) : unit =
        ()
    
    abstract setRandomGeographicMapCellHistoryList : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * pathsList: BasicArrayList -> unit
    default this.setRandomGeographicMapCellHistoryList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, pathsList: BasicArrayList) : unit =
        ()
    
    abstract moveAwayFromBuilding : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.moveAwayFromBuilding(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract needToMove : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * unitWaypointBehavior: WaypointBehaviorBase -> unit
    default this.needToMove(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior: WaypointBehaviorBase) : unit =
        ()
    
    abstract setRandomGeographicMapCellHistory : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.setRandomGeographicMapCellHistory(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract setCurrentPathGeographicMapCellPosition : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * existingCurrentPathGeographicMapCellPosition: GeographicMapCellPosition * currentPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setCurrentPathGeographicMapCellPosition(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, existingCurrentPathGeographicMapCellPosition: GeographicMapCellPosition, currentPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        ()
    
    abstract setNextUnvisitedPathGeographicMapCellPosition : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * existingNextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition * nextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setNextUnvisitedPathGeographicMapCellPosition(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, existingNextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition, nextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        ()


