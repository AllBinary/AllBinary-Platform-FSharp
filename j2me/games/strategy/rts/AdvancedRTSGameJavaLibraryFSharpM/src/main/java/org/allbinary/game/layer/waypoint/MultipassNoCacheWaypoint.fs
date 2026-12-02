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
type MultipassNoCacheWaypoint =
    inherit WaypointBase
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable ownerLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not MultipassNoCacheWaypoint.jclinitDone then
            MultipassNoCacheWaypoint.jclinitDone <- true
            MultipassNoCacheWaypoint.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_MultipassNoCacheWaypoint() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new (ownerLayer: PathFindingLayerInterface, sound: Sound) as this =
        { inherit WaypointBase(sound) }
        then
            this.jfields_MultipassNoCacheWaypoint()
            this.jctor1(ownerLayer, sound)
    member this.jctor1(ownerLayer: PathFindingLayerInterface, sound: Sound) : unit =
        ()
        this.ownerLayer <- ownerLayer
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        ()
    
    abstract releaseCachedPaths : unit -> unit
    default this.releaseCachedPaths() : unit =
        ()
    
    override this.getPathFindingInfo(geographicMapCellPosition: GeographicMapCellPosition) : PathFindingInfo =
        let mutable jflow = 0
        let mutable jret : PathFindingInfo = Unchecked.defaultof<PathFindingInfo>
        let mutable startGeographicMapCellPosition : GeographicMapCellPosition = geographicMapCellPosition
        let mutable endGeographicMapCellPosition : GeographicMapCellPosition = this.getEndGeographicMapCellPosition(startGeographicMapCellPosition)
        if (JR.same(endGeographicMapCellPosition, null)) then
            jret <- PathFindingInfo.NULL_PATH_FINDING_INFO
            jflow <- 1
        if jflow = 0 then
            if (JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition)) then
                if this.ownerLayer.shouldHandleStartSameAsEnd() then
                    jret <- PathFindingInfo.NULL_PATH_FINDING_INFO
                    jflow <- 1
                else
                    raise ((new JException((JR.nn("Start should not be End: ") + JR.str(endGeographicMapCellPosition)))))
            if jflow = 0 then
                let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
                let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
                let mutable raceTrackGeographicMap : RaceTrackGeographicMap = (box (geographicMapInterface) :?> RaceTrackGeographicMap)
                let mutable raceTrackGeographicMapCellTypeFactory : GeographicMapCellTypeFactory = raceTrackGeographicMap.getGeographicMapCellTypeFactory()
                let mutable customMapGenerator : CustomMapGenerator = (box (raceTrackGeographicMap.getCustomMapGenerator()) :?> CustomMapGenerator)
                customMapGenerator.copyMapIntoCustomMap()
                let mutable customMapArray : int[][] = customMapGenerator.getCustomMapArray()
                customMapArray.[startGeographicMapCellPosition.getRow()].[startGeographicMapCellPosition.getColumn()] <- raceTrackGeographicMapCellTypeFactory.getStartType()
                customMapArray.[endGeographicMapCellPosition.getRow()].[endGeographicMapCellPosition.getColumn()] <- raceTrackGeographicMapCellTypeFactory.getEndType()
                let mutable pathFindingInfo : PathFindingInfo = PathFindingInfoFactory.getInstance().getInstancePathFindingInfo(raceTrackGeographicMap, customMapArray)
                jret <- pathFindingInfo
                jflow <- 1
        jret
    
    override this.getPathsList(geographicMapCellPosition: GeographicMapCellPosition, pathFindingInfo: PathFindingInfo, multipassState: MultipassState) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        try
            if (JR.same(pathFindingInfo, null)) then
                this.logUtil.putF((JR.nn("pathFindingInfo: ") + JR.str(pathFindingInfo)), this, "getPathsList")
                jret <- BasicArrayListUtil.getInstance().getImmutableInstance()
                jflow <- 1
            if jflow = 0 then
                let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
                let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
                let mutable list_ : BasicArrayList = PathGenerator.getInstance().createN(geographicMapInterface, pathFindingInfo, 2, multipassState)
                if (not (JR.same(list_, null))) && (not (JR.same(list_, BasicArrayListUtil.getInstance().getImmutableInstance()))) then
                    if list_.size() < 1 then
                        raise ((new JException("Path may have been cleared by clearing caching")))
                    jret <- list_
                    jflow <- 1
                if jflow = 0 then
                    jret <- BasicArrayListUtil.getInstance().getImmutableInstance()
                    jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, "getPathsList", e)
                jret <- BasicArrayListUtil.getInstance().getImmutableInstance()
                jflow <- 1
            | _ -> reraise ()
        jret
    
    abstract getEndGeographicMapCellPosition : startGeographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellPosition
    default this.getEndGeographicMapCellPosition(startGeographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let mutable endList : BasicArrayList = this.ownerLayer.getEndGeographicMapCellPositionList()
        let mutable endGeographicMapCellPosition : GeographicMapCellPosition = (box (BasicArrayListUtil.getInstance().getRandom(endList)) :?> GeographicMapCellPosition)
        if (JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition)) then
            let mutable index : int = endList.size() - 1
            while jflow = 0 && (index >= 0) do
                endGeographicMapCellPosition <- (box (endList.get(index)) :?> GeographicMapCellPosition)
                if not (JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition)) then
                    jflow <- 100001
                if jflow = 200001 then jflow <- 0
                if jflow = 0 then index <- index - 1
            if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            jret <- endGeographicMapCellPosition
            jflow <- 1
        jret
    
    override this.onEvent(eventObject: AllBinaryEventObject) : unit =
        ForcedLogUtil.log(EventStrings.getInstance().PERFORMANCE_MESSAGE, this)
        ()
    
    abstract onBuildingEvent : event_: RTSLayerEvent -> unit
    default this.onBuildingEvent(event_: RTSLayerEvent) : unit =
        ()
    
    override this.reset() : unit =
        this.getConnectedWaypointList().clear()
        ()
    
    override this.visit(unitLayer: PathFindingLayerInterface) : unit =
        let mutable jflow = 0
        if unitLayer.getGroupInterface().[0] <> this.ownerLayer.getGroupInterface().[0] then
            jflow <- 1
        if jflow = 0 then
            let mutable size : int = this.getConnectedWaypointList().size()
            if size > 0 then
                let mutable unitWaypointBehavior : UnitWaypointBehavior = (box (unitLayer.getWaypointBehavior()) :?> UnitWaypointBehavior)
                while jflow = 0 && (this.getConnectedWaypointList().size() > 0) do
                    let mutable rtsLayer : CollidableDestroyableDamageableLayer = (box (this.getConnectedWaypointList().get(0)) :?> CollidableDestroyableDamageableLayer)
                    if rtsLayer.isDestroyed() then
                        ignore (this.getConnectedWaypointList().remove(rtsLayer))
                    else
                        unitLayer.handleCost(this.ownerLayer)
                        ignore (unitWaypointBehavior.insertWaypoint(0, rtsLayer))
                        jflow <- 100002
                    if jflow = 200002 then jflow <- 0
                if jflow = 100002 then jflow <- 0
    interface BuildingEventListenerInterface with
        member this.onBuildingEvent(jp0: RTSLayerEvent) : unit = this.onBuildingEvent(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


