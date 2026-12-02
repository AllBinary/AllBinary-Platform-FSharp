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
type Aggression =
    [<DefaultValue(false)>] val mutable ram : Integer
    [<DefaultValue(false)>] val mutable projectile : Integer
    [<DefaultValue(false)>] val mutable drops : Integer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not Aggression.jclinitDone then
            Aggression.jclinitDone <- true
            Aggression.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_Aggression() : unit =
        this.ram <- SmallIntegerSingletonFactory.getInstance().getAt(0)
        this.projectile <- SmallIntegerSingletonFactory.getInstance().getAt(0)
        this.drops <- SmallIntegerSingletonFactory.getInstance().getAt(0)
        ()
    
    new (ram: Integer, projectile: Integer, drops: Integer) as this =
        {  }
        then
            this.jfields_Aggression()
            this.jctor1(ram, projectile, drops)
    member this.jctor1(ram: Integer, projectile: Integer, drops: Integer) : unit =
        this.setRam(ram)
        this.setProjectile(projectile)
        this.setDrops(drops)
        ()
    
    abstract getRam : unit -> Integer
    default this.getRam() : Integer =
        this.ram
    
    abstract setRam : ram: Integer -> unit
    default this.setRam(ram: Integer) : unit =
        this.ram <- ram
    
    abstract getProjectile : unit -> Integer
    default this.getProjectile() : Integer =
        this.projectile
    
    abstract setProjectile : projectile: Integer -> unit
    default this.setProjectile(projectile: Integer) : unit =
        this.projectile <- projectile
    
    abstract getDrops : unit -> Integer
    default this.getDrops() : Integer =
        this.drops
    
    abstract setDrops : drops: Integer -> unit
    default this.setDrops(drops: Integer) : unit =
        this.drops <- drops


