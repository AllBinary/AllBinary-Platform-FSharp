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
type PathGenerator =
    [<DefaultValue(false)>] static val mutable private jcell_SINGLETON : PathGenerator
    static member SINGLETON with get() : PathGenerator = (PathGenerator.jclinit(); PathGenerator.jcell_SINGLETON) and set (jvalue: PathGenerator) = (PathGenerator.jclinit(); PathGenerator.jcell_SINGLETON <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathGenerator.jclinitDone then
            PathGenerator.jclinitDone <- true
            PathGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        PathGenerator.jcell_SINGLETON <- (new PathGenerator())
        ()
    
    static member getInstance() : PathGenerator =
        PathGenerator.SINGLETON
    
    new () =
        {  }
    
    abstract init : geographicMapInterface: obj * totalPaths: int -> unit
    default this.init(geographicMapInterface: obj, totalPaths: int) : unit =
        ()
    
    abstract getInstanceNoCache : geographicMapInterface: BasicGeographicMap * pathFindingInfo: PathFindingInfo * totalPaths: int -> BasicArrayList
    default this.getInstanceNoCache(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, totalPaths: int) : BasicArrayList =
        let mutable geographicMapCellPositionBasicArrayList : BasicArrayList = this.create(geographicMapInterface, pathFindingInfo, totalPaths)
        geographicMapCellPositionBasicArrayList
    
    abstract createList : geographicMapInterface: BasicGeographicMap * geographicMapCellHistory: GeographicMapCellHistory * pathFindingInfo: PathFindingInfo * totalPaths: int -> BasicArrayList
    default this.createList(geographicMapInterface: BasicGeographicMap, geographicMapCellHistory: GeographicMapCellHistory, pathFindingInfo: PathFindingInfo, totalPaths: int) : BasicArrayList =
        raise ((new JRuntimeException()))
    
    member this.create(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, totalPaths: int) : BasicArrayList =
        let mutable startPathFindingNodeList : BasicArrayList = pathFindingInfo.getStartPathFindingNodeList()
        let mutable endPathFindingNodeList : BasicArrayList = pathFindingInfo.getEndPathFindingNodeList()
        let mutable geographicPathFinderInterface : GeographicPathFinderBase = pathFindingInfo.getPathFinder()
        let mutable geographicMapCellPositionBasicArrayList : BasicArrayList = geographicPathFinderInterface.searchTotalPath(startPathFindingNodeList, endPathFindingNodeList, totalPaths)
        geographicMapCellPositionBasicArrayList
    
    abstract createN : geographicMapInterface: BasicGeographicMap * pathFindingInfo: PathFindingInfo * totalPaths: int * multipassState: MultipassState -> BasicArrayList
    default this.createN(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, totalPaths: int, multipassState: MultipassState) : BasicArrayList =
        let mutable startPathFindingNodeList : BasicArrayList = pathFindingInfo.getStartPathFindingNodeList()
        let mutable endPathFindingNodeList : BasicArrayList = pathFindingInfo.getEndPathFindingNodeList()
        let mutable geographicPathFinderInterface : GeographicPathFinderBase = pathFindingInfo.getPathFinder()
        let mutable geographicMapCellPositionBasicArrayList : BasicArrayList = geographicPathFinderInterface.searchTotalPathN(startPathFindingNodeList, endPathFindingNodeList, totalPaths, multipassState)
        geographicMapCellPositionBasicArrayList
    
    member this.isValid(pathList: BasicArrayList, geographicMapCellHistory: GeographicMapCellHistory) : bool =
        raise ((new JRuntimeException()))
    interface PathGeneratorInterface with
        member this.createList(jp0: BasicGeographicMap, jp1: GeographicMapCellHistory, jp2: PathFindingInfo, jp3: int) : BasicArrayList = this.createList(jp0, jp1, jp2, jp3)


