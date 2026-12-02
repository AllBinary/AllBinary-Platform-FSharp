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
type RaceTrackFrictionProperties =
    [<DefaultValue(false)>] val mutable ROAD_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] val mutable GROUND_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackFrictionProperties.jclinitDone then
            RaceTrackFrictionProperties.jclinitDone <- true
            RaceTrackFrictionProperties.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (roadFriction: int, groundFriction: int) as this =
        {  }
        then
            this.jctor1(roadFriction, groundFriction)
    member this.jctor1(roadFriction: int, groundFriction: int) : unit =
        this.ROAD_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - roadFriction
        this.GROUND_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - groundFriction
        ()
    
    abstract getRoadFrictionNominator : unit -> int
    default this.getRoadFrictionNominator() : int =
        this.ROAD_FRICTION_NOMINATOR
    
    abstract getGroundFrictionNominator : unit -> int
    default this.getGroundFrictionNominator() : int =
        this.GROUND_FRICTION_NOMINATOR


