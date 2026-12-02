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
type BasePathFinderGraphVisitor =
    inherit PathFinderGraphVisitorBase
    [<DefaultValue(false)>] val mutable geographicMapInterface : BasicGeographicMap
    [<DefaultValue(false)>] val mutable edgeMinimum : int
    [<DefaultValue(false)>] val mutable minPathWeight : int
    [<DefaultValue(false)>] val mutable maxPathWeight : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasePathFinderGraphVisitor.jclinitDone then
            BasePathFinderGraphVisitor.jclinitDone <- true
            BasePathFinderGraphVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (geographicMapInterface: BasicGeographicMap, edgeMinimum: int, minPathWeight: int, maxPathWeight: int) as this =
        { inherit PathFinderGraphVisitorBase() }
        then
            this.jctor1(geographicMapInterface, edgeMinimum, minPathWeight, maxPathWeight)
    member this.jctor1(geographicMapInterface: BasicGeographicMap, edgeMinimum: int, minPathWeight: int, maxPathWeight: int) : unit =
        this.geographicMapInterface <- geographicMapInterface
        this.edgeMinimum <- edgeMinimum
        this.minPathWeight <- minPathWeight
        this.maxPathWeight <- maxPathWeight
        ()
    
    override this.visit(graph: obj, startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList) : unit =
        ()
    
    override this.fixPath(startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList, pathList: BasicArrayList) : unit =
        let mutable startPathFindingNode : PathFindingNode = null
        let mutable index : int = startPathFindingNodeList.size() - 1
        while index >= 0 do
            startPathFindingNode <- (box (startPathFindingNodeList.get(index)) :?> PathFindingNode)
            ignore (pathList.remove(startPathFindingNode.geographicMapCellPosition))
            pathList.addAt(0, startPathFindingNode.geographicMapCellPosition)
            index <- index - 1
    
    override this.isValid(graphPath: obj) : bool =
        false
    
    override this.getInvalidReason(graphPath: obj) : string =
        StringUtil.getInstance().EMPTY_STRING


