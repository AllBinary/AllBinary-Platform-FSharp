namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
 *  
 * By agreeing to this license you and any business entity you represent are 
 * legally bound to the AllBinary Open License Version 1 legal agreement. 
 *  
 * You may obtain the AllBinary Open License Version 1 legal agreement from 
 * AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
 *  
 * Created By: Travis Berthelot  
 *)

[<AllowNullLiteral>]
type WaypointEventHandler =
    inherit BasicEventHandler
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointEventHandler.jclinitDone then
            WaypointEventHandler.jclinitDone <- true
            WaypointEventHandler.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new () =
        { inherit BasicEventHandler() }
    
    override this.process_(eventObject: AllBinaryEventObject, eventListenerInterface: EventListenerInterface) : unit =
        let mutable waypointEventListenerInterface : WaypointEventListenerInterface = ((box (eventListenerInterface) :?> WaypointEventListenerInterface))
        waypointEventListenerInterface.onWaypointEvent((box (eventObject) :?> RTSLayerEvent))
        ()


