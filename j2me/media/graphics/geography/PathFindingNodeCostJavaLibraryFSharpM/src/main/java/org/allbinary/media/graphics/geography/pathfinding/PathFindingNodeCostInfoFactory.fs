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
type PathFindingNodeCostInfoFactory =
    inherit PathFindingNodeCostInfoFactoryBase
    [<DefaultValue(false)>] val mutable pathFindingNodeCostInfoAdjacencyList : PathFindingNodeCostInfo[][]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingNodeCostInfoFactory.jclinitDone then
            PathFindingNodeCostInfoFactory.jclinitDone <- true
            PathFindingNodeCostInfoFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (max_: int) as this =
        { inherit PathFindingNodeCostInfoFactoryBase() }
        then
            this.jctor1(max_)
    member this.jctor1(max_: int) : unit =
        this.pathFindingNodeCostInfoAdjacencyList <- (JR.newArray2<PathFindingNodeCostInfo>(max_, max_))
        ()
    
    override this.create(geographicMapInterface: BasicGeographicMap, goingToGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition, costFromStart: int64, costToEnd: int64) : unit =
        ignore (this.getInstance(goingToGeographicMapCellPosition, geographicMapCellPosition, costFromStart, costToEnd))
        ()
    
    abstract getInstance : goingToGeographicMapCellPosition: GeographicMapCellPosition * geographicMapCellPosition: GeographicMapCellPosition * costFromStart: int64 * costToEnd: int64 -> PathFindingNodeCostInfo
    default this.getInstance(goingToGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition, costFromStart: int64, costToEnd: int64) : PathFindingNodeCostInfo =
        let mutable pathFindingNodeCostInfo : PathFindingNodeCostInfo = this.getInstance(goingToGeographicMapCellPosition, geographicMapCellPosition)
        if (JR.same(pathFindingNodeCostInfo, null)) then
            pathFindingNodeCostInfo <- (new PathFindingNodeCostInfo(costFromStart, costToEnd))
            pathFindingNodeCostInfo.setCalculatedTotalCost()
            this.pathFindingNodeCostInfoAdjacencyList.[geographicMapCellPosition.getId()].[goingToGeographicMapCellPosition.getId()] <- pathFindingNodeCostInfo
        else
            pathFindingNodeCostInfo.setCostFromStart(costFromStart)
            pathFindingNodeCostInfo.setCostToEnd(costToEnd)
            pathFindingNodeCostInfo.setCalculatedTotalCost()
        pathFindingNodeCostInfo
    
    abstract getInstance : goingToFromGeographicMapCellPosition: GeographicMapCellPosition * geographicMapCellPosition: GeographicMapCellPosition -> PathFindingNodeCostInfo
    default this.getInstance(goingToFromGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition) : PathFindingNodeCostInfo =
        this.pathFindingNodeCostInfoAdjacencyList.[geographicMapCellPosition.getId()].[goingToFromGeographicMapCellPosition.getId()]
    
    override this.getTotalCost(geographicMapInterface: BasicGeographicMap, comingFromGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition) : int64 =
        this.getInstance(comingFromGeographicMapCellPosition, geographicMapCellPosition).totalCostP


