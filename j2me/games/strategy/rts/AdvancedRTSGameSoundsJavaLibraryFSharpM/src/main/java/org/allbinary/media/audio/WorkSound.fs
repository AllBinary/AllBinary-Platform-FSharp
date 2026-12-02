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
type WorkSound =
    inherit CompositeSound
    [<DefaultValue(false)>] static val mutable private jcell_soundInterface : Sound
    static member soundInterface with get() : Sound = (WorkSound.jclinit(); WorkSound.jcell_soundInterface) and set (jvalue: Sound) = (WorkSound.jclinit(); WorkSound.jcell_soundInterface <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WorkSound.jclinitDone then
            WorkSound.jclinitDone <- true
            WorkSound.jclinitBody()
    static member private jclinitBody() : unit =
        WorkSound.jcell_soundInterface <- (new WorkSound())
        ()
    
    new () =
        { inherit CompositeSound("resource:/wav/work.wav") }
    
    static member getInstance() : Sound =
        WorkSound.soundInterface


