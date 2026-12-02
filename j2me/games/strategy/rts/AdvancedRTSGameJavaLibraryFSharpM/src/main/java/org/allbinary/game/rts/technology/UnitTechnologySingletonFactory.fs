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
type UnitTechnologySingletonFactory =
    [<DefaultValue(false)>] val mutable damage : int
    [<DefaultValue(false)>] val mutable health : int
    [<DefaultValue(false)>] val mutable reload : int
    [<DefaultValue(false)>] val mutable repair : int
    [<DefaultValue(false)>] val mutable speed : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : UnitTechnologySingletonFactory
    static member instance with get() : UnitTechnologySingletonFactory = (UnitTechnologySingletonFactory.jclinit(); UnitTechnologySingletonFactory.jcell_instance) and set (jvalue: UnitTechnologySingletonFactory) = (UnitTechnologySingletonFactory.jclinit(); UnitTechnologySingletonFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitTechnologySingletonFactory.jclinitDone then
            UnitTechnologySingletonFactory.jclinitDone <- true
            UnitTechnologySingletonFactory.jclinitBody()
    static member private jclinitBody() : unit =
        UnitTechnologySingletonFactory.jcell_instance <- (new UnitTechnologySingletonFactory())
        ()
    
    static member getInstance() : UnitTechnologySingletonFactory =
        UnitTechnologySingletonFactory.instance
    
    new () =
        {  }
    
    abstract init : unit -> unit
    default this.init() : unit =
        this.setDamage(0)
        this.setHealth(0)
        this.setReload(0)
        this.setRepair(0)
        this.setSpeed(0)
        ()
    
    abstract getDamage : unit -> int
    default this.getDamage() : int =
        this.damage
    
    abstract setDamage : damage: int -> unit
    default this.setDamage(damage: int) : unit =
        this.damage <- damage
    
    abstract getHealth : unit -> int
    default this.getHealth() : int =
        this.health
    
    abstract setHealth : health: int -> unit
    default this.setHealth(health: int) : unit =
        this.health <- health
    
    abstract getReload : unit -> int
    default this.getReload() : int =
        this.reload
    
    abstract setReload : reload: int -> unit
    default this.setReload(reload: int) : unit =
        this.reload <- reload
    
    abstract getRepair : unit -> int
    default this.getRepair() : int =
        this.repair
    
    abstract setRepair : repair: int -> unit
    default this.setRepair(repair: int) : unit =
        this.repair <- repair
    
    abstract getSpeed : unit -> int
    default this.getSpeed() : int =
        this.speed
    
    abstract setSpeed : speed: int -> unit
    default this.setSpeed(speed: int) : unit =
        this.speed <- speed


