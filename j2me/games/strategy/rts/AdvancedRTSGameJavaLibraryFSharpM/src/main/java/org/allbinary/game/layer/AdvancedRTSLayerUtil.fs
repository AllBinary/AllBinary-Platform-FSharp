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
type AdvancedRTSLayerUtil =
    [<DefaultValue(false)>] static val mutable private jcell_instance : AdvancedRTSLayerUtil
    static member instance with get() : AdvancedRTSLayerUtil = (AdvancedRTSLayerUtil.jclinit(); AdvancedRTSLayerUtil.jcell_instance) and set (jvalue: AdvancedRTSLayerUtil) = (AdvancedRTSLayerUtil.jclinit(); AdvancedRTSLayerUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AdvancedRTSLayerUtil.jclinitDone then
            AdvancedRTSLayerUtil.jclinitDone <- true
            AdvancedRTSLayerUtil.jclinitBody()
    static member private jclinitBody() : unit =
        AdvancedRTSLayerUtil.jcell_instance <- (new AdvancedRTSLayerUtil())
        ()
    new () =
        {  }
    
    static member getInstance() : AdvancedRTSLayerUtil =
        AdvancedRTSLayerUtil.instance
    
    member this.createFakeRTSLayerHashtable(baseRaceTrackGeographicMap: BaseRaceTrackGeographicMap) : ABHashtable =
        let mutable hashtable : ABHashtable = RTSLayerUtil.getInstance().createFakeRTSLayerHashtable(baseRaceTrackGeographicMap)
        ignore (hashtable.put(WorkWaypoint.ID, SmallIntegerSingletonFactory.getInstance().getAt(50)))
        hashtable


