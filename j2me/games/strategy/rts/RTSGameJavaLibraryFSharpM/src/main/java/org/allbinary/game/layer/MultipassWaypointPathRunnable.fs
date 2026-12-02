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
type MultipassWaypointPathRunnable =
    inherit WaypointPathRunnableBase
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable basicArrayListUtil : BasicArrayListUtil
    [<DefaultValue(false)>] val mutable multipassState : MultipassState
    [<DefaultValue(false)>] val mutable done_ : bool
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable pathFindingInfo : obj
    [<DefaultValue(false)>] val mutable FIRST_RUNNABLE : Runnable
    [<DefaultValue(false)>] val mutable SECOND_RUNNABLE : Runnable
    [<DefaultValue(false)>] val mutable END_RUNNABLE : Runnable
    [<DefaultValue(false)>] val mutable ALREADY_ENDED_RUNNABLE : Runnable
    [<DefaultValue(false)>] val mutable currentPassRunnable : Runnable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not MultipassWaypointPathRunnable.jclinitDone then
            MultipassWaypointPathRunnable.jclinitDone <- true
            MultipassWaypointPathRunnable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_MultipassWaypointPathRunnable() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.basicArrayListUtil <- BasicArrayListUtil.getInstance()
        this.multipassState <- (new MultipassState())
        this.done_ <- false
        this.list <- this.basicArrayListUtil.getImmutableInstance()
        this.pathFindingInfo <- NullUtil.getInstance().NULL_OBJECT
        this.FIRST_RUNNABLE <- (new FirstRunnable(this, this))
        this.SECOND_RUNNABLE <- (new SecondRunnable(this, this))
        this.END_RUNNABLE <- (new EndRunnable(this, this))
        this.ALREADY_ENDED_RUNNABLE <- (new MultipassWaypointPathRunnable_jAnon1(this))
        this.currentPassRunnable <- this.FIRST_RUNNABLE
        ()
    
    new () as this =
        { inherit WaypointPathRunnableBase() }
        then
            this.jfields_MultipassWaypointPathRunnable()
    
    override this.setRunning(isRunning: bool) : unit =
        this.runningP <- isRunning
        if this.runningP then
            this.reset()
            this.done_ <- false
    
    override this.run() : unit =
        let mutable logUtil : LogUtil = LogUtil.getInstance()
        try
            this.currentPassRunnable.run()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                logUtil.put(commonStrings.EXCEPTION, this, commonStrings.RUN, e)
                this.setRunning(false)
            | _ -> reraise ()
    
    member this.reset2() : unit =
        this.multipassState.step <- 0
        this.multipassState.iteration <- 0
        this.multipassState.iteration2 <- 0
        this.pathFindingInfo <- NullUtil.getInstance().NULL_OBJECT
    
    member this.finish() : unit =
        this.reset2()
        this.currentPassRunnable <- this.ALREADY_ENDED_RUNNABLE
        this.done_ <- true
    
    override this.isDone() : bool =
        this.done_
    
    override this.reset() : unit =
        this.reset2()
        this.currentPassRunnable <- this.FIRST_RUNNABLE
        this.done_ <- false
    
    member this.processFirstRunnable() : unit =
        try
            ignore (this.pathFindingLayer.getWaypointRunnableLogHelper().start(this.pathFindingLayer))
            this.reset2()
            let mutable geographicMapCellPosition : GeographicMapCellPosition = this.pathFindingLayer.getCurrentGeographicMapCellPosition()
            if (JR.same(geographicMapCellPosition, null)) then
                raise ((new JException("Should never be running here")))
            this.pathFindingInfo <- this.targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathFindingInfo(geographicMapCellPosition)
            let mutable localPathFindingInfo : PathFindingInfo = (box (this.pathFindingInfo) :?> PathFindingInfo)
            this.list <- this.targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathsList(geographicMapCellPosition, localPathFindingInfo, this.multipassState)
            if not (JR.same(this.list, this.basicArrayListUtil.getImmutableInstance())) then
                this.END_RUNNABLE.run()
            else
                this.currentPassRunnable <- this.SECOND_RUNNABLE
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, commonStrings.RUN, e)
                this.setRunning(false)
                this.finish()
            | _ -> reraise ()
    
    member this.processSecondRunnable() : unit =
        try
            let mutable geographicMapCellPosition : GeographicMapCellPosition = this.pathFindingLayer.getCurrentGeographicMapCellPosition()
            let mutable localPathFindingInfo : PathFindingInfo = (box (this.pathFindingInfo) :?> PathFindingInfo)
            this.list <- this.targetPathFindingLayer.getWaypointBehavior().getWaypoint().getPathsList(geographicMapCellPosition, localPathFindingInfo, this.multipassState)
            if not (JR.same(this.list, this.basicArrayListUtil.getImmutableInstance())) then
                this.END_RUNNABLE.run()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, commonStrings.RUN, e)
                this.setRunning(false)
                this.finish()
            | _ -> reraise ()
    
    member this.processEndRunnable() : unit =
        try
            let mutable waypointBehavior : WaypointBehaviorBase = this.pathFindingLayer.getWaypointBehavior()
            waypointBehavior.setWaypointPathsList(this.list)
            ignore (this.pathFindingLayer.getWaypointRunnableLogHelper().end_(this.pathFindingLayer))
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, commonStrings.RUN, e)
                this.setRunning(false)
            | _ -> reraise ()
        this.finish()
        ()


[<AllowNullLiteral>]
type FirstRunnable =
    inherit ARunnable
    [<DefaultValue(false)>] val mutable multipassWaypointPathRunnable : MultipassWaypointPathRunnable
    [<DefaultValue(false)>] val mutable jouter : MultipassWaypointPathRunnable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not FirstRunnable.jclinitDone then
            FirstRunnable.jclinitDone <- true
            FirstRunnable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (jouter: MultipassWaypointPathRunnable, multipassWaypointPathRunnable: MultipassWaypointPathRunnable) as this =
        { inherit ARunnable() }
        then
            this.jouter <- jouter
            this.jctor1(multipassWaypointPathRunnable)
    member this.jctor1(multipassWaypointPathRunnable: MultipassWaypointPathRunnable) : unit =
        this.multipassWaypointPathRunnable <- multipassWaypointPathRunnable
        ()
    
    override this.run() : unit =
        this.multipassWaypointPathRunnable.processFirstRunnable()
        ()


[<AllowNullLiteral>]
type SecondRunnable =
    inherit ARunnable
    [<DefaultValue(false)>] val mutable multipassWaypointPathRunnable : MultipassWaypointPathRunnable
    [<DefaultValue(false)>] val mutable jouter : MultipassWaypointPathRunnable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SecondRunnable.jclinitDone then
            SecondRunnable.jclinitDone <- true
            SecondRunnable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (jouter: MultipassWaypointPathRunnable, multipassWaypointPathRunnable: MultipassWaypointPathRunnable) as this =
        { inherit ARunnable() }
        then
            this.jouter <- jouter
            this.jctor1(multipassWaypointPathRunnable)
    member this.jctor1(multipassWaypointPathRunnable: MultipassWaypointPathRunnable) : unit =
        this.multipassWaypointPathRunnable <- multipassWaypointPathRunnable
        ()
    
    override this.run() : unit =
        this.multipassWaypointPathRunnable.processSecondRunnable()
        ()


[<AllowNullLiteral>]
type EndRunnable =
    inherit ARunnable
    [<DefaultValue(false)>] val mutable multipassWaypointPathRunnable : MultipassWaypointPathRunnable
    [<DefaultValue(false)>] val mutable jouter : MultipassWaypointPathRunnable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not EndRunnable.jclinitDone then
            EndRunnable.jclinitDone <- true
            EndRunnable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (jouter: MultipassWaypointPathRunnable, multipassWaypointPathRunnable: MultipassWaypointPathRunnable) as this =
        { inherit ARunnable() }
        then
            this.jouter <- jouter
            this.jctor1(multipassWaypointPathRunnable)
    member this.jctor1(multipassWaypointPathRunnable: MultipassWaypointPathRunnable) : unit =
        this.multipassWaypointPathRunnable <- multipassWaypointPathRunnable
        ()
    
    override this.run() : unit =
        this.multipassWaypointPathRunnable.processEndRunnable()
        ()


[<AllowNullLiteral>]
type MultipassWaypointPathRunnable_jAnon1 =
    inherit ARunnable
    [<DefaultValue(false)>] val mutable jouter : MultipassWaypointPathRunnable
    new (jouter: MultipassWaypointPathRunnable) as this =
        { inherit ARunnable() }
        then
            this.jouter <- jouter
            ()
    override this.run() : unit =
        raise ((new JRuntimeException()))


