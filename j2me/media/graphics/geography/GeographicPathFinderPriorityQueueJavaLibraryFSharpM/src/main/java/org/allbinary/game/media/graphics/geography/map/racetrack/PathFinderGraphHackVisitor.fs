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
type PathFinderGraphHackVisitor =
    inherit BasePathFinderGraphVisitor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFinderGraphHackVisitor.jclinitDone then
            PathFinderGraphHackVisitor.jclinitDone <- true
            PathFinderGraphHackVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (geographicMapInterface: BasicGeographicMap, edgeMinimum: int, minPathWeight: int, maxPathWeight: int) =
        { inherit BasePathFinderGraphVisitor(geographicMapInterface, edgeMinimum, minPathWeight, maxPathWeight) }
    
    override this.visit(graph: obj, startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList) : unit =
        this.fixStart(graph, startPathFindingNodeList)
        this.fixEnd(graph, endPathFindingNodeList)
        this.fixOverPassEdges(graph)
        ()
    
    member this.fixStart(graph: obj, startPathFindingNodeList: BasicArrayList) : unit =
        ()
    
    member this.fixEnd(graph: obj, endPathFindingNodeList: BasicArrayList) : unit =
        ()
    
    member this.fixOverPassEdges(graph: obj) : unit =
        ()
    
    override this.fixPath(startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList, pathList: BasicArrayList) : unit =
        ()
    
    member this.removeOverPassEdges(pathList: BasicArrayList) : unit =
        ()
    
    override this.isValid(graphPath: obj) : bool =
        false


