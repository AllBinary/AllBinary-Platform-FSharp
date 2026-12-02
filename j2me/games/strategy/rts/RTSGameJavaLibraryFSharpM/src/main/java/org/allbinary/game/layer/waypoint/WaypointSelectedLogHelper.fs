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
type WaypointSelectedLogHelper =
    inherit WaypointLogHelper
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonSeps : CommonSeps
    [<DefaultValue(false)>] val mutable stringUtil : StringUtil
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : WaypointSelectedLogHelper
    static member instanceC with get() : WaypointSelectedLogHelper = (WaypointSelectedLogHelper.jclinit(); WaypointSelectedLogHelper.jcell_instanceC) and set (jvalue: WaypointSelectedLogHelper) = (WaypointSelectedLogHelper.jclinit(); WaypointSelectedLogHelper.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointSelectedLogHelper.jclinitDone then
            WaypointSelectedLogHelper.jclinitDone <- true
            WaypointSelectedLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        WaypointSelectedLogHelper.jcell_instanceC <- (new WaypointSelectedLogHelper())
        ()
    new () as this =
        { inherit WaypointLogHelper() }
        then
            this.jfields_WaypointSelectedLogHelper()
    member this.jfields_WaypointSelectedLogHelper() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonSeps <- CommonSeps.getInstance()
        this.stringUtil <- StringUtil.getInstance()
        ()
    
    static member getInstance() : WaypointSelectedLogHelper =
        WaypointSelectedLogHelper.instanceC
    
    override this.onWaypointEvent(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" onWaypointEvent: "))
        ignore (stringBuffer.append(advancedRTSGameLayer.getName()))
        if not (JR.same(advancedRTSGameLayer.getParentLayer(), null)) then
            ignore (stringBuffer.append(" With Parent: "))
            ignore (stringBuffer.append(advancedRTSGameLayer.getParentLayer().getName()))
        this.logUtil.putF(stringBuffer.ToString(), this, "onWaypointEvent")
        ()
    
    override this.addWaypointFromBuilding(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" Adding Waypoint: "))
        ignore (stringBuffer.append(advancedRTSGameLayer.getName()))
        if not (JR.same(advancedRTSGameLayer.getParentLayer(), null)) then
            ignore (stringBuffer.append(" With Parent: "))
            ignore (stringBuffer.append(advancedRTSGameLayer.getParentLayer().getName()))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: onWaypointEvent")
        ()
    
    override this.addWaypointFromBuildingList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface, list_: BasicArrayList) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" Waypoints: "))
        ignore (stringBuffer.append(this.stringUtil.toString(list_)))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: onWaypointEvent")
        ()
    
    override this.insertWaypoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, index: int, rtsLayer: CollidableDestroyableDamageableLayer, waypointName: string) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(waypointName))
        ignore (stringBuffer.append(" Insert: "))
        ignore (stringBuffer.append(rtsLayer.getName()))
        ignore (stringBuffer.append(" for Waypoint: "))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: insertWaypoint")
        ()
    
    override this.insertWaypointList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, index: int, rtsLayer: CollidableDestroyableDamageableLayer, waypointName: string, list_: BasicArrayList) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(waypointName))
        ignore (stringBuffer.append(" Insert: "))
        ignore (stringBuffer.append(rtsLayer.getName()))
        ignore (stringBuffer.append(" Waypoints: "))
        ignore (stringBuffer.append(this.stringUtil.toString(list_)))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: insertWaypoint")
        ()
    
    override this.setRandomGeographicMapCellHistoryList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, pathsList: BasicArrayList) : unit =
        let mutable size : int = pathsList.size()
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(CommonLabels.getInstance().START))
        ignore (stringBuffer.appendint(size))
        ignore (stringBuffer.append(" -> "))
        ignore (stringBuffer.append(this.stringUtil.toString(pathsList)))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: setRandomGeographicMapCellHistory")
        ()
    
    override this.moveAwayFromBuilding(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" Trying to move away from building").ToString(), this, "selected: moveAwayFromBuilding")
        ()
    
    override this.needToMove(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior: WaypointBehaviorBase) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(unitWaypointBehavior.getMovementLogicAsString()).ToString(), this, "needToMove")
        ()
    
    override this.setRandomGeographicMapCellHistory(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" pathsList is null").ToString(), this, "setRandomGeographicMapCellHistory")
        ()
    
    override this.setCurrentPathGeographicMapCellPosition(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, existingCurrentPathGeographicMapCellPosition: GeographicMapCellPosition, currentPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        if (JR.same(existingCurrentPathGeographicMapCellPosition, null)) then
            this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" currentPathGeographicMapCellPosition: ").append(this.stringUtil.toString(currentPathGeographicMapCellPosition)).ToString(), this, "setCurrentPathGeographicMapCellPosition")
    
    override this.setNextUnvisitedPathGeographicMapCellPosition(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, existingNextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition, nextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        if not (JR.same(existingNextUnvisitedPathGeographicMapCellPosition, nextUnvisitedPathGeographicMapCellPosition)) then
            this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" nextUnvisitedPathGeographicMapCellPosition: ").append(this.stringUtil.toString(nextUnvisitedPathGeographicMapCellPosition)).ToString(), this, "setNextUnvisitedPathGeographicMapCellPosition")


