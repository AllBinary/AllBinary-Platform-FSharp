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
type AttackSound =
    inherit CompositeSound
    [<DefaultValue(false)>] static val mutable private jcell_soundInterface : Sound
    static member soundInterface with get() : Sound = (AttackSound.jclinit(); AttackSound.jcell_soundInterface) and set (jvalue: Sound) = (AttackSound.jclinit(); AttackSound.jcell_soundInterface <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AttackSound.jclinitDone then
            AttackSound.jclinitDone <- true
            AttackSound.jclinitBody()
    static member private jclinitBody() : unit =
        AttackSound.jcell_soundInterface <- (new AttackSound())
        ()
    
    new () =
        { inherit CompositeSound("resource:/wav/attack.wav") }
    
    static member getInstance() : Sound =
        AttackSound.soundInterface


