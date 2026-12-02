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
type DowngradeSound =
    inherit CompositeSound
    [<DefaultValue(false)>] static val mutable private jcell_soundInterface : Sound
    static member soundInterface with get() : Sound = (DowngradeSound.jclinit(); DowngradeSound.jcell_soundInterface) and set (jvalue: Sound) = (DowngradeSound.jclinit(); DowngradeSound.jcell_soundInterface <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not DowngradeSound.jclinitDone then
            DowngradeSound.jclinitDone <- true
            DowngradeSound.jclinitBody()
    static member private jclinitBody() : unit =
        DowngradeSound.jcell_soundInterface <- (new DowngradeSound())
        ()
    
    new () =
        { inherit CompositeSound("resource:/wav/downgrade.wav") }
    
    static member getInstance() : Sound =
        DowngradeSound.soundInterface


