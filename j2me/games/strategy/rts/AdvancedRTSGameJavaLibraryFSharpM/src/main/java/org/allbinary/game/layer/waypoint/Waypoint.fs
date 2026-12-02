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
type Waypoint =
    inherit WaypointBase
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable basicArrayListUtil : BasicArrayListUtil
    [<DefaultValue(false)>] val mutable ownerLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] val mutable endList : BasicArrayList
    [<DefaultValue(false)>] val mutable paths : BasicArrayList[][]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not Waypoint.jclinitDone then
            Waypoint.jclinitDone <- true
            Waypoint.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_Waypoint() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.basicArrayListUtil <- BasicArrayListUtil.getInstance()
        this.endList <- this.basicArrayListUtil.getImmutableInstance()
        this.paths <- this.basicArrayListUtil.NULL_ARRAY_OF_ARRAY
        ()
    
    new (ownerLayer: PathFindingLayerInterface, sound: Sound) as this =
        { inherit WaypointBase(sound) }
        then
            this.jfields_Waypoint()
            this.jctor1(ownerLayer, sound)
    member this.jctor1(ownerLayer: PathFindingLayerInterface, sound: Sound) : unit =
        ()
        this.ownerLayer <- ownerLayer
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        if not (JR.same(this.paths, this.basicArrayListUtil.NULL_ARRAY_OF_ARRAY)) then
            raise ((new JRuntimeException()))
        this.endList <- this.ownerLayer.getEndGeographicMapCellPositionList()
        this.paths <- (JR.newArray2<BasicArrayList>(tiledLayer.getColumns(), tiledLayer.getRows()))
        this.clearPaths()
        ()
    
    abstract releaseCachedPaths : unit -> unit
    default this.releaseCachedPaths() : unit =
        let mutable columnIndex : int = this.paths.Length
        while ((columnIndex <- columnIndex - 1; columnIndex)) >= 0 do
            let mutable rowIndex : int = this.paths.Length
            while ((rowIndex <- rowIndex - 1; rowIndex)) >= 0 do
                let mutable pathsList : BasicArrayList = this.paths.[columnIndex].[rowIndex]
                if not (JR.same(pathsList, this.basicArrayListUtil.getImmutableInstance())) then
                    BasicGeographicMapExtractedPathsCacheFactory.getInstance().release(pathsList)
    
    override this.getPathsListFromCacheOnly(geographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        this.paths.[geographicMapCellPosition.getColumn()].[geographicMapCellPosition.getRow()]
    
    override this.getPathsListRunnable(geographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        let mutable pathsList : BasicArrayList = this.paths.[geographicMapCellPosition.getColumn()].[geographicMapCellPosition.getRow()]
        if (JR.same(pathsList, this.basicArrayListUtil.getImmutableInstance())) then
            pathsList <- this.createPaths(geographicMapCellPosition)
            this.paths.[geographicMapCellPosition.getColumn()].[geographicMapCellPosition.getRow()] <- pathsList
        pathsList
    
    abstract getEndGeographicMapCellPosition : startGeographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellPosition
    default this.getEndGeographicMapCellPosition(startGeographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let mutable endGeographicMapCellPosition : GeographicMapCellPosition = (box (this.basicArrayListUtil.getRandom(this.endList)) :?> GeographicMapCellPosition)
        if (JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition)) then
            let mutable index : int = this.endList.size() - 1
            while jflow = 0 && (index >= 0) do
                endGeographicMapCellPosition <- (box (this.endList.get(index)) :?> GeographicMapCellPosition)
                if not (JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition)) then
                    jflow <- 100003
                if jflow = 200003 then jflow <- 0
                if jflow = 0 then index <- index - 1
            if jflow = 100003 then jflow <- 0
        if jflow = 0 then
            jret <- endGeographicMapCellPosition
            jflow <- 1
        jret
    
    member this.createPaths(startGeographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        if this.endList.size() = 0 then
            jret <- this.basicArrayListUtil.getImmutableInstance()
            jflow <- 1
        if jflow = 0 then
            let mutable endGeographicMapCellPosition : GeographicMapCellPosition = this.getEndGeographicMapCellPosition(startGeographicMapCellPosition)
            if (JR.same(endGeographicMapCellPosition, null)) then
                jret <- this.basicArrayListUtil.getImmutableInstance()
                jflow <- 1
            if jflow = 0 then
                if (JR.same(startGeographicMapCellPosition, endGeographicMapCellPosition)) then
                    if this.ownerLayer.shouldHandleStartSameAsEnd() then
                        jret <- this.basicArrayListUtil.getImmutableInstance()
                        jflow <- 1
                    else
                        raise ((new JException((JR.nn("Start should not be End: ") + JR.str(this.endList.size())))))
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
                    let mutable list_ : BasicArrayList = PathGenerator.getInstance().getInstanceNoCache(geographicMapInterface, pathFindingInfo, 2)
                    if list_.size() < 1 then
                        raise ((new JException("Path may have been cleared by clearing caching")))
                    jret <- list_
                    jflow <- 1
        jret
    
    override this.onEvent(eventObject: AllBinaryEventObject) : unit =
        ForcedLogUtil.log(EventStrings.getInstance().PERFORMANCE_MESSAGE, this)
        ()
    
    abstract onBuildingEvent : event_: RTSLayerEvent -> unit
    default this.onBuildingEvent(event_: RTSLayerEvent) : unit =
        this.clearPaths()
        ()
    
    member this.clearPaths() : unit =
        let mutable columnIndex : int = this.paths.Length
        while ((columnIndex <- columnIndex - 1; columnIndex)) >= 0 do
            let mutable rowIndex : int = this.paths.Length
            while ((rowIndex <- rowIndex - 1; rowIndex)) >= 0 do
                this.paths.[columnIndex].[rowIndex] <- this.basicArrayListUtil.getImmutableInstance()
    
    override this.reset() : unit =
        this.getConnectedWaypointList().clear()
        this.releaseCachedPaths()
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
                        jflow <- 100006
                    if jflow = 200006 then jflow <- 0
                if jflow = 100006 then jflow <- 0
    interface BuildingEventListenerInterface with
        member this.onBuildingEvent(jp0: RTSLayerEvent) : unit = this.onBuildingEvent(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


