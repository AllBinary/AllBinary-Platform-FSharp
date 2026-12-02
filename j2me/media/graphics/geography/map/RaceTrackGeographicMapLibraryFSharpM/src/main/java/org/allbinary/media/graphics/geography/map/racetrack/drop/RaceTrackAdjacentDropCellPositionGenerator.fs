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
type RaceTrackAdjacentDropCellPositionGenerator =
    inherit RaceTrackDropCellPositionGenerator
    [<DefaultValue(false)>] val mutable layerCoveringCellPositionsUtil : LayerCoveringCellPositionsUtil
    [<DefaultValue(false)>] val mutable groupCommonFactory : GroupCommonFactory
    [<DefaultValue(false)>] val mutable surroundingCellPositions : GeographicMapCellPosition[]
    [<DefaultValue(false)>] val mutable hashtable : ABHashtable
    [<DefaultValue(false)>] val mutable geographicMapDirectionUtil : GeographicMapDirectionUtil
    [<DefaultValue(false)>] static val mutable private jcell_SINGLETON : RaceTrackAdjacentDropCellPositionGenerator
    static member SINGLETON with get() : RaceTrackAdjacentDropCellPositionGenerator = (RaceTrackAdjacentDropCellPositionGenerator.jclinit(); RaceTrackAdjacentDropCellPositionGenerator.jcell_SINGLETON) and set (jvalue: RaceTrackAdjacentDropCellPositionGenerator) = (RaceTrackAdjacentDropCellPositionGenerator.jclinit(); RaceTrackAdjacentDropCellPositionGenerator.jcell_SINGLETON <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackAdjacentDropCellPositionGenerator.jclinitDone then
            RaceTrackAdjacentDropCellPositionGenerator.jclinitDone <- true
            RaceTrackAdjacentDropCellPositionGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        RaceTrackAdjacentDropCellPositionGenerator.jcell_SINGLETON <- (new RaceTrackAdjacentDropCellPositionGenerator())
        ()
    member this.jfields_RaceTrackAdjacentDropCellPositionGenerator() : unit =
        this.layerCoveringCellPositionsUtil <- LayerCoveringCellPositionsUtil.getInstance()
        this.groupCommonFactory <- GroupCommonFactory.getInstance()
        this.surroundingCellPositions <- (Array.zeroCreate<GeographicMapCellPosition> (4))
        this.hashtable <- StdUtil.getInstance().createHashtable()
        this.geographicMapDirectionUtil <- GeographicMapDirectionUtil.getInstance()
        ()
    
    static member getInstance() : DropCellPositionGeneratorInterface =
        RaceTrackAdjacentDropCellPositionGenerator.SINGLETON
    
    new () as this =
        { inherit RaceTrackDropCellPositionGenerator() }
        then
            this.jfields_RaceTrackAdjacentDropCellPositionGenerator()
    
    member this.getFirstNonRoadAdjacentCellPosition(column: int, row: int) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let mutable nonRoadGeographicMapCellPosition : GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = this.raceTrackGeographicMap.getGeographicMapCellPositionFactory()
        this.surroundingCellPositions.[0] <- geographicMapCellPositionFactory.getAt(column, (row - 1))
        this.surroundingCellPositions.[1] <- geographicMapCellPositionFactory.getAt(column, (row + 1))
        this.surroundingCellPositions.[2] <- geographicMapCellPositionFactory.getAt((column - 1), row)
        this.surroundingCellPositions.[3] <- geographicMapCellPositionFactory.getAt((column + 1), row)
        let mutable baseRaceTrackGeographicMap : BaseRaceTrackGeographicMap = (box (this.raceTrackGeographicMap) :?> BaseRaceTrackGeographicMap)
        let mutable raceTrackGeographicMapCellTypeFactory : RaceTrackGeographicMapCellTypeFactory = (box (baseRaceTrackGeographicMap.getGeographicMapCellTypeFactory()) :?> RaceTrackGeographicMapCellTypeFactory)
        let mutable geographicMapCellPosition : GeographicMapCellPosition = null
        let mutable raceTrackGeographicMapCellType : RaceTrackGeographicMapCellType = null
        let mutable index : int = this.surroundingCellPositions.Length
        while jflow = 0 && (((index <- index - 1; index)) >= 0) do
            geographicMapCellPosition <- this.surroundingCellPositions.[index]
            raceTrackGeographicMapCellType <- (box (this.raceTrackGeographicMap.getCellTypeAt(geographicMapCellPosition)) :?> RaceTrackGeographicMapCellType)
            if not (raceTrackGeographicMapCellTypeFactory.isPath(raceTrackGeographicMapCellType)) then
                nonRoadGeographicMapCellPosition <- geographicMapCellPosition
                jflow <- 100001
            if jflow = 200001 then jflow <- 0
        if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            jret <- nonRoadGeographicMapCellPosition
            jflow <- 1
        jret
    
    override this.update(allBinaryGameLayerManager: AllBinaryGameLayerManager, geographicMapInterface: BasicGeographicMap) : unit =
        ignore (this.hashtable.put(AllBinaryGameLayerManager.ID, allBinaryGameLayerManager))
        base.update(allBinaryGameLayerManager, geographicMapInterface)
        ()
    
    override this.drop(allBinaryLayerManager: AllBinaryLayerManager, index: int) : unit =
        let mutable jflow = 0
        let mutable geographicMapCellPosition : GeographicMapCellPosition = (box (this.list.get(index)) :?> GeographicMapCellPosition)
        let mutable randomGeographicMapCellPosition : GeographicMapCellPosition = this.getFirstNonRoadAdjacentCellPosition(geographicMapCellPosition.getColumn(), geographicMapCellPosition.getRow())
        if (JR.same(randomGeographicMapCellPosition, null)) then
            jflow <- 1
        if jflow = 0 then
            let mutable dropCellPositionHistory : DropCellPositionHistory = DropCellPositionHistory.getInstance()
            if not (dropCellPositionHistory.isCellPositionWithDrop(geographicMapCellPosition)) then
                let mutable direction : Direction = this.geographicMapDirectionUtil.getDirectionFromCellPositionToAdjacentCellPosition(randomGeographicMapCellPosition, geographicMapCellPosition)
                let mutable objectCanBeNull : obj = this.hashtable.get(this.groupCommonFactory.ID)
                if not (JR.same(objectCanBeNull, null)) then
                    ()
                else
                    ignore (this.hashtable.put(this.groupCommonFactory.ID, BasicGroupFactory.getInstance().NONE_ARRAY))
                ignore (this.hashtable.put(DirectionFactory.getInstance().NAME, direction))
                let mutable point : GPoint = randomGeographicMapCellPosition.getPoint()
                let mutable x : int = point.getX()
                let mutable y : int = point.getY()
                let mutable z : int = point.getZ()
                let mutable layerInterface : AllBinaryLayer = RaceTrackAdjacentDropLayerFactory.getInstance().getRandomInstance().getNextInstance(this.hashtable, x, y, z)
                let mutable baseRaceTrackGeographicMap : BaseRaceTrackGeographicMap = (box (this.raceTrackGeographicMap) :?> BaseRaceTrackGeographicMap)
                let mutable list_ : BasicArrayList = this.layerCoveringCellPositionsUtil.getAll(baseRaceTrackGeographicMap, randomGeographicMapCellPosition, layerInterface, (new BasicArrayListD()))
                if dropCellPositionHistory.anyCellPositionWithDrop(list_) then
                    jflow <- 1
                if jflow = 0 then
                    let mutable geographicMapCellType : GeographicMapCellType = null
                    let mutable index2 : int = list_.size()
                    while jflow = 0 && (((index2 <- index2 - 1; index2)) >= 0) do
                        geographicMapCellType <- this.raceTrackGeographicMap.getCellTypeAt((box (list_.get(index2)) :?> GeographicMapCellPosition))
                        if this.raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellType) then
                            jflow <- 1
                        if jflow = 200002 then jflow <- 0
                    if jflow = 100002 then jflow <- 0
                    if jflow = 0 then
                        dropCellPositionHistory.addAll(list_, layerInterface)
                        allBinaryLayerManager.append(layerInterface)


