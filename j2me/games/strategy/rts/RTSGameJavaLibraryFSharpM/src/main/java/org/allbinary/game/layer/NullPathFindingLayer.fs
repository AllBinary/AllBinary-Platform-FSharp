namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type NullPathFindingLayer =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_PATH_FINDING_LAYER : NullPathFindingLayer
    static member NULL_PATH_FINDING_LAYER with get() : NullPathFindingLayer = (NullPathFindingLayer.jclinit(); NullPathFindingLayer.jcell_NULL_PATH_FINDING_LAYER) and set (jvalue: NullPathFindingLayer) = (NullPathFindingLayer.jclinit(); NullPathFindingLayer.jcell_NULL_PATH_FINDING_LAYER <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullPathFindingLayer.jclinitDone then
            NullPathFindingLayer.jclinitDone <- true
            NullPathFindingLayer.jclinitBody()
    static member private jclinitBody() : unit =
        NullPathFindingLayer.jcell_NULL_PATH_FINDING_LAYER <- (new NullPathFindingLayer())
        ()
    new () =
        {  }
    
    abstract getName : unit -> string
    default this.getName() : string =
        raise ((new JRuntimeException()))
    
    abstract getEndGeographicMapCellPositionList : unit -> BasicArrayList
    default this.getEndGeographicMapCellPositionList() : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract shouldHandleStartSameAsEnd : unit -> bool
    default this.shouldHandleStartSameAsEnd() : bool =
        raise ((new JRuntimeException()))
    
    abstract getGeographicMapCellPositionArea : unit -> GeographicMapCellPositionAreaBase
    default this.getGeographicMapCellPositionArea() : GeographicMapCellPositionAreaBase =
        raise ((new JRuntimeException()))
    
    abstract getHudPaintable : unit -> SelectionHudPaintable
    default this.getHudPaintable() : SelectionHudPaintable =
        raise ((new JRuntimeException()))
    
    abstract handleCost : ownerLayer: PathFindingLayerInterface -> unit
    default this.handleCost(ownerLayer: PathFindingLayerInterface) : unit =
        raise ((new JRuntimeException()))
    
    abstract getParentLayer : unit -> PathFindingLayerInterface
    default this.getParentLayer() : PathFindingLayerInterface =
        raise ((new JRuntimeException()))
    
    abstract getRTSLayer2LogHelper : unit -> RTSLayer2LogHelper
    default this.getRTSLayer2LogHelper() : RTSLayer2LogHelper =
        raise ((new JRuntimeException()))
    
    abstract setTarget : targetGameLayer: PathFindingLayerInterface -> unit
    default this.setTarget(targetGameLayer: PathFindingLayerInterface) : unit =
        raise ((new JRuntimeException()))
    
    abstract init : geographicMapCellHistory: GeographicMapCellHistory * geographicMapCellPositionBasicArrayList: BasicArrayList -> unit
    default this.init(geographicMapCellHistory: GeographicMapCellHistory, geographicMapCellPositionBasicArrayList: BasicArrayList) : unit =
        raise ((new JRuntimeException()))
    
    abstract getMoveOutOfBuildAreaPath : geographicMapCellPosition: GeographicMapCellPosition -> BasicArrayList
    default this.getMoveOutOfBuildAreaPath(geographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract setClosestGeographicMapCellHistory : pathsList: BasicArrayList -> unit
    default this.setClosestGeographicMapCellHistory(pathsList: BasicArrayList) : unit =
        raise ((new JRuntimeException()))
    
    abstract teleportTo : geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.teleportTo(geographicMapCellPosition: GeographicMapCellPosition) : unit =
        raise ((new JRuntimeException()))
    
    abstract setLoad : resource: int -> unit
    default this.setLoad(resource: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract getSurroundingGeographicMapCellPositionList : unit -> BasicArrayList
    default this.getSurroundingGeographicMapCellPositionList() : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract isSelected : unit -> bool
    default this.isSelected() : bool =
        raise ((new JRuntimeException()))
    
    abstract shouldAddWaypointFromBuilding : unit -> bool
    default this.shouldAddWaypointFromBuilding() : bool =
        raise ((new JRuntimeException()))
    
    abstract isShowMoreCaptionStates : unit -> bool
    default this.isShowMoreCaptionStates() : bool =
        raise ((new JRuntimeException()))
    
    abstract trackTo : reason: string -> unit
    default this.trackTo(reason: string) : unit =
        raise ((new JRuntimeException()))
    
    abstract trackToDXY : dx: int * dy: int -> unit
    default this.trackToDXY(dx: int, dy: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract buildingChase : allbinaryLayer: AllBinaryLayer * cellPosition: GeographicMapCellPosition -> bool
    default this.buildingChase(allbinaryLayer: AllBinaryLayer, cellPosition: GeographicMapCellPosition) : bool =
        raise ((new JRuntimeException()))
    
    abstract getTrackingEvent : unit -> TrackingEvent
    default this.getTrackingEvent() : TrackingEvent =
        raise ((new JRuntimeException()))
    
    abstract allStop : unit -> unit
    default this.allStop() : unit =
        raise ((new JRuntimeException()))
    
    abstract isWaypointListEmptyOrOnlyTargets : unit -> bool
    default this.isWaypointListEmptyOrOnlyTargets() : bool =
        raise ((new JRuntimeException()))
    
    abstract getCurrentGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getCurrentGeographicMapCellPosition() : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getTopLeftGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getTopLeftGeographicMapCellPosition() : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getCaptionAnimationHelper : unit -> CaptionAnimationHelperBase
    default this.getCaptionAnimationHelper() : CaptionAnimationHelperBase =
        raise ((new JRuntimeException()))
    
    abstract getWaypointBehavior : unit -> WaypointBehaviorBase
    default this.getWaypointBehavior() : WaypointBehaviorBase =
        raise ((new JRuntimeException()))
    
    abstract getWaypointLogHelper : unit -> WaypointLogHelper
    default this.getWaypointLogHelper() : WaypointLogHelper =
        raise ((new JRuntimeException()))
    
    abstract getWaypoint2LogHelper : unit -> Waypoint2LogHelper
    default this.getWaypoint2LogHelper() : Waypoint2LogHelper =
        raise ((new JRuntimeException()))
    
    abstract getWaypointRunnableLogHelper : unit -> WaypointRunnableLogHelper
    default this.getWaypointRunnableLogHelper() : WaypointRunnableLogHelper =
        raise ((new JRuntimeException()))
    
    abstract getGroupInterface : unit -> Group[]
    default this.getGroupInterface() : Group[] =
        raise ((new JRuntimeException()))
    
    abstract isDestroyed : unit -> bool
    default this.isDestroyed() : bool =
        raise ((new JRuntimeException()))
    
    abstract getSourceId : unit -> int
    default this.getSourceId() : int =
        raise ((new JRuntimeException()))
    interface PathFindingLayerInterface with
        member this.getEndGeographicMapCellPositionList() : BasicArrayList = this.getEndGeographicMapCellPositionList()
        member this.shouldHandleStartSameAsEnd() : bool = this.shouldHandleStartSameAsEnd()
        member this.getGeographicMapCellPositionArea() : GeographicMapCellPositionAreaBase = this.getGeographicMapCellPositionArea()
        member this.getHudPaintable() : SelectionHudPaintable = this.getHudPaintable()
        member this.handleCost(jp0: PathFindingLayerInterface) : unit = this.handleCost(jp0)
        member this.getParentLayer() : PathFindingLayerInterface = this.getParentLayer()
        member this.getRTSLayer2LogHelper() : RTSLayer2LogHelper = this.getRTSLayer2LogHelper()
        member this.setTarget(jp0: PathFindingLayerInterface) : unit = this.setTarget(jp0)
    interface WaypointLayerInterface with
        member this.init(jp0: GeographicMapCellHistory, jp1: BasicArrayList) : unit = this.init(jp0, jp1)
        member this.getMoveOutOfBuildAreaPath(jp0: GeographicMapCellPosition) : BasicArrayList = this.getMoveOutOfBuildAreaPath(jp0)
        member this.setClosestGeographicMapCellHistory(jp0: BasicArrayList) : unit = this.setClosestGeographicMapCellHistory(jp0)
        member this.teleportTo(jp0: GeographicMapCellPosition) : unit = this.teleportTo(jp0)
        member this.setLoad(jp0: int) : unit = this.setLoad(jp0)
        member this.getSurroundingGeographicMapCellPositionList() : BasicArrayList = this.getSurroundingGeographicMapCellPositionList()
        member this.isSelected() : bool = this.isSelected()
        member this.shouldAddWaypointFromBuilding() : bool = this.shouldAddWaypointFromBuilding()
        member this.isShowMoreCaptionStates() : bool = this.isShowMoreCaptionStates()
        member this.trackTo(jp0: string) : unit = this.trackTo(jp0)
        member this.trackToDXY(jp0: int, jp1: int) : unit = this.trackToDXY(jp0, jp1)
        member this.buildingChase(jp0: AllBinaryLayer, jp1: GeographicMapCellPosition) : bool = this.buildingChase(jp0, jp1)
        member this.getTrackingEvent() : TrackingEvent = this.getTrackingEvent()
        member this.allStop() : unit = this.allStop()
        member this.isWaypointListEmptyOrOnlyTargets() : bool = this.isWaypointListEmptyOrOnlyTargets()
        member this.getCurrentGeographicMapCellPosition() : GeographicMapCellPosition = this.getCurrentGeographicMapCellPosition()
        member this.getTopLeftGeographicMapCellPosition() : GeographicMapCellPosition = this.getTopLeftGeographicMapCellPosition()
        member this.getCaptionAnimationHelper() : CaptionAnimationHelperBase = this.getCaptionAnimationHelper()
        member this.getWaypointBehavior() : WaypointBehaviorBase = this.getWaypointBehavior()
        member this.getWaypointLogHelper() : WaypointLogHelper = this.getWaypointLogHelper()
        member this.getWaypoint2LogHelper() : Waypoint2LogHelper = this.getWaypoint2LogHelper()
        member this.getWaypointRunnableLogHelper() : WaypointRunnableLogHelper = this.getWaypointRunnableLogHelper()
    interface GameKeyEventSourceInterface with
        member this.getSourceId() : int = this.getSourceId()
    interface GroupInterfaceCompositeInterface with
        member this.getGroupInterface() : Group[] = this.getGroupInterface()
    interface DestroyableInterface with
        member this.isDestroyed() : bool = this.isDestroyed()
    interface NamedInterface with
        member this.getName() : string = this.getName()


