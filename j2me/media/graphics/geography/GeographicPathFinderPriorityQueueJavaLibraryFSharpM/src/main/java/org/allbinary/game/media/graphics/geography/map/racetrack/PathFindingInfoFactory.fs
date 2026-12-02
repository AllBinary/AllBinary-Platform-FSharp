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
type PathFindingInfoFactory =
    inherit BasePathFindingInfoFactory
    [<DefaultValue(false)>] val mutable pathFindingInfo : PathFindingInfo
    [<DefaultValue(false)>] val mutable pathFinder : PathFinder
    [<DefaultValue(false)>] static val mutable private jcell_instance : PathFindingInfoFactory
    static member instance with get() : PathFindingInfoFactory = (PathFindingInfoFactory.jclinit(); PathFindingInfoFactory.jcell_instance) and set (jvalue: PathFindingInfoFactory) = (PathFindingInfoFactory.jclinit(); PathFindingInfoFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jcell_MAX : int
    static member MAX with get() : int = (PathFindingInfoFactory.jclinit(); PathFindingInfoFactory.jcell_MAX) and set (jvalue: int) = (PathFindingInfoFactory.jclinit(); PathFindingInfoFactory.jcell_MAX <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingInfoFactory.jclinitDone then
            PathFindingInfoFactory.jclinitDone <- true
            PathFindingInfoFactory.jclinitBody()
    static member private jclinitBody() : unit =
        PathFindingInfoFactory.jcell_instance <- (new PathFindingInfoFactory())
        PathFindingInfoFactory.jcell_MAX <- 32768
        ()
    
    static member getInstance() : PathFindingInfoFactory =
        PathFindingInfoFactory.instance
    
    static member initMax(max_: int) : unit =
        PathFindingInfoFactory.MAX <- max_
    
    new () as this =
        { inherit BasePathFindingInfoFactory() }
        then
            this.jctor1()
    member this.jctor1() : unit =
        this.pathFindingInfo <- (new PathFindingInfo((new PathFindingNodeCostInfoFactory(PathFindingInfoFactory.MAX)), (new BasicArrayListS(1)), (new BasicArrayListS(1))))
        this.pathFinder <- (new PathFinder())
        ()
    
    override this.getInstancePathFindingInfo(geographicMapInterface: BasicGeographicMap, mapArray: int[][]) : PathFindingInfo =
        let mutable pathFindingInfo : PathFindingInfo = (new PathFindingInfo(this.pathFindingInfo.getPathFindingNodeCostInfoFactoryInterface(), (new BasicArrayListS(1)), (new BasicArrayListS(1))))
        RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance().init()
        this.init(geographicMapInterface, pathFindingInfo, mapArray)
        this.pathFinder.init(geographicMapInterface)
        pathFindingInfo.setPathFinder(this.pathFinder)
        pathFindingInfo
    
    override this.init(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, mapArray: int[][]) : unit =
        base.init(geographicMapInterface, pathFindingInfo, mapArray)
        this.buildPathFindingNodes(geographicMapInterface, pathFindingInfo, mapArray)
        ()
    
    member this.buildPathFindingNodesForCellPosition(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, mapArray: int[][], cellPosition: GeographicMapCellPosition) : unit =
        ()
    
    member this.buildPathFindingNodes(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, mapArray: int[][]) : unit =
        let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable totalColumns : int = allBinaryTiledLayer.getColumns()
        let mutable totalRows : int = allBinaryTiledLayer.getRows()
        let mutable column : int = 0
        while column < totalColumns do
            let mutable row : int = 0
            while row < totalRows do
                this.buildPathFindingNodesForCellPosition(geographicMapInterface, pathFindingInfo, mapArray, geographicMapCellPositionFactory.getAt(column, row))
                row <- row + 1
            column <- column + 1


