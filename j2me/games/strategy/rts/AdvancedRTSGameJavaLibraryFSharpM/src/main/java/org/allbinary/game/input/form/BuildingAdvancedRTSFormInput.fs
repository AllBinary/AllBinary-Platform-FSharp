namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
 *  
 * By agreeing to this license you and any business entity you represent are 
 * legally bound to the AllBinary Open License Version 1 legal agreement. 
 *  
 * You may obtain the AllBinary Open License Version 1 legal agreement from 
 * AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
 *  
 * Created By: Travis Berthelot  
 *)

[<AllowNullLiteral>]
type BuildingAdvancedRTSFormInput =
    inherit BuildingRTSFormInput
    [<DefaultValue(false)>] val mutable atLeastOneHouseGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable BUILD_BUILDING_RTS_LAYER_EVENT : RTSLayerEvent
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BuildingAdvancedRTSFormInput.jclinitDone then
            BuildingAdvancedRTSFormInput.jclinitDone <- true
            BuildingAdvancedRTSFormInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BuildingAdvancedRTSFormInput() : unit =
        this.BUILD_BUILDING_RTS_LAYER_EVENT <- (new RTSLayerEvent(NullPathFindingLayer.NULL_PATH_FINDING_LAYER))
        ()
    
    new (groupInterface: Group[], isUnitProducer: bool) as this =
        { inherit BuildingRTSFormInput(groupInterface, isUnitProducer) }
        then
            this.jfields_BuildingAdvancedRTSFormInput()
            this.jctor1(groupInterface, isUnitProducer)
    member this.jctor1(groupInterface: Group[], isUnitProducer: bool) : unit =
        ()
        let mutable basicColorFactory : BasicColorFactory = BasicColorFactory.getInstance()
        this.atLeastOneHouseGameNotificationEvent <- (new GameNotificationEvent(this, "Build At Least One House First", SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.atLeastOneHouseGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        ()
    
    override this.isPositionBlocked() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if DropCellPositionHistory.getInstance().isCellPositionWithDrop(this.getSelectedGeographicCellPosition()) || WaypointCellPositionHistory.getInstance().isCellPositionWithDrop(this.getSelectedGeographicCellPosition()) then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    override this.isBuildAttemptValid(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerInterface: RTSLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable advancedRTSPlayerLayerInterface : AdvancedRTSPlayerLayerInterface = (box (rtsPlayerLayerInterface) :?> AdvancedRTSPlayerLayerInterface)
        let mutable advancedPlayerOwnedRTSLayers : AdvancedPlayerOwnedRTSLayers = advancedRTSPlayerLayerInterface.getAdvancedPlayerOwnedRTSLayers()
        let mutable totalHouses : int = advancedPlayerOwnedRTSLayers.getHouseList().size()
        if (totalHouses < 1) && (JString.indexOf(layerInterface.getName(), " House") < 0) then
            ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
            if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                GameNotificationEventHandler.getInstance().fireEvent(this.atLeastOneHouseGameNotificationEvent)
            jret <- false
            jflow <- 1
        if jflow = 0 then
            jret <- base.isBuildAttemptValid(rtsPlayerLayerInterface, layerInterface)
            jflow <- 1
        jret
    
    override this.add(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, layerInterface: RTSLayer) : unit =
        this.BUILD_BUILDING_RTS_LAYER_EVENT.setRtsLayer(layerInterface)
        BuildingEventHandler.getInstance().fireEvent(this.BUILD_BUILDING_RTS_LAYER_EVENT)
        if ((box (rtsPlayerLayerInterface) :?> AdvancedRTSPlayerLayerInterface)).isLocalPlayer() then
            LocalPlayerBuildingEventHandler.getInstance().fireEvent(this.BUILD_BUILDING_RTS_LAYER_EVENT)
        base.add(rtsPlayerLayerInterface, layerManager, layerInterface)
        ()


