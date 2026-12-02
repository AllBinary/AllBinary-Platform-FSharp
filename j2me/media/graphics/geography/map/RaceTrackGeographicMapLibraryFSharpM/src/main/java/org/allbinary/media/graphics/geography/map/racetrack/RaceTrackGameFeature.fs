namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2011 AllBinary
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
type RaceTrackGameFeature =
    inherit GameFeature
    [<DefaultValue(false)>] static val mutable private jcell_MINI_MAP : GameFeature
    static member MINI_MAP with get() : GameFeature = (RaceTrackGameFeature.jclinit(); RaceTrackGameFeature.jcell_MINI_MAP) and set (jvalue: GameFeature) = (RaceTrackGameFeature.jclinit(); RaceTrackGameFeature.jcell_MINI_MAP <- jvalue)
    [<DefaultValue(false)>] static val mutable private jcell_AUTO_FINISH_AI : GameFeature
    static member AUTO_FINISH_AI with get() : GameFeature = (RaceTrackGameFeature.jclinit(); RaceTrackGameFeature.jcell_AUTO_FINISH_AI) and set (jvalue: GameFeature) = (RaceTrackGameFeature.jclinit(); RaceTrackGameFeature.jcell_AUTO_FINISH_AI <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackGameFeature.jclinitDone then
            RaceTrackGameFeature.jclinitDone <- true
            RaceTrackGameFeature.jclinitBody()
    static member private jclinitBody() : unit =
        RaceTrackGameFeature.jcell_MINI_MAP <- (new RaceTrackGameFeature("Mini Map"))
        RaceTrackGameFeature.jcell_AUTO_FINISH_AI <- (new RaceTrackGameFeature("Auto Finish AI"))
        ()
    
    new (name: string) =
        { inherit GameFeature(name) }


