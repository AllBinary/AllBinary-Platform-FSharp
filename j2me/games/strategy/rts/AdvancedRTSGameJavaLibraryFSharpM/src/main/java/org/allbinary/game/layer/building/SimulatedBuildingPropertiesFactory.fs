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
type SimulatedBuildingPropertiesFactory =
    inherit BuildingPropertiesFactory
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : SimulatedBuildingPropertiesFactory
    static member instanceC with get() : SimulatedBuildingPropertiesFactory = (SimulatedBuildingPropertiesFactory.jclinit(); SimulatedBuildingPropertiesFactory.jcell_instanceC) and set (jvalue: SimulatedBuildingPropertiesFactory) = (SimulatedBuildingPropertiesFactory.jclinit(); SimulatedBuildingPropertiesFactory.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SimulatedBuildingPropertiesFactory.jclinitDone then
            SimulatedBuildingPropertiesFactory.jclinitDone <- true
            SimulatedBuildingPropertiesFactory.jclinitBody()
    static member private jclinitBody() : unit =
        SimulatedBuildingPropertiesFactory.jcell_instanceC <- (new SimulatedBuildingPropertiesFactory())
        ()
    new () =
        { inherit BuildingPropertiesFactory() }
    
    static member getInstance() : SimulatedBuildingPropertiesFactory =
        SimulatedBuildingPropertiesFactory.instanceC
    
    override this.getEfficiencyPerLevel(buildingLayer: BuildingLayer) : int =
        0
    
    override this.getDamageFloaters(buildingLayer: BuildingLayer) : DamageFloaters =
        let mutable damageFloaters : DamageFloaters = DamageFloaters.getInstance()
        this.damageFloatersPaintableInterface <- damageFloaters
        damageFloaters
    
    override this.getHealthBar(buildingLayer: BuildingLayer) : Paintable =
        NullPaintable.getInstance()
    
    override this.getHashtable() : ABHashtable =
        StdUtil.getInstance().NULL_TABLE
    
    override this.getTrackingEvent(buildingLayer: BuildingLayer) : TrackingEvent =
        (new TrackingEvent(TrackingEventHandler.getInstance()))


