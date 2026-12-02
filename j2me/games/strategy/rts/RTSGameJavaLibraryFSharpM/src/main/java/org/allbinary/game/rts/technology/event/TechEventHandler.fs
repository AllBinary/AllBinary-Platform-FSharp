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
type TechEventHandler =
    inherit BasicEventHandler
    [<DefaultValue(false)>] static val mutable private jcell_eventHandler : TechEventHandler
    static member eventHandler with get() : TechEventHandler = (TechEventHandler.jclinit(); TechEventHandler.jcell_eventHandler) and set (jvalue: TechEventHandler) = (TechEventHandler.jclinit(); TechEventHandler.jcell_eventHandler <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TechEventHandler.jclinitDone then
            TechEventHandler.jclinitDone <- true
            TechEventHandler.jclinitBody()
    static member private jclinitBody() : unit =
        TechEventHandler.jcell_eventHandler <- (new TechEventHandler())
        ()
    
    new () =
        { inherit BasicEventHandler() }
    
    static member getInstance() : TechEventHandler =
        TechEventHandler.eventHandler
    
    override this.process_(eventObject: AllBinaryEventObject, eventListenerInterface: EventListenerInterface) : unit =
        let mutable techEventListenerInterface : TechEventListenerInterface = ((box (eventListenerInterface) :?> TechEventListenerInterface))
        techEventListenerInterface.onTechEvent(eventObject)
        ()


