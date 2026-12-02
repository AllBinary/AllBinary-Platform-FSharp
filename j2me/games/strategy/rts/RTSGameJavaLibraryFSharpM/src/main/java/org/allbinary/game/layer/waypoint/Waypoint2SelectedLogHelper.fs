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
type Waypoint2SelectedLogHelper =
    inherit Waypoint2LogHelper
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonSeps : CommonSeps
    [<DefaultValue(false)>] val mutable positionStrings : PositionStrings
    [<DefaultValue(false)>] val mutable stringUtil : StringUtil
    [<DefaultValue(false)>] val mutable ENEMY_POSSIBLE_TARGET : string
    [<DefaultValue(false)>] val mutable CLOSE_RANGE : string
    [<DefaultValue(false)>] val mutable SENSOR_RANGE : string
    [<DefaultValue(false)>] val mutable ONLY_TARGETS : string
    [<DefaultValue(false)>] val mutable SHORTER_THAN_CURRENT_TARGET_DISTANCE : string
    [<DefaultValue(false)>] val mutable CURRENT_TARGET_DESTROYED : string
    [<DefaultValue(false)>] val mutable CURRENT_TARGET_NOT_AVAILABLE : string
    [<DefaultValue(false)>] val mutable PROCESS_POSSIBLE_TARGET : string
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : Waypoint2SelectedLogHelper
    static member instanceC with get() : Waypoint2SelectedLogHelper = (Waypoint2SelectedLogHelper.jclinit(); Waypoint2SelectedLogHelper.jcell_instanceC) and set (jvalue: Waypoint2SelectedLogHelper) = (Waypoint2SelectedLogHelper.jclinit(); Waypoint2SelectedLogHelper.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not Waypoint2SelectedLogHelper.jclinitDone then
            Waypoint2SelectedLogHelper.jclinitDone <- true
            Waypoint2SelectedLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        Waypoint2SelectedLogHelper.jcell_instanceC <- (new Waypoint2SelectedLogHelper())
        ()
    new () as this =
        { inherit Waypoint2LogHelper() }
        then
            this.jfields_Waypoint2SelectedLogHelper()
    member this.jfields_Waypoint2SelectedLogHelper() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonSeps <- CommonSeps.getInstance()
        this.positionStrings <- PositionStrings.getInstance()
        this.stringUtil <- StringUtil.getInstance()
        this.ENEMY_POSSIBLE_TARGET <- " Enemy Possible Target: "
        this.CLOSE_RANGE <- "closeRange: "
        this.SENSOR_RANGE <- " sensorRange: "
        this.ONLY_TARGETS <- " Only Targets: "
        this.SHORTER_THAN_CURRENT_TARGET_DISTANCE <- " isShorterThanCurrentTargetDistance: "
        this.CURRENT_TARGET_DESTROYED <- " isCurrentTargetDestroyed: "
        this.CURRENT_TARGET_NOT_AVAILABLE <- " isCurrentTargetNotAvailable: "
        this.PROCESS_POSSIBLE_TARGET <- "selected: processPossibleTarget1"
        ()
    
    static member getInstance() : Waypoint2LogHelper =
        Waypoint2SelectedLogHelper.instanceC
    
    override this.initRange(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, closeRange: int, sensorRange: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.CLOSE_RANGE))
        ignore (stringBuffer.appendint(closeRange))
        ignore (stringBuffer.append(this.SENSOR_RANGE))
        ignore (stringBuffer.appendint(sensorRange))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: initRange")
        ()
    
    override this.processPossibleTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, waypointBehaviorBase: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int, isShorterThanCurrentTargetDistance: bool, isCurrentTargetDestroyed: bool) : unit =
        if waypointBehaviorBase.isWaypointListEmptyOrOnlyTargets() && waypointBehaviorBase.isInSensorRange((box (layerInterface) :?> CollidableDestroyableDamageableLayer), anotherTargetDistance) then
            let mutable stringBuffer : StringMaker = (new StringMaker())
            ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
            ignore (stringBuffer.append(this.ONLY_TARGETS))
            ignore (stringBuffer.appendboolean(waypointBehaviorBase.isWaypointListEmptyOrOnlyTargets()))
            ignore (stringBuffer.append(this.SHORTER_THAN_CURRENT_TARGET_DISTANCE))
            ignore (stringBuffer.appendboolean(isShorterThanCurrentTargetDistance))
            ignore (stringBuffer.append(this.CURRENT_TARGET_DESTROYED))
            ignore (stringBuffer.appendboolean(isCurrentTargetDestroyed))
            ignore (stringBuffer.append(this.CURRENT_TARGET_NOT_AVAILABLE))
            ignore (stringBuffer.appendboolean(((JR.same(waypointBehaviorBase.getCurrentTargetLayerInterface(), null)))))
            this.logUtil.putF(stringBuffer.ToString(), this, this.PROCESS_POSSIBLE_TARGET)
    
    override this.processSetTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, waypointBehaviorBase: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(waypointBehaviorBase.getCurrentTargetingStateString()))
        ignore (stringBuffer.append(this.ENEMY_POSSIBLE_TARGET))
        ignore (stringBuffer.append(layerInterface.getName()))
        ignore (stringBuffer.append(" anotherTargetDistance: "))
        ignore (stringBuffer.appendint(anotherTargetDistance))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: processPossibleTarget2")
        ()
    
    override this.processPossibleTargetCloser(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, waypointBehaviorBase: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(waypointBehaviorBase.getCurrentTargetingStateString()))
        ignore (stringBuffer.append(this.ENEMY_POSSIBLE_TARGET))
        ignore (stringBuffer.append(layerInterface.getName()))
        ignore (stringBuffer.append(" anotherTargetDistance: "))
        ignore (stringBuffer.appendint(anotherTargetDistance))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: processPossibleTarget3")
        ()
    
    override this.setTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, waypointBehaviorBase: WaypointBehaviorBase, layerInterface: PathFindingLayerInterface, anotherTargetDistance: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(waypointBehaviorBase.getName()))
        ignore (stringBuffer.append(" targeting: "))
        ignore (stringBuffer.append(layerInterface.getName()))
        ignore (stringBuffer.append(" at: "))
        ignore (stringBuffer.appendint(anotherTargetDistance))
        ignore (stringBuffer.append(" instead of: "))
        ignore (stringBuffer.append(waypointBehaviorBase.getCurrentTargetingStateString()))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: setTarget")
        ()
    
    override this.setTargetPath(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF("Target Destroyed", this, "selected: setTargetPath")
        ()
    
    override this.setTargetPathIgnoreNewPath(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, waypointBehaviorBase: WaypointBehaviorBase) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" Set Path To Target: "))
        ignore (stringBuffer.append(waypointBehaviorBase.getCurrentTargetLayerInterface().getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(this.stringUtil.toString(waypointBehaviorBase.getCurrentTargetLayerInterface())))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: setTargetPath")
        ()
    
    override this.processWaypoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, waypointBehaviorBase: WaypointBehaviorBase, targetLayer: PathFindingLayerInterface, size: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" Size: "))
        ignore (stringBuffer.appendint(size))
        ignore (stringBuffer.append(" Waypoint: "))
        ignore (stringBuffer.append(targetLayer.getName()))
        ignore (stringBuffer.append(" Target: "))
        ignore (stringBuffer.append(this.stringUtil.toString(waypointBehaviorBase.getCurrentTargetLayerInterface())))
        ignore (stringBuffer.append(" isTrackingWaypoint: "))
        ignore (stringBuffer.appendboolean(waypointBehaviorBase.isTrackingWaypoint()))
        ignore (stringBuffer.append(" WaypointOverridesAttacking: "))
        ignore (stringBuffer.appendboolean(waypointBehaviorBase.isWaypointOverridesAttacking()))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: processWaypoint")
        ()
    
    override this.processWaypointTracked(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, waypointBehaviorBase: WaypointBehaviorBase) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" currentPathGeographicMapCellPosition: "))
        ignore (stringBuffer.append(this.stringUtil.toString(waypointBehaviorBase.getCurrentPathGeographicMapCellPosition())))
        ignore (stringBuffer.append(" nextUnvisitedPathGeographicMapCellPosition: "))
        ignore (stringBuffer.append(this.stringUtil.toString(waypointBehaviorBase.getNextUnvisitedPathGeographicMapCellPosition())))
        ignore (stringBuffer.append(" Tracked: "))
        ignore (stringBuffer.append(this.stringUtil.toString(waypointBehaviorBase.getCurrentGeographicMapCellHistory().getTracked())))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: processWaypoint")
        ()
    
    override this.processWaypointTrackedVisit(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, geographicMapCellPosition: GeographicMapCellPosition) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" Visited: "))
        ignore (stringBuffer.append(this.stringUtil.toString(geographicMapCellPosition)))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: processWaypoint")
        ()
    
    override this.processWaypointTrackedWithoutProgress(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, reason: string) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(reason).ToString(), this, "turnTo")
        ()
    
    override this.wander(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF(associatedAdvancedRTSGameLayer.getName(), this, "wander")
        ()
    
    override this.targetDestroyed(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" Target Destroyed").ToString(), this, "selected: processTargeting")
        ()
    
    override this.processTargeting(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, dx: int, dy: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(this.positionStrings.DX_LABEL))
        ignore (stringBuffer.appendint(dx))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(this.positionStrings.DY_LABEL))
        ignore (stringBuffer.appendint(dy))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: processTargeting")
        ()
    
    override this.processTargetingNonWayPoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, dx: int, dy: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" Targeting Non Waypoint "))
        ignore (stringBuffer.append(this.positionStrings.DX_LABEL))
        ignore (stringBuffer.appendint(dx))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(this.positionStrings.DY_LABEL))
        ignore (stringBuffer.appendint(dy))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: processTargeting")
        ()
    
    override this.removeWaypoint(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, waypointLayer: PathFindingLayerInterface, reason: string) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(unitWaypointBehavior2.getName()))
        ignore (stringBuffer.append(" remove: "))
        ignore (stringBuffer.append(waypointLayer.getName()))
        ignore (stringBuffer.append(" because: "))
        ignore (stringBuffer.append(reason))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: removeWaypoint")
        ()
    
    override this.removeWaypointList(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, unitWaypointBehavior2: WaypointBehaviorBase, list_: BasicArrayList) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(unitWaypointBehavior2.getName()))
        ignore (stringBuffer.append(" Waypoints: "))
        ignore (stringBuffer.append(this.stringUtil.toString(list_)))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: removeWaypoint")
        ()
    
    override this.removeWaypointClear(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" Clearing removed waypoint").ToString(), this, "selected: removeWaypoint")
        ()
    
    override this.clearTarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" Cleared Target").ToString(), this, "selected: clearTarget")
        ()
    
    override this.addWaypointFromUser(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, advancedRTSGameLayer: PathFindingLayerInterface) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" Adding Waypoint to Selected: "))
        ignore (stringBuffer.append(advancedRTSGameLayer.getName()))
        if not (JR.same(advancedRTSGameLayer.getParentLayer(), null)) then
            ignore (stringBuffer.append(" With Parent: "))
            ignore (stringBuffer.append(advancedRTSGameLayer.getParentLayer().getName()))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: onWaypointEvent")
        ()
    
    override this.targetMovedSoRetarget(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" - target moved so retargeting").ToString(), this, "turnTo")
        ()


