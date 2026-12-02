namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type WaypointRunnableLogHelper =
    [<DefaultValue(false)>] static val mutable private jcell_instance : WaypointRunnableLogHelper
    static member instance with get() : WaypointRunnableLogHelper = (WaypointRunnableLogHelper.jclinit(); WaypointRunnableLogHelper.jcell_instance) and set (jvalue: WaypointRunnableLogHelper) = (WaypointRunnableLogHelper.jclinit(); WaypointRunnableLogHelper.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointRunnableLogHelper.jclinitDone then
            WaypointRunnableLogHelper.jclinitDone <- true
            WaypointRunnableLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        WaypointRunnableLogHelper.jcell_instance <- (new WaypointRunnableLogHelper())
        ()
    new () =
        {  }
    
    static member getInstance() : WaypointRunnableLogHelper =
        WaypointRunnableLogHelper.instance
    
    abstract start : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.start(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        ()
    
    abstract end_ : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.end_(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        ()


