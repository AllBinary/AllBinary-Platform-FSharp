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
type NullJ2SEControl =
    inherit SampledControl
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullJ2SEControl.jclinitDone then
            NullJ2SEControl.jclinitDone <- true
            NullJ2SEControl.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (type_: Type) =
        { inherit SampledControl(type_) }


