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
type PathFinderGraphVisitorBase =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFinderGraphVisitorBase.jclinitDone then
            PathFinderGraphVisitorBase.jclinitDone <- true
            PathFinderGraphVisitorBase.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract visit : graph: obj * startPathFindingNodeList: BasicArrayList * endPathFindingNodeList: BasicArrayList -> unit
    default this.visit(graph: obj, startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList) : unit =
        raise ((new JRuntimeException()))
    
    abstract fixPath : startPathFindingNodeList: BasicArrayList * endPathFindingNodeList: BasicArrayList * pathList: BasicArrayList -> unit
    default this.fixPath(startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList, pathList: BasicArrayList) : unit =
        raise ((new JRuntimeException()))
    
    abstract isValid : graphPath: obj -> bool
    default this.isValid(graphPath: obj) : bool =
        raise ((new JRuntimeException()))
    
    abstract getInvalidReason : graphPath: obj -> string
    default this.getInvalidReason(graphPath: obj) : string =
        raise ((new JRuntimeException()))


