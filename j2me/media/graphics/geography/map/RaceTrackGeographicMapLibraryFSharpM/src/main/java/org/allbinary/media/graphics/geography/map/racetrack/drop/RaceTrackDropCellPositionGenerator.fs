namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2011 AllBinary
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
type RaceTrackDropCellPositionGenerator =
    inherit BaseDropCellPositionGenerator
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable timeDelayHelper : TimeDelayHelper
    [<DefaultValue(false)>] val mutable STRAIGHTAWAY : int
    [<DefaultValue(false)>] val mutable raceTrackGeographicMap : RaceTrackGeographicMapInterface
    [<DefaultValue(false)>] val mutable raceTrackGeographicMapCellTypeFactory : GeographicMapCellTypeFactory
    [<DefaultValue(false)>] val mutable basicArrayListUtil : BasicArrayListUtil
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackDropCellPositionGenerator.jclinitDone then
            RaceTrackDropCellPositionGenerator.jclinitDone <- true
            RaceTrackDropCellPositionGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RaceTrackDropCellPositionGenerator() : unit =
        this.list <- (new BasicArrayListD())
        this.STRAIGHTAWAY <- 4
        this.raceTrackGeographicMap <- NullRaceTrackGeographicMap.NULL_RACE_TRACK_GEOGRAPHIC_MAP
        this.raceTrackGeographicMapCellTypeFactory <- GeographicMapCellTypeFactory.getInstance()
        this.basicArrayListUtil <- BasicArrayListUtil.getInstance()
        ()
    
    new () as this =
        { inherit BaseDropCellPositionGenerator() }
        then
            this.jfields_RaceTrackDropCellPositionGenerator()
            this.jctor1()
    member this.jctor1() : unit =
        this.timeDelayHelper <- (new TimeDelayHelper(10000))
        ()
    
    member this.init() : unit =
        this.list.clear()
        ()
    
    override this.isDropAllowedAt(geographicMapCellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable raceTrackGeographicMapCellType : RaceTrackGeographicMapCellType = (box (this.raceTrackGeographicMap.getCellTypeAt(geographicMapCellPosition)) :?> RaceTrackGeographicMapCellType)
        let mutable raceTrackGeographicMapCellTypeFactory : RaceTrackGeographicMapCellTypeFactory = (box (this.raceTrackGeographicMapCellTypeFactory) :?> RaceTrackGeographicMapCellTypeFactory)
        if ((JR.same(raceTrackGeographicMapCellType, raceTrackGeographicMapCellTypeFactory.HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE))) || ((JR.same(raceTrackGeographicMapCellType, raceTrackGeographicMapCellTypeFactory.VERTICAL_STRAIGHT_ROAD_CELL_TYPE))) then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.update(allBinaryGameLayerManager: AllBinaryGameLayerManager, geographicMapInterface: BasicGeographicMap) : unit =
        let mutable jflow = 0
        this.init()
        let mutable baseRaceTrackGeographicMap : BaseRaceTrackGeographicMap = (box (geographicMapInterface) :?> BaseRaceTrackGeographicMap)
        this.raceTrackGeographicMap <- baseRaceTrackGeographicMap
        this.raceTrackGeographicMapCellTypeFactory <- (box (baseRaceTrackGeographicMap.getGeographicMapCellTypeFactory()) :?> RaceTrackGeographicMapCellTypeFactory)
        let mutable roadGeographicMapCellHistory : GeographicMapCellHistory = RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance()
        let mutable trackedList : BasicArrayList = roadGeographicMapCellHistory.getTracked()
        let mutable geographicMapCellPosition : GeographicMapCellPosition = null
        let mutable lastIndex : int = trackedList.size() - 1
        let mutable total : int = 0
        let mutable ahead : int = 0
        let mutable index : int = lastIndex
        while jflow = 0 && (index > 0) do
            geographicMapCellPosition <- (box (trackedList.get(index)) :?> GeographicMapCellPosition)
            total <- 0
            ahead <- index
            while jflow = 0 && (this.isDropAllowedAt((box (trackedList.get(ahead)) :?> GeographicMapCellPosition))) do
                total <- total + 1
                if total > this.STRAIGHTAWAY then
                    ignore (this.list.add(geographicMapCellPosition))
                    jflow <- 100002
                if jflow = 0 then
                    ahead <- ahead + 1
                    if ahead > lastIndex then
                        jflow <- 100002
                if jflow = 200002 then jflow <- 0
            if jflow = 100002 then jflow <- 0
            if jflow = 200001 then jflow <- 0
            if jflow = 0 then index <- index - 1
        if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            let mutable size : int = this.list.size()
            let mutable index : int = size - 1
            while index >= 0 do
                this.drop(allBinaryGameLayerManager, index)
                index <- index - 1
    
    override this.processTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        if this.timeDelayHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().startTime) then
            let mutable index : int = this.basicArrayListUtil.getRandomIndex(this.list)
            this.drop(allBinaryLayerManager, index)
    
    abstract drop : allBinaryLayerManager: AllBinaryLayerManager * index: int -> unit
    default this.drop(allBinaryLayerManager: AllBinaryLayerManager, index: int) : unit =
        raise ((new JException(CommonStrings.getInstance().NOT_IMPLEMENTED)))


