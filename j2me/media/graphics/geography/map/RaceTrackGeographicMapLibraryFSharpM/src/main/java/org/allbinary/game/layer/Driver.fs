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
type Driver =
    [<DefaultValue(false)>] val mutable turnSpeed : Integer
    [<DefaultValue(false)>] val mutable trackPathSelectionSkill : Integer
    [<DefaultValue(false)>] val mutable aggression : Aggression
    [<DefaultValue(false)>] static val mutable private jcell_NULL_DRIVER : Driver
    static member NULL_DRIVER with get() : Driver = (Driver.jclinit(); Driver.jcell_NULL_DRIVER) and set (jvalue: Driver) = (Driver.jclinit(); Driver.jcell_NULL_DRIVER <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not Driver.jclinitDone then
            Driver.jclinitDone <- true
            Driver.jclinitBody()
    static member private jclinitBody() : unit =
        Driver.jcell_NULL_DRIVER <- (new Driver(SmallIntegerSingletonFactory.getInstance().getAt(0), SmallIntegerSingletonFactory.getInstance().getAt(0), (new Aggression(SmallIntegerSingletonFactory.getInstance().getAt(0), SmallIntegerSingletonFactory.getInstance().getAt(0), SmallIntegerSingletonFactory.getInstance().getAt(0)))))
        ()
    member this.jfields_Driver() : unit =
        this.turnSpeed <- SmallIntegerSingletonFactory.getInstance().getAt(0)
        this.trackPathSelectionSkill <- SmallIntegerSingletonFactory.getInstance().getAt(0)
        ()
    
    new (turnSpeed: Integer, trackPathSelectionSkill: Integer, aggression: Aggression) as this =
        {  }
        then
            this.jfields_Driver()
            this.jctor1(turnSpeed, trackPathSelectionSkill, aggression)
    member this.jctor1(turnSpeed: Integer, trackPathSelectionSkill: Integer, aggression: Aggression) : unit =
        this.setTurnSpeed(turnSpeed)
        this.setTrackPathSelectionSkill(trackPathSelectionSkill)
        this.aggression <- aggression
        ()
    
    abstract getTurnSpeed : unit -> Integer
    default this.getTurnSpeed() : Integer =
        this.turnSpeed
    
    abstract setTurnSpeed : turnSpeed: Integer -> unit
    default this.setTurnSpeed(turnSpeed: Integer) : unit =
        this.turnSpeed <- turnSpeed
    
    abstract getTrackPathSelectionSkill : unit -> Integer
    default this.getTrackPathSelectionSkill() : Integer =
        this.trackPathSelectionSkill
    
    abstract setTrackPathSelectionSkill : trackPathSelectionSkill: Integer -> unit
    default this.setTrackPathSelectionSkill(trackPathSelectionSkill: Integer) : unit =
        this.trackPathSelectionSkill <- trackPathSelectionSkill
    
    abstract getAggression : unit -> Aggression
    default this.getAggression() : Aggression =
        this.aggression
    
    abstract setAggression : aggression: Aggression -> unit
    default this.setAggression(aggression: Aggression) : unit =
        this.aggression <- aggression


