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
type LocalPlayerBuildingEventHandler =
    inherit BasicEventHandler
    [<DefaultValue(false)>] static val mutable private jcell_eventHandler : LocalPlayerBuildingEventHandler
    static member eventHandler with get() : LocalPlayerBuildingEventHandler = (LocalPlayerBuildingEventHandler.jclinit(); LocalPlayerBuildingEventHandler.jcell_eventHandler) and set (jvalue: LocalPlayerBuildingEventHandler) = (LocalPlayerBuildingEventHandler.jclinit(); LocalPlayerBuildingEventHandler.jcell_eventHandler <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LocalPlayerBuildingEventHandler.jclinitDone then
            LocalPlayerBuildingEventHandler.jclinitDone <- true
            LocalPlayerBuildingEventHandler.jclinitBody()
    static member private jclinitBody() : unit =
        LocalPlayerBuildingEventHandler.jcell_eventHandler <- (new LocalPlayerBuildingEventHandler())
        ()
    
    new () =
        { inherit BasicEventHandler() }
    
    static member getInstance() : LocalPlayerBuildingEventHandler =
        LocalPlayerBuildingEventHandler.eventHandler
    
    override this.process_(eventObject: AllBinaryEventObject, eventListenerInterface: EventListenerInterface) : unit =
        let mutable buildingEventListenerInterface : BuildingEventListenerInterface = ((box (eventListenerInterface) :?> BuildingEventListenerInterface))
        buildingEventListenerInterface.onBuildingEvent((box (eventObject) :?> RTSLayerEvent))
        ()


