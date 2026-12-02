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
type BuildingRTSFormInput =
    inherit RTSFormInput
    [<DefaultValue(false)>] val mutable isUnitProducer : bool
    [<DefaultValue(false)>] val mutable buildOnPathGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable spotTakenGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable selectBuildSpotGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable roadCollisionGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable noMoneyGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable buildingCollisionGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable structureToCloseCollisionGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable buildingGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable mapEdgeGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable dropCellPositionHistory : DropCellPositionHistory
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BuildingRTSFormInput.jclinitDone then
            BuildingRTSFormInput.jclinitDone <- true
            BuildingRTSFormInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BuildingRTSFormInput() : unit =
        this.dropCellPositionHistory <- DropCellPositionHistory.getInstance()
        ()
    
    new (groupInterface: Group[], isUnitProducer: bool) as this =
        { inherit RTSFormInput(groupInterface) }
        then
            this.jfields_BuildingRTSFormInput()
            this.jctor1(groupInterface, isUnitProducer)
    member this.jctor1(groupInterface: Group[], isUnitProducer: bool) : unit =
        ()
        this.isUnitProducer <- isUnitProducer
        let mutable smallIntegerSingletonFactory : SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        let mutable basicColorFactory : BasicColorFactory = BasicColorFactory.getInstance()
        this.buildOnPathGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().BUILD_ON_PATH, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.spotTakenGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().SPOT_TAKEN, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.selectBuildSpotGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().SELECT_BUILD_SPOT, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.roadCollisionGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().ROAD_COLLISION, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.noMoneyGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NO_MONEY, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.buildingCollisionGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().BUILDING_COLLISION, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.structureToCloseCollisionGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().STRUCTURE_TO_CLOSE, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.buildingGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().BUILDING, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.mapEdgeGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().MAP_EDGE, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.buildOnPathGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.spotTakenGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.selectBuildSpotGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.roadCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.buildingCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.structureToCloseCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.buildingGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.mapEdgeGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        ()
    
    override this.processGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, itemIndex: int) : unit =
        base.process_(layerManager)
        this.buildFromMotionInput(rtsPlayerLayerInterface, layerManager, item, itemIndex)
        ()
    
    abstract isPositionBlocked : unit -> bool
    default this.isPositionBlocked() : bool =
        this.dropCellPositionHistory.isCellPositionWithDrop(this.getSelectedGeographicCellPosition())
    
    member this.isDemoLocked(item: ABCustomItem) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable factoryItem : LayerInterfaceFactoryImageItem = (box (item) :?> LayerInterfaceFactoryImageItem)
        let mutable layerInterfaceFactoryInterface : DemoLockedWithCostLayerInterfaceFactoryInterface = (box (factoryItem.getLayerInterfaceFactoryInterface()) :?> DemoLockedWithCostLayerInterfaceFactoryInterface)
        if LockedUtil.getInstance().isLocked() && layerInterfaceFactoryInterface.isDemoLocked() then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract buildFromMotionInput : rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * item: ABCustomItem * itemIndex: int -> unit
    default this.buildFromMotionInput(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, itemIndex: int) : unit =
        let mutable jflow = 0
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        this.logUtil.putF(commonStrings.START, this, "buildFromMotionInput")
        if (JR.same(layerManager, null)) then
            raise ((new JRuntimeException()))
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (layerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        if this.isDemoLocked(item) then
            ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
            LockedFeatureNotificationUtil.getInstance().fireWithColor(geographicMapInterface.getForegroundBasicColor())
            jflow <- 1
        if jflow = 0 then
            let mutable geographicMapCellPosition : GeographicMapCellPosition = this.getSelectedGeographicCellPosition()
            if not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
                if not (this.isPositionBlocked()) then
                    let mutable geographicMapCellType : GeographicMapCellType = geographicMapInterface.getCellTypeAt(geographicMapCellPosition)
                    let mutable raceTrackGeographicMapCellTypeFactory : RaceTrackGeographicMapCellTypeFactory = (box (geographicMapInterface.getGeographicMapCellTypeFactory()) :?> RaceTrackGeographicMapCellTypeFactory)
                    if not (raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellType)) then
                        if this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] = CollidableDestroyableDamageableLayer.getNullInstance() then
                            this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] <- this.getInstance(layerManager, item, geographicMapCellPosition)
                        else
                            let mutable positionedLayer : RTSLayer = (box (this.newUnconstructedRTSLayerInterfaceArray.[itemIndex]) :?> RTSLayer)
                            let mutable cellPoint : GPoint = geographicMapCellPosition.getPoint()
                            positionedLayer.setPosition(cellPoint.getX(), cellPoint.getY(), cellPoint.getZ())
                            positionedLayer.geographicMapCellPositionAreaBase.update(geographicMapInterface)
                        let mutable rtsLayer : RTSLayer = (box (this.newUnconstructedRTSLayerInterfaceArray.[itemIndex]) :?> RTSLayer)
                        ignore (this.attemptBuild(rtsPlayerLayerInterface, layerManager, rtsLayer, itemIndex))
                    else
                        ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                        if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                            GameNotificationEventHandler.getInstance().fireEvent(this.buildOnPathGameNotificationEvent)
                else
                    ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                    if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                        GameNotificationEventHandler.getInstance().fireEvent(this.spotTakenGameNotificationEvent)
            else
                ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                    GameNotificationEventHandler.getInstance().fireEvent(this.selectBuildSpotGameNotificationEvent)
    
    abstract attemptBuild : rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * layerInterface: RTSLayer * itemIndex: int -> bool
    default this.attemptBuild(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, layerInterface: RTSLayer, itemIndex: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        this.logUtil.putF((new StringMaker()).append("Layer: ").append(StringUtil.getInstance().toString(layerInterface)).ToString(), this, "attemptBuild")
        let mutable geographicMapCellPositionArea : GeographicMapCellPositionAreaBase = layerInterface.geographicMapCellPositionAreaBase
        let mutable occupyList : BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        if not (this.isBuildAttemptValid(rtsPlayerLayerInterface, layerInterface)) then
            jret <- false
            jflow <- 1
        if jflow = 0 then
            let mutable geographicMapCellType : GeographicMapCellType = null
            let mutable index : int = occupyList.size() - 1
            while jflow = 0 && (index >= 0) do
                let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (layerManager) :?> GeographicMapCompositeInterface)
                let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
                geographicMapCellType <- geographicMapInterface.getCellTypeAt((box (occupyList.get(index)) :?> GeographicMapCellPosition))
                let mutable raceTrackGeographicMapCellTypeFactory : RaceTrackGeographicMapCellTypeFactory = (box (geographicMapInterface.getGeographicMapCellTypeFactory()) :?> RaceTrackGeographicMapCellTypeFactory)
                if raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellType) then
                    ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                    if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                        GameNotificationEventHandler.getInstance().fireEvent(this.roadCollisionGameNotificationEvent)
                    jret <- false
                    jflow <- 1
                if jflow = 200001 then jflow <- 0
                if jflow = 0 then index <- index - 1
            if jflow = 100001 then jflow <- 0
            if jflow = 0 then
                let mutable cost : int = layerInterface.getCost()
                let mutable capital : Capital = rtsPlayerLayerInterface.getCapital()
                let mutable stringBuffer : StringMaker = (new StringMaker())
                ignore (stringBuffer.append("Trying to Build: "))
                ignore (stringBuffer.append(layerInterface.getName()))
                ignore (stringBuffer.append(" for: $"))
                ignore (stringBuffer.appendint(cost))
                ignore (stringBuffer.append(" with "))
                ignore (stringBuffer.appendint(capital.getTotalMoney()))
                this.logUtil.putF(stringBuffer.ToString(), this, "attemptBuild")
                if cost <= capital.getTotalMoney() then
                    layerInterface.construct(rtsPlayerLayerInterface)
                    this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] <- CollidableDestroyableDamageableLayer.getNullInstance()
                    capital.removeMoney(cost)
                    this.add(rtsPlayerLayerInterface, layerManager, layerInterface)
                    jret <- true
                    jflow <- 1
                else
                    ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                    if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                        GameNotificationEventHandler.getInstance().fireEvent(this.noMoneyGameNotificationEvent)
                    jret <- false
                    jflow <- 1
        jret
    
    abstract isBuildAttemptValid : rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerInterface: RTSLayer -> bool
    default this.isBuildAttemptValid(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerInterface: RTSLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable geographicMapCellPositionArea : GeographicMapCellPositionAreaBase = layerInterface.geographicMapCellPositionAreaBase
        let mutable occupyList : BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        if this.dropCellPositionHistory.anyCellPositionWithDrop(occupyList) then
            ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
            if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                GameNotificationEventHandler.getInstance().fireEvent(this.buildingCollisionGameNotificationEvent)
            jret <- false
            jflow <- 1
        if jflow = 0 then
            if this.isUnitProducer && this.dropCellPositionHistory.anyCellPositionWithDrop(geographicMapCellPositionArea.getSurroundingGeographicMapCellPositionList()) then
                ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                    GameNotificationEventHandler.getInstance().fireEvent(this.structureToCloseCollisionGameNotificationEvent)
                jret <- false
                jflow <- 1
            else
                if this.isSurroundingCellsOffMap(layerInterface) then
                    ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                    if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                        GameNotificationEventHandler.getInstance().fireEvent(this.mapEdgeGameNotificationEvent)
                    jret <- false
                    jflow <- 1
            if jflow = 0 then
                jret <- true
                jflow <- 1
        jret
    
    abstract add : rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * layerInterface: RTSLayer -> unit
    default this.add(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, layerInterface: RTSLayer) : unit =
        let mutable geographicMapCellPositionArea : GeographicMapCellPositionAreaBase = layerInterface.geographicMapCellPositionAreaBase
        let mutable occupyList : BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        this.dropCellPositionHistory.addAll(occupyList, layerInterface)
        let mutable rtsPlayerGameInput : RTSPlayerGameInput = (box (rtsPlayerLayerInterface.getPlayerGameInput()) :?> RTSPlayerGameInput)
        rtsPlayerGameInput.setSelectedRTSLayer(layerInterface, this.getSelectedGeographicCellPosition())
        ignore (layerManager.append(layerInterface))
        ignore (rtsPlayerLayerInterface.add(BuildingSound.getInstance()))
        if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
            GameNotificationEventHandler.getInstance().fireEvent(this.buildingGameNotificationEvent)
    
    member this.isSurroundingCellsOffMap(layerInterface: RTSLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable geographicMapCellPositionArea : GeographicMapCellPositionAreaBase = layerInterface.geographicMapCellPositionAreaBase
        let mutable occupyList : BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        let mutable surroundList : BasicArrayList = geographicMapCellPositionArea.getSurroundingGeographicMapCellPositionList()
        let mutable occupySize : int = occupyList.size()
        let mutable surroundSize : int = surroundList.size()
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("occupySize: "))
        ignore (stringBuffer.appendint(occupySize))
        ignore (stringBuffer.append(" surroundSize: "))
        ignore (stringBuffer.appendint(surroundSize))
        ignore (stringBuffer.append(" surroundList: "))
        ignore (stringBuffer.append(StringUtil.getInstance().toString(surroundList)))
        this.logUtil.putF(stringBuffer.ToString(), this, "isSurroundingCellsOffMap")
        let mutable isSurroundOffMap : bool = false
        if (occupySize = 1) && (surroundSize <> 8) then
            isSurroundOffMap <- true
        elif (occupySize = 4) && (surroundSize <> 12) then
            isSurroundOffMap <- true
        if (occupySize = 0) || isSurroundOffMap then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret


