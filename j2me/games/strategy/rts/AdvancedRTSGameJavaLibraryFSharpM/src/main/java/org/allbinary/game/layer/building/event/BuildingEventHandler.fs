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
type BuildingEventHandler =
    inherit BasicEventHandler
    [<DefaultValue(false)>] static val mutable private jcell_eventHandler : BuildingEventHandler
    static member eventHandler with get() : BuildingEventHandler = (BuildingEventHandler.jclinit(); BuildingEventHandler.jcell_eventHandler) and set (jvalue: BuildingEventHandler) = (BuildingEventHandler.jclinit(); BuildingEventHandler.jcell_eventHandler <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BuildingEventHandler.jclinitDone then
            BuildingEventHandler.jclinitDone <- true
            BuildingEventHandler.jclinitBody()
    static member private jclinitBody() : unit =
        BuildingEventHandler.jcell_eventHandler <- (new BuildingEventHandler())
        ()
    
    new () =
        { inherit BasicEventHandler() }
    
    static member getInstance() : BuildingEventHandler =
        BuildingEventHandler.eventHandler
    
    override this.process_(eventObject: AllBinaryEventObject, eventListenerInterface: EventListenerInterface) : unit =
        let mutable buildingEventListenerInterface : BuildingEventListenerInterface = ((box (eventListenerInterface) :?> BuildingEventListenerInterface))
        buildingEventListenerInterface.onBuildingEvent((box (eventObject) :?> RTSLayerEvent))
        ()


