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
type PathFindingNodeCost =
    inherit PathFindingNode
    [<DefaultValue(false)>] val mutable commonSeps : CommonSeps
    [<DefaultValue(false)>] val mutable pathFindingNodeCostInfoP : PathFindingNodeCostInfo
    [<DefaultValue(false)>] static val mutable private jcell_NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY : PathFindingNodeCost[][]
    static member NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY with get() : PathFindingNodeCost[][] = (PathFindingNodeCost.jclinit(); PathFindingNodeCost.jcell_NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY) and set (jvalue: PathFindingNodeCost[][]) = (PathFindingNodeCost.jclinit(); PathFindingNodeCost.jcell_NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingNodeCost.jclinitDone then
            PathFindingNodeCost.jclinitDone <- true
            PathFindingNodeCost.jclinitBody()
    static member private jclinitBody() : unit =
        PathFindingNodeCost.jcell_NULL_PATH_FINDING_NODE_COST_ARRAY_ARRAY <- (JR.newArray2<PathFindingNodeCost>(0, 0))
        ()
    member this.jfields_PathFindingNodeCost() : unit =
        this.commonSeps <- CommonSeps.getInstance()
        ()
    
    new (parent: obj, geographicMapCellPosition: GeographicMapCellPosition, pathFindingNodeCostInfo: PathFindingNodeCostInfo) as this =
        { inherit PathFindingNode(parent, geographicMapCellPosition) }
        then
            this.jfields_PathFindingNodeCost()
            this.jctor1(parent, geographicMapCellPosition, pathFindingNodeCostInfo)
    member this.jctor1(parent: obj, geographicMapCellPosition: GeographicMapCellPosition, pathFindingNodeCostInfo: PathFindingNodeCostInfo) : unit =
        ()
        this.pathFindingNodeCostInfoP <- pathFindingNodeCostInfo
        if (JR.same(this.geographicMapCellPosition, null)) then
            raise ((new JException("No GeographicMapCellPosition")))
        if (JR.same(this.getPathFindingNodeCostInfo(), null)) then
            raise ((new JException("No PathFindingNodeCostInfo")))
        ()
    
    abstract getPathFindingNodeCostInfo : unit -> PathFindingNodeCostInfo
    default this.getPathFindingNodeCostInfo() : PathFindingNodeCostInfo =
        this.pathFindingNodeCostInfoP
    
    abstract setPathFindingNodeCostInfo : pathFindingNodeCostInfo: PathFindingNodeCostInfo -> unit
    default this.setPathFindingNodeCostInfo(pathFindingNodeCostInfo: PathFindingNodeCostInfo) : unit =
        this.pathFindingNodeCostInfoP <- pathFindingNodeCostInfo
    
    abstract compareTo : pathFindingNodeCost: PathFindingNodeCost -> int
    default this.compareTo(pathFindingNodeCost: PathFindingNodeCost) : int =
        this.pathFindingNodeCostInfoP.compareTo(pathFindingNodeCost.pathFindingNodeCostInfoP)
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(JR.getClass(this)))
        ignore (stringBuffer.append(CommonLabels.getInstance().COLON_SEP))
        ignore (stringBuffer.append(this.getPathFindingNodeCostInfo().ToString()))
        ignore (stringBuffer.append(" Path: "))
        ignore (stringBuffer.append(this.geographicMapCellPosition.ToString()))
        let mutable pathFindingNode : PathFindingNode = (box (this.parent) :?> PathFindingNode)
        while not (JR.same(pathFindingNode, null)) do
            ignore (stringBuffer.append(pathFindingNode.geographicMapCellPosition.ToString()))
            ignore (stringBuffer.append(this.commonSeps.SPACE))
            pathFindingNode <- (box (pathFindingNode.parent) :?> PathFindingNode)
        stringBuffer.ToString()
    interface Comparable with
        member this.compareTo(jp0: obj) : int = this.compareTo(jp0 :?> PathFindingNodeCost)


