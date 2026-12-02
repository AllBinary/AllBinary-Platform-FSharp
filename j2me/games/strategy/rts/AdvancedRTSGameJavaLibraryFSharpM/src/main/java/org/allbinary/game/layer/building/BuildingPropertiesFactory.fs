namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type BuildingPropertiesFactory =
    [<DefaultValue(false)>] val mutable damageFloatersPaintableInterface : Paintable
    [<DefaultValue(false)>] static val mutable private jcell_instance : BuildingPropertiesFactory
    static member instance with get() : BuildingPropertiesFactory = (BuildingPropertiesFactory.jclinit(); BuildingPropertiesFactory.jcell_instance) and set (jvalue: BuildingPropertiesFactory) = (BuildingPropertiesFactory.jclinit(); BuildingPropertiesFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BuildingPropertiesFactory.jclinitDone then
            BuildingPropertiesFactory.jclinitDone <- true
            BuildingPropertiesFactory.jclinitBody()
    static member private jclinitBody() : unit =
        BuildingPropertiesFactory.jcell_instance <- (new BuildingPropertiesFactory())
        ()
    new () as this =
        {  }
        then
            this.jfields_BuildingPropertiesFactory()
    member this.jfields_BuildingPropertiesFactory() : unit =
        this.damageFloatersPaintableInterface <- NullPaintable.getInstance()
        ()
    
    static member getInstance() : BuildingPropertiesFactory =
        BuildingPropertiesFactory.instance
    
    abstract getEfficiencyPerLevel : buildingLayer: BuildingLayer -> int
    default this.getEfficiencyPerLevel(buildingLayer: BuildingLayer) : int =
        (10000 / buildingLayer.getMaxLevel()) + (10000 % buildingLayer.getMaxLevel())
    
    abstract getDamageFloaters : buildingLayer: BuildingLayer -> DamageFloaters
    default this.getDamageFloaters(buildingLayer: BuildingLayer) : DamageFloaters =
        let mutable damageFloaters : DamageFloaters = DamageFloaters.getInstance()
        if Features.getInstance().isFeature(GameFeatureFactory.getInstance().DAMAGE_FLOATERS) then
            damageFloaters <- (new PtsDamageFloaters(buildingLayer))
            this.damageFloatersPaintableInterface <- damageFloaters
        else
            damageFloaters <- (new DamageFloaters())
        damageFloaters
    
    abstract getHealthBar : buildingLayer: BuildingLayer -> Paintable
    default this.getHealthBar(buildingLayer: BuildingLayer) : Paintable =
        let mutable healthBar : Paintable = NullPaintable.getInstance()
        if Features.getInstance().isFeature(GameFeatureFactory.getInstance().HEALTH_BARS) then
            healthBar <- (new HealthBar(buildingLayer, buildingLayer.getHealthInterface(), (new HealthBarTwodAnimation((box (buildingLayer) :?> AllBinaryLayer), BasicHudFactory.getInstance().BOTTOMLEFT)), -1))
        healthBar
    
    abstract getHashtable : unit -> ABHashtable
    default this.getHashtable() : ABHashtable =
        StdUtil.getInstance().createHashtable()
    
    abstract getTrackingEvent : buildingLayer: BuildingLayer -> TrackingEvent
    default this.getTrackingEvent(buildingLayer: BuildingLayer) : TrackingEvent =
        (new TrackingEvent(buildingLayer))


