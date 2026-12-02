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
type RaceTracksPathPrinter =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTracksPathPrinter.jclinitDone then
            RaceTracksPathPrinter.jclinitDone <- true
            RaceTracksPathPrinter.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    member this.printPath(list_: BasicArrayList) : unit =
        let mutable size : int = list_.size()
        let mutable index : int = 0
        while index < size do
            let mutable anyType : obj = list_.get(index)
            PreLogUtil.put((new StringMaker()).append("pathList.add(cellPositionFactory.getInstance").append(anyType.ToString()).append(");").ToString(), this, "printPath")
            index <- index + 1
    
    abstract printPaths : list_: BasicArrayList -> unit
    default this.printPaths(list_: BasicArrayList) : unit =
        let mutable size : int = list_.size()
        let mutable index : int = 0
        while index < size do
            JSystem.out.println((new StringMaker()).append(" Path ").appendint(index).append(CommonLabels.getInstance().COLON_SEP).ToString())
            this.printPath((box (list_.get(index)) :?> BasicArrayList))
            index <- index + 1


