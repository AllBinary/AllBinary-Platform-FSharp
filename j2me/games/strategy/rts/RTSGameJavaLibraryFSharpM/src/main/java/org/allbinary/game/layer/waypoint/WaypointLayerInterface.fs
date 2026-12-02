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
type WaypointLayerInterface =
    abstract init : geographicMapCellHistory: GeographicMapCellHistory * geographicMapCellPositionBasicArrayList: BasicArrayList -> unit
    abstract getMoveOutOfBuildAreaPath : geographicMapCellPosition: GeographicMapCellPosition -> BasicArrayList
    abstract setClosestGeographicMapCellHistory : pathsList: BasicArrayList -> unit
    abstract teleportTo : geographicMapCellPosition: GeographicMapCellPosition -> unit
    abstract setLoad : resource: int -> unit
    abstract getSurroundingGeographicMapCellPositionList : unit -> BasicArrayList
    abstract isSelected : unit -> bool
    abstract shouldAddWaypointFromBuilding : unit -> bool
    abstract isShowMoreCaptionStates : unit -> bool
    abstract trackTo : reason: string -> unit
    abstract trackToDXY : dx: int * dy: int -> unit
    abstract buildingChase : allbinaryLayer: AllBinaryLayer * cellPosition: GeographicMapCellPosition -> bool
    abstract getTrackingEvent : unit -> TrackingEvent
    abstract allStop : unit -> unit
    abstract isWaypointListEmptyOrOnlyTargets : unit -> bool
    abstract getCurrentGeographicMapCellPosition : unit -> GeographicMapCellPosition
    abstract getTopLeftGeographicMapCellPosition : unit -> GeographicMapCellPosition
    abstract getCaptionAnimationHelper : unit -> CaptionAnimationHelperBase
    abstract getWaypointBehavior : unit -> WaypointBehaviorBase
    abstract getWaypointLogHelper : unit -> WaypointLogHelper
    abstract getWaypoint2LogHelper : unit -> Waypoint2LogHelper
    abstract getWaypointRunnableLogHelper : unit -> WaypointRunnableLogHelper


