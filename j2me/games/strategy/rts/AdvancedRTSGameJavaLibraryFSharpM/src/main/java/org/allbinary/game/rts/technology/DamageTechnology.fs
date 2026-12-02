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
type DamageTechnology =
    [<DefaultValue(false)>] val mutable level : int
    [<DefaultValue(false)>] val mutable maxLevel : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not DamageTechnology.jclinitDone then
            DamageTechnology.jclinitDone <- true
            DamageTechnology.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (maxLevel: int) as this =
        {  }
        then
            this.jctor1(maxLevel)
    member this.jctor1(maxLevel: int) : unit =
        this.maxLevel <- maxLevel
        ()
    
    abstract isCompleted : unit -> bool
    default this.isCompleted() : bool =
        false
    
    abstract getPercentComplete : unit -> int
    default this.getPercentComplete() : int =
        0
    
    abstract getLevel : unit -> int
    default this.getLevel() : int =
        this.level
    
    abstract getMaxLevel : unit -> int
    default this.getMaxLevel() : int =
        this.maxLevel
    
    abstract getCost : unit -> int
    default this.getCost() : int =
        0
    
    abstract downgrade : unit -> unit
    default this.downgrade() : unit =
        ()
    
    abstract getDowngradeCost : unit -> int
    default this.getDowngradeCost() : int =
        0
    
    abstract isDowngradeable : unit -> bool
    default this.isDowngradeable() : bool =
        false
    
    abstract getUpgradeCost : unit -> int
    default this.getUpgradeCost() : int =
        (this.getLevel() * this.getLevel()) * 1000
    
    abstract isUpgradeable : unit -> bool
    default this.isUpgradeable() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.getLevel() < this.getMaxLevel() then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract upgrade : unit -> unit
    default this.upgrade() : unit =
        this.level <- this.level + 1
        let mutable unitTechnologySingletonFactory : UnitTechnologySingletonFactory = UnitTechnologySingletonFactory.getInstance()
        unitTechnologySingletonFactory.setDamage((unitTechnologySingletonFactory.getDamage() + (this.getLevel() * 100)))
        ()
    
    abstract isSelfUpgradeable : unit -> bool
    default this.isSelfUpgradeable() : bool =
        false
    interface RTSInterface with
        member this.isSelfUpgradeable() : bool = this.isSelfUpgradeable()
        member this.isCompleted() : bool = this.isCompleted()
        member this.getPercentComplete() : int = this.getPercentComplete()
        member this.getLevel() : int = this.getLevel()
        member this.getMaxLevel() : int = this.getMaxLevel()
        member this.getCost() : int = this.getCost()
        member this.downgrade() : unit = this.downgrade()
        member this.getDowngradeCost() : int = this.getDowngradeCost()
        member this.isDowngradeable() : bool = this.isDowngradeable()
        member this.getUpgradeCost() : int = this.getUpgradeCost()
        member this.isUpgradeable() : bool = this.isUpgradeable()
        member this.upgrade() : unit = this.upgrade()


