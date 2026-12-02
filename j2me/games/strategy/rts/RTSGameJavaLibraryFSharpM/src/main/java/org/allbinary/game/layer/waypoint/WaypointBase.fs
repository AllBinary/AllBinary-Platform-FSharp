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
type WaypointBase =
    [<DefaultValue(false)>] val mutable connectedWaypointList : BasicArrayList
    [<DefaultValue(false)>] val mutable sound : Sound
    [<DefaultValue(false)>] val mutable allBinaryGameLayerManagerP : AllBinaryGameLayerManager
    [<DefaultValue(false)>] static val mutable private jcell_NULL_WAYPOINT_BASE : WaypointBase
    static member NULL_WAYPOINT_BASE with get() : WaypointBase = (WaypointBase.jclinit(); WaypointBase.jcell_NULL_WAYPOINT_BASE) and set (jvalue: WaypointBase) = (WaypointBase.jclinit(); WaypointBase.jcell_NULL_WAYPOINT_BASE <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointBase.jclinitDone then
            WaypointBase.jclinitDone <- true
            WaypointBase.jclinitBody()
    static member private jclinitBody() : unit =
        WaypointBase.jcell_NULL_WAYPOINT_BASE <- (new WaypointBase(NoSound.getInstance()))
        ()
    member this.jfields_WaypointBase() : unit =
        this.connectedWaypointList <- (new BasicArrayListD())
        this.allBinaryGameLayerManagerP <- AllBinaryGameLayerManager.getNullInstance()
        ()
    
    new (sound: Sound) as this =
        {  }
        then
            this.jfields_WaypointBase()
            this.jctor1(sound)
    member this.jctor1(sound: Sound) : unit =
        this.sound <- sound
        ()
    
    abstract getSound : unit -> Sound
    default this.getSound() : Sound =
        this.sound
    
    abstract setAllBinaryGameLayerManager : allBinaryGameLayerManager: AllBinaryGameLayerManager -> unit
    default this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        this.allBinaryGameLayerManagerP <- allBinaryGameLayerManager
    
    abstract getConnectedWaypointList : unit -> BasicArrayList
    default this.getConnectedWaypointList() : BasicArrayList =
        this.connectedWaypointList
    
    abstract onEvent : eventObject: AllBinaryEventObject -> unit
    default this.onEvent(eventObject: AllBinaryEventObject) : unit =
        ForcedLogUtil.log(EventStrings.getInstance().PERFORMANCE_MESSAGE, this)
        ()
    
    abstract getPathFindingInfo : geographicMapCellPosition: GeographicMapCellPosition -> PathFindingInfo
    default this.getPathFindingInfo(geographicMapCellPosition: GeographicMapCellPosition) : PathFindingInfo =
        raise ((new JRuntimeException()))
    
    abstract getPathsList : geographicMapCellPosition: GeographicMapCellPosition * pathFindingInfo: PathFindingInfo * multipassState: MultipassState -> BasicArrayList
    default this.getPathsList(geographicMapCellPosition: GeographicMapCellPosition, pathFindingInfo: PathFindingInfo, multipassState: MultipassState) : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract getPathsListRunnable : geographicMapCellPosition: GeographicMapCellPosition -> BasicArrayList
    default this.getPathsListRunnable(geographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract getPathsListFromCacheOnly : geographicMapCellPosition: GeographicMapCellPosition -> BasicArrayList
    default this.getPathsListFromCacheOnly(geographicMapCellPosition: GeographicMapCellPosition) : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract visit : unitLayer: PathFindingLayerInterface -> unit
    default this.visit(unitLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract reset : unit -> unit
    default this.reset() : unit =
        ()
    
    abstract getType : unit -> int
    default this.getType() : int =
        0
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


