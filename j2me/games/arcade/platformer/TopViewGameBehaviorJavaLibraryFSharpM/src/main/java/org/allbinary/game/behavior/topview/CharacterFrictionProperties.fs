namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2006 AllBinary 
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
type CharacterFrictionProperties =
    inherit FrictionProperties
    [<DefaultValue(false)>] val mutable WATER_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] val mutable AIR_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] val mutable COLLISION_FRICTION_NOMINATOR : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CharacterFrictionProperties.jclinitDone then
            CharacterFrictionProperties.jclinitDone <- true
            CharacterFrictionProperties.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (airFriction: int, waterFriction: int, collisionFriction: int) as this =
        { inherit FrictionProperties() }
        then
            this.jctor1(airFriction, waterFriction, collisionFriction)
    member this.jctor1(airFriction: int, waterFriction: int, collisionFriction: int) : unit =
        this.AIR_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - airFriction
        this.COLLISION_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - collisionFriction
        this.WATER_FRICTION_NOMINATOR <- FrictionData.getFrictionDenominator() - waterFriction
        ()
    
    abstract getWATER_FRICTION_NOMINATOR : unit -> int
    default this.getWATER_FRICTION_NOMINATOR() : int =
        this.WATER_FRICTION_NOMINATOR
    
    abstract getAIR_FRICTION_NOMINATOR : unit -> int
    default this.getAIR_FRICTION_NOMINATOR() : int =
        this.AIR_FRICTION_NOMINATOR
    
    abstract getCOLLISION_FRICTION_NOMINATOR : unit -> int
    default this.getCOLLISION_FRICTION_NOMINATOR() : int =
        this.COLLISION_FRICTION_NOMINATOR


