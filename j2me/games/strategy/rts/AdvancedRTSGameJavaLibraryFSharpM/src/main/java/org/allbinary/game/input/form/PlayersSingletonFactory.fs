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
type PlayersSingletonFactory =
    [<DefaultValue(false)>] static val mutable private jcell_total : int
    static member total with get() : int = (PlayersSingletonFactory.jclinit(); PlayersSingletonFactory.jcell_total) and set (jvalue: int) = (PlayersSingletonFactory.jclinit(); PlayersSingletonFactory.jcell_total <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PlayersSingletonFactory.jclinitDone then
            PlayersSingletonFactory.jclinitDone <- true
            PlayersSingletonFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }


