namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type CapitalEventHandlerFactory =
    [<DefaultValue(false)>] static val mutable private jcell_capitalEventHandlerArray : CapitalEventHandler[]
    static member capitalEventHandlerArray with get() : CapitalEventHandler[] = (CapitalEventHandlerFactory.jclinit(); CapitalEventHandlerFactory.jcell_capitalEventHandlerArray) and set (jvalue: CapitalEventHandler[]) = (CapitalEventHandlerFactory.jclinit(); CapitalEventHandlerFactory.jcell_capitalEventHandlerArray <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CapitalEventHandlerFactory.jclinitDone then
            CapitalEventHandlerFactory.jclinitDone <- true
            CapitalEventHandlerFactory.jclinitBody()
    static member private jclinitBody() : unit =
        CapitalEventHandlerFactory.jcell_capitalEventHandlerArray <- (Array.zeroCreate<CapitalEventHandler> (10))
        let mutable index : int = CapitalEventHandlerFactory.capitalEventHandlerArray.Length - 1
        while index >= 0 do
            CapitalEventHandlerFactory.capitalEventHandlerArray.[index] <- (new CapitalEventHandler())
            index <- index - 1
        ()
    new () =
        {  }
    
    
    static member getInstance(groupInterface: Group) : CapitalEventHandler =
        let mutable groupId : int = int (groupInterface.getGroupId())
        CapitalEventHandlerFactory.capitalEventHandlerArray.[groupId]
    
    static member removeAll() : unit =
        let mutable index : int = CapitalEventHandlerFactory.capitalEventHandlerArray.Length - 1
        while index >= 0 do
            CapitalEventHandlerFactory.capitalEventHandlerArray.[index].removeAllListeners()
            index <- index - 1


