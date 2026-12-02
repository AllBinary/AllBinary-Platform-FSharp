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
type WaypointRTSFormInput =
    inherit RTSFormInput
    [<DefaultValue(false)>] val mutable WAYPOINT_EVENT : RTSLayerEvent
    [<DefaultValue(false)>] val mutable dragToSpotGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable spotTakenGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable buildingCollisionGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable roadCollisionGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable newWaypointGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable noMoneyGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable isPrimaryWaypointCreator : bool
    [<DefaultValue(false)>] val mutable stickyAssociatedRtsLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointRTSFormInput.jclinitDone then
            WaypointRTSFormInput.jclinitDone <- true
            WaypointRTSFormInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_WaypointRTSFormInput() : unit =
        this.WAYPOINT_EVENT <- (new RTSLayerEvent(NullRTSLayer.NULL_RTS_LAYER))
        this.stickyAssociatedRtsLayer <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        ()
    
    new (groupInterface: Group[], isPrimaryWaypointCreator: bool) as this =
        { inherit RTSFormInput(groupInterface) }
        then
            this.jfields_WaypointRTSFormInput()
            this.jctor1(groupInterface, isPrimaryWaypointCreator)
    member this.jctor1(groupInterface: Group[], isPrimaryWaypointCreator: bool) : unit =
        ()
        this.isPrimaryWaypointCreator <- isPrimaryWaypointCreator
        let mutable smallIntegerSingletonFactory : SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        let mutable basicColorFactory : BasicColorFactory = BasicColorFactory.getInstance()
        this.dragToSpotGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().DRAG_TO_SPOT, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        this.spotTakenGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().SPOT_TAKEN, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        this.buildingCollisionGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().BUILDING_COLLISION, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        this.roadCollisionGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().ROAD_COLLISION, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        this.newWaypointGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NEW_WAYPOINT, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        this.noMoneyGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NO_MONEY, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.dragToSpotGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.spotTakenGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.buildingCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.roadCollisionGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.newWaypointGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        ()
    
    override this.processAtPoint(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, point: GPoint) : unit =
        base.process_(layerManager)
        if this.isStickyItemSelected() || ((JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance()))) then
            if this.isStickyItemSelected() && ((JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance()))) then
                let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (layerManager) :?> GeographicMapCompositeInterface)
                let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
                let mutable allBinaryTiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
                let mutable x : int = point.getX() + allBinaryTiledLayer.getXP()
                let mutable y : int = point.getY() + allBinaryTiledLayer.getYP()
                let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXY(x, y)
                this.processCellPosition(rtsPlayerLayerInterface, layerManager, geographicMapCellPosition)
            else
                if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                    GameNotificationEventHandler.getInstance().fireEvent(this.dragToSpotGameNotificationEvent)
        else
            if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                GameNotificationEventHandler.getInstance().fireEvent(this.spotTakenGameNotificationEvent)
    
    member this.processCellPosition(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, geographicMapCellPosition: GeographicMapCellPosition) : unit =
        let mutable itemIndex : int = this.getSelectedStickyItemIndex()
        if this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] = CollidableDestroyableDamageableLayer.getNullInstance() then
            this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] <- this.getInstance(layerManager, this.getSelectedStickyItem(), geographicMapCellPosition)
        else
            let mutable cellPoint : GPoint = geographicMapCellPosition.getPoint()
            let mutable rtsLayer : RTSLayer = (box (this.newUnconstructedRTSLayerInterfaceArray.[itemIndex]) :?> RTSLayer)
            rtsLayer.setPosition(cellPoint.getX(), cellPoint.getY(), rtsLayer.getZP())
            let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (rtsLayer.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
            let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
            rtsLayer.geographicMapCellPositionAreaBase.update(geographicMapInterface)
        ignore (this.attemptBuild(rtsPlayerLayerInterface, layerManager, (box (this.newUnconstructedRTSLayerInterfaceArray.[itemIndex]) :?> RTSLayer), itemIndex))
        ()
    
    override this.processStickyGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, index: int) : unit =
        this.logUtil.putF((JR.nn("Set Sticking Item: ") + JR.str(item)), this, "processSticky")
        this.setSelectedStickyItem(item)
        this.setSelectedStickyItemIndex(index)
        this.setStickyItemSelected(true)
        this.stickyAssociatedRtsLayer <- (box (associatedRtsLayer) :?> RTSLayer)
        ignore (this.getHashtable().put(Layer.ID, associatedRtsLayer))
        ()
    
    abstract attemptBuild : rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * layerInterface: RTSLayer * itemIndex: int -> bool
    default this.attemptBuild(rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, layerInterface: RTSLayer, itemIndex: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        this.logUtil.putF((JR.nn("Layer: ") + JR.str(layerInterface)), this, "attemptBuild")
        if (JR.same(layerInterface, null)) then
            this.logUtil.put("Layer was null", this, "attemptBuild", (new JException()))
            jret <- false
            jflow <- 1
        if jflow = 0 then
            let mutable geographicMapCellPositionArea : GeographicMapCellPositionAreaBase = layerInterface.geographicMapCellPositionAreaBase
            let mutable list_ : BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
            if DropCellPositionHistory.getInstance().anyCellPositionWithDrop(list_) || WaypointCellPositionHistory.getInstance().anyCellPositionWithDrop(list_) then
                ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                    GameNotificationEventHandler.getInstance().fireEvent(this.buildingCollisionGameNotificationEvent)
                jret <- false
                jflow <- 1
            if jflow = 0 then
                let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (layerManager) :?> GeographicMapCompositeInterface)
                let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
                let mutable raceTrackGeographicMapCellTypeFactory : RaceTrackGeographicMapCellTypeFactory = (box (geographicMapInterface.getGeographicMapCellTypeFactory()) :?> RaceTrackGeographicMapCellTypeFactory)
                let mutable geographicMapCellType : GeographicMapCellType = null
                let mutable index : int = list_.size()
                while jflow = 0 && (((index <- index - 1; index)) >= 0) do
                    geographicMapCellType <- geographicMapInterface.getCellTypeAt((box (list_.get(index)) :?> GeographicMapCellPosition))
                    if raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellType) then
                        ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                        if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                            GameNotificationEventHandler.getInstance().fireEvent(this.roadCollisionGameNotificationEvent)
                        jret <- false
                        jflow <- 1
                    if jflow = 200001 then jflow <- 0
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
                        WaypointCellPositionHistory.getInstance().addList(list_, layerInterface)
                        let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXY(layerInterface.getXP(), layerInterface.getYP())
                        let mutable waypointLayer : WaypointLayer = (box (layerInterface) :?> WaypointLayer)
                        this.addWayPoint(waypointLayer)
                        let mutable rtsPlayerGameInput : RTSPlayerGameInput = (box (rtsPlayerLayerInterface.getPlayerGameInput()) :?> RTSPlayerGameInput)
                        rtsPlayerGameInput.setSelectedRTSLayer(layerInterface, geographicMapCellPosition)
                        let mutable advancedRTSPlayerLayerInterface : AdvancedRTSPlayerLayerInterface = (box (rtsPlayerLayerInterface) :?> AdvancedRTSPlayerLayerInterface)
                        advancedRTSPlayerLayerInterface.getAdvancedPlayerOwnedRTSLayers().addWaypoint(layerInterface)
                        ignore (layerManager.append(layerInterface))
                        let mutable waypointAvancedRTSGameLayer : AdvancedRTSGameLayer = (box (waypointLayer) :?> AdvancedRTSGameLayer)
                        ignore (rtsPlayerLayerInterface.add(waypointAvancedRTSGameLayer.getWaypointBehavior().getWaypoint().getSound()))
                        if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                            GameNotificationEventHandler.getInstance().fireEvent(this.newWaypointGameNotificationEvent)
                        jret <- true
                        jflow <- 1
                    else
                        ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                        if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                            GameNotificationEventHandler.getInstance().fireEvent(this.noMoneyGameNotificationEvent)
                        jret <- false
                        jflow <- 1
        jret
    
    member this.addWayPoint(layerInterface: WaypointLayer) : unit =
        let mutable stickyAssociatedAdvandedRtsLayer : AdvancedRTSGameLayer = (box (this.stickyAssociatedRtsLayer) :?> AdvancedRTSGameLayer)
        let mutable list_ : BasicArrayList = stickyAssociatedAdvandedRtsLayer.getWaypointBehavior().getOwnedWaypointList()
        RTSLayerUtil.getInstance().destroyAndClear(list_)
        ignore (list_.add(layerInterface))
        if this.isPrimaryWaypointCreator then
            PrimaryWaypointHelper.getInstance().setWaypointLayer(layerInterface)
        this.WAYPOINT_EVENT.setRtsLayer(layerInterface)
        WaypointEventHandlerFactory.getInstance(layerInterface.getGroupInterface().[0]).fireEvent(this.WAYPOINT_EVENT)
        ()


