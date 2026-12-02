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
type PathFindingInfo =
    [<DefaultValue(false)>] val mutable pathFinder : GeographicPathFinderBase
    [<DefaultValue(false)>] val mutable startPathFindingNodeList : BasicArrayList
    [<DefaultValue(false)>] val mutable endPathFindingNodeList : BasicArrayList
    [<DefaultValue(false)>] val mutable pathFindingNodeCostInfoFactoryInterface : PathFindingNodeCostInfoFactoryBase
    [<DefaultValue(false)>] static val mutable private jcell_NULL_PATH_FINDING_INFO : PathFindingInfo
    static member NULL_PATH_FINDING_INFO with get() : PathFindingInfo = (PathFindingInfo.jclinit(); PathFindingInfo.jcell_NULL_PATH_FINDING_INFO) and set (jvalue: PathFindingInfo) = (PathFindingInfo.jclinit(); PathFindingInfo.jcell_NULL_PATH_FINDING_INFO <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingInfo.jclinitDone then
            PathFindingInfo.jclinitDone <- true
            PathFindingInfo.jclinitBody()
    static member private jclinitBody() : unit =
        PathFindingInfo.jcell_NULL_PATH_FINDING_INFO <- (new PathFindingInfo(PathFindingNodeCostInfoFactoryBase.NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE, BasicArrayListUtil.getInstance().getImmutableInstance(), BasicArrayListUtil.getInstance().getImmutableInstance()))
        ()
    member this.jfields_PathFindingInfo() : unit =
        this.pathFinder <- GeographicPathFinderBase.NULL_GEOGRAPHIC_PATH_FINDER_BASE
        ()
    
    new (pathFindingNodeCostInfoFactoryInterface: PathFindingNodeCostInfoFactoryBase, startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList) as this =
        {  }
        then
            this.jfields_PathFindingInfo()
            this.jctor1(pathFindingNodeCostInfoFactoryInterface, startPathFindingNodeList, endPathFindingNodeList)
    member this.jctor1(pathFindingNodeCostInfoFactoryInterface: PathFindingNodeCostInfoFactoryBase, startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList) : unit =
        this.pathFindingNodeCostInfoFactoryInterface <- pathFindingNodeCostInfoFactoryInterface
        this.startPathFindingNodeList <- startPathFindingNodeList
        this.endPathFindingNodeList <- endPathFindingNodeList
        ()
    
    abstract getStartPathFindingNodeList : unit -> BasicArrayList
    default this.getStartPathFindingNodeList() : BasicArrayList =
        this.startPathFindingNodeList
    
    abstract getEndPathFindingNodeList : unit -> BasicArrayList
    default this.getEndPathFindingNodeList() : BasicArrayList =
        this.endPathFindingNodeList
    
    abstract getPathFinder : unit -> GeographicPathFinderBase
    default this.getPathFinder() : GeographicPathFinderBase =
        this.pathFinder
    
    abstract addStartPathFindingNode : startPathFindingNode: PathFindingNode -> unit
    default this.addStartPathFindingNode(startPathFindingNode: PathFindingNode) : unit =
        ignore (this.startPathFindingNodeList.add(startPathFindingNode))
        ()
    
    abstract addEndPathFindingNode : endPathFindingNode: PathFindingNode -> unit
    default this.addEndPathFindingNode(endPathFindingNode: PathFindingNode) : unit =
        ignore (this.endPathFindingNodeList.add(endPathFindingNode))
        ()
    
    abstract setPathFinder : pathFinder: GeographicPathFinderBase -> unit
    default this.setPathFinder(pathFinder: GeographicPathFinderBase) : unit =
        this.pathFinder <- pathFinder
    
    abstract getPathFindingNodeCostInfoFactoryInterface : unit -> PathFindingNodeCostInfoFactoryBase
    default this.getPathFindingNodeCostInfoFactoryInterface() : PathFindingNodeCostInfoFactoryBase =
        this.pathFindingNodeCostInfoFactoryInterface
    interface PathFindingInfoInterface with
        member this.getStartPathFindingNodeList() : BasicArrayList = this.getStartPathFindingNodeList()
        member this.getEndPathFindingNodeList() : BasicArrayList = this.getEndPathFindingNodeList()
        member this.getPathFinder() : GeographicPathFinderBase = this.getPathFinder()


