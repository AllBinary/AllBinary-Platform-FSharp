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
type CollidableVehicleBehavior =
    inherit CollidableDestroyableDamageableBehavior
    [<DefaultValue(false)>] val mutable totalImpactVelocity : int64
    [<DefaultValue(false)>] val mutable halfImpactVelocityX : int64
    [<DefaultValue(false)>] val mutable halfImpactVelocityY : int64
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CollidableVehicleBehavior.jclinitDone then
            CollidableVehicleBehavior.jclinitDone <- true
            CollidableVehicleBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_CollidableVehicleBehavior() : unit =
        this.totalImpactVelocity <- 0L
        ()
    
    new (collidable: bool) as this =
        { inherit CollidableDestroyableDamageableBehavior(collidable) }
        then
            this.jfields_CollidableVehicleBehavior()
    
    override this.collide(ownerLayer: CollidableCompositeLayer, collidableInterfaceCompositeInterface: CollidableCompositeLayer) : unit =
        let mutable collisionTypeFactory : CollisionTypeFactory = CollisionTypeFactory.getInstance()
        let mutable collisionType : CollisionType = collidableInterfaceCompositeInterface.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        if (JR.same(collisionType, collisionTypeFactory.PICKUP)) then
            let mutable collidableDestroyableDamageableLayer : CollidableDestroyableDamageableLayer = ((box (ownerLayer) :?> CollidableDestroyableDamageableLayer))
            collidableDestroyableDamageableLayer.getPickupBehavior().doPickupLayer((box (collidableInterfaceCompositeInterface) :?> PickedUpLayerInterface))
        elif (JR.same(collisionType, collisionTypeFactory.COLLISION)) then
            base.collide(ownerLayer, collidableInterfaceCompositeInterface)
        else
            this.collideVehicle(ownerLayer, (box (collidableInterfaceCompositeInterface) :?> VehiclePropertiesCompositeInterface))
    
    override this.collideInterface(ownerLayer: CollidableCompositeLayer, collidableInterfaceCompositeInterface: CollidableInterfaceCompositeInterface) : unit =
        ForcedLogUtil.log("Don't Use Interface Version It Is Slower", this)
        ()
    
    abstract collideVehicle : ownerLayer: CollidableCompositeLayer * vehiclePropertiesCompositeInterface: VehiclePropertiesCompositeInterface -> unit
    default this.collideVehicle(ownerLayer: CollidableCompositeLayer, vehiclePropertiesCompositeInterface: VehiclePropertiesCompositeInterface) : unit =
        let mutable ownerVehicleLayerInterface : VehiclePropertiesCompositeInterface = ((box (ownerLayer) :?> VehiclePropertiesCompositeInterface))
        let mutable ownerVehicleProperties : VehicleProperties = ownerVehicleLayerInterface.getVehicleProperties()
        let mutable vehicleProperties : VehicleProperties = vehiclePropertiesCompositeInterface.getVehicleProperties()
        let mutable impactVelocityX : int64 = ownerVehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().getUnscaled() - vehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().getUnscaled()
        let mutable impactVelocityY : int64 = ownerVehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().getUnscaled() - vehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().getUnscaled()
        if impactVelocityX <> 0L then
            this.halfImpactVelocityX <- (impactVelocityX >>> 1)
            ignore (ownerVehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().addlong(this.halfImpactVelocityX))
            ignore (vehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().addlong(this.halfImpactVelocityX))
        else
            ()
        if impactVelocityY <> 0L then
            this.halfImpactVelocityY <- (impactVelocityY >>> 1)
            ignore (ownerVehicleProperties.getVelocityProperties().getVelocityYBasicDecimalP().addlong(this.halfImpactVelocityY))
            ignore (vehicleProperties.getVelocityProperties().getVelocityXBasicDecimalP().addlong(this.halfImpactVelocityY))
        else
            ()
        this.collideFriction(ownerVehicleLayerInterface)
        this.collideFriction(vehiclePropertiesCompositeInterface)
        this.totalImpactVelocity <- impactVelocityX + impactVelocityY
    
    member this.collideFriction(vehiclePropertiesCompositeInterface: VehiclePropertiesCompositeInterface) : unit =
        let mutable vehicleFrictionProperties : VehicleFrictionProperties = vehiclePropertiesCompositeInterface.getVehicleProperties().getVehicleFrictionProperties()
        vehiclePropertiesCompositeInterface.getVehicleProperties().getVehicleFrictionProperties().friction(vehiclePropertiesCompositeInterface.getVehicleProperties().getVelocityProperties(), vehicleFrictionProperties.getCrashFrictionNominator())
        ()


