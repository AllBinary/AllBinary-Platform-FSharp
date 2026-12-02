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
type SensorActionFactory =
    [<DefaultValue(false)>] val mutable ATTACK : SensorAction
    [<DefaultValue(false)>] val mutable EVADE : SensorAction
    [<DefaultValue(false)>] static val mutable private jcell_instance : SensorActionFactory
    static member instance with get() : SensorActionFactory = (SensorActionFactory.jclinit(); SensorActionFactory.jcell_instance) and set (jvalue: SensorActionFactory) = (SensorActionFactory.jclinit(); SensorActionFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SensorActionFactory.jclinitDone then
            SensorActionFactory.jclinitDone <- true
            SensorActionFactory.jclinitBody()
    static member private jclinitBody() : unit =
        SensorActionFactory.jcell_instance <- (new SensorActionFactory())
        ()
    member this.jfields_SensorActionFactory() : unit =
        this.ATTACK <- (new SensorAction("Attack"))
        this.EVADE <- (new SensorAction("Evade"))
        ()
    
    static member getInstance() : SensorActionFactory =
        SensorActionFactory.instance
    
    new () as this =
        {  }
        then
            this.jfields_SensorActionFactory()


