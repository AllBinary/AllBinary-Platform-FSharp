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
type PathData =
    [<DefaultValue(false)>] val mutable OFFSET : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : PathData
    static member instance with get() : PathData = (PathData.jclinit(); PathData.jcell_instance) and set (jvalue: PathData) = (PathData.jclinit(); PathData.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathData.jclinitDone then
            PathData.jclinitDone <- true
            PathData.jclinitBody()
    static member private jclinitBody() : unit =
        PathData.jcell_instance <- (new PathData())
        ()
    new () as this =
        {  }
        then
            this.jfields_PathData()
    member this.jfields_PathData() : unit =
        this.OFFSET <- 400
        ()
    
    static member getInstance() : PathData =
        PathData.instance


