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
type SelectBuildingSound =
    inherit CompositeSound
    [<DefaultValue(false)>] static val mutable private jcell_soundInterface : Sound
    static member soundInterface with get() : Sound = (SelectBuildingSound.jclinit(); SelectBuildingSound.jcell_soundInterface) and set (jvalue: Sound) = (SelectBuildingSound.jclinit(); SelectBuildingSound.jcell_soundInterface <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectBuildingSound.jclinitDone then
            SelectBuildingSound.jclinitDone <- true
            SelectBuildingSound.jclinitBody()
    static member private jclinitBody() : unit =
        SelectBuildingSound.jcell_soundInterface <- (new SelectBuildingSound())
        ()
    
    new () =
        { inherit CompositeSound("resource:/wav/select_building.wav") }
    
    static member getInstance() : Sound =
        SelectBuildingSound.soundInterface


