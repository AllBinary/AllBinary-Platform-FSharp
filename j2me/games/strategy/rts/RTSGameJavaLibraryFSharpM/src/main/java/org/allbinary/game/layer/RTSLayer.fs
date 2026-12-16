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

[<JavaTypeName("org.allbinary.game.layer.RTSLayer")>]
[<AllowNullLiteral>]
type RTSLayer =
    inherit MultiPlayerGameLayer
    [<DefaultValue(false)>] val mutable debug : bool
    [<DefaultValue(false)>] val mutable showMoreCaptionStates : bool
    [<DefaultValue(false)>] val mutable inputProcessorArray : GameInputProcessor[]
    [<DefaultValue(false)>] val mutable rtsLayer2LogHelper : RTSLayer2LogHelper
    [<DefaultValue(false)>] val mutable waypointLogHelperP : WaypointLogHelper
    [<DefaultValue(false)>] val mutable waypoint2LogHelperP : Waypoint2LogHelper
    [<DefaultValue(false)>] val mutable waypointRunnableLogHelperP : WaypointRunnableLogHelper
    [<DefaultValue(false)>] val mutable rtsFormInput : RTSFormInput
    [<DefaultValue(false)>] val mutable verticleBuildAnimationInterface : IndexedAnimation
    [<DefaultValue(false)>] val mutable rangeAnimation : Animation
    [<DefaultValue(false)>] val mutable initRangeAnimation : Animation
    [<DefaultValue(false)>] val mutable sensorRangeAnimation : Animation
    [<DefaultValue(false)>] val mutable initSensorRangeAnimation : Animation
    [<DefaultValue(false)>] val mutable baseAnimationInterface : Animation
    [<DefaultValue(false)>] val mutable buildFrameTimeHelper : TimeDelayHelper
    [<DefaultValue(false)>] val mutable buildAnimationInterface : Animation
    [<DefaultValue(false)>] val mutable animationInterface : Animation
    [<DefaultValue(false)>] val mutable initAnimationInterface : IndexedAnimation
    [<DefaultValue(false)>] val mutable indexedButShouldBeRotationAnimationInterface : IndexedAnimation
    [<DefaultValue(false)>] val mutable emptyAnimationInterface : IndexedAnimation
    [<DefaultValue(false)>] val mutable destroyAnimationInterface : IndexedAnimation
    [<DefaultValue(false)>] val mutable fireTimeHelper : TimeDelayHelper
    [<DefaultValue(false)>] val mutable rootName : string
    [<DefaultValue(false)>] val mutable hashtable : ABHashtable
    [<DefaultValue(false)>] val mutable BUILD_VALUE : int
    [<DefaultValue(false)>] val mutable geographicMapCellPositionAreaBase : GeographicMapCellPositionAreaBase
    [<DefaultValue(false)>] val mutable healthInterface : Health
    [<DefaultValue(false)>] val mutable level : int
    [<DefaultValue(false)>] val mutable maxLevel : int
    [<DefaultValue(false)>] val mutable hackVerticleBuild : int
    [<DefaultValue(false)>] val mutable slightAngle : int
    [<DefaultValue(false)>] val mutable percentCompleteP : int
    [<DefaultValue(false)>] val mutable destroyed : bool
    [<DefaultValue(false)>] val mutable selected : bool
    [<DefaultValue(false)>] val mutable rtsLayerUtil : RTSLayerUtil
    [<DefaultValue(false)>] val mutable layerDistanceUtil : LayerDistanceUtil
    static member id : int = 0
    static member MAIN_INDEX : int = 0
    static member SECONDARY_INDEX : int = 1
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayer.jclinitDone then
            RTSLayer.jclinitDone <- true
            RTSLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSLayer() : unit =
        this.debug <- true
        this.showMoreCaptionStates <- this.debug
        this.inputProcessorArray <- (Array.zeroCreate<GameInputProcessor> (InputFactory.getInstance().MAX))
        this.rtsLayer2LogHelper <- RTSLayer2LogHelper.getInstance()
        this.waypointLogHelperP <- WaypointLogHelper.getInstance()
        this.waypoint2LogHelperP <- Waypoint2LogHelper.getInstance()
        this.waypointRunnableLogHelperP <- WaypointRunnableLogHelper.getInstance()
        this.buildFrameTimeHelper <- (new TimeDelayHelper(50))
        this.fireTimeHelper <- (new TimeDelayHelper(700))
        this.hashtable <- StdUtil.getInstance().createHashtable()
        this.BUILD_VALUE <- 63
        this.healthInterface <- Health.NULL_HEALTH
        this.level <- 1
        this.maxLevel <- 1
        this.hackVerticleBuild <- this.BUILD_VALUE
        this.slightAngle <- 0
        this.destroyed <- false
        this.selected <- false
        this.rtsLayerUtil <- RTSLayerUtil.getInstance()
        this.layerDistanceUtil <- LayerDistanceUtil.getInstance()
        ()
    
    static member createSimulatedInstance(remoteInfo: RemoteInfo) : RTSLayer =
        let mutable nullAnimationInterfaceFactoryInterface : AnimationInterfaceFactoryInterface = NullAnimationFactory.getFactoryInstance()
        let mutable nullIndexedAnimationInterfaceFactoryInterface : AnimationInterfaceFactoryInterface = NullIndexedAnimationFactory.getFactoryInstance()
        (new RTSLayer(RemoteInfo.REMOTE_INFO, GroupFactory.getInstance().NULL_GROUP_ARRAY, StringUtil.getInstance().EMPTY_STRING, StringUtil.getInstance().EMPTY_STRING, Health.NULL_HEALTH, NullRTSFormInputFactory.getInstance(), nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, NullIndexedAnimationFactory.getFactoryInstance(), RectangleFactory.SINGLETON, 0, 0, (new TileLayerPositionIntoViewPosition())))
    
    new (remoteInfo: RemoteInfo, groupInterface: Group[], rootName: string, name: string, healthInterface: Health, rtsFormInput: RTSFormInput, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int, viewPosition: ViewPositionBase) as this =
        { inherit MultiPlayerGameLayer(remoteInfo, groupInterface, name, rectangle, viewPosition) }
        then JR.javaConstructor(this, typeof<RTSLayer>, fun () ->
            this.jfields_RTSLayer()
            this.jctor1(remoteInfo, groupInterface, rootName, name, healthInterface, rtsFormInput, animationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y, viewPosition)
            ())
    member this.jctor1(remoteInfo: RemoteInfo, groupInterface: Group[], rootName: string, name: string, healthInterface: Health, rtsFormInput: RTSFormInput, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int, viewPosition: ViewPositionBase) : unit =
        ()
        this.initInputProcessors()
        this.rootName <- rootName
        this.healthInterface <- healthInterface
        this.rtsFormInput <- rtsFormInput
        this.setPosition(x, y, this.z)
        this.verticleBuildAnimationInterface <- (box (verticleBuildAnimationInterfaceFactoryInterface.getInstance(0)) :?> IndexedAnimation)
        this.buildAnimationInterface <- buildAnimationInterfaceFactoryInterface.getInstance(0)
        this.baseAnimationInterface <- baseAnimationInterfaceFactoryInterface.getInstance(0)
        this.emptyAnimationInterface <- (box (emptyAnimationInterfaceFactoryInterface.getInstance(0)) :?> IndexedAnimation)
        this.indexedButShouldBeRotationAnimationInterface <- (box (animationInterfaceFactoryInterface.getInstance(0)) :?> IndexedAnimation)
        this.initAnimationInterface <- this.indexedButShouldBeRotationAnimationInterface
        this.destroyAnimationInterface <- (box (proceduralAnimationInterfaceFactoryInterface.getInstanceAnimation(this.indexedButShouldBeRotationAnimationInterface)) :?> IndexedAnimation)
        let mutable animation : Animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        this.rangeAnimation <- animation
        this.initRangeAnimation <- animation
        this.sensorRangeAnimation <- animation
        this.initSensorRangeAnimation <- animation
        this.animationInterface <- this.initAnimationInterface
        this.geographicMapCellPositionAreaBase <- (new GeographicMapCellPositionArea(this))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable viewPosition2 : TileLayerPositionIntoViewPosition = (box (this.getViewPosition()) :?> TileLayerPositionIntoViewPosition)
        viewPosition2.setTiledLayer(tiledLayer)
        this.updateWaypointBehavior(geographicMapInterface)
        ()
    
    abstract updateWaypointBehavior : geographicMapInterface: BasicGeographicMap -> unit
    default this.updateWaypointBehavior(geographicMapInterface: BasicGeographicMap) : unit =
        this.geographicMapCellPositionAreaBase.update(geographicMapInterface)
        ()
    
    abstract construct : rtsPlayerLayerInterface: RTSPlayerLayerInterface -> unit
    default this.construct(rtsPlayerLayerInterface: RTSPlayerLayerInterface) : unit =
        ViewPositionEventHandler.getInstance().addListener((box (this) :?> AllBinaryLayer))
        this.animationInterface <- this.buildAnimationInterface
        this.hackVerticleBuild <- 0
    
    abstract select_ : unit -> unit
    default this.select_() : unit =
        this.rangeAnimation <- this.initRangeAnimation
        this.sensorRangeAnimation <- this.initSensorRangeAnimation
        this.setSelected(true)
        ()
    
    abstract deselect : unit -> unit
    default this.deselect() : unit =
        let mutable animation : Animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        this.rangeAnimation <- animation
        this.sensorRangeAnimation <- animation
        this.setSelected(false)
        ()
    
    abstract setSelected : selected: bool -> unit
    default this.setSelected(selected: bool) : unit =
        this.selected <- selected
    
    abstract isSelected : unit -> bool
    default this.isSelected() : bool =
        this.selected
    
    abstract getPercentComplete : unit -> int
    default this.getPercentComplete() : int =
        this.percentCompleteP
    
    abstract getScrollSelectionForm : unit -> ScrollSelectionForm
    default this.getScrollSelectionForm() : ScrollSelectionForm =
        ScrollSelectionForm.getNullScrollSelectionForm()
    
    abstract initInputProcessors : unit -> unit
    default this.initInputProcessors() : unit =
        GameInputProcessorUtil.init(this.inputProcessorArray)
        ()
    
    abstract processBuiltTick : allBinaryLayerManager: AllBinaryLayerManager -> unit
    default this.processBuiltTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        this.animationInterface <- this.indexedButShouldBeRotationAnimationInterface
    
    override this.processTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        try
            if this.isCompleted() then
                this.processBuiltTick(allBinaryLayerManager)
            else
                this.build()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "processTick", e)
            | _ -> reraise ()
    
    override this.processInput(layerManager: AllBinaryLayerManager) : unit =
        ()
    
    abstract reload : unit -> unit
    default this.reload() : unit =
        ()
    
    abstract onMovement : trackingEvent: TrackingEvent -> unit
    default this.onMovement(trackingEvent: TrackingEvent) : unit =
        ()
    
    abstract onMovementFound : trackingEvent: TrackingEvent -> unit
    default this.onMovementFound(trackingEvent: TrackingEvent) : unit =
        ()
    
    override this.paint(graphics: Graphics) : unit =
        base.paintFirst(graphics)
        let mutable viewPosition : ViewPositionBase = this.getViewPosition()
        let mutable viewX : int = viewPosition.getX()
        let mutable viewY : int = viewPosition.getY()
        this.getAnimationInterface().paintXY(graphics, viewX, viewY)
        ()
    
    override this.damage(damage: int, damageType: int) : unit =
        ()
    
    abstract getSourceId : unit -> int
    default this.getSourceId() : int =
        RTSLayer.id
    
    abstract downgrade : unit -> unit
    default this.downgrade() : unit =
        this.rtsLayerUtil.downgrade(this)
        ()
    
    abstract upgrade : unit -> unit
    default this.upgrade() : unit =
        this.rtsLayerUtil.upgrade(this)
        ()
    
    abstract isCompleted : unit -> bool
    default this.isCompleted() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.hackVerticleBuild < this.BUILD_VALUE then
            jret <- false
            jflow <- 1
        else
            jret <- true
            jflow <- 1
        jret
    
    member this.build() : unit =
        if this.buildFrameTimeHelper.isTimeTNT() then
            this.animationInterface <- this.buildAnimationInterface
            this.verticleBuildAnimationInterface.nextFrame()
            this.hackVerticleBuild <- this.hackVerticleBuild + 1
        this.percentCompleteP <- (100 * this.hackVerticleBuild) / this.BUILD_VALUE
        this.getHudPaintable().updateInfo()
        ()
    
    abstract isSelfUpgradeable : unit -> bool
    default this.isSelfUpgradeable() : bool =
        true
    
    abstract getCost : unit -> int
    default this.getCost() : int =
        this.rtsLayerUtil.getCost(this)
    
    abstract getDowngradeCost : unit -> int
    default this.getDowngradeCost() : int =
        this.rtsLayerUtil.getDowngradeCost(this)
    
    abstract getUpgradeCost : unit -> int
    default this.getUpgradeCost() : int =
        this.rtsLayerUtil.getUpgradeCost(this)
    
    abstract isUpgradeable : unit -> bool
    default this.isUpgradeable() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.getLevel() < this.getMaxLevel() then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract isDowngradeable : unit -> bool
    default this.isDowngradeable() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.getLevel() > 1 then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract getLevel : unit -> int
    default this.getLevel() : int =
        this.level
    
    abstract setLevel : level: int -> unit
    default this.setLevel(level: int) : unit =
        this.level <- level
    
    abstract getVerticleBuildAnimationInterface : unit -> Animation
    default this.getVerticleBuildAnimationInterface() : Animation =
        this.verticleBuildAnimationInterface
    
    abstract getAnimationInterface : unit -> Animation
    default this.getAnimationInterface() : Animation =
        this.animationInterface
    
    abstract setAnimationInterface : animationInterface: Animation -> unit
    default this.setAnimationInterface(animationInterface: Animation) : unit =
        this.animationInterface <- animationInterface
    
    abstract setTarget : targetGameLayer: PathFindingLayerInterface -> unit
    default this.setTarget(targetGameLayer: PathFindingLayerInterface) : unit =
        let mutable anotherTargetDistance : int = this.layerDistanceUtil.getDistance((box (this) :?> AllBinaryLayer), (box (targetGameLayer) :?> AllBinaryLayer))
        let mutable waypointBehaviorBase : WaypointBehaviorBase = this.getWaypointBehavior()
        waypointBehaviorBase.setTargetWithDistance((box (targetGameLayer) :?> PathFindingLayerInterface), anotherTargetDistance)
        ()
    
    abstract createHudPaintable : unit -> SelectionHudPaintable
    default this.createHudPaintable() : SelectionHudPaintable =
        raise ((new JRuntimeException()))
    
    abstract getHudPaintable : unit -> SelectionHudPaintable
    default this.getHudPaintable() : SelectionHudPaintable =
        raise ((new JRuntimeException()))
    
    abstract getMaxLevel : unit -> int
    default this.getMaxLevel() : int =
        this.maxLevel
    
    abstract setMaxLevel : maxLevel: int -> unit
    default this.setMaxLevel(maxLevel: int) : unit =
        this.maxLevel <- maxLevel
    
    abstract getHealthInterface : unit -> Health
    default this.getHealthInterface() : Health =
        this.healthInterface
    
    abstract setHealthInterface : healthInterface: Health -> unit
    default this.setHealthInterface(healthInterface: Health) : unit =
        this.healthInterface <- healthInterface
    
    abstract getRTSFormInput : unit -> RTSFormInput
    default this.getRTSFormInput() : RTSFormInput =
        this.rtsFormInput
    
    override this.isDestroyed() : bool =
        this.destroyed
    
    abstract setDestroyed : destroyed: bool -> unit
    default this.setDestroyed(destroyed: bool) : unit =
        this.destroyed <- destroyed
        if this.isDestroyed() then
            ignore (DestroyedLayerProcessor.getInstance().add(this))
            ViewPositionEventHandler.getInstance().removeListener(this)
    
    abstract getEndGeographicMapCellPositionList : unit -> BasicArrayList
    default this.getEndGeographicMapCellPositionList() : BasicArrayList =
        this.geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
    
    abstract getGeographicMapCellPositionArea : unit -> GeographicMapCellPositionAreaBase
    default this.getGeographicMapCellPositionArea() : GeographicMapCellPositionAreaBase =
        this.geographicMapCellPositionAreaBase
    
    abstract shouldHandleStartSameAsEnd : unit -> bool
    default this.shouldHandleStartSameAsEnd() : bool =
        true
    
    abstract handleCost : ownerLayer: PathFindingLayerInterface -> unit
    default this.handleCost(ownerLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract getWaypointBehavior : unit -> WaypointBehaviorBase
    default this.getWaypointBehavior() : WaypointBehaviorBase =
        raise ((new JRuntimeException()))
    
    abstract getParentLayer : unit -> PathFindingLayerInterface
    default this.getParentLayer() : PathFindingLayerInterface =
        raise ((new JRuntimeException()))
    
    abstract getRTSLayer2LogHelper : unit -> RTSLayer2LogHelper
    default this.getRTSLayer2LogHelper() : RTSLayer2LogHelper =
        this.rtsLayer2LogHelper
    
    abstract getWaypointLogHelper : unit -> WaypointLogHelper
    default this.getWaypointLogHelper() : WaypointLogHelper =
        this.waypointLogHelperP
    
    abstract getWaypoint2LogHelper : unit -> Waypoint2LogHelper
    default this.getWaypoint2LogHelper() : Waypoint2LogHelper =
        this.waypoint2LogHelperP
    
    abstract getWaypointRunnableLogHelper : unit -> WaypointRunnableLogHelper
    default this.getWaypointRunnableLogHelper() : WaypointRunnableLogHelper =
        this.waypointRunnableLogHelperP
    
    abstract shouldAddWaypointFromBuilding : unit -> bool
    default this.shouldAddWaypointFromBuilding() : bool =
        false
    
    abstract getCaptionAnimationHelper : unit -> CaptionAnimationHelperBase
    default this.getCaptionAnimationHelper() : CaptionAnimationHelperBase =
        raise ((new JRuntimeException()))
    
    abstract isShowMoreCaptionStates : unit -> bool
    default this.isShowMoreCaptionStates() : bool =
        this.showMoreCaptionStates
    
    abstract init : geographicMapCellHistory: GeographicMapCellHistory * geographicMapCellPositionBasicArrayList: BasicArrayList -> unit
    default this.init(geographicMapCellHistory: GeographicMapCellHistory, geographicMapCellPositionBasicArrayList: BasicArrayList) : unit =
        ()
    
    abstract getCurrentGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getCurrentGeographicMapCellPosition() : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getTopLeftGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getTopLeftGeographicMapCellPosition() : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getMoveOutOfBuildAreaPath : geographicMapCellPosition: GeographicMapCellPosition -> BasicArrayList
    default this.getMoveOutOfBuildAreaPath(geographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract setClosestGeographicMapCellHistory : pathsList: BasicArrayList -> unit
    default this.setClosestGeographicMapCellHistory(pathsList: BasicArrayList) : unit =
        ()
    
    abstract teleportTo : geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.teleportTo(geographicMapCellPosition: GeographicMapCellPosition) : unit =
        ()
    
    abstract setLoad : resource: int -> unit
    default this.setLoad(resource: int) : unit =
        ()
    
    abstract getSurroundingGeographicMapCellPositionList : unit -> BasicArrayList
    default this.getSurroundingGeographicMapCellPositionList() : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract trackTo : reason: string -> unit
    default this.trackTo(reason: string) : unit =
        ()
    
    abstract trackToDXY : dx: int * dy: int -> unit
    default this.trackToDXY(dx: int, dy: int) : unit =
        ()
    
    abstract isWaypointListEmptyOrOnlyTargets : unit -> bool
    default this.isWaypointListEmptyOrOnlyTargets() : bool =
        false
    
    abstract getTrackingEvent : unit -> TrackingEvent
    default this.getTrackingEvent() : TrackingEvent =
        raise ((new JRuntimeException()))
    
    abstract buildingChase : allbinaryLayer: AllBinaryLayer * cellPosition: GeographicMapCellPosition -> bool
    default this.buildingChase(allbinaryLayer: AllBinaryLayer, cellPosition: GeographicMapCellPosition) : bool =
        false
    
    abstract allStop : unit -> unit
    default this.allStop() : unit =
        ()
    
    static member getMinStaticType() : int =
        1
    
    static member getMaxStaticType() : int =
        4
    
    static member isRTSLayer(layerInterface: AllBinaryLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if (layerInterface.getType() >= RTSLayer.getMinStaticType()) && (layerInterface.getType() <= RTSLayer.getMaxStaticType()) then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.implmentsTickableInterface() : bool =
        true
    
    override this.implmentsGameInputInterface() : bool =
        true
    
    abstract getRootName : unit -> string
    default this.getRootName() : string =
        this.rootName
    
    abstract getRotationAnimationInterface : unit -> RotationAnimation
    default this.getRotationAnimationInterface() : RotationAnimation =
        (box (this.indexedButShouldBeRotationAnimationInterface) :?> RotationAnimation)
    
    abstract setFrame : index: int -> unit
    default this.setFrame(index: int) : unit =
        this.getRotationAnimationInterface().setFrame(index)
        ()
    
    abstract setRotationAnimationInterface : rotationAnimationInterface: RotationAnimation -> unit
    default this.setRotationAnimationInterface(rotationAnimationInterface: RotationAnimation) : unit =
        this.indexedButShouldBeRotationAnimationInterface <- rotationAnimationInterface
    interface TickableInterface with
        member this.processTick(jp0: AllBinaryLayerManager) : unit = this.processTick(jp0)
    interface GameInputInterface with
        member this.processInput(jp0: AllBinaryLayerManager) : unit = this.processInput(jp0)
        member this.initInputProcessors() : unit = this.initInputProcessors()
    interface GameKeyEventSourceInterface with
        member this.getSourceId() : int = this.getSourceId()
    interface RTSInterface with
        member this.isSelfUpgradeable() : bool = this.isSelfUpgradeable()
        member this.isCompleted() : bool = this.isCompleted()
        member this.getPercentComplete() : int = this.getPercentComplete()
        member this.getLevel() : int = this.getLevel()
        member this.getMaxLevel() : int = this.getMaxLevel()
        member this.getCost() : int = this.getCost()
        member this.downgrade() : unit = this.downgrade()
        member this.getDowngradeCost() : int = this.getDowngradeCost()
        member this.isDowngradeable() : bool = this.isDowngradeable()
        member this.getUpgradeCost() : int = this.getUpgradeCost()
        member this.isUpgradeable() : bool = this.isUpgradeable()
        member this.upgrade() : unit = this.upgrade()
    interface PathFindingLayerInterface with
        member this.getEndGeographicMapCellPositionList() : BasicArrayList = this.getEndGeographicMapCellPositionList()
        member this.shouldHandleStartSameAsEnd() : bool = this.shouldHandleStartSameAsEnd()
        member this.getGeographicMapCellPositionArea() : GeographicMapCellPositionAreaBase = this.getGeographicMapCellPositionArea()
        member this.getHudPaintable() : SelectionHudPaintable = this.getHudPaintable()
        member this.handleCost(jp0: PathFindingLayerInterface) : unit = this.handleCost(jp0)
        member this.getParentLayer() : PathFindingLayerInterface = this.getParentLayer()
        member this.getRTSLayer2LogHelper() : RTSLayer2LogHelper = this.getRTSLayer2LogHelper()
        member this.setTarget(jp0: PathFindingLayerInterface) : unit = this.setTarget(jp0)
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
    interface GroupInterfaceCompositeInterface with
        member this.getGroupInterface() : Group[] = this.getGroupInterface()
    interface DestroyableInterface with
        member this.isDestroyed() : bool = this.isDestroyed()


