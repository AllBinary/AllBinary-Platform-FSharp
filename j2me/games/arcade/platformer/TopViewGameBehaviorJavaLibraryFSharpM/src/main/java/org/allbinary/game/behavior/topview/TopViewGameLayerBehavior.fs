namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type TopViewGameLayerBehavior =
    inherit GameLayerBehavior
    [<DefaultValue(false)>] val mutable maxGravityActionIndex : int
    [<DefaultValue(false)>] val mutable isJumpAction : bool
    [<DefaultValue(false)>] val mutable isJumpOver : bool
    [<DefaultValue(false)>] val mutable isFallingWithoutJumpAttempt : bool
    [<DefaultValue(false)>] val mutable gravityActionIndex : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TopViewGameLayerBehavior.jclinitDone then
            TopViewGameLayerBehavior.jclinitDone <- true
            TopViewGameLayerBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_TopViewGameLayerBehavior() : unit =
        this.isJumpAction <- true
        this.isJumpOver <- false
        this.isFallingWithoutJumpAttempt <- false
        this.gravityActionIndex <- 0
        ()
    
    new (maxGravityActionIndex: int) as this =
        { inherit GameLayerBehavior() }
        then
            this.jfields_TopViewGameLayerBehavior()
            this.jctor1(maxGravityActionIndex)
    member this.jctor1(maxGravityActionIndex: int) : unit =
        this.maxGravityActionIndex <- maxGravityActionIndex
        ()
    
    abstract gravity : unit -> unit
    default this.gravity() : unit =
        if this.gravityActionIndex = 0 then
            this.gravityActionIndex <- this.gravityActionIndex + 1
            this.isFallingWithoutJumpAttempt <- true
    
    abstract land_ : velocityProperties: VelocityProperties -> unit
    default this.land_(velocityProperties: VelocityProperties) : unit =
        velocityProperties.getVelocityYBasicDecimalP().setint(0)
        this.landReset()
        ()
    
    abstract landReset : unit -> unit
    default this.landReset() : unit =
        this.gravityActionIndex <- 0
        this.isFallingWithoutJumpAttempt <- false
        this.isJumpAction <- true
        this.isJumpOver <- false
    
    abstract up : velocityProperties: VelocityProperties * acceleration: BasicAccelerationProperties * jumpBehavior: InitialJumpBehavior * accelerationMultiplier: int -> unit
    default this.up(velocityProperties: VelocityProperties, acceleration: BasicAccelerationProperties, jumpBehavior: InitialJumpBehavior, accelerationMultiplier: int) : unit =
        if not (this.isJumpOver) then
            if this.gravityActionIndex < this.maxGravityActionIndex then
                let mutable acceleration2 : int = (-(acceleration.getForward())) * accelerationMultiplier
                velocityProperties.getVelocityYBasicDecimalP().addint(acceleration2)
                velocityProperties.limitXYToForwardAndReverseMaxVelocity()
                this.gravityActionIndex <- this.gravityActionIndex + 1
            else
                ()
        else
            ()
        if this.isJumpAction then
            jumpBehavior.process_()
            this.isJumpAction <- false
    
    abstract inputFrames : velocityProperties: VelocityProperties -> unit
    default this.inputFrames(velocityProperties: VelocityProperties) : unit =
        if (this.gravityActionIndex > 0) && (velocityProperties.getVelocityYBasicDecimalP().getUnscaled() > int64 (0L)) then
            this.isJumpOver <- true


