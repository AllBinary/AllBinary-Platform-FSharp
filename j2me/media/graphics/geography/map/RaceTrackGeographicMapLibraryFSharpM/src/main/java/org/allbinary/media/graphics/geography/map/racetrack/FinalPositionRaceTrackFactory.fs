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
type FinalPositionRaceTrackFactory =
    static member FIRST_POSITION : int = 1
    [<DefaultValue(false)>] static val mutable private jcell_index : int
    static member index with get() : int = (FinalPositionRaceTrackFactory.jclinit(); FinalPositionRaceTrackFactory.jcell_index) and set (jvalue: int) = (FinalPositionRaceTrackFactory.jclinit(); FinalPositionRaceTrackFactory.jcell_index <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not FinalPositionRaceTrackFactory.jclinitDone then
            FinalPositionRaceTrackFactory.jclinitDone <- true
            FinalPositionRaceTrackFactory.jclinitBody()
    static member private jclinitBody() : unit =
        FinalPositionRaceTrackFactory.jcell_index <- FinalPositionRaceTrackFactory.FIRST_POSITION
        ()
    
    new () =
        {  }
    
    static member getInstance() : int =
        (let jt = FinalPositionRaceTrackFactory.index in FinalPositionRaceTrackFactory.index <- FinalPositionRaceTrackFactory.index + 1; jt)
    
    static member reset() : unit =
        FinalPositionRaceTrackFactory.index <- FinalPositionRaceTrackFactory.FIRST_POSITION


