namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type GeographicMapCellHistoryProgressBase =
    [<DefaultValue(false)>] static val mutable private jcell_instance : GeographicMapCellHistoryProgressBase
    static member instance with get() : GeographicMapCellHistoryProgressBase = (GeographicMapCellHistoryProgressBase.jclinit(); GeographicMapCellHistoryProgressBase.jcell_instance) and set (jvalue: GeographicMapCellHistoryProgressBase) = (GeographicMapCellHistoryProgressBase.jclinit(); GeographicMapCellHistoryProgressBase.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellHistoryProgressBase.jclinitDone then
            GeographicMapCellHistoryProgressBase.jclinitDone <- true
            GeographicMapCellHistoryProgressBase.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapCellHistoryProgressBase.jcell_instance <- (new GeographicMapCellHistoryProgressBase())
        ()
    
    static member getInstance() : GeographicMapCellHistoryProgressBase =
        GeographicMapCellHistoryProgressBase.instance
    
    new () =
        {  }
    
    abstract init : unit -> unit
    default this.init() : unit =
        raise ((new JRuntimeException()))
    
    abstract isAnyProgress : unit -> bool
    default this.isAnyProgress() : bool =
        raise ((new JRuntimeException()))


