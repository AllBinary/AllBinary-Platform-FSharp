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
type WaypointPathRunnable =
    inherit WaypointPathRunnableBase
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointPathRunnable.jclinitDone then
            WaypointPathRunnable.jclinitDone <- true
            WaypointPathRunnable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_WaypointPathRunnable() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new () as this =
        { inherit WaypointPathRunnableBase() }
        then
            this.jfields_WaypointPathRunnable()
    
    override this.run() : unit =
        try
            ignore (this.pathFindingLayer.getWaypointRunnableLogHelper().start(this.pathFindingLayer))
            let mutable waypointBehavior : WaypointBehaviorBase = this.pathFindingLayer.getWaypointBehavior()
            let mutable geographicMapCellPosition : GeographicMapCellPosition = this.pathFindingLayer.getCurrentGeographicMapCellPosition()
            if (JR.same(geographicMapCellPosition, null)) then
                raise ((new JException("Should never be running here")))
            waypointBehavior.setWaypointPathsList(this.targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathsListRunnable(geographicMapCellPosition))
            ignore (this.pathFindingLayer.getWaypointRunnableLogHelper().end_(this.pathFindingLayer))
            ignore (Thread.sleep((15L + int64 ((this.priorityP * 2)))))
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, commonStrings.RUN, e)
                this.setRunning(false)
            | _ -> reraise ()
    
    override this.isDone() : bool =
        true


