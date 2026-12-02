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
type PathFinder =
    inherit GeographicPathFinderBase
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable basicArrayListUtil : BasicArrayListUtil
    [<DefaultValue(false)>] val mutable mathUtil : MathUtil
    [<DefaultValue(false)>] val mutable openPriorityQueue : ABPriorityQueue
    [<DefaultValue(false)>] val mutable closedSet : ABHashSet
    [<DefaultValue(false)>] val mutable geographicMapInterface : obj
    [<DefaultValue(false)>] val mutable costArray : PathFindingNodeCost[][]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFinder.jclinitDone then
            PathFinder.jclinitDone <- true
            PathFinder.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit GeographicPathFinderBase() }
        then
            this.jfields_PathFinder()
    member this.jfields_PathFinder() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.basicArrayListUtil <- BasicArrayListUtil.getInstance()
        this.mathUtil <- MathUtil.getInstance()
        this.openPriorityQueue <- (new ABPriorityQueue())
        this.closedSet <- (new ABHashSet())
        this.geographicMapInterface <- NullUtil.getInstance().NULL_OBJECT
        this.costArray <- PathFindingNodeCost.NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY
        ()
    
    abstract init : geographicMapInterface: BasicGeographicMap -> unit
    default this.init(geographicMapInterface: BasicGeographicMap) : unit =
        this.geographicMapInterface <- geographicMapInterface
        let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        this.costArray <- (JR.newArray2<PathFindingNodeCost>(tiledLayer.getColumns(), tiledLayer.getRows()))
        let mutable basicGeographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
        let mutable node : PathFindingNodeCost = null
        let mutable sizeX : int = this.costArray.Length
        let mutable sizeY : int = this.costArray.[0].Length
        let mutable column : int = 0
        while column < sizeX do
            let mutable row : int = 0
            while row < sizeY do
                let mutable geographicMapCellType : GeographicMapCellType = geographicMapInterface.getCellTypeAt(basicGeographicMapCellPositionFactory.getAt(column, row))
                let mutable raceTrackGeographicMapCellType : RaceTrackGeographicMapCellType = (box (geographicMapCellType) :?> RaceTrackGeographicMapCellType)
                node <- (new PathFindingNodeCost(NullUtil.getInstance().NULL_OBJECT, basicGeographicMapCellPositionFactory.getAt(column, row), (new PathFindingNodeCostInfo(int64 (raceTrackGeographicMapCellType.getTravelCost()), int64 (-1)))))
                this.costArray.[column].[row] <- node
                row <- row + 1
            column <- column + 1
    
    override this.searchTotalPath(startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList, totalPaths: int) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        try
            jret <- this.search((box (startPathFindingNodeList.get(0)) :?> PathFindingNode), (box (endPathFindingNodeList.get(0)) :?> PathFindingNode))
            jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, "search", e)
                jret <- this.basicArrayListUtil.getImmutableInstance()
                jflow <- 1
            | _ -> reraise ()
        jret
    
    override this.searchTotalPathN(startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList, totalPaths: int, multipassState: MultipassState) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        if multipassState.step = 0 then
            multipassState.step <- multipassState.step + 1
        elif multipassState.step = 1 then
            this.searchStart((box (startPathFindingNodeList.get(0)) :?> PathFindingNode), (box (endPathFindingNodeList.get(0)) :?> PathFindingNode), multipassState)
        elif multipassState.step = 2 then
            jret <- this.searchN((box (startPathFindingNodeList.get(0)) :?> PathFindingNode), (box (endPathFindingNodeList.get(0)) :?> PathFindingNode), multipassState)
            jflow <- 1
        if jflow = 0 then
            jret <- this.basicArrayListUtil.getImmutableInstance()
            jflow <- 1
        jret
    
    abstract search : startPathFindingNode: PathFindingNode * endPathFindingNode: PathFindingNode -> BasicArrayList
    default this.search(startPathFindingNode: PathFindingNode, endPathFindingNode: PathFindingNode) : BasicArrayList =
        let mutable list_ : BasicArrayList = this.findPath(startPathFindingNode.geographicMapCellPosition, endPathFindingNode.geographicMapCellPosition)
        let mutable pathList : BasicArrayList = (new BasicArrayListD())
        ignore (pathList.add(list_))
        pathList
    
    abstract searchStart : startPathFindingNode: PathFindingNode * endPathFindingNode: PathFindingNode * multipassState: MultipassState -> unit
    default this.searchStart(startPathFindingNode: PathFindingNode, endPathFindingNode: PathFindingNode, multipassState: MultipassState) : unit =
        this.findPathStart(startPathFindingNode.geographicMapCellPosition, endPathFindingNode.geographicMapCellPosition, multipassState)
        ()
    
    abstract searchN : startPathFindingNode: PathFindingNode * endPathFindingNode: PathFindingNode * multipassState: MultipassState -> BasicArrayList
    default this.searchN(startPathFindingNode: PathFindingNode, endPathFindingNode: PathFindingNode, multipassState: MultipassState) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        let mutable list_ : BasicArrayList = this.findPathEnd(startPathFindingNode.geographicMapCellPosition, endPathFindingNode.geographicMapCellPosition, multipassState)
        if (JR.same(list_, null)) then
            jret <- this.basicArrayListUtil.getImmutableInstance()
            jflow <- 1
        if jflow = 0 then
            let mutable pathList : BasicArrayList = (new BasicArrayListD())
            ignore (pathList.add(list_))
            multipassState.iteration <- 0
            multipassState.step <- 0
            jret <- pathList
            jflow <- 1
        jret
    
    abstract findPath : start: GeographicMapCellPosition * target: GeographicMapCellPosition -> BasicArrayList
    default this.findPath(start: GeographicMapCellPosition, target: GeographicMapCellPosition) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        this.openPriorityQueue.clear()
        this.closedSet.clear()
        let mutable discoveryCalculation : int64 = 0L
        let mutable node : PathFindingNodeCost = null
        let mutable targetColumn : int = target.getColumn()
        let mutable targetRow : int = target.getRow()
        let mutable sizeX : int = this.costArray.Length
        let mutable sizeY : int = this.costArray.[0].Length
        let mutable column : int = 0
        while column < sizeX do
            let mutable row : int = 0
            while row < sizeY do
                discoveryCalculation <- int64 (this.mathUtil.abs((column - targetColumn))) + int64 (int64 (this.mathUtil.abs((row - targetRow))))
                node <- this.costArray.[column].[row]
                node.pathFindingNodeCostInfoP.totalCostP <- 0L
                node.pathFindingNodeCostInfoP.costToEndP <- discoveryCalculation
                row <- row + 1
            column <- column + 1
        let mutable startNode : PathFindingNodeCost = this.costArray.[start.getColumn()].[start.getRow()]
        ignore (this.openPriorityQueue.add(startNode))
        let mutable geographicMapInterface : BasicGeographicMap = (box (this.geographicMapInterface) :?> BasicGeographicMap)
        let mutable basicGeographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable targetNode : PathFindingNodeCost = this.costArray.[target.getColumn()].[target.getRow()]
        let mutable current : PathFindingNodeCost = null
        let mutable jfirst5 = true
        while jflow = 0 && (jfirst5 || (not (this.openPriorityQueue.isEmpty()))) do
            jfirst5 <- false
            current <- (box (this.openPriorityQueue.poll()) :?> PathFindingNodeCost)
            ignore (this.closedSet.add(current))
            if JR.equals(current, targetNode) then
                jret <- this.extractPath(start, current)
                jflow <- 1
            if jflow = 0 then
                let mutable neighbor : PathFindingNodeCost = null
                let mutable neighborInfo : PathFindingNodeCostInfo = null
                let mutable calculatedCost : int64 = 0L
                let mutable column : int = current.geographicMapCellPosition.getColumn() - 1
                while jflow = 0 && (column < (current.geographicMapCellPosition.getColumn() + 2)) do
                    let mutable row : int = current.geographicMapCellPosition.getRow() - 1
                    while jflow = 0 && (row < (current.geographicMapCellPosition.getRow() + 2)) do
                        if ((((column > 0) && (row > 0)) && (column < allBinaryTiledLayer.getColumns())) && (row < allBinaryTiledLayer.getRows())) && geographicMapInterface.isOnMap(basicGeographicMapCellPositionFactory.getAt(column, row)) then
                            neighbor <- this.costArray.[column].[row]
                            if this.closedSet.contains(neighbor) then
                                jflow <- 200007
                            if jflow = 0 then
                                neighborInfo <- neighbor.pathFindingNodeCostInfoP
                                calculatedCost <- (neighborInfo.costToEndP + neighborInfo.costFromStartP) + current.pathFindingNodeCostInfoP.totalCostP
                                if (calculatedCost < neighborInfo.totalCostP) || (not (this.openPriorityQueue.contains(neighbor))) then
                                    neighborInfo.totalCostP <- calculatedCost
                                    neighbor.parent <- current
                                    if not (this.openPriorityQueue.contains(neighbor)) then
                                        if geographicMapInterface.isOfFourDirections(current.geographicMapCellPosition, neighbor.geographicMapCellPosition) then
                                            ignore (this.openPriorityQueue.add(neighbor))
                        if jflow = 200007 then jflow <- 0
                        if jflow = 0 then row <- row + 1
                    if jflow = 100007 then jflow <- 0
                    if jflow = 200006 then jflow <- 0
                    if jflow = 0 then column <- column + 1
                if jflow = 100006 then jflow <- 0
            if jflow = 200005 then jflow <- 0
        if jflow = 100005 then jflow <- 0
        if jflow = 0 then
            raise ((new JRuntimeException()))
        jret
    
    abstract findPathStart : start: GeographicMapCellPosition * target: GeographicMapCellPosition * multipassState: MultipassState -> unit
    default this.findPathStart(start: GeographicMapCellPosition, target: GeographicMapCellPosition, multipassState: MultipassState) : unit =
        this.openPriorityQueue.clear()
        this.closedSet.clear()
        let mutable discoveryCalculation : int64 = 0L
        let mutable node : PathFindingNodeCost = null
        let mutable targetColumn : int = target.getColumn()
        let mutable targetRow : int = target.getRow()
        let mutable sizeX : int = this.costArray.Length
        let mutable sizeY : int = this.costArray.[0].Length
        let mutable column : int = 0
        while column < sizeX do
            let mutable row : int = 0
            while row < sizeY do
                discoveryCalculation <- int64 (this.mathUtil.abs((column - targetColumn))) + int64 (int64 (this.mathUtil.abs((row - targetRow))))
                node <- this.costArray.[column].[row]
                node.pathFindingNodeCostInfoP.totalCostP <- 0L
                node.pathFindingNodeCostInfoP.costToEndP <- discoveryCalculation
                row <- row + 1
            column <- column + 1
        let mutable startNode : PathFindingNodeCost = this.costArray.[start.getColumn()].[start.getRow()]
        ignore (this.openPriorityQueue.add(startNode))
        multipassState.step <- multipassState.step + 1
    
    abstract findPathEnd : start: GeographicMapCellPosition * target: GeographicMapCellPosition * multipassState: MultipassState -> BasicArrayList
    default this.findPathEnd(start: GeographicMapCellPosition, target: GeographicMapCellPosition, multipassState: MultipassState) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        let mutable geographicMapInterface : BasicGeographicMap = (box (this.geographicMapInterface) :?> BasicGeographicMap)
        let mutable basicGeographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable targetNode : PathFindingNodeCost = this.costArray.[target.getColumn()].[target.getRow()]
        let mutable current : PathFindingNodeCost = null
        let mutable total : int = 0
        let mutable jfirst10 = true
        while jflow = 0 && (jfirst10 || (not (this.openPriorityQueue.isEmpty()))) do
            jfirst10 <- false
            current <- (box (this.openPriorityQueue.poll()) :?> PathFindingNodeCost)
            ignore (this.closedSet.add(current))
            if JR.equals(current, targetNode) then
                jret <- this.extractPath(start, current)
                jflow <- 1
            if jflow = 0 then
                let mutable neighbor : PathFindingNodeCost = null
                let mutable neighborInfo : PathFindingNodeCostInfo = null
                let mutable calculatedCost : int64 = 0L
                let mutable column : int = current.geographicMapCellPosition.getColumn() - 1
                while jflow = 0 && (column < (current.geographicMapCellPosition.getColumn() + 2)) do
                    let mutable row : int = current.geographicMapCellPosition.getRow() - 1
                    while jflow = 0 && (row < (current.geographicMapCellPosition.getRow() + 2)) do
                        if ((((column > 0) && (row > 0)) && (column < allBinaryTiledLayer.getColumns())) && (row < allBinaryTiledLayer.getRows())) && geographicMapInterface.isOnMap(basicGeographicMapCellPositionFactory.getAt(column, row)) then
                            neighbor <- this.costArray.[column].[row]
                            if this.closedSet.contains(neighbor) then
                                jflow <- 200012
                            if jflow = 0 then
                                neighborInfo <- neighbor.pathFindingNodeCostInfoP
                                calculatedCost <- (neighborInfo.costToEndP + neighborInfo.costFromStartP) + current.pathFindingNodeCostInfoP.totalCostP
                                if (calculatedCost < neighborInfo.totalCostP) || (not (this.openPriorityQueue.contains(neighbor))) then
                                    neighborInfo.totalCostP <- calculatedCost
                                    neighbor.parent <- current
                                    if not (this.openPriorityQueue.contains(neighbor)) then
                                        if geographicMapInterface.isOfFourDirections(current.geographicMapCellPosition, neighbor.geographicMapCellPosition) then
                                            ignore (this.openPriorityQueue.add(neighbor))
                        if jflow = 200012 then jflow <- 0
                        if jflow = 0 then row <- row + 1
                    if jflow = 100012 then jflow <- 0
                    if jflow = 200011 then jflow <- 0
                    if jflow = 0 then column <- column + 1
                if jflow = 100011 then jflow <- 0
                if jflow = 0 then
                    total <- total + 1
                    if total > 10 then
                        jret <- this.basicArrayListUtil.getImmutableInstance()
                        jflow <- 1
            if jflow = 200010 then jflow <- 0
        if jflow = 100010 then jflow <- 0
        if jflow = 0 then
            raise ((new JRuntimeException()))
        jret
    
    member this.extractPath(start: GeographicMapCellPosition, current: PathFindingNodeCost) : BasicArrayList =
        let mutable current = current
        let mutable path : BasicArrayList = (new BasicArrayListD())
        while not (JR.same(current.parent, NullUtil.getInstance().NULL_OBJECT)) do
            ignore (path.add(current.geographicMapCellPosition))
            current <- (box (current.parent) :?> PathFindingNodeCost)
        ignore (path.add(start))
        this.basicArrayListUtil.reverse(path)
        path


