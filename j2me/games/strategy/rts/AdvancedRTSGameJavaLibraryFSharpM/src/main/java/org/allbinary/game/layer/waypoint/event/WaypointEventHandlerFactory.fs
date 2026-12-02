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
type WaypointEventHandlerFactory =
    [<DefaultValue(false)>] static val mutable private jcell_eventHandlerArray : WaypointEventHandler[]
    static member eventHandlerArray with get() : WaypointEventHandler[] = (WaypointEventHandlerFactory.jclinit(); WaypointEventHandlerFactory.jcell_eventHandlerArray) and set (jvalue: WaypointEventHandler[]) = (WaypointEventHandlerFactory.jclinit(); WaypointEventHandlerFactory.jcell_eventHandlerArray <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointEventHandlerFactory.jclinitDone then
            WaypointEventHandlerFactory.jclinitDone <- true
            WaypointEventHandlerFactory.jclinitBody()
    static member private jclinitBody() : unit =
        WaypointEventHandlerFactory.jcell_eventHandlerArray <- ([| (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()); (new WaypointEventHandler()) |] : WaypointEventHandler[])
        ()
    new () =
        {  }
    
    static member getInstance(groupInterface: Group) : WaypointEventHandler =
        let mutable groupId : int = int (groupInterface.getGroupId())
        WaypointEventHandlerFactory.eventHandlerArray.[groupId]
    
    static member removeAll() : unit =
        let mutable index : int = WaypointEventHandlerFactory.eventHandlerArray.Length - 1
        while index >= 0 do
            WaypointEventHandlerFactory.eventHandlerArray.[index].removeAllListeners()
            index <- index - 1


