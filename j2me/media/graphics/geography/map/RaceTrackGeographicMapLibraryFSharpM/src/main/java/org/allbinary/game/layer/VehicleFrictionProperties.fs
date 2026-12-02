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
type VehicleFrictionProperties =
    inherit FrictionProperties
    [<DefaultValue(false)>] val mutable TIRE_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] val mutable BRAKE_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] val mutable AIR_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] val mutable CRASH_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not VehicleFrictionProperties.jclinitDone then
            VehicleFrictionProperties.jclinitDone <- true
            VehicleFrictionProperties.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (tireFriction: int, brakeFriction: int, airFriction: int, crashFriction: int) as this =
        { inherit FrictionProperties() }
        then
            this.jctor1(tireFriction, brakeFriction, airFriction, crashFriction)
    member this.jctor1(tireFriction: int, brakeFriction: int, airFriction: int, crashFriction: int) : unit =
        this.TIRE_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - tireFriction
        this.BRAKE_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - brakeFriction
        this.AIR_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - airFriction
        this.CRASH_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - crashFriction
        ()
    
    abstract getTireFrictionNominator : unit -> int
    default this.getTireFrictionNominator() : int =
        this.TIRE_FRICTION_NOMINATOR
    
    abstract getBrakeFrictionNominator : unit -> int
    default this.getBrakeFrictionNominator() : int =
        this.BRAKE_FRICTION_NOMINATOR
    
    abstract getAirFrictionNominator : unit -> int
    default this.getAirFrictionNominator() : int =
        this.AIR_FRICTION_NOMINATOR
    
    abstract getCrashFrictionNominator : unit -> int
    default this.getCrashFrictionNominator() : int =
        this.CRASH_FRICTION_NOMINATOR


