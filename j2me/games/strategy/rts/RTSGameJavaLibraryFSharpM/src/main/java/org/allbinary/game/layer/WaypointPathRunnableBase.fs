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
type WaypointPathRunnableBase =
    [<DefaultValue(false)>] val mutable layerDistanceUtil : LayerDistanceUtil
    [<DefaultValue(false)>] val mutable pathFindingLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] val mutable targetPathFindingLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] val mutable priorityP : int
    [<DefaultValue(false)>] val mutable runningP : bool
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointPathRunnableBase.jclinitDone then
            WaypointPathRunnableBase.jclinitDone <- true
            WaypointPathRunnableBase.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        {  }
        then
            this.jfields_WaypointPathRunnableBase()
    member this.jfields_WaypointPathRunnableBase() : unit =
        this.layerDistanceUtil <- LayerDistanceUtil.getInstance()
        this.pathFindingLayer <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        this.targetPathFindingLayer <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        this.priorityP <- Integer.MAX_VALUE
        ()
    
    abstract isRunning : unit -> bool
    default this.isRunning() : bool =
        this.runningP
    
    abstract setRunning : isRunning: bool -> unit
    default this.setRunning(isRunning: bool) : unit =
        this.runningP <- isRunning
    
    abstract setThread : thread: Thread -> unit
    default this.setThread(thread: Thread) : unit =
        ()
    
    abstract setTargetLayer : waypointLayer: PathFindingLayerInterface -> unit
    default this.setTargetLayer(waypointLayer: PathFindingLayerInterface) : unit =
        this.targetPathFindingLayer <- waypointLayer
        this.setPriority()
        ()
    
    abstract setPriority : unit -> unit
    default this.setPriority() : unit =
        let mutable pathFindingLayer : AllBinaryLayer = (box (this.pathFindingLayer) :?> AllBinaryLayer)
        let mutable targetLayer : AllBinaryLayer = (box (this.targetPathFindingLayer) :?> AllBinaryLayer)
        if not (JR.same(targetLayer, null)) then
            let mutable distance : int = this.layerDistanceUtil.getDistance(targetLayer, pathFindingLayer)
            let mutable distanceCategory : int = distance / 70
            this.priorityP <- distanceCategory
    
    abstract getTargetLayer : unit -> PathFindingLayerInterface
    default this.getTargetLayer() : PathFindingLayerInterface =
        this.targetPathFindingLayer
    
    abstract setUnitLayer : unitLayer: PathFindingLayerInterface -> unit
    default this.setUnitLayer(unitLayer: PathFindingLayerInterface) : unit =
        this.pathFindingLayer <- unitLayer
    
    abstract getPriority : unit -> int
    default this.getPriority() : int =
        this.priorityP
    
    abstract isDone : unit -> bool
    default this.isDone() : bool =
        true
    
    abstract run : unit -> unit
    default this.run() : unit =
        ()
    
    abstract reset : unit -> unit
    default this.reset() : unit =
        ()
    interface RunnableInterface with
        member this.isRunning() : bool = this.isRunning()
        member this.setRunning(jp0: bool) : unit = this.setRunning(jp0)
        member this.setThread(jp0: Thread) : unit = this.setThread(jp0)
    interface PriorityRunnable with
        member this.getPriority() : int = this.getPriority()
        member this.isDone() : bool = this.isDone()
        member this.reset() : unit = this.reset()
    interface Runnable with
        member this.run() : unit = this.run()


