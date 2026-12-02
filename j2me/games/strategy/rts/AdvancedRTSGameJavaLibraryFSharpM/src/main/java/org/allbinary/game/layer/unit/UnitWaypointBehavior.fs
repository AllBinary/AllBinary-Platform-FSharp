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
type UnitWaypointBehavior =
    inherit WaypointBehaviorBase
    [<DefaultValue(false)>] val mutable commonSeps : CommonSeps
    [<DefaultValue(false)>] val mutable unitWaypointStrings : UnitWaypointStrings
    [<DefaultValue(false)>] val mutable longWeaponRange : int
    [<DefaultValue(false)>] val mutable sensorAction : SensorAction
    [<DefaultValue(false)>] val mutable completeTimeDelayHelper : TimeDelayHelper
    [<DefaultValue(false)>] val mutable currentGeographicMapCellHistoryP : GeographicMapCellHistory
    [<DefaultValue(false)>] val mutable lastPathGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable currentPathGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable FAKE_WAYPOINT_LAYER : CollidableDestroyableDamageableLayer
    [<DefaultValue(false)>] val mutable targetList : BasicArrayList
    [<DefaultValue(false)>] val mutable possibleTargetList : BasicArrayList
    [<DefaultValue(false)>] val mutable associatedAdvancedRTSGameLayer : UnitLayer
    [<DefaultValue(false)>] val mutable moving : bool
    [<DefaultValue(false)>] val mutable movingFromStopped : bool
    [<DefaultValue(false)>] val mutable waypointPathsListP : BasicArrayList
    [<DefaultValue(false)>] val mutable currentTargetDistance : int
    [<DefaultValue(false)>] val mutable currentTargetLayerInterfaceP : CollidableDestroyableDamageableLayer
    [<DefaultValue(false)>] val mutable trackingWaypoint : bool
    [<DefaultValue(false)>] val mutable repeatedToLong : TimeDelayHelper
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitWaypointBehavior.jclinitDone then
            UnitWaypointBehavior.jclinitDone <- true
            UnitWaypointBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_UnitWaypointBehavior() : unit =
        this.commonSeps <- CommonSeps.getInstance()
        this.unitWaypointStrings <- UnitWaypointStrings.getInstance()
        this.longWeaponRange <- 0
        this.sensorAction <- SensorActionFactory.getInstance().ATTACK
        this.lastPathGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.currentPathGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.moving <- false
        this.movingFromStopped <- false
        this.waypointPathsListP <- BasicArrayListUtil.getInstance().getImmutableInstance()
        this.currentTargetDistance <- Integer.MAX_VALUE
        this.currentTargetLayerInterfaceP <- CollidableDestroyableDamageableLayer.getNullInstance()
        this.repeatedToLong <- (new TimeDelayHelper(22000))
        ()
    
    new (associatedAdvancedRTSGameLayer: UnitLayer, fakeWaypoint: CollidableDestroyableDamageableLayer) as this =
        { inherit WaypointBehaviorBase() }
        then
            this.jfields_UnitWaypointBehavior()
            this.jctor1(associatedAdvancedRTSGameLayer, fakeWaypoint)
    member this.jctor1(associatedAdvancedRTSGameLayer: UnitLayer, fakeWaypoint: CollidableDestroyableDamageableLayer) : unit =
        this.associatedAdvancedRTSGameLayer <- associatedAdvancedRTSGameLayer
        this.completeTimeDelayHelper <- (new TimeDelayHelper(30000))
        this.targetList <- (new BasicArrayListD())
        this.possibleTargetList <- (new BasicArrayListD())
        this.setWaypointPathsList(BasicArrayListUtil.getInstance().getImmutableInstance())
        this.currentGeographicMapCellHistoryP <- (new GeographicMapCellHistory())
        this.FAKE_WAYPOINT_LAYER <- fakeWaypoint
        ()
    
    abstract initRange : weaponRange: int -> unit
    default this.initRange(weaponRange: int) : unit =
        this.longWeaponRange <- weaponRange / 2
    
    abstract onEvent : eventObject: AllBinaryEventObject -> unit
    default this.onEvent(eventObject: AllBinaryEventObject) : unit =
        ForcedLogUtil.log(EventStrings.getInstance().PERFORMANCE_MESSAGE, this)
        ()
    
    abstract onWaypointEvent : event_: RTSLayerEvent -> unit
    default this.onWaypointEvent(event_: RTSLayerEvent) : unit =
        let mutable advancedRTSGameLayer : AdvancedRTSGameLayer = (box (event_.getRtsLayer()) :?> AdvancedRTSGameLayer)
        this.associatedAdvancedRTSGameLayer.waypointLogHelperP.onWaypointEvent(this.associatedAdvancedRTSGameLayer, advancedRTSGameLayer)
        if this.associatedAdvancedRTSGameLayer.isSelected() then
            this.addWaypointFromUser(advancedRTSGameLayer)
        elif advancedRTSGameLayer.shouldAddWaypointFromBuilding() then
            this.addWaypointFromBuilding(advancedRTSGameLayer)
    
    abstract addWaypointFromUser : advancedRTSGameLayer: AdvancedRTSGameLayer -> unit
    default this.addWaypointFromUser(advancedRTSGameLayer: AdvancedRTSGameLayer) : unit =
        ()
    
    member this.addWaypointFromBuilding(advancedRTSGameLayer: AdvancedRTSGameLayer) : unit =
        if ((JR.same(advancedRTSGameLayer, PrimaryWaypointHelper.getInstance().getWaypointLayer()))) || ((JR.same(advancedRTSGameLayer.getParentLayer(), this.associatedAdvancedRTSGameLayer.getParentLayer()))) then
            if not (this.targetList.contains(advancedRTSGameLayer)) then
                this.associatedAdvancedRTSGameLayer.waypointLogHelperP.addWaypointFromBuilding(this.associatedAdvancedRTSGameLayer, advancedRTSGameLayer)
                if advancedRTSGameLayer.isDestroyed() then
                    raise ((new JException((JR.nn("Trying to add a dead: ") + JR.str(advancedRTSGameLayer)))))
                ignore (this.targetList.add(advancedRTSGameLayer))
                this.associatedAdvancedRTSGameLayer.waypointLogHelperP.addWaypointFromBuildingList(this.associatedAdvancedRTSGameLayer, advancedRTSGameLayer, this.targetList)
    
    override this.isWaypointListEmptyOrOnlyTargets() : bool =
        false
    
    abstract insertWaypoint : index: int * rtsLayer: CollidableDestroyableDamageableLayer -> bool
    default this.insertWaypoint(index: int, rtsLayer: CollidableDestroyableDamageableLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.canInsertWaypoint(index, rtsLayer) then
            this.associatedAdvancedRTSGameLayer.waypointLogHelperP.insertWaypoint(this.associatedAdvancedRTSGameLayer, index, rtsLayer, this.getName())
            if rtsLayer.isDestroyed() then
                raise ((new JException((JR.nn("Trying to add a dead: ") + JR.str(rtsLayer)))))
            this.targetList.addAt(index, rtsLayer)
            this.associatedAdvancedRTSGameLayer.waypointLogHelperP.insertWaypointList(this.associatedAdvancedRTSGameLayer, index, rtsLayer, this.getName(), this.targetList)
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract move : unit -> unit
    default this.move() : unit =
        if this.isMoving() then
            this.setMovingFromStopped(false)
        else
            this.setMovingFromStopped(true)
        this.setMoving(false)
        ()
    
    abstract setRandomGeographicMapCellHistory : pathsList: BasicArrayList -> unit
    default this.setRandomGeographicMapCellHistory(pathsList: BasicArrayList) : unit =
        let mutable size : int = pathsList.size()
        this.associatedAdvancedRTSGameLayer.waypointLogHelperP.setRandomGeographicMapCellHistoryList(this.associatedAdvancedRTSGameLayer, pathsList)
        if size > 0 then
            let mutable geographicMapCellPositionBasicArrayList : BasicArrayList = (box (BasicArrayListUtil.getInstance().getRandom(pathsList)) :?> BasicArrayList)
            this.setGeographicMapCellHistoryPath(geographicMapCellPositionBasicArrayList)
    
    abstract setGeographicMapCellHistoryPath : geographicMapCellPositionBasicArrayList: BasicArrayList -> unit
    default this.setGeographicMapCellHistoryPath(geographicMapCellPositionBasicArrayList: BasicArrayList) : unit =
        this.lastPathGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        if this.associatedAdvancedRTSGameLayer.showMoreCaptionStates then
            this.associatedAdvancedRTSGameLayer.getCaptionAnimationHelper().update(this.unitWaypointStrings.PATHING, BasicColorFactory.getInstance().GREEN)
        this.currentGeographicMapCellHistoryP.init()
        this.associatedAdvancedRTSGameLayer.init(this.currentGeographicMapCellHistoryP, geographicMapCellPositionBasicArrayList)
        this.setTrackingWaypoint(true)
        this.getCompleteTimeDelayHelper().setStartTimeTNT()
        ()
    
    abstract canInsertWaypoint : index: int * rtsLayer: CollidableDestroyableDamageableLayer -> bool
    default this.canInsertWaypoint(index: int, rtsLayer: CollidableDestroyableDamageableLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.targetList.size() > 4 then
            ()
        elif this.targetList.contains(rtsLayer) then
            ()
        else
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract addBuildingChase : allbinaryLayer: AllBinaryLayer * cellPosition: GeographicMapCellPosition -> unit
    default this.addBuildingChase(allbinaryLayer: AllBinaryLayer, cellPosition: GeographicMapCellPosition) : unit =
        ()
    
    abstract moveAwayFromBuilding : buildingLayer: BuildingLayer -> unit
    default this.moveAwayFromBuilding(buildingLayer: BuildingLayer) : unit =
        let mutable geographicMapCellPosition : GeographicMapCellPosition = this.associatedAdvancedRTSGameLayer.getCurrentGeographicMapCellPosition()
        let mutable list_ : BasicArrayList = buildingLayer.geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        if list_.contains(geographicMapCellPosition) then
            if this.insertWaypoint(0, this.FAKE_WAYPOINT_LAYER) then
                this.associatedAdvancedRTSGameLayer.waypointLogHelperP.moveAwayFromBuilding(this.associatedAdvancedRTSGameLayer)
                this.setCurrentTargetLayerInterface((box (this.FAKE_WAYPOINT_LAYER) :?> CollidableDestroyableDamageableLayer))
                let mutable pathsList : BasicArrayList = buildingLayer.getMoveOutOfBuildAreaPath(geographicMapCellPosition)
                this.associatedAdvancedRTSGameLayer.setClosestGeographicMapCellHistory(pathsList)
    
    override this.needToMove() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        this.associatedAdvancedRTSGameLayer.waypointLogHelperP.needToMove(this.associatedAdvancedRTSGameLayer, this)
        if (this.isTrackingWaypoint() || ((JR.same(this.sensorAction, SensorActionFactory.getInstance().EVADE)))) || ((not (JR.same(this.currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance()))) && (this.getCurrentTargetDistance() >= (this.longWeaponRange + this.currentTargetLayerInterfaceP.getHalfHeight()))) then
            this.repeatedToLong.setStartTimeTNT()
            jret <- true
            jflow <- 1
        if jflow = 0 then
            if this.repeatedToLong.isTimeTNT() then
                let mutable message : string = JR.nn("Repeating too long: ") + JR.nn(this.getMovementLogicAsString())
                ForcedLogUtil.log(message, this.associatedAdvancedRTSGameLayer)
            jret <- false
            jflow <- 1
        jret
    
    override this.getMovementLogicAsString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("isTrackingWaypoint: "))
        ignore (stringBuffer.appendboolean(this.isTrackingWaypoint()))
        ignore (stringBuffer.append(" sensorAction: "))
        ignore (stringBuffer.append(this.sensorAction.name))
        ignore (stringBuffer.append(" getCurrentTargetLayerInterface: "))
        ignore (stringBuffer.append(StringUtil.getInstance().toString(this.currentTargetLayerInterfaceP)))
        if not (JR.same(this.currentTargetLayerInterfaceP, CollidableDestroyableDamageableLayer.getNullInstance())) then
            ignore (stringBuffer.append(" Target Range: "))
            ignore (stringBuffer.appendint(this.getCurrentTargetDistance()))
            ignore (stringBuffer.append(" >= "))
            ignore (stringBuffer.appendint((this.longWeaponRange + this.currentTargetLayerInterfaceP.getHalfHeight())))
        stringBuffer.ToString()
    
    abstract isMovingFromStopped : unit -> bool
    default this.isMovingFromStopped() : bool =
        this.movingFromStopped
    
    abstract setMovingFromStopped : movingFromStopped: bool -> unit
    default this.setMovingFromStopped(movingFromStopped: bool) : unit =
        this.movingFromStopped <- movingFromStopped
    
    override this.setWaypointPathsList(waypointPathsList: BasicArrayList) : unit =
        this.waypointPathsListP <- waypointPathsList
    
    override this.getWaypointPathsList() : BasicArrayList =
        this.waypointPathsListP
    
    abstract isMoving : unit -> bool
    default this.isMoving() : bool =
        this.moving
    
    abstract setMoving : moving: bool -> unit
    default this.setMoving(moving: bool) : unit =
        this.moving <- moving
    
    override this.isTrackingWaypoint() : bool =
        this.trackingWaypoint
    
    abstract getPossibleTargetList : unit -> BasicArrayList
    default this.getPossibleTargetList() : BasicArrayList =
        this.possibleTargetList
    
    abstract setLastPathGeographicMapCellPosition : lastPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setLastPathGeographicMapCellPosition(lastPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.lastPathGeographicMapCellPosition <- lastPathGeographicMapCellPosition
    
    abstract getLastPathGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getLastPathGeographicMapCellPosition() : GeographicMapCellPosition =
        this.lastPathGeographicMapCellPosition
    
    abstract setCurrentPathGeographicMapCellPosition : currentPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setCurrentPathGeographicMapCellPosition(currentPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.currentPathGeographicMapCellPosition <- currentPathGeographicMapCellPosition
    
    override this.getCurrentPathGeographicMapCellPosition() : GeographicMapCellPosition =
        this.currentPathGeographicMapCellPosition
    
    abstract setSensorAction : sensorAction: SensorAction -> unit
    default this.setSensorAction(sensorAction: SensorAction) : unit =
        this.sensorAction <- sensorAction
    
    abstract getSensorAction : unit -> SensorAction
    default this.getSensorAction() : SensorAction =
        this.sensorAction
    
    abstract setCurrentTargetLayerInterface : currentTargetLayerInterface: CollidableDestroyableDamageableLayer -> unit
    default this.setCurrentTargetLayerInterface(currentTargetLayerInterface: CollidableDestroyableDamageableLayer) : unit =
        this.currentTargetLayerInterfaceP <- currentTargetLayerInterface
    
    override this.getCurrentTargetLayerInterface() : CollidableDestroyableDamageableLayer =
        this.currentTargetLayerInterfaceP
    
    abstract setCurrentTargetDistance : currentTargetDistance: int -> unit
    default this.setCurrentTargetDistance(currentTargetDistance: int) : unit =
        this.currentTargetDistance <- currentTargetDistance
    
    abstract getCurrentTargetDistance : unit -> int
    default this.getCurrentTargetDistance() : int =
        this.currentTargetDistance
    
    abstract getCompleteTimeDelayHelper : unit -> TimeDelayHelper
    default this.getCompleteTimeDelayHelper() : TimeDelayHelper =
        this.completeTimeDelayHelper
    
    override this.getCurrentGeographicMapCellHistory() : GeographicMapCellHistory =
        this.currentGeographicMapCellHistoryP
    
    abstract setTrackingWaypoint : trackingWaypoint: bool -> unit
    default this.setTrackingWaypoint(trackingWaypoint: bool) : unit =
        this.trackingWaypoint <- trackingWaypoint
    interface WaypointEventListenerInterface with
        member this.onWaypointEvent(jp0: RTSLayerEvent) : unit = this.onWaypointEvent(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


