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
type AdvancedRTSGameLayer =
    inherit RTSLayer
    [<DefaultValue(false)>] val mutable shakeListener : ShakeAnimationListener
    [<DefaultValue(false)>] val mutable vibration : AllBinaryVibrationME
    [<DefaultValue(false)>] val mutable duration : int
    [<DefaultValue(false)>] val mutable parentLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] val mutable waypointBehaviorBase : TickableInterface
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AdvancedRTSGameLayer.jclinitDone then
            AdvancedRTSGameLayer.jclinitDone <- true
            AdvancedRTSGameLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_AdvancedRTSGameLayer() : unit =
        this.parentLayer <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        this.waypointBehaviorBase <- NullTickable.getInstance()
        ()
    
    static member createSimulated() : AdvancedRTSGameLayer =
        let mutable nullAnimationInterfaceFactoryInterface : AnimationInterfaceFactoryInterface = NullAnimationFactory.getFactoryInstance()
        let mutable nullIndexedAnimationInterfaceFactoryInterface : AnimationInterfaceFactoryInterface = NullIndexedAnimationFactory.getFactoryInstance()
        (new AdvancedRTSGameLayer(RemoteInfo.REMOTE_INFO, NullPathFindingLayer.NULL_PATH_FINDING_LAYER, AdvancedRTSProperties.createPropertiesSimulated(), GroupFactory.getInstance().NULL_GROUP_ARRAY, StringUtil.getInstance().EMPTY_STRING, StringUtil.getInstance().EMPTY_STRING, Health.NULL_HEALTH, NullRTSFormInputFactory.getInstance(), nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullAnimationInterfaceFactoryInterface, nullIndexedAnimationInterfaceFactoryInterface, NullIndexedAnimationFactory.getFactoryInstance(), RectangleFactory.SINGLETON, 0, 0, (new TileLayerPositionIntoViewPosition())))
    
    new (remoteInfo: RemoteInfo, parentLayer: PathFindingLayerInterface, advancedRTSProperties: AdvancedRTSProperties, groupInterface: Group[], rootName: string, name: string, healthInterface: Health, rtsFormInput: RTSFormInput, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int, viewPosition: ViewPositionBase) as this =
        { inherit RTSLayer(remoteInfo, groupInterface, rootName, name, healthInterface, rtsFormInput, animationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y, viewPosition) }
        then
            this.jfields_AdvancedRTSGameLayer()
            this.jctor1(remoteInfo, parentLayer, advancedRTSProperties, groupInterface, rootName, name, healthInterface, rtsFormInput, animationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y, viewPosition)
    member this.jctor1(remoteInfo: RemoteInfo, parentLayer: PathFindingLayerInterface, advancedRTSProperties: AdvancedRTSProperties, groupInterface: Group[], rootName: string, name: string, healthInterface: Health, rtsFormInput: RTSFormInput, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, emptyAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, baseAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, buildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, verticleBuildAnimationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int, viewPosition: ViewPositionBase) : unit =
        ()
        this.setVisible(false)
        this.setWaypointBehavior((new WaypointBehaviorBase()))
        this.shakeListener <- advancedRTSProperties.shakeListener
        this.vibration <- advancedRTSProperties.vibration
        this.duration <- advancedRTSProperties.duration
        this.setParentLayer(parentLayer)
        ()
    
    override this.updateWaypointBehavior(geographicMapInterface: BasicGeographicMap) : unit =
        base.updateWaypointBehavior(geographicMapInterface)
        this.getWaypointBehavior().getWaypoint().setAllBinaryGameLayerManager(this.allBinaryGameLayerManagerP)
        ()
    
    abstract initVisibility : rtsPlayerLayerInterface: RTSPlayerLayerInterface -> unit
    default this.initVisibility(rtsPlayerLayerInterface: RTSPlayerLayerInterface) : unit =
        let mutable advancedRTSPlayerLayerInterface : AdvancedRTSPlayerLayerInterface = (box (rtsPlayerLayerInterface) :?> AdvancedRTSPlayerLayerInterface)
        if advancedRTSPlayerLayerInterface.isLocalPlayer() || ((JR.same(advancedRTSPlayerLayerInterface.getGameType(), GameTypeFactory.getInstance().BOT))) then
            this.setVisible(true)
        else
            this.setVisible(false)
    
    override this.construct(rtsPlayerLayerInterface: RTSPlayerLayerInterface) : unit =
        base.construct(rtsPlayerLayerInterface)
        this.initVisibility(rtsPlayerLayerInterface)
        BuildingEventHandler.getInstance().addListenerInterface(this.getWaypointBehavior().getWaypoint())
        ()
    
    override this.setDestroyed(destroyed: bool) : unit =
        base.setDestroyed(destroyed)
        if this.isDestroyed() then
            BuildingEventHandler.getInstance().removeListener(this.getWaypointBehavior().getWaypoint())
            BuildingEventHandler.getInstance().removeListener(this)
            DestroyedEventHandler.getInstance().addListener(this)
            RTSLayerUtil.getInstance().destroyAndClear(this.getWaypointBehavior().getOwnedWaypointList())
    
    override this.getParentLayer() : PathFindingLayerInterface =
        this.parentLayer
    
    abstract setParentLayer : parentLayer: PathFindingLayerInterface -> unit
    default this.setParentLayer(parentLayer: PathFindingLayerInterface) : unit =
        this.parentLayer <- parentLayer
    
    override this.getWaypointBehavior() : WaypointBehaviorBase =
        (box (this.waypointBehaviorBase) :?> WaypointBehaviorBase)
    
    abstract setWaypointBehavior : unitWaypointHelper: WaypointBehaviorBase -> unit
    default this.setWaypointBehavior(unitWaypointHelper: WaypointBehaviorBase) : unit =
        this.waypointBehaviorBase <- unitWaypointHelper
    
    override this.getWaypointLogHelper() : WaypointLogHelper =
        this.waypointLogHelperP
    
    override this.getWaypoint2LogHelper() : Waypoint2LogHelper =
        this.waypoint2LogHelperP
    
    override this.getWaypointRunnableLogHelper() : WaypointRunnableLogHelper =
        this.waypointRunnableLogHelperP
    
    override this.shouldAddWaypointFromBuilding() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if not (JR.same(this.parentLayer, NullPathFindingLayer.NULL_PATH_FINDING_LAYER)) then
            let mutable parentAdvancedRTSGameLayer : AdvancedRTSGameLayer = (box (this.parentLayer) :?> AdvancedRTSGameLayer)
            if parentAdvancedRTSGameLayer.getType() <> 1 then
                jret <- true
                jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.isWaypointListEmptyOrOnlyTargets() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.getType() <> 1 then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.buildingChase(allbinaryLayer: AllBinaryLayer, cellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable geographicMapCellPosition : GeographicMapCellPosition = this.getCurrentGeographicMapCellPosition()
        let mutable buildingDirection : Direction = GeographicMapDirectionUtil.getInstance().getDirectionFromCellPositionToAdjacentCellPosition(geographicMapCellPosition, cellPosition)
        let mutable angleInfo : AngleInfo = this.getRotationAnimationInterface().getAngleInfoP()
        let mutable angle : int = FrameUtil.getInstance().adjustAngleToFrameAngle((int (int (angleInfo.getAngle())) + 90))
        let mutable gameKeyEventFactory : GameKeyEventFactory = GameKeyEventFactory.getInstance()
        if (JR.same(buildingDirection, DirectionFactory.getInstance().UP)) then
            this.rtsLayer2LogHelper.buildingAbove(this)
            if (angle > 180) && (angle < 360) then
                this.rtsLayer2LogHelper.buildingChaseLeft(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.LEFT)))
                if angle <= 190 then
                    jret <- true
                    jflow <- 1
            else
                this.rtsLayer2LogHelper.buildingChaseRight(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.RIGHT)))
                if angle >= 170 then
                    jret <- true
                    jflow <- 1
        elif (JR.same(buildingDirection, DirectionFactory.getInstance().DOWN)) then
            this.rtsLayer2LogHelper.buildingDown(this)
            if (angle > 180) && (angle < 360) then
                this.rtsLayer2LogHelper.buildingChaseLeft(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.RIGHT)))
                if angle > 315 then
                    jret <- true
                    jflow <- 1
            else
                this.rtsLayer2LogHelper.buildingChaseRight(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.LEFT)))
                if angle < 45 then
                    jret <- true
                    jflow <- 1
        elif (JR.same(buildingDirection, DirectionFactory.getInstance().LEFT)) then
            this.rtsLayer2LogHelper.buildingLeft()
            if (angle > 90) && (angle < 270) then
                this.rtsLayer2LogHelper.buildingChaseDown(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.LEFT)))
                if angle < 135 then
                    jret <- true
                    jflow <- 1
            else
                this.rtsLayer2LogHelper.buildingChaseUp(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.RIGHT)))
                if angle > 45 then
                    jret <- true
                    jflow <- 1
        elif (JR.same(buildingDirection, DirectionFactory.getInstance().RIGHT)) then
            this.rtsLayer2LogHelper.buildingRight()
            if (angle > 90) && (angle < 270) then
                this.rtsLayer2LogHelper.buildingChaseDown(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.RIGHT)))
                if angle > 225 then
                    jret <- true
                    jflow <- 1
            else
                this.rtsLayer2LogHelper.buildingChaseUp(this, angle)
                ignore (this.getGameKeyEventList().add(gameKeyEventFactory.getInstanceForKey(this, Canvas.LEFT)))
                if (angle < 315) && (angle > 180) then
                    jret <- true
                    jflow <- 1
        else
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.getSurroundingGeographicMapCellPositionList() : BasicArrayList =
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.geographicMapCellPositionAreaBase.update(geographicMapInterface)
        this.geographicMapCellPositionAreaBase.getSurroundingGeographicMapCellPositionList()
    
    override this.setSelected(selected: bool) : unit =
        base.setSelected(selected)
        if this.debug then
            if selected then
                this.waypointLogHelperP <- WaypointSelectedLogHelper.getInstance()
                this.waypoint2LogHelperP <- Waypoint2SelectedLogHelper.getInstance()
                this.waypointRunnableLogHelperP <- WaypointRunnableSelectedLogHelper.getInstance()
            else
                this.waypointLogHelperP <- WaypointLogHelper.getInstance()
                this.waypoint2LogHelperP <- Waypoint2LogHelper.getInstance()
                this.waypointRunnableLogHelperP <- WaypointRunnableLogHelper.getInstance()
    
    override this.onDestroyed(destroyedEvent: DestroyedEvent) : unit =
        try
            let mutable layerInterface : AllBinaryLayer = destroyedEvent.getLayerInterface()
            if (JR.same(layerInterface, this)) then
                DestroyedEventHandler.getInstance().removeListener(this)
                let mutable waypoint : WaypointBase = (box (this.getWaypointBehavior().getWaypoint()) :?> WaypointBase)
                waypoint.reset()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "onDestroyed", e)
            | _ -> reraise ()
    interface DestroyedEventListenerInterface with
        member this.onDestroyed(jp0: DestroyedEvent) : unit = this.onDestroyed(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


