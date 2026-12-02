namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type RTSLayerUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable groupCommonFactory : GroupCommonFactory
    [<DefaultValue(false)>] val mutable MAX_RELOAD_TIME : int64
    [<DefaultValue(false)>] static val mutable private jcell_instance : RTSLayerUtil
    static member instance with get() : RTSLayerUtil = (RTSLayerUtil.jclinit(); RTSLayerUtil.jcell_instance) and set (jvalue: RTSLayerUtil) = (RTSLayerUtil.jclinit(); RTSLayerUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerUtil.jclinitDone then
            RTSLayerUtil.jclinitDone <- true
            RTSLayerUtil.jclinitBody()
    static member private jclinitBody() : unit =
        RTSLayerUtil.jcell_instance <- (new RTSLayerUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_RTSLayerUtil()
    member this.jfields_RTSLayerUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.groupCommonFactory <- GroupCommonFactory.getInstance()
        this.MAX_RELOAD_TIME <- int64 (Integer.MAX_VALUE) / int64 (100000L)
        ()
    
    static member getInstance() : RTSLayerUtil =
        RTSLayerUtil.instance
    
    member this.createWeaponProperties(weaponProperties: WeaponProperties, currentLevel: int, lastLevel: int) : WeaponProperties =
        let mutable reloadTime : int64 = weaponProperties.getReloadTime()
        if lastLevel > currentLevel then
            reloadTime <- reloadTime + int64 (50L)
        elif lastLevel < currentLevel then
            reloadTime <- reloadTime - int64 (50L)
        let mutable newWeaponProperties : WeaponProperties = (new WeaponProperties(reloadTime, weaponProperties.getTargetingTime(), weaponProperties.getSpeed().getUnscaled(), ((weaponProperties.getDamage() / lastLevel) * currentLevel), weaponProperties.getDissipation()))
        newWeaponProperties
    
    abstract downgrade : rtsLayer: RTSLayer -> unit
    default this.downgrade(rtsLayer: RTSLayer) : unit =
        rtsLayer.setLevel((rtsLayer.getLevel() - 1))
        let mutable partInterfaceArray : PartInterface[] = rtsLayer.getPartInterfaceArray()
        let mutable size : int = partInterfaceArray.Length
        let mutable partInterface : BasicWeaponPart = null
        let mutable index : int = size
        while ((index <- index - 1; index)) >= 0 do
            partInterface <- (box (partInterfaceArray.[index]) :?> BasicWeaponPart)
            partInterface.setWeaponProperties(this.createWeaponProperties(partInterface.getWeaponProperties(), rtsLayer.getLevel(), (rtsLayer.getLevel() + 1)))
        rtsLayer.select_()
        ()
    
    abstract upgrade : rtsLayer: RTSLayer -> unit
    default this.upgrade(rtsLayer: RTSLayer) : unit =
        rtsLayer.setLevel((rtsLayer.getLevel() + 1))
        let mutable partInterfaceArray : PartInterface[] = rtsLayer.getPartInterfaceArray()
        let mutable size : int = partInterfaceArray.Length
        let mutable partInterface : BasicWeaponPart = null
        let mutable index : int = size
        while ((index <- index - 1; index)) >= 0 do
            partInterface <- (box (partInterfaceArray.[index]) :?> BasicWeaponPart)
            partInterface.setWeaponProperties(this.createWeaponProperties(partInterface.getWeaponProperties(), rtsLayer.getLevel(), (rtsLayer.getLevel() - 1)))
        rtsLayer.select_()
        ()
    
    abstract getCostExponential : cost: int64 -> int64
    default this.getCostExponential(cost: int64) : int64 =
        (((cost * cost) * cost) / (cost * int64 (1000L)))
    
    member this.getWeaponPropertiesCost(weaponProperties: WeaponProperties) : int =
        let mutable cost : int64 = (int64 (int64 (weaponProperties.getDamage() + weaponProperties.getRange())) + ((this.MAX_RELOAD_TIME / weaponProperties.getReloadTime()) >>> 1))
        cost <- this.getCostExponential(cost)
        int (cost)
    
    abstract getCost : rtsLayer: RTSLayer -> int
    default this.getCost(rtsLayer: RTSLayer) : int =
        let mutable total : int = 0
        let mutable partInterfaceArray : PartInterface[] = rtsLayer.getPartInterfaceArray()
        let mutable size : int = partInterfaceArray.Length
        let mutable partInterface : BasicWeaponPart = null
        let mutable weaponProperties : WeaponProperties = null
        let mutable index : int = size - 1
        while index >= 0 do
            partInterface <- (box (partInterfaceArray.[index]) :?> BasicWeaponPart)
            weaponProperties <- partInterface.getWeaponProperties()
            total <- total + this.getWeaponPropertiesCost(weaponProperties)
            index <- index - 1
        total
    
    abstract getDowngradeCost : rtsLayer: RTSLayer -> int
    default this.getDowngradeCost(rtsLayer: RTSLayer) : int =
        let mutable partInterfaceArray : PartInterface[] = rtsLayer.getPartInterfaceArray()
        let mutable size : int = partInterfaceArray.Length
        let mutable downgradeCost : int = 0
        let mutable partInterface : BasicWeaponPart = null
        let mutable weaponProperties : WeaponProperties = null
        let mutable downgradeWeaponCost : int = 0
        let mutable currentWeaponCost : int = 0
        let mutable index : int = size - 1
        while index >= 0 do
            partInterface <- (box (partInterfaceArray.[index]) :?> BasicWeaponPart)
            weaponProperties <- partInterface.getWeaponProperties()
            downgradeWeaponCost <- this.getWeaponPropertiesCost(this.createWeaponProperties(weaponProperties, (rtsLayer.getLevel() - 1), rtsLayer.getLevel()))
            currentWeaponCost <- this.getWeaponPropertiesCost(weaponProperties)
            downgradeCost <- downgradeCost + (currentWeaponCost - downgradeWeaponCost)
            index <- index - 1
        downgradeCost <- (downgradeCost * 9) / 10
        this.logUtil.putF((new StringMaker()).append("Total Cost: ").appendint(downgradeCost).ToString(), this, "getDowngradeCost")
        downgradeCost
    
    abstract getUpgradeCost : rtsLayer: RTSLayer -> int
    default this.getUpgradeCost(rtsLayer: RTSLayer) : int =
        let mutable upgradeCost : int = 0
        let mutable partInterfaceArray : PartInterface[] = rtsLayer.getPartInterfaceArray()
        let mutable size : int = partInterfaceArray.Length
        let mutable partInterface : BasicWeaponPart = null
        let mutable weaponProperties : WeaponProperties = null
        let mutable upgradedWeaponCost : int = 0
        let mutable currentWeaponCost : int = 0
        let mutable index : int = size - 1
        while index >= 0 do
            partInterface <- (box (partInterfaceArray.[index]) :?> BasicWeaponPart)
            weaponProperties <- partInterface.getWeaponProperties()
            upgradedWeaponCost <- this.getWeaponPropertiesCost(this.createWeaponProperties(weaponProperties, (rtsLayer.getLevel() + 1), rtsLayer.getLevel()))
            currentWeaponCost <- this.getWeaponPropertiesCost(weaponProperties)
            upgradeCost <- upgradeCost + (upgradedWeaponCost - currentWeaponCost)
            index <- index - 1
        this.logUtil.putF((new StringMaker()).append("Total Cost: ").appendint(upgradeCost).ToString(), this, "getUpgradeCost")
        upgradeCost
    
    member this.destroyAndClear(list_: BasicArrayList) : unit =
        let mutable rtsLayer : RTSLayer = null
        let mutable index : int = list_.size() - 1
        while index >= 0 do
            rtsLayer <- (box (list_.get(index)) :?> RTSLayer)
            rtsLayer.setDestroyed(true)
            index <- index - 1
        list_.clear()
        ()
    
    member this.createFakeRTSLayerHashtable(baseRaceTrackGeographicMap: BaseRaceTrackGeographicMap) : ABHashtable =
        let mutable hashtable : ABHashtable = StdUtil.getInstance().createHashtable()
        let mutable layerManager : FakeLayerManager = (new FakeLayerManager(GameInfo.NONE))
        layerManager.setGeographicMapInterface(([| baseRaceTrackGeographicMap |] : BasicGeographicMap[]))
        ignore (hashtable.put(AllBinaryGameLayerManager.ID, layerManager))
        ignore (hashtable.put(DirectionFactory.getInstance().NAME, DirectionFactory.getInstance().LEFT))
        ignore (hashtable.put(this.groupCommonFactory.ID, BasicGroupFactory.getInstance().NONE_ARRAY))
        hashtable


