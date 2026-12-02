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
type NullRTSLayer =
    inherit NullPathFindingLayer
    [<DefaultValue(false)>] static val mutable private jcell_NULL_RTS_LAYER : NullRTSLayer
    static member NULL_RTS_LAYER with get() : NullRTSLayer = (NullRTSLayer.jclinit(); NullRTSLayer.jcell_NULL_RTS_LAYER) and set (jvalue: NullRTSLayer) = (NullRTSLayer.jclinit(); NullRTSLayer.jcell_NULL_RTS_LAYER <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullRTSLayer.jclinitDone then
            NullRTSLayer.jclinitDone <- true
            NullRTSLayer.jclinitBody()
    static member private jclinitBody() : unit =
        NullRTSLayer.jcell_NULL_RTS_LAYER <- (new NullRTSLayer())
        ()
    new () =
        { inherit NullPathFindingLayer() }
    
    override this.getName() : string =
        raise ((new JRuntimeException()))
    
    abstract processInput : layerManager: AllBinaryLayerManager -> unit
    default this.processInput(layerManager: AllBinaryLayerManager) : unit =
        raise ((new JRuntimeException()))
    
    abstract initInputProcessors : unit -> unit
    default this.initInputProcessors() : unit =
        raise ((new JRuntimeException()))
    
    abstract getGameNotificationHud : unit -> GameNotificationHud
    default this.getGameNotificationHud() : GameNotificationHud =
        raise ((new JRuntimeException()))
    
    abstract getCurrentScrollSelectionForm : unit -> ScrollSelectionForm
    default this.getCurrentScrollSelectionForm() : ScrollSelectionForm =
        raise ((new JRuntimeException()))
    
    abstract setCurrentScrollSelectionForm : currentScrollSelectionForm: ScrollSelectionForm -> unit
    default this.setCurrentScrollSelectionForm(currentScrollSelectionForm: ScrollSelectionForm) : unit =
        raise ((new JRuntimeException()))
    
    abstract getBuildingScrollSelectionForm : unit -> ScrollSelectionForm
    default this.getBuildingScrollSelectionForm() : ScrollSelectionForm =
        raise ((new JRuntimeException()))
    
    abstract getPlayerGameInput : unit -> PlayerGameInput
    default this.getPlayerGameInput() : PlayerGameInput =
        raise ((new JRuntimeException()))
    
    abstract onEvent : eventObject: AllBinaryEventObject -> unit
    default this.onEvent(eventObject: AllBinaryEventObject) : unit =
        raise ((new JRuntimeException()))
    
    abstract onDestroyed : destroyedEvent: DestroyedEvent -> unit
    default this.onDestroyed(destroyedEvent: DestroyedEvent) : unit =
        raise ((new JRuntimeException()))
    
    abstract processTick : allBinaryLayerManager: AllBinaryLayerManager -> unit
    default this.processTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        raise ((new JRuntimeException()))
    
    abstract getCapital : unit -> Capital
    default this.getCapital() : Capital =
        raise ((new JRuntimeException()))
    
    abstract getRTSFormInput : unit -> RTSFormInput
    default this.getRTSFormInput() : RTSFormInput =
        NullRTSFormInputFactory.getInstance()
    
    abstract add : sound: Sound -> unit
    default this.add(sound: Sound) : unit =
        raise ((new JRuntimeException()))
    
    abstract getPlayerOwnedRTSLayers : unit -> PlayerOwnedRTSLayers
    default this.getPlayerOwnedRTSLayers() : PlayerOwnedRTSLayers =
        raise ((new JRuntimeException()))
    
    abstract implmentsArtificialIntelligenceCompositeInterface : unit -> bool
    default this.implmentsArtificialIntelligenceCompositeInterface() : bool =
        raise ((new JRuntimeException()))
    interface RTSPlayerLayerInterface with
        member this.getCapital() : Capital = this.getCapital()
        member this.getRTSFormInput() : RTSFormInput = this.getRTSFormInput()
        member this.add(jp0: Sound) : unit = this.add(jp0)
        member this.getPlayerOwnedRTSLayers() : PlayerOwnedRTSLayers = this.getPlayerOwnedRTSLayers()
        member this.implmentsArtificialIntelligenceCompositeInterface() : bool = this.implmentsArtificialIntelligenceCompositeInterface()
    interface GameNotificationHudCompositeInterface with
        member this.getGameNotificationHud() : GameNotificationHud = this.getGameNotificationHud()
    interface BuildMenuCompositeInterface with
        member this.getCurrentScrollSelectionForm() : ScrollSelectionForm = this.getCurrentScrollSelectionForm()
        member this.setCurrentScrollSelectionForm(jp0: ScrollSelectionForm) : unit = this.setCurrentScrollSelectionForm(jp0)
        member this.getBuildingScrollSelectionForm() : ScrollSelectionForm = this.getBuildingScrollSelectionForm()
    interface PlayerGameInputCompositeInterface with
        member this.getPlayerGameInput() : PlayerGameInput = this.getPlayerGameInput()
    interface DestroyedEventListenerInterface with
        member this.onDestroyed(jp0: DestroyedEvent) : unit = this.onDestroyed(jp0)
    interface TickableInterface with
        member this.processTick(jp0: AllBinaryLayerManager) : unit = this.processTick(jp0)
    interface PathFindingLayerInterface with
        member this.getEndGeographicMapCellPositionList() : BasicArrayList = this.getEndGeographicMapCellPositionList()
        member this.shouldHandleStartSameAsEnd() : bool = this.shouldHandleStartSameAsEnd()
        member this.getGeographicMapCellPositionArea() : GeographicMapCellPositionAreaBase = this.getGeographicMapCellPositionArea()
        member this.getHudPaintable() : SelectionHudPaintable = this.getHudPaintable()
        member this.handleCost(jp0: PathFindingLayerInterface) : unit = this.handleCost(jp0)
        member this.getParentLayer() : PathFindingLayerInterface = this.getParentLayer()
        member this.getRTSLayer2LogHelper() : RTSLayer2LogHelper = this.getRTSLayer2LogHelper()
        member this.setTarget(jp0: PathFindingLayerInterface) : unit = this.setTarget(jp0)
    interface GameInputInterface with
        member this.processInput(jp0: AllBinaryLayerManager) : unit = this.processInput(jp0)
        member this.initInputProcessors() : unit = this.initInputProcessors()
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)
    interface NamedInterface with
        member this.getName() : string = this.getName()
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


