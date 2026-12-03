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
type UnitLayer =
    inherit AdvancedRTSGameLayer
    [<DefaultValue(false)>] val mutable basicColorFactory : BasicColorFactory
    [<DefaultValue(false)>] val mutable groupCommonFactory : GroupCommonFactory
    [<DefaultValue(false)>] val mutable layerPartialCellPositionsUtil : LayerPartialCellPositionsUtil
    [<DefaultValue(false)>] val mutable layerDistanceUtil : LayerDistanceUtil
    [<DefaultValue(false)>] val mutable angleFactory : AngleFactory
    [<DefaultValue(false)>] val mutable cellPositionFactory : CellPositionFactory
    [<DefaultValue(false)>] val mutable maxResourceLoad : int16
    [<DefaultValue(false)>] val mutable vehicleProperties : VehicleProperties
    [<DefaultValue(false)>] val mutable accelerationBasicDecimal : BasicDecimal
    [<DefaultValue(false)>] val mutable decelerationBasicDecimal : BasicDecimal
    [<DefaultValue(false)>] val mutable trackingEvent : TrackingEvent
    [<DefaultValue(false)>] val mutable damageFloaters : DamageFloaters
    [<DefaultValue(false)>] val mutable damageFloatersPaintableInterface : Paintable
    [<DefaultValue(false)>] val mutable healthBar : Paintable
    [<DefaultValue(false)>] val mutable moveSoundInterface : Sound
    [<DefaultValue(false)>] val mutable initResourceAnimation : RotationAnimation
    [<DefaultValue(false)>] val mutable resourceAnimation : IndexedAnimation
    [<DefaultValue(false)>] val mutable initPathAnimation : PathAnimation
    [<DefaultValue(false)>] val mutable pathAnimation : Animation
    [<DefaultValue(false)>] val mutable captionAnimationHelper : CaptionAnimationHelperBase
    [<DefaultValue(false)>] val mutable decalAnimation : RotationAnimation
    [<DefaultValue(false)>] val mutable waypointLayerInterfaceFactoryInterface : LayerInterfaceFactoryInterface
    [<DefaultValue(false)>] val mutable resourceLoad : int
    [<DefaultValue(false)>] val mutable weaponRange : int
    [<DefaultValue(false)>] val mutable rtsLogHelper : RTSLayerLogHelper
    [<DefaultValue(false)>] val mutable rotationAnimationInterfaceP : RotationAnimation
    [<DefaultValue(false)>] val mutable movementAngle : NamedAngle
    [<DefaultValue(false)>] val mutable steeringInsideGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable sensorGeographicMapCellPositionList : BasicArrayList
    [<DefaultValue(false)>] val mutable CAPITAL_EVENT : CapitalEvent
    [<DefaultValue(false)>] static val mutable private jcell_partialPositionList : BasicArrayList
    static member partialPositionList with get() : BasicArrayList = (UnitLayer.jclinit(); UnitLayer.jcell_partialPositionList) and set (jvalue: BasicArrayList) = (UnitLayer.jclinit(); UnitLayer.jcell_partialPositionList <- jvalue)
    static member SENSOR_RANGE_MULTIPLIER : int = 6
    static member MOVE : string = "Moving"
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitLayer.jclinitDone then
            UnitLayer.jclinitDone <- true
            UnitLayer.jclinitBody()
    static member private jclinitBody() : unit =
        UnitLayer.jcell_partialPositionList <- (new BasicArrayListS(4))
        ()
    member this.jfields_UnitLayer() : unit =
        this.basicColorFactory <- BasicColorFactory.getInstance()
        this.groupCommonFactory <- GroupCommonFactory.getInstance()
        this.layerPartialCellPositionsUtil <- LayerPartialCellPositionsUtil.getInstance()
        this.layerDistanceUtil <- LayerDistanceUtil.getInstance()
        this.angleFactory <- AngleFactory.getInstance()
        this.cellPositionFactory <- CellPositionFactory.getInstance()
        this.accelerationBasicDecimal <- (new BasicDecimal(1600L))
        this.decelerationBasicDecimal <- (new BasicDecimal(int64 (-1000)))
        this.resourceAnimation <- (box (NullIndexedAnimationFactory.getFactoryInstance().getInstance(0)) :?> IndexedAnimation)
        this.pathAnimation <- NullAnimationFactory.getFactoryInstance().getInstance(0)
        this.captionAnimationHelper <- (new CaptionAnimationHelper(FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().get(LayerCaptionResources.getInstance().RESOURCE).getInstance(0), -23, -25, 6, 0))
        this.resourceLoad <- 0
        this.rtsLogHelper <- RTSLayerLogHelper.getInstance()
        this.movementAngle <- this.angleFactory.NOT_ANGLE
        this.steeringInsideGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.sensorGeographicMapCellPositionList <- (new BasicArrayListD())
        this.CAPITAL_EVENT <- (new CapitalEvent(this))
        ()
    
    new (remoteInfo: RemoteInfo, parentLayer: PathFindingLayerInterface, advancedRTSProperties: AdvancedRTSProperties, groupInterface: Group[], rootName: string, name: string, vehicleProperties: VehicleProperties, healthInterface: Health, maxResourceLoad: Integer, moveSoundInterface: Sound, waypointLayerInterfaceFactoryInterface: LayerInterfaceFactoryInterface, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, decalAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, resourceAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, direction: Direction, x: int, y: int, z: int, viewPosition: ViewPositionBase) as this =
        { inherit AdvancedRTSGameLayer(remoteInfo, parentLayer, advancedRTSProperties, groupInterface, rootName, name, healthInterface, (new WaypointRTSFormInput(groupInterface, true)), animationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y, viewPosition) }
        then
            this.jfields_UnitLayer()
            this.jctor1(remoteInfo, parentLayer, advancedRTSProperties, groupInterface, rootName, name, vehicleProperties, healthInterface, maxResourceLoad, moveSoundInterface, waypointLayerInterfaceFactoryInterface, animationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, decalAnimationInterfaceFactoryInterface, resourceAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, direction, x, y, z, viewPosition)
    member this.jctor1(remoteInfo: RemoteInfo, parentLayer: PathFindingLayerInterface, advancedRTSProperties: AdvancedRTSProperties, groupInterface: Group[], rootName: string, name: string, vehicleProperties: VehicleProperties, healthInterface: Health, maxResourceLoad: Integer, moveSoundInterface: Sound, waypointLayerInterfaceFactoryInterface: LayerInterfaceFactoryInterface, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, decalAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, resourceAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, direction: Direction, x: int, y: int, z: int, viewPosition: ViewPositionBase) : unit =
        ()
        this.setCollidableInferface((new CollidableUnitBehavior(true)))
        this.waypointLayerInterfaceFactoryInterface <- waypointLayerInterfaceFactoryInterface
        this.maxResourceLoad <- maxResourceLoad.shortValue()
        this.moveSoundInterface <- moveSoundInterface
        if Features.getInstance().isFeature(GameFeatureFactory.getInstance().DAMAGE_FLOATERS) then
            this.damageFloaters <- (new PtsDamageFloaters(this))
            this.damageFloatersPaintableInterface <- this.damageFloaters
        else
            this.damageFloatersPaintableInterface <- NullPaintable.getInstance()
            this.damageFloaters <- (new DamageFloaters())
        if Features.getInstance().isFeature(GameFeatureFactory.getInstance().HEALTH_BARS) then
            this.healthBar <- (new HealthBar(this, this.getHealthInterface(), (new HealthBarTwodAnimation((box (this) :?> AllBinaryLayer), BasicHudFactory.getInstance().BOTTOMLEFT)), -1))
        else
            this.healthBar <- NullPaintable.getInstance()
        this.decalAnimation <- (box (decalAnimationInterfaceFactoryInterface.getInstance(0)) :?> RotationAnimation)
        this.initResourceAnimation <- (box (resourceAnimationInterfaceFactoryInterface.getInstance(0)) :?> RotationAnimation)
        this.initResourceAnimation.setFrameByDirection(direction)
        this.decalAnimation.setFrameByDirection(direction)
        this.rotationAnimationInterfaceP <- (box (this.indexedButShouldBeRotationAnimationInterface) :?> RotationAnimation)
        this.rotationAnimationInterfaceP.setFrameByDirection(direction)
        this.setMaxLevel(12)
        this.vehicleProperties <- vehicleProperties
        this.trackingEvent <- (new TrackingEvent(this))
        this.initPathAnimation <- (new PathAnimation(this, LinePathRelativeAnimation.getInstance()))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        this.initPathAnimation.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        ()
    
    override this.updateWaypointBehavior(geographicMapInterface: BasicGeographicMap) : unit =
        let mutable hashtable : ABHashtable = StdUtil.getInstance().createHashtable()
        ignore (hashtable.put(this.groupCommonFactory.ID, this.getGroupInterface()))
        ignore (hashtable.put(Layer.ID, this))
        ignore (hashtable.put(AllBinaryGameLayerManager.ID, this.allBinaryGameLayerManagerP))
        this.setWaypointBehavior((new UnitWaypointBehavior2(this, (box (this.waypointLayerInterfaceFactoryInterface.getNextInstance(hashtable, this.x, this.y, this.z)) :?> AdvancedRTSGameLayer))))
        let mutable features : Features = Features.getInstance()
        let mutable waypoint : WaypointBase = (if J2MEUtil.isHTML() then ((new MultipassNoCacheWaypoint(this, AttackSound.getInstance())) :> WaypointBase) else ((new NoCacheWaypoint(this, AttackSound.getInstance())) :> WaypointBase))
        this.getWaypointBehavior().setWaypoint(waypoint)
        base.updateWaypointBehavior(geographicMapInterface)
        this.initRangeHack()
        ()
    
    override this.construct(rtsPlayerLayerInterface: RTSPlayerLayerInterface) : unit =
        base.construct(rtsPlayerLayerInterface)
        TrackingEventHandler.getInstance().addListenerInterface(this)
        WaypointEventHandlerFactory.getInstance(this.getGroupInterface().[0]).addListenerInterface(this.getUnitWaypointBehavior())
        BuildingEventHandler.getInstance().addListenerInterface(this)
        this.getUnitWaypointBehavior().setCurrentPathGeographicMapCellPosition(this.getCurrentGeographicMapCellPosition())
        this.updateSensorGeographicMapCellPositionList()
        this.getUnitWaypointBehavior().setLastPathGeographicMapCellPosition(this.getUnitWaypointBehavior().getCurrentPathGeographicMapCellPosition())
        ()
    
    abstract updateSensorGeographicMapCellPositionList : unit -> unit
    default this.updateSensorGeographicMapCellPositionList() : unit =
        if VisibleCellPositionsSingleton.getInstance().shouldProcess() then
            let mutable currentGeographicMapCellPosition : GeographicMapCellPosition = this.getCurrentGeographicMapCellPosition()
            this.sensorGeographicMapCellPositionList.clear()
            ignore (this.sensorGeographicMapCellPositionList.add(currentGeographicMapCellPosition))
            let mutable sensorRange : int = this.weaponRange * UnitLayer.SENSOR_RANGE_MULTIPLIER
            let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
            let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
            let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
            let mutable totalCells : int = (sensorRange / tiledLayer.getCellHeight()) / 2
            let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
            let mutable column : int = currentGeographicMapCellPosition.getColumn()
            let mutable row : int = currentGeographicMapCellPosition.getRow()
            let mutable lastColumn : int = column + totalCells
            let mutable lastRow : int = row + totalCells
            if lastColumn > tiledLayer.getColumns() then
                lastColumn <- tiledLayer.getColumns()
            if lastRow > tiledLayer.getRows() then
                lastRow <- tiledLayer.getRows()
            let mutable firstColumn : int = column - totalCells
            let mutable firstRow : int = row - totalCells
            if firstColumn < 0 then
                firstColumn <- 0
            if firstRow < 0 then
                firstRow <- 0
            let mutable index : int = lastColumn - 1
            while index >= firstColumn do
                let mutable index2 : int = lastRow - 1
                while index2 >= firstRow do
                    let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(index, index2)
                    if not (this.sensorGeographicMapCellPositionList.contains(geographicMapCellPosition)) then
                        ignore (this.sensorGeographicMapCellPositionList.add(geographicMapCellPosition))
                    index2 <- index2 - 1
                index <- index - 1
    
    abstract getSensorGeographicMapCellPositionList : unit -> BasicArrayList
    default this.getSensorGeographicMapCellPositionList() : BasicArrayList =
        this.sensorGeographicMapCellPositionList
    
    override this.select_() : unit =
        this.pathAnimation <- this.initPathAnimation
        base.select_()
        ()
    
    override this.deselect() : unit =
        this.pathAnimation <- NullAnimationFactory.getFactoryInstance().getInstance(0)
        base.deselect()
        ()
    
    override this.setSelected(selected: bool) : unit =
        base.setSelected(selected)
        if selected then
            if this.debug then
                this.rtsLogHelper <- RTSLayerSelectedLogHelper.getInstance()
            this.rtsLayer2LogHelper <- RTSLayer2SelectedLogHelper.getInstance()
        else
            if this.debug then
                this.rtsLogHelper <- RTSLayerLogHelper.getInstance()
            this.rtsLayer2LogHelper <- RTSLayer2LogHelper.getInstance()
    
    override this.setClosestGeographicMapCellHistory(pathsList: BasicArrayList) : unit =
        this.rtsLogHelper.setClosestGeographicMapCellHistory(this, pathsList)
        let mutable closestIndex : int = -1
        let mutable shortestDistance : int = Integer.MAX_VALUE
        let mutable currentDistance : int = Integer.MAX_VALUE
        let mutable index : int = pathsList.size() - 1
        while index >= 0 do
            let mutable geographicMapCellPositionBasicArrayList : BasicArrayList = (box (pathsList.get(index)) :?> BasicArrayList)
            let mutable geographicMapCellPosition : GeographicMapCellPosition = (box (geographicMapCellPositionBasicArrayList.get((geographicMapCellPositionBasicArrayList.size() - 1))) :?> GeographicMapCellPosition)
            currentDistance <- this.layerDistanceUtil.getDistanceAt(this, geographicMapCellPosition.getMidPoint())
            if currentDistance < shortestDistance then
                shortestDistance <- currentDistance
                closestIndex <- index
            index <- index - 1
        if closestIndex >= 0 then
            let mutable geographicMapCellPositionBasicArrayList : BasicArrayList = (box (pathsList.get(closestIndex)) :?> BasicArrayList)
            let mutable geographicMapCellPosition : GeographicMapCellPosition = (box (geographicMapCellPositionBasicArrayList.get(0)) :?> GeographicMapCellPosition)
            this.teleportTo(geographicMapCellPosition)
    
    override this.init(geographicMapCellHistory: GeographicMapCellHistory, geographicMapCellPositionBasicArrayList: BasicArrayList) : unit =
        geographicMapCellHistory.trackAll(geographicMapCellPositionBasicArrayList)
        ()
    
    override this.onMovement(trackingEvent: TrackingEvent) : unit =
        try
            let mutable layerInterface : AdvancedRTSGameLayer = (box (trackingEvent.getLayerInterface()) :?> AdvancedRTSGameLayer)
            if layerInterface.getGroupInterface().[0] <> this.getGroupInterface().[0] then
                ignore (this.getUnitWaypointBehavior().getPossibleTargetList().add(layerInterface))
                layerInterface.onMovementFound(this.getTrackingEvent())
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "onMovement", e)
            | _ -> reraise ()
    
    override this.onMovementFound(trackingEvent: TrackingEvent) : unit =
        let mutable layerInterface : AdvancedRTSGameLayer = (box (trackingEvent.getLayerInterface()) :?> AdvancedRTSGameLayer)
        if layerInterface.getGroupInterface().[0] <> this.getGroupInterface().[0] then
            ignore (this.getUnitWaypointBehavior().getPossibleTargetList().add(layerInterface))
    
    abstract initRangeHack : unit -> unit
    default this.initRangeHack() : unit =
        let mutable basicWeaponPart : BasicWeaponPart = (box (this.getPartInterfaceArray().[0]) :?> BasicWeaponPart)
        let mutable weaponProperties : WeaponProperties = basicWeaponPart.getWeaponProperties()
        this.weaponRange <- weaponProperties.getRange()
        this.initRangeAnimation <- AdjustedCircleAnimation.createW(this.weaponRange, this.weaponRange, this.getWidth(), this.basicColorFactory.GREEN)
        let mutable sensorRange : int = this.weaponRange * UnitLayer.SENSOR_RANGE_MULTIPLIER
        this.initSensorRangeAnimation <- AdjustedCircleAnimation.createW(sensorRange, sensorRange, this.getWidth(), this.basicColorFactory.RED)
        this.getUnitWaypointBehavior().initRange(this.weaponRange)
        this.fireTimeHelper.delay <- (int (weaponProperties.getReloadTime()))
    
    override this.processBuiltTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        if not (this.getHealthInterface().isAlive()) then
            if this.isReadyForExplosion() then
                let mutable currentFrame : int = this.destroyAnimationInterface.getFrame()
                let mutable size : int = this.destroyAnimationInterface.getSize() - 1
                if currentFrame = size then
                    if not (this.getHealthInterface().isAlive()) then
                        this.setDestroyed(true)
                else
                    this.destroyAnimationInterface.nextFrame()
            else
                this.setAnimationInterface(this.destroyAnimationInterface)
                ignore (SecondaryPlayerQueueFactory.getInstance().add(ExplosionBasicSound.getInstance()))
                this.shakeListener.onSmallShakeEvent()
                this.vibration.vibrate(this.duration, 0, 0)
                this.setReadyForExplosion(true)
        else
            base.processBuiltTick(allBinaryLayerManager)
        this.captionAnimationHelper.tick()
        this.getUnitWaypointBehavior().processTick(allBinaryLayerManager)
        ()
    
    override this.teleportTo(geographicMapCellPosition: GeographicMapCellPosition) : unit =
        let mutable point : GPoint = geographicMapCellPosition.getMidPoint()
        this.setPosition((point.getX() - this.getHalfWidth()), (point.getY() - this.getHalfHeight()), this.z)
        ()
    
    override this.getCurrentGeographicMapCellPosition() : GeographicMapCellPosition =
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXY((this.x + this.getHalfWidth()), (this.y + this.getHalfHeight()))
        let mutable raceTrackGeographicMap : RaceTrackGeographicMap = (box (geographicMapInterface) :?> RaceTrackGeographicMap)
        if not (raceTrackGeographicMap.isValid(geographicMapCellPosition)) then
            raise ((new JException((JR.nn("Position is not really on the map: ") + JR.str(geographicMapCellPosition)))))
        geographicMapCellPosition
    
    override this.fire(layerManager: AllBinaryLayerManager, gameKeyEvent: GameKeyEvent) : unit =
        if this.fireTimeHelper.isTimeTNT() then
            this.fireAll(layerManager)
        else
            this.reload()
    
    override this.left() : unit =
        this.initResourceAnimation.previousRotation()
        this.decalAnimation.previousRotation()
        this.rotationAnimationInterfaceP.previousRotation()
        ()
    
    override this.right() : unit =
        this.initResourceAnimation.nextRotation()
        this.decalAnimation.nextRotation()
        this.rotationAnimationInterfaceP.nextRotation()
        ()
    
    override this.down() : unit =
        let mutable velocityProperties : VelocityProperties = this.getVehicleProperties().getVelocityProperties()
        if not (velocityProperties.isOverXYMaxForwardVelocity()) then
            this.accelerate(this.decelerationBasicDecimal)
    
    override this.up() : unit =
        let mutable velocityProperties : VelocityProperties = this.getVehicleProperties().getVelocityProperties()
        if not (velocityProperties.isOverXYMaxForwardVelocity()) then
            this.accelerate(this.accelerationBasicDecimal)
    
    override this.initInputProcessors() : unit =
        this.inputProcessorArray.[Canvas.RIGHT] <- (new SpecialRightGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.LEFT] <- (new SpecialLeftGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.KEY_NUM0] <- (new SpecialFireGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.KEY_POUND] <- this.inputProcessorArray.[Canvas.KEY_NUM0]
        this.inputProcessorArray.[Canvas.DOWN] <- (new SpecialDownGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.UP] <- (new SpecialUpGameInputProcessor(this))
        base.initInputProcessors()
        ()
    
    override this.processInput(layerManager: AllBinaryLayerManager) : unit =
        let mutable list_ : BasicArrayList = this.getGameKeyEventList()
        let mutable size : int = list_.size()
        let mutable index : int = 0
        while index < size do
            let mutable anyType : obj = list_.get(index)
            let mutable key : int = GameKeyEventUtil.getKey(anyType)
            this.inputProcessorArray.[key].processEvent(layerManager, GameKeyEvent.NONE)
            index <- index + 1
        list_.clear()
        this.groundFriction()
        this.move()
        ()
    
    abstract accelerate : accelerate: BasicDecimal -> unit
    default this.accelerate(accelerate: BasicDecimal) : unit =
        this.getVehicleProperties().getVelocityProperties().addVelocityi(accelerate.getUnscaled(), int (this.rotationAnimationInterfaceP.getAngleInfoP().getAngle()), 90)
        ()
    
    abstract fireAll : layerManager: AllBinaryLayerManager -> unit
    default this.fireAll(layerManager: AllBinaryLayerManager) : unit =
        let mutable angleInfo : AngleInfo = this.rotationAnimationInterfaceP.getAngleInfoP()
        let mutable angle : int = int ((int (angleInfo.getAngle()) + this.slightAngle))
        ignore (this.hashtable.put(SmallIntegerSingletonFactory.getInstance().getAt(1), SmallIntegerSingletonFactory.getInstance().getAt(int (AngleFactory.getInstance().getAt(angle).getValue()))))
        let mutable salvoInterface : SalvoInterface = (box (this.getPartInterfaceArray().[0]) :?> SalvoInterface)
        salvoInterface.process_(layerManager, int16 (angle), int16 (90))
        ()
    
    override this.downgrade() : unit =
        if this.getLevel() > 1 then
            base.downgrade()
    
    override this.upgrade() : unit =
        base.upgrade()
        this.initRangeHack()
        ()
    
    abstract groundFriction : unit -> unit
    default this.groundFriction() : unit =
        let mutable vehicleFrictionProperties : VehicleFrictionProperties = this.getVehicleProperties().getVehicleFrictionProperties()
        this.getVehicleProperties().getVehicleFrictionProperties().friction(this.getVehicleProperties().getVelocityProperties(), vehicleFrictionProperties.getTireFrictionNominator())
        ()
    
    override this.trackTo(reason: string) : unit =
        let mutable waypointBehaviorBase : WaypointBehaviorBase = (box (this.waypointBehaviorBase) :?> WaypointBehaviorBase)
        let mutable nextUnvisitedPathGeographicMapCellPosition : GeographicMapCellPosition = waypointBehaviorBase.getNextUnvisitedPathGeographicMapCellPosition()
        let mutable point : GPoint = nextUnvisitedPathGeographicMapCellPosition.getMidPoint()
        let mutable dx : int = (this.getXP() + this.getHalfWidth()) - point.getX()
        let mutable dy : int = (this.getYP() + this.getHalfHeight()) - point.getY()
        this.rtsLogHelper.trackTo(this, nextUnvisitedPathGeographicMapCellPosition, dx, dy, reason)
        this.trackToDXY(dx, dy)
        ()
    
    override this.trackToDXY(dx: int, dy: int) : unit =
        let mutable angleOfTarget : int = 0
        this.trackToDXYTargetAngle(dx, dy, angleOfTarget)
        ()
    
    member this.turnTo(dx: int, dy: int, targetAngle: int) : bool =
        let mutable targetAngle = targetAngle
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable waypointBehaviorBase : WaypointBehaviorBase = (box (this.waypointBehaviorBase) :?> WaypointBehaviorBase)
        let mutable nextUnvisitedPathGeographicMapCellPosition : GeographicMapCellPosition = waypointBehaviorBase.getNextUnvisitedPathGeographicMapCellPosition()
        let mutable evading : bool = false
        if (JR.same(this.getUnitWaypointBehavior().getSensorAction(), SensorActionFactory.getInstance().EVADE)) then
            this.rtsLogHelper.evade(this)
            evading <- true
            targetAngle <- targetAngle + 180
        let mutable angleInfo : AngleInfo = this.rotationAnimationInterfaceP.getAngleInfoP()
        let mutable angle : int = FrameUtil.getInstance().adjustAngleToFrameAngle((int (int (angleInfo.getAngle())) - 270))
        this.rtsLogHelper.turnTo(this, dx, dy, angleInfo, angle, this.movementAngle, evading, targetAngle)
        let mutable gameKeyEventFactory : GameKeyEventFactory = GameKeyEventFactory.getInstance()
        if (dx = 0) && (dy = 0) then
            this.rtsLogHelper.doneMoving(this)
            jret <- true
            jflow <- 1
        elif (int (this.movementAngle.getValue())) = angle then
            if (dx > 0) && ((JR.same(this.movementAngle, this.angleFactory.LEFT))) then
                this.rtsLogHelper.movingLeft(this)
                jret <- false
                jflow <- 1
            if jflow = 0 then
                if (dx < 0) && ((JR.same(this.movementAngle, this.angleFactory.RIGHT))) then
                    this.rtsLogHelper.movingRight(this)
                    jret <- false
                    jflow <- 1
                if jflow = 0 then
                    if (dy > 0) && ((JR.same(this.movementAngle, this.angleFactory.UP))) then
                        this.rtsLogHelper.movingUp(this)
                        jret <- false
                        jflow <- 1
                    if jflow = 0 then
                        if (dy < 0) && ((JR.same(this.movementAngle, this.angleFactory.DOWN))) then
                            this.rtsLogHelper.movingDown(this)
                            jret <- false
                            jflow <- 1
                        if jflow = 0 then
                            this.rtsLogHelper.currentMoveEnded(this)
                            if ((JR.same(this.movementAngle, this.angleFactory.LEFT))) || ((JR.same(this.movementAngle, this.angleFactory.RIGHT))) then
                                this.handleDeltalY(dx, dy)
                            elif ((JR.same(this.movementAngle, this.angleFactory.UP))) || ((JR.same(this.movementAngle, this.angleFactory.DOWN))) then
                                this.handleDeltalX(dx, dy)
                            jret <- true
                            jflow <- 1
        else
            if not (JR.same(nextUnvisitedPathGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
                if not (JR.same(this.steeringInsideGeographicMapCellPosition, nextUnvisitedPathGeographicMapCellPosition)) then
                    if (JMath.abs(dx) > JMath.abs(dy)) && (dy <> 0) then
                        this.handleDeltalY(dx, dy)
                    elif dx <> 0 then
                        this.handleDeltalX(dx, dy)
                    else
                        this.handleDeltalY(dx, dy)
                let mutable deltaAngle2 : int = int (int (this.movementAngle.getValue())) - angle
                if deltaAngle2 > 0 then
                    this.rtsLogHelper.rotateRight(this)
                    ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.RIGHT)))
                else
                    this.rtsLogHelper.rotateLeft(this)
                    ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.LEFT)))
                jret <- true
                jflow <- 1
            else
                this.rtsLogHelper.noRotation(this)
            if jflow = 0 then
                jret <- false
                jflow <- 1
        jret
    
    member this.handleDeltalX(dx: int, dy: int) : unit =
        let mutable waypointBehaviorBase : WaypointBehaviorBase = (box (this.waypointBehaviorBase) :?> WaypointBehaviorBase)
        let mutable nextUnvisitedPathGeographicMapCellPosition : GeographicMapCellPosition = waypointBehaviorBase.getNextUnvisitedPathGeographicMapCellPosition()
        if dx > 0 then
            this.movementAngle <- this.angleFactory.LEFT
            this.steeringInsideGeographicMapCellPosition <- nextUnvisitedPathGeographicMapCellPosition
        else
            this.movementAngle <- this.angleFactory.RIGHT
            this.steeringInsideGeographicMapCellPosition <- nextUnvisitedPathGeographicMapCellPosition
        this.rtsLogHelper.handle(this, this.movementAngle)
        ()
    
    member this.handleDeltalY(dx: int, dy: int) : unit =
        let mutable waypointBehaviorBase : WaypointBehaviorBase = (box (this.waypointBehaviorBase) :?> WaypointBehaviorBase)
        let mutable nextUnvisitedPathGeographicMapCellPosition : GeographicMapCellPosition = waypointBehaviorBase.getNextUnvisitedPathGeographicMapCellPosition()
        if dy > 0 then
            this.movementAngle <- this.angleFactory.UP
            this.steeringInsideGeographicMapCellPosition <- nextUnvisitedPathGeographicMapCellPosition
        else
            this.movementAngle <- this.angleFactory.DOWN
            this.steeringInsideGeographicMapCellPosition <- nextUnvisitedPathGeographicMapCellPosition
        this.rtsLogHelper.handle(this, this.movementAngle)
        ()
    
    member this.trackToDXYTargetAngle(dx: int, dy: int, targetAngle: int) : unit =
        let mutable list_ : BasicArrayList = this.getUnitWaypointBehavior().getSteeringVisitorList()
        if list_.size() > 0 then
            let mutable index : int = list_.size() - 1
            while index >= 0 do
                let mutable steeringVisitor : SteeringVisitor = (box (list_.get(index)) :?> SteeringVisitor)
                let mutable anyType : obj = steeringVisitor.visit(this)
                if (JR.same(anyType, null)) then
                    ignore (list_.removeAt(index))
                index <- index - 1
            this.fireOrMove()
        elif not (this.turnTo(dx, dy, targetAngle)) then
            this.fireOrMove()
    
    abstract fireOrMove : unit -> unit
    default this.fireOrMove() : unit =
        let mutable gameKeyEventFactory : GameKeyEventFactory = GameKeyEventFactory.getInstance()
        if this.getUnitWaypointBehavior().needToMove() then
            this.rtsLayer2LogHelper.steeringUp(this)
            if this.showMoreCaptionStates && (not (this.captionAnimationHelper.isShowing())) then
                this.captionAnimationHelper.update(UnitLayer.MOVE, this.basicColorFactory.GREEN)
            ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.UP)))
        else
            this.captionAnimationHelper.update(CommonPhoneStrings.getInstance().FIRE, this.basicColorFactory.RED)
            this.rtsLayer2LogHelper.steeringFireOrStop(this)
            this.allStop()
            ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.KEY_NUM0)))
            TrackingEventHandler.getInstance().fireEvent(this.getTrackingEvent())
    
    override this.move() : unit =
        try
            let mutable velocityProperties : VelocityProperties = this.getVehicleProperties().getVelocityProperties()
            let mutable velocityXScaled : int64 = int64 (velocityProperties.getVelocityXBasicDecimalP().getScaled())
            let mutable velocityYScaled : int64 = int64 (velocityProperties.getVelocityYBasicDecimalP().getScaled())
            this.getUnitWaypointBehavior().move()
            if (velocityXScaled <> 0L) || (velocityYScaled <> 0L) then
                this.getUnitWaypointBehavior().setMoving(true)
                let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
                let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
                ignore (this.layerPartialCellPositionsUtil.getAllDXY(geographicMapInterface, this, int (velocityXScaled), int (velocityYScaled), UnitLayer.getPartialpositionlist()))
                let mutable cellPosition : GeographicMapCellPosition = (box (DropCellPositionHistory.getInstance().getCellPositionWithDrop(UnitLayer.getPartialpositionlist())) :?> GeographicMapCellPosition)
                if (JR.same(cellPosition, this.cellPositionFactory.NONE)) then
                    let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
                    let mutable tiledLayerUtil : TiledLayerUtil = TiledLayerUtil.getInstance()
                    let mutable x : int = this.x + int (velocityXScaled)
                    let mutable y : int = this.y + int (velocityYScaled)
                    x <- tiledLayerUtil.keepOnMapX(tiledLayer, x, this.getWidth())
                    y <- tiledLayerUtil.keepOnMapY(tiledLayer, y, this.getHeight())
                    this.setPosition(x, y, this.z)
                else
                    let mutable allbinaryLayer : AllBinaryLayer = DropCellPositionHistory.getInstance().getLayerInterface(cellPosition)
                    this.getUnitWaypointBehavior().setMovingFromStopped(false)
                    this.getUnitWaypointBehavior().addBuildingChase(allbinaryLayer, cellPosition)
            if this.getUnitWaypointBehavior().isMoving() then
                TrackingEventHandler.getInstance().fireEvent(this.getTrackingEvent())
            else
                this.getUnitWaypointBehavior().setMovingFromStopped(false)
            if this.getUnitWaypointBehavior().isMovingFromStopped() && this.isVisible() then
                ignore (SecondaryPlayerQueueFactory.getInstance().add(this.moveSoundInterface))
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "move", e)
            | _ -> reraise ()
    
    override this.allStop() : unit =
        let mutable velocityProperties : VelocityProperties = this.getVehicleProperties().getVelocityProperties()
        velocityProperties.getVelocityXBasicDecimalP().setint(0)
        velocityProperties.getVelocityYBasicDecimalP().setint(0)
        ()
    
    override this.paint(graphics: Graphics) : unit =
        if this.isVisible() then
            base.paint(graphics)
            let mutable viewPosition : ViewPositionBase = this.getViewPosition()
            let mutable viewX : int = viewPosition.getX()
            let mutable viewY : int = viewPosition.getY()
            this.decalAnimation.paintXY(graphics, viewX, viewY)
            this.rangeAnimation.paintXY(graphics, viewX, viewY)
            this.sensorRangeAnimation.paintXY(graphics, viewX, viewY)
            this.damageFloatersPaintableInterface.paint(graphics)
            this.healthBar.paint(graphics)
            this.captionAnimationHelper.paintXY(graphics, viewX, viewY)
            this.pathAnimation.paintXY(graphics, viewX, viewY)
            this.resourceAnimation.paintXY(graphics, viewX, viewY)
    
    abstract onBuildingEvent : event_: RTSLayerEvent -> unit
    default this.onBuildingEvent(event_: RTSLayerEvent) : unit =
        let mutable buildingLayer : BuildingLayer = (box (event_.getRtsLayer()) :?> BuildingLayer)
        this.getUnitWaypointBehavior().moveAwayFromBuilding(buildingLayer)
        ()
    
    abstract getVehicleProperties : unit -> VehicleProperties
    default this.getVehicleProperties() : VehicleProperties =
        this.vehicleProperties
    
    override this.damage(damage: int, damageType: int) : unit =
        base.damage(damage, damageType)
        ignore (this.damageFloaters.add(damage))
        if damage > 0 then
            this.getHealthInterface().damage(damage)
    
    override this.getDamage(damageType: int) : int =
        0
    
    override this.setDestroyed(destroyed: bool) : unit =
        this.logUtil.putF(this.commonStrings.START, this, "setDestroyed")
        base.setDestroyed(destroyed)
        if this.isDestroyed() then
            WaypointEventHandlerFactory.getInstance(this.getGroupInterface().[0]).removeListener(this.getUnitWaypointBehavior())
            TrackingEventHandler.getInstance().removeListener(this)
            BuildingEventHandler.getInstance().removeListener(this)
            if not (this.getHealthInterface().isAlive()) then
                let mutable damage : int = this.getHealthInterface().getMaxHealth()
                if damage > 10 then
                    ignore (SecondaryPlayerQueueFactory.getInstance().add(ExplosionBasicSound.getInstance()))
                    if damage < 100 then
                        this.shakeListener.onSmallShakeEvent()
                        this.vibration.vibrate(this.duration, 0, 0)
                    elif damage < 1000 then
                        this.shakeListener.onMediumShakeEvent()
                        this.vibration.vibrate((this.duration * 2), 0, 0)
                    elif damage < 3000 then
                        this.shakeListener.onLargeShakeEvent()
                        this.vibration.vibrate((this.duration * 4), 0, 0)
    
    abstract getLoad : unit -> int
    default this.getLoad() : int =
        this.resourceLoad
    
    abstract clearResourceAnimation : unit -> unit
    default this.clearResourceAnimation() : unit =
        this.resourceAnimation <- (box (NullIndexedAnimationFactory.getFactoryInstance().getInstance(0)) :?> IndexedAnimation)
    
    override this.setLoad(resource: int) : unit =
        if resource > 0 then
            this.resourceAnimation <- this.initResourceAnimation
        else
            this.clearResourceAnimation()
        this.resourceLoad <- resource
    
    abstract addLoad : resource: int -> unit
    default this.addLoad(resource: int) : unit =
        this.resourceLoad <- this.resourceLoad + resource
    
    override this.handleCost(ownerLayer: PathFindingLayerInterface) : unit =
        if this.getLoad() > 0 then
            this.CAPITAL_EVENT.setValue(this.getLoad())
            CapitalEventHandlerFactory.getInstance(ownerLayer.getGroupInterface().[0]).fireEvent(this.CAPITAL_EVENT)
            this.setLoad(0)
    
    override this.createHudPaintable() : SelectionHudPaintable =
        let mutable rtsLayerHudPaintable : RTSLayerHudPaintable = RTSLayerHudPaintable.getInstance()
        rtsLayerHudPaintable.setBasicColorP(this.allBinaryGameLayerManagerP.getForegroundBasicColor())
        rtsLayerHudPaintable.setRtsLayer(this)
        rtsLayerHudPaintable
    
    override this.getHudPaintable() : SelectionHudPaintable =
        let mutable rtsLayerHudPaintable : RTSLayerHudPaintable = RTSLayerHudPaintable.getInstance()
        rtsLayerHudPaintable
    
    override this.getType() : int =
        1
    
    static member getStaticType() : int =
        1
    
    abstract getUnitWaypointBehavior : unit -> UnitWaypointBehavior
    default this.getUnitWaypointBehavior() : UnitWaypointBehavior =
        (box (this.getWaypointBehavior()) :?> UnitWaypointBehavior)
    
    override this.getTrackingEvent() : TrackingEvent =
        this.trackingEvent
    
    override this.getCaptionAnimationHelper() : CaptionAnimationHelperBase =
        this.captionAnimationHelper
    
    override this.isSelfUpgradeable() : bool =
        false
    
    abstract getMaxResourceLoad : unit -> int16
    default this.getMaxResourceLoad() : int16 =
        this.maxResourceLoad
    
    static member getPartialpositionlist() : BasicArrayList =
        UnitLayer.partialPositionList
    interface BuildingEventListenerInterface with
        member this.onBuildingEvent(jp0: RTSLayerEvent) : unit = this.onBuildingEvent(jp0)
    interface TrackingEventListenerInterface with
        member this.onMovement(jp0: TrackingEvent) : unit = this.onMovement(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


