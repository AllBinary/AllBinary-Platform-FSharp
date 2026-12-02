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
type AdvancedPlayerOwnedRTSLayers =
    inherit PlayerOwnedRTSLayers
    [<DefaultValue(false)>] val mutable unitsList : BasicArrayList
    [<DefaultValue(false)>] val mutable waypointsList : BasicArrayList
    [<DefaultValue(false)>] val mutable buildingList : BasicArrayList
    [<DefaultValue(false)>] val mutable baseList : BasicArrayList
    [<DefaultValue(false)>] val mutable garrisonList : BasicArrayList
    [<DefaultValue(false)>] val mutable houseList : BasicArrayList
    [<DefaultValue(false)>] val mutable labList : BasicArrayList
    [<DefaultValue(false)>] val mutable factoryList : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AdvancedPlayerOwnedRTSLayers.jclinitDone then
            AdvancedPlayerOwnedRTSLayers.jclinitDone <- true
            AdvancedPlayerOwnedRTSLayers.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit PlayerOwnedRTSLayers() }
        then
            this.jfields_AdvancedPlayerOwnedRTSLayers()
    member this.jfields_AdvancedPlayerOwnedRTSLayers() : unit =
        this.unitsList <- (new BasicArrayListD())
        this.waypointsList <- (new BasicArrayListD())
        this.buildingList <- (new BasicArrayListD())
        this.baseList <- (new BasicArrayListD())
        this.garrisonList <- (new BasicArrayListD())
        this.houseList <- (new BasicArrayListD())
        this.labList <- (new BasicArrayListD())
        this.factoryList <- (new BasicArrayListD())
        ()
    
    abstract addUnit : rtsLayer: RTSLayer -> unit
    default this.addUnit(rtsLayer: RTSLayer) : unit =
        ignore (this.unitsList.add(rtsLayer))
        ignore (this.rtsLayerList.add(rtsLayer))
        ()
    
    abstract addWaypoint : rtsLayer: RTSLayer -> unit
    default this.addWaypoint(rtsLayer: RTSLayer) : unit =
        ignore (this.waypointsList.add(rtsLayer))
        ignore (this.rtsLayerList.add(rtsLayer))
        ()
    
    abstract addBase : rtsLayer: RTSLayer -> unit
    default this.addBase(rtsLayer: RTSLayer) : unit =
        ignore (this.baseList.add(rtsLayer))
        ignore (this.buildingList.add(rtsLayer))
        ignore (this.rtsLayerList.add(rtsLayer))
        ()
    
    abstract addGarrison : rtsLayer: RTSLayer -> unit
    default this.addGarrison(rtsLayer: RTSLayer) : unit =
        ignore (this.garrisonList.add(rtsLayer))
        ignore (this.buildingList.add(rtsLayer))
        ignore (this.rtsLayerList.add(rtsLayer))
        ()
    
    abstract addHouse : rtsLayer: RTSLayer -> unit
    default this.addHouse(rtsLayer: RTSLayer) : unit =
        ignore (this.houseList.add(rtsLayer))
        ignore (this.buildingList.add(rtsLayer))
        ignore (this.rtsLayerList.add(rtsLayer))
        ()
    
    abstract addLab : rtsLayer: RTSLayer -> unit
    default this.addLab(rtsLayer: RTSLayer) : unit =
        ignore (this.labList.add(rtsLayer))
        ignore (this.buildingList.add(rtsLayer))
        ignore (this.rtsLayerList.add(rtsLayer))
        ()
    
    abstract addFactory : rtsLayer: RTSLayer -> unit
    default this.addFactory(rtsLayer: RTSLayer) : unit =
        ignore (this.factoryList.add(rtsLayer))
        ignore (this.buildingList.add(rtsLayer))
        ignore (this.rtsLayerList.add(rtsLayer))
        ()
    
    abstract removeUnit : gameLayer: AllBinaryGameLayer -> unit
    default this.removeUnit(gameLayer: AllBinaryGameLayer) : unit =
        ignore (this.unitsList.remove(gameLayer))
        ignore (this.rtsLayerList.remove(gameLayer))
        ()
    
    abstract removeWaypoint : gameLayer: AllBinaryGameLayer -> unit
    default this.removeWaypoint(gameLayer: AllBinaryGameLayer) : unit =
        ignore (this.waypointsList.remove(gameLayer))
        ignore (this.rtsLayerList.remove(gameLayer))
        ()
    
    abstract getUnitsList : unit -> BasicArrayList
    default this.getUnitsList() : BasicArrayList =
        this.unitsList
    
    abstract getWaypointsList : unit -> BasicArrayList
    default this.getWaypointsList() : BasicArrayList =
        this.waypointsList
    
    abstract getBaseList : unit -> BasicArrayList
    default this.getBaseList() : BasicArrayList =
        this.baseList
    
    abstract getGarrisonList : unit -> BasicArrayList
    default this.getGarrisonList() : BasicArrayList =
        this.garrisonList
    
    abstract getHouseList : unit -> BasicArrayList
    default this.getHouseList() : BasicArrayList =
        this.houseList
    
    abstract getLabList : unit -> BasicArrayList
    default this.getLabList() : BasicArrayList =
        this.labList
    
    abstract getFactoryList : unit -> BasicArrayList
    default this.getFactoryList() : BasicArrayList =
        this.factoryList
    
    abstract getTotalBuildings : unit -> int
    default this.getTotalBuildings() : int =
        (((this.baseList.size() + this.garrisonList.size()) + this.houseList.size()) + this.labList.size()) + this.factoryList.size()
    
    abstract removeBuilding : layerInterface: AllBinaryGameLayer -> unit
    default this.removeBuilding(layerInterface: AllBinaryGameLayer) : unit =
        ignore (this.buildingList.add(layerInterface))
        if this.getBaseList().remove(layerInterface) then
            ignore (this.rtsLayerList.remove(layerInterface))
        elif this.getFactoryList().remove(layerInterface) then
            ignore (this.rtsLayerList.remove(layerInterface))
        elif this.getGarrisonList().remove(layerInterface) then
            ignore (this.rtsLayerList.remove(layerInterface))
        elif this.getLabList().remove(layerInterface) then
            ignore (this.rtsLayerList.remove(layerInterface))
        elif this.getHouseList().remove(layerInterface) then
            ignore (this.rtsLayerList.remove(layerInterface))
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(base.ToString()))
        ignore (stringBuffer.append(" Bases: "))
        ignore (stringBuffer.appendint(this.getBaseList().size()))
        ignore (stringBuffer.append(" Factory: "))
        ignore (stringBuffer.appendint(this.getFactoryList().size()))
        ignore (stringBuffer.append(" Garrison: "))
        ignore (stringBuffer.appendint(this.getGarrisonList().size()))
        ignore (stringBuffer.append(" Labs: "))
        ignore (stringBuffer.appendint(this.getLabList().size()))
        ignore (stringBuffer.append(" Houses: "))
        ignore (stringBuffer.appendint(this.getHouseList().size()))
        ignore (stringBuffer.append(" Waypoints: "))
        ignore (stringBuffer.appendint(this.getWaypointsList().size()))
        ignore (stringBuffer.append(" Units: "))
        ignore (stringBuffer.appendint(this.getUnitsList().size()))
        stringBuffer.ToString()
    
    abstract getBuildingList : unit -> BasicArrayList
    default this.getBuildingList() : BasicArrayList =
        this.buildingList


