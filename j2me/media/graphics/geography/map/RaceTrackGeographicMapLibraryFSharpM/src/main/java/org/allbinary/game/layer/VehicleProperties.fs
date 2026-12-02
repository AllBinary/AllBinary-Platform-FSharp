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
type VehicleProperties =
    [<DefaultValue(false)>] val mutable velocityProperties : VelocityProperties
    [<DefaultValue(false)>] val mutable vehicleFrictionProperties : VehicleFrictionProperties
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not VehicleProperties.jclinitDone then
            VehicleProperties.jclinitDone <- true
            VehicleProperties.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (velocityProperties: VelocityProperties, vehicleFrictionProperties: VehicleFrictionProperties) as this =
        {  }
        then
            this.jctor1(velocityProperties, vehicleFrictionProperties)
    member this.jctor1(velocityProperties: VelocityProperties, vehicleFrictionProperties: VehicleFrictionProperties) : unit =
        this.velocityProperties <- velocityProperties
        this.vehicleFrictionProperties <- vehicleFrictionProperties
        ()
    
    abstract getVehicleFrictionProperties : unit -> VehicleFrictionProperties
    default this.getVehicleFrictionProperties() : VehicleFrictionProperties =
        this.vehicleFrictionProperties
    
    abstract setVehicleFrictionProperties : vehicleFrictionProperties: VehicleFrictionProperties -> unit
    default this.setVehicleFrictionProperties(vehicleFrictionProperties: VehicleFrictionProperties) : unit =
        this.vehicleFrictionProperties <- vehicleFrictionProperties
    
    abstract getVelocityProperties : unit -> VelocityProperties
    default this.getVelocityProperties() : VelocityProperties =
        this.velocityProperties


