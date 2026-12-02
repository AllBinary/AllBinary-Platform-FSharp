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
type BuildingLayer =
    inherit AdvancedRTSGameLayer
    [<DefaultValue(false)>] val mutable buildingLevelCost : int
    [<DefaultValue(false)>] val mutable productivity : int
    [<DefaultValue(false)>] val mutable efficiency : int
    [<DefaultValue(false)>] val mutable efficiencyPerLevel : int
    [<DefaultValue(false)>] val mutable trackingEvent : TrackingEvent
    [<DefaultValue(false)>] val mutable damageFloaters : DamageFloaters
    [<DefaultValue(false)>] val mutable damageFloatersPaintableInterface : Paintable
    [<DefaultValue(false)>] val mutable healthBar : Paintable
    [<DefaultValue(false)>] val mutable pathsHashtable : ABHashtable
    [<DefaultValue(false)>] val mutable local : bool
    [<DefaultValue(false)>] val mutable timeDelayHelper : TimeDelayHelper
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BuildingLayer.jclinitDone then
            BuildingLayer.jclinitDone <- true
            BuildingLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BuildingLayer() : unit =
        this.timeDelayHelper <- (new TimeDelayHelper(3000))
        ()
    
    static member createSimulated() : BuildingLayer =
        let mutable nullAnimationInterfaceFactoryInterface : AnimationInterfaceFactoryInterface = NullAnimationFactory.getFactoryInstance()
        let mutable nullIndexedAnimationInterfaceFactoryInterface : AnimationInterfaceFactoryInterface = NullIndexedAnimationFactory.getFactoryInstance()
        (new BuildingLayer(RemoteInfo.REMOTE_INFO, SimulatedBuildingPropertiesFactory.getInstance(), AdvancedRTSProperties.createPropertiesSimulated(), GroupFactory.getInstance().NULL_GROUP_ARRAY, StringUtil.getInstance().EMPTY_STRING, StringUtil.getInstance().EMPTY_STRING, Health.NULL_HEALTH, NullRTSFormInputFactory.getInstance(), nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, NullIndexedAnimationFactory.getFactoryInstance(), RectangleFactory.SINGLETON, 0, 0))
    
    new (remoteInfo: RemoteInfo, buildingPropertiesFactory: BuildingPropertiesFactory, advancedRTSProperties: AdvancedRTSProperties, groupInterface: Group[], rootName: string, name: string, healthInterface: Health, rtsFormInput: RTSFormInput, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int) as this =
        { inherit AdvancedRTSGameLayer(remoteInfo, NullPathFindingLayer.NULL_PATH_FINDING_LAYER, advancedRTSProperties, groupInterface, rootName, name, healthInterface, rtsFormInput, animationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y, (new TileLayerPositionIntoViewPosition())) }
        then
            this.jfields_BuildingLayer()
            this.jctor1(remoteInfo, buildingPropertiesFactory, advancedRTSProperties, groupInterface, rootName, name, healthInterface, rtsFormInput, animationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y)
    member this.jctor1(remoteInfo: RemoteInfo, buildingPropertiesFactory: BuildingPropertiesFactory, advancedRTSProperties: AdvancedRTSProperties, groupInterface: Group[], rootName: string, name: string, healthInterface: Health, rtsFormInput: RTSFormInput, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int) : unit =
        ()
        this.setCollidableInferface((new CollidableRTSBehavior(true)))
        this.getWaypointBehavior().setWaypoint((new Waypoint(this, SelectSound.getInstance())))
        this.damageFloaters <- buildingPropertiesFactory.getDamageFloaters(this)
        this.damageFloatersPaintableInterface <- buildingPropertiesFactory.damageFloatersPaintableInterface
        this.healthBar <- buildingPropertiesFactory.getHealthBar(this)
        this.pathsHashtable <- buildingPropertiesFactory.getHashtable()
        this.setMaxLevel(30)
        this.setProductivity(1)
        this.setEfficiency(this.calculateEfficiency())
        this.efficiencyPerLevel <- buildingPropertiesFactory.getEfficiencyPerLevel(this)
        this.efficiency <- this.efficiencyPerLevel
        this.generateMoveOutOfBuildAreaPaths()
        this.trackingEvent <- buildingPropertiesFactory.getTrackingEvent(this)
        ()
    
    override this.initVisibility(rtsPlayerLayerInterface: RTSPlayerLayerInterface) : unit =
        let mutable advancedRTSPlayerLayerInterface : AdvancedRTSPlayerLayerInterface = (box (rtsPlayerLayerInterface) :?> AdvancedRTSPlayerLayerInterface)
        if advancedRTSPlayerLayerInterface.isLocalPlayer() then
            this.local <- true
            this.addVisibility()
        else
            this.local <- false
        base.initVisibility(rtsPlayerLayerInterface)
        ()
    
    override this.construct(rtsPlayerLayerInterface: RTSPlayerLayerInterface) : unit =
        base.construct(rtsPlayerLayerInterface)
        TrackingEventHandler.getInstance().addListenerInterface(this)
        ()
    
    override this.onMovement(trackingEvent: TrackingEvent) : unit =
        try
            let mutable layerInterface : AdvancedRTSGameLayer = (box (trackingEvent.getLayerInterface()) :?> AdvancedRTSGameLayer)
            if layerInterface.getGroupInterface().[0] <> this.getGroupInterface().[0] then
                layerInterface.onMovementFound(this.trackingEvent)
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "onMovement", e)
            | _ -> reraise ()
    
    override this.processBuiltTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        if this.getHealthInterface().isDamaged() then
            this.setAnimationInterface(this.destroyAnimationInterface)
        if not (this.getHealthInterface().isAlive()) then
            if this.isReadyForExplosion() then
                let mutable currentFrame : int = this.destroyAnimationInterface.getFrame()
                let mutable size : int = this.destroyAnimationInterface.getSize() - 1
                if (currentFrame = size) && (not (this.timeDelayHelper.isTimeTNT())) then
                    if not (this.getHealthInterface().isAlive()) then
                        this.setDestroyed(true)
                else
                    this.destroyAnimationInterface.nextFrame()
            else
                this.setAnimationInterface(this.destroyAnimationInterface)
                ignore (SecondaryPlayerQueueFactory.getInstance().add(ExplosionBasicSound.getInstance()))
                this.shakeListener.onSmallShakeEvent()
                this.vibration.vibrate(this.duration, 0, 0)
                this.timeDelayHelper.setStartTimeTNT()
                this.setReadyForExplosion(true)
        else
            base.processBuiltTick(allBinaryLayerManager)
        this.indexedButShouldBeRotationAnimationInterface.nextFrame()
        ()
    
    member this.calculateEfficiency() : int =
        this.efficiencyPerLevel
    
    override this.getCost() : int =
        let mutable total : int64 = RTSLayerUtil.getInstance().getCostExponential(int64 ((this.getLevel() * this.getBuildingLevelCost())))
        int (total)
    
    override this.getDowngradeCost() : int =
        let mutable downgradeCost : int64 = RTSLayerUtil.getInstance().getCostExponential(int64 (((this.getLevel() - 1) * this.getBuildingLevelCost())))
        this.logUtil.putF((JR.nn("Cost: ") + JR.str(downgradeCost)), this, "getDowngradeCost")
        (int (downgradeCost) * 9) / 10
    
    override this.getUpgradeCost() : int =
        let mutable upgradeCost : int64 = RTSLayerUtil.getInstance().getCostExponential(int64 (((this.getLevel() + 1) * this.getBuildingLevelCost())))
        int (upgradeCost)
    
    override this.downgrade() : unit =
        base.downgrade()
        this.setProductivity((this.getProductivity() - 1))
        this.setEfficiency((this.getEfficiency() - this.calculateEfficiency()))
        this.getHealthInterface().setMaxHealth((this.getHealthInterface().getMaxHealth() - ((this.getLevel() + 1) * 100)))
        ()
    
    override this.upgrade() : unit =
        base.upgrade()
        this.setProductivity((this.getProductivity() + 1))
        this.setEfficiency((this.getEfficiency() + this.calculateEfficiency()))
        this.getHealthInterface().setMaxHealth((this.getHealthInterface().getMaxHealth() + (this.getLevel() * 100)))
        ()
    
    member this.getBuildingLevelCost() : int =
        this.buildingLevelCost
    
    abstract setBuildingLevelCost : buildingLevelCost: int -> unit
    default this.setBuildingLevelCost(buildingLevelCost: int) : unit =
        this.buildingLevelCost <- buildingLevelCost
    
    abstract getProductivity : unit -> int
    default this.getProductivity() : int =
        this.productivity
    
    abstract setProductivity : productivity: int -> unit
    default this.setProductivity(productivity: int) : unit =
        this.productivity <- productivity
    
    abstract getEfficiency : unit -> int
    default this.getEfficiency() : int =
        this.efficiency
    
    abstract setEfficiency : efficiency: int -> unit
    default this.setEfficiency(efficiency: int) : unit =
        this.efficiency <- efficiency
    
    member this.generateMoveOutOfBuildAreaPaths() : unit =
        let mutable occupyList : BasicArrayList = this.geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        let mutable surroundList : BasicArrayList = this.geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
        let mutable NO_DIRECTION : Direction = DirectionFactory.getInstance().NO_DIRECTION
        let mutable geographicMapDirectionUtil : GeographicMapDirectionUtil = GeographicMapDirectionUtil.getInstance()
        let mutable pathsList : BasicArrayList = null
        let mutable occupyGeographicMapCellPosition : GeographicMapCellPosition = null
        let mutable surroundGeographicMapCellPosition : GeographicMapCellPosition = null
        let mutable list_ : BasicArrayList = null
        let mutable index2 : int = occupyList.size() - 1
        while index2 >= 0 do
            pathsList <- (new BasicArrayListD())
            occupyGeographicMapCellPosition <- (box (occupyList.get(index2)) :?> GeographicMapCellPosition)
            let mutable index : int = surroundList.size() - 1
            while index >= 0 do
                surroundGeographicMapCellPosition <- (box (surroundList.get(index)) :?> GeographicMapCellPosition)
                if not (JR.same(geographicMapDirectionUtil.getEightDirectionFromCellPositionToAdjacentCellPosition(surroundGeographicMapCellPosition, occupyGeographicMapCellPosition), NO_DIRECTION)) then
                    list_ <- (new BasicArrayListS(1))
                    ignore (list_.add(surroundGeographicMapCellPosition))
                    ignore (pathsList.add(list_))
                index <- index - 1
            ignore (this.pathsHashtable.put(occupyGeographicMapCellPosition, pathsList))
            index2 <- index2 - 1
    
    override this.getMoveOutOfBuildAreaPath(geographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        let mutable pathsList : BasicArrayList = (box (this.pathsHashtable.get(geographicMapCellPosition)) :?> BasicArrayList)
        pathsList
    
    override this.getEndGeographicMapCellPositionList() : BasicArrayList =
        this.geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
    
    override this.shouldHandleStartSameAsEnd() : bool =
        false
    
    override this.paint(graphics: Graphics) : unit =
        if this.isVisible() then
            base.paint(graphics)
            this.damageFloatersPaintableInterface.paint(graphics)
            this.healthBar.paint(graphics)
    
    override this.damage(damage: int, damageType: int) : unit =
        base.damage(damage, damageType)
        ignore (this.damageFloaters.add(damage))
        if damage > 0 then
            this.getHealthInterface().damage(damage)
    
    override this.getDamage(damageType: int) : int =
        0
    
    abstract addVisibility : unit -> unit
    default this.addVisibility() : unit =
        let mutable geographicMapCellPositionArea : GeographicMapCellPositionAreaBase = this.geographicMapCellPositionAreaBase
        let mutable occupyList : BasicArrayList = geographicMapCellPositionArea.getOccupyingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().addStationaryCellPositions(occupyList)
        let mutable surroundList : BasicArrayList = geographicMapCellPositionArea.getSurroundingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().addStationaryCellPositions(surroundList)
        ()
    
    abstract removeVisibility : unit -> unit
    default this.removeVisibility() : unit =
        let mutable occupyList : BasicArrayList = this.geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().removeStationaryCellPositions(occupyList)
        let mutable surroundList : BasicArrayList = this.geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
        VisibleCellPositionsSingleton.getInstance().removeStationaryCellPositions(surroundList)
        ()
    
    override this.setDestroyed(destroyed: bool) : unit =
        base.setDestroyed(destroyed)
        if this.isDestroyed() then
            DropCellPositionHistory.getInstance().removeAll(this)
            TrackingEventHandler.getInstance().removeListener(this)
            if this.local then
                this.removeVisibility()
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
    
    override this.createHudPaintable() : SelectionHudPaintable =
        let mutable buildingInfoHudPaintable : BuildingInfoHudPaintable = BuildingInfoHudPaintable.getInstance()
        buildingInfoHudPaintable.setBasicColorP(this.allBinaryGameLayerManagerP.getForegroundBasicColor())
        buildingInfoHudPaintable.setRtsLayer(this)
        buildingInfoHudPaintable
    
    override this.getHudPaintable() : SelectionHudPaintable =
        let mutable buildingInfoHudPaintable : BuildingInfoHudPaintable = BuildingInfoHudPaintable.getInstance()
        buildingInfoHudPaintable
    
    override this.getType() : int =
        BuildingLayer.getStaticType()
    
    static member getStaticType() : int =
        2
    
    override this.getRotationAnimationInterface() : RotationAnimation =
        base.getRotationAnimationInterface()
    
    override this.setFrame(index: int) : unit =
        base.setFrame(index)
        ()
    interface RotationAnimationInterfaceCompositeInterface with
        member this.getRotationAnimationInterface() : RotationAnimation = this.getRotationAnimationInterface()
        member this.setFrame(jp0: int) : unit = this.setFrame(jp0)
    interface TrackingEventListenerInterface with
        member this.onMovement(jp0: TrackingEvent) : unit = this.onMovement(jp0)
    interface IndexedAnimationInterfaceCompositeInterface
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


