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
type UpgradeSound =
    inherit CompositeSound
    [<DefaultValue(false)>] static val mutable private jcell_soundInterface : Sound
    static member soundInterface with get() : Sound = (UpgradeSound.jclinit(); UpgradeSound.jcell_soundInterface) and set (jvalue: Sound) = (UpgradeSound.jclinit(); UpgradeSound.jcell_soundInterface <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UpgradeSound.jclinitDone then
            UpgradeSound.jclinitDone <- true
            UpgradeSound.jclinitBody()
    static member private jclinitBody() : unit =
        UpgradeSound.jcell_soundInterface <- (new UpgradeSound())
        ()
    
    new () =
        { inherit CompositeSound("resource:/wav/upgrade.wav") }
    
    static member getInstance() : Sound =
        UpgradeSound.soundInterface


