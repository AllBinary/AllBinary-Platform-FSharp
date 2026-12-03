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
type WorkWaypoint =
    inherit Waypoint
    [<DefaultValue(false)>] static val mutable private jcell_ID : Integer
    static member ID with get() : Integer = (WorkWaypoint.jclinit(); WorkWaypoint.jcell_ID) and set (jvalue: Integer) = (WorkWaypoint.jclinit(); WorkWaypoint.jcell_ID <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WorkWaypoint.jclinitDone then
            WorkWaypoint.jclinitDone <- true
            WorkWaypoint.jclinitBody()
    static member private jclinitBody() : unit =
        WorkWaypoint.jcell_ID <- SmallIntegerSingletonFactory.getInstance().getAt(25)
        ()
    
    new (ownerLayer: PathFindingLayerInterface) =
        { inherit Waypoint(ownerLayer, WorkSound.getInstance()) }
    
    abstract visit : unitLayer: UnitLayer -> unit
    default this.visit(unitLayer: UnitLayer) : unit =
        let mutable jflow = 0
        if unitLayer.getGroupInterface().[0] <> this.ownerLayer.getGroupInterface().[0] then
            jflow <- 1
        if jflow = 0 then
            let mutable size : int = this.getConnectedWaypointList().size()
            if size > 0 then
                let mutable occupyList : BasicArrayList = this.ownerLayer.getGeographicMapCellPositionArea().getOccupyingGeographicMapCellPositionList()
                let mutable outOfResources : bool = true
                let mutable geologicalGeographicMapCellPosition : GeologicalGeographicMapCellPosition = null
                let mutable geologicalResource : GeologicalResource = null
                let mutable index : int = occupyList.size()
                while ((index <- index - 1; index)) >= 0 do
                    geologicalGeographicMapCellPosition <- (box (occupyList.get(index)) :?> GeologicalGeographicMapCellPosition)
                    geologicalResource <- geologicalGeographicMapCellPosition.getGeologicalResource()
                    if geologicalResource.getTotal() >= 1 then
                        outOfResources <- false
                        let mutable maxResourceLoad : int = int (unitLayer.getMaxResourceLoad())
                        ignore (geologicalResource.remove(maxResourceLoad))
                        unitLayer.setLoad(maxResourceLoad)
                let mutable waypointInfoHudPaintable : WaypointInfoHudPaintable = (box (this.ownerLayer.getHudPaintable()) :?> WaypointInfoHudPaintable)
                if (JR.same(this.ownerLayer, waypointInfoHudPaintable.getRtsLayer())) then
                    waypointInfoHudPaintable.updateSelectionInfo()
                if not (outOfResources) then
                    let mutable unitWaypointBehavior : UnitWaypointBehavior = (box (unitLayer.getWaypointBehavior()) :?> UnitWaypointBehavior)
                    let mutable rtsLayer : RTSLayer = null
                    while jflow = 0 && (this.getConnectedWaypointList().size() > 0) do
                        rtsLayer <- (box (this.getConnectedWaypointList().get(0)) :?> RTSLayer)
                        if rtsLayer.isDestroyed() then
                            ignore (this.getConnectedWaypointList().remove(rtsLayer))
                        else
                            ignore (unitWaypointBehavior.insertWaypoint(0, rtsLayer))
                            jflow <- 100002
                        if jflow = 200002 then jflow <- 0
                    if jflow = 100002 then jflow <- 0
    
    override this.getType() : int =
        2


