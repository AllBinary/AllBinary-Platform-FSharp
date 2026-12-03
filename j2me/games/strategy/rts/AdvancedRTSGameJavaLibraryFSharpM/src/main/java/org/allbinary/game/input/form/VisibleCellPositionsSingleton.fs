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
type VisibleCellPositionsSingleton =
    [<DefaultValue(false)>] val mutable stationaryVisibleCellPositions : int16[][]
    [<DefaultValue(false)>] val mutable visibleCellPositions : int16[][]
    [<DefaultValue(false)>] val mutable currentlyVisibleCellPositions : int16[][]
    [<DefaultValue(false)>] val mutable ALL_VISIBLE_TILEDLAYER : SimpleTiledLayer
    [<DefaultValue(false)>] val mutable simpleTiledLayer : SimpleTiledLayer
    [<DefaultValue(false)>] val mutable paintSimpleTiledLayer : SimpleTiledLayer
    [<DefaultValue(false)>] val mutable currentIndex : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : VisibleCellPositionsSingleton
    static member instance with get() : VisibleCellPositionsSingleton = (VisibleCellPositionsSingleton.jclinit(); VisibleCellPositionsSingleton.jcell_instance) and set (jvalue: VisibleCellPositionsSingleton) = (VisibleCellPositionsSingleton.jclinit(); VisibleCellPositionsSingleton.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not VisibleCellPositionsSingleton.jclinitDone then
            VisibleCellPositionsSingleton.jclinitDone <- true
            VisibleCellPositionsSingleton.jclinitBody()
    static member private jclinitBody() : unit =
        VisibleCellPositionsSingleton.jcell_instance <- (new VisibleCellPositionsSingleton())
        ()
    member this.jfields_VisibleCellPositionsSingleton() : unit =
        this.stationaryVisibleCellPositions <- NullUtil.getInstance().NULL_SHORT_ARRAY_ARRAY
        this.visibleCellPositions <- NullUtil.getInstance().NULL_SHORT_ARRAY_ARRAY
        this.currentlyVisibleCellPositions <- NullUtil.getInstance().NULL_SHORT_ARRAY_ARRAY
        this.ALL_VISIBLE_TILEDLAYER <- (new SimpleTiledLayer(0, 0, 0, 0))
        this.simpleTiledLayer <- this.ALL_VISIBLE_TILEDLAYER
        this.paintSimpleTiledLayer <- this.ALL_VISIBLE_TILEDLAYER
        ()
    
    static member getInstance() : VisibleCellPositionsSingleton =
        VisibleCellPositionsSingleton.instance
    
    new () as this =
        {  }
        then
            this.jfields_VisibleCellPositionsSingleton()
            this.jctor1()
    member this.jctor1() : unit =
        LocalPlayerBuildingEventHandler.getInstance().addListenerInterface(this)
        ScrollMapEventHandler.getInstance().addListenerInterface(this)
        ()
    
    abstract init : simpleTiledLayer: SimpleTiledLayer -> unit
    default this.init(simpleTiledLayer: SimpleTiledLayer) : unit =
        this.paintSimpleTiledLayer <- this.ALL_VISIBLE_TILEDLAYER
        this.currentIndex <- 0
        let mutable rows : int = simpleTiledLayer.getRows()
        let mutable columns : int = simpleTiledLayer.getColumns()
        this.stationaryVisibleCellPositions <- (JR.newArray2<int16>(rows, columns))
        this.visibleCellPositions <- (JR.newArray2<int16>(rows, columns))
        this.currentlyVisibleCellPositions <- (JR.newArray2<int16>(rows, columns))
        this.setSimpleTiledLayer(simpleTiledLayer)
        ()
    
    abstract onEvent : eventObject: AllBinaryEventObject -> unit
    default this.onEvent(eventObject: AllBinaryEventObject) : unit =
        ForcedLogUtil.log(EventStrings.getInstance().PERFORMANCE_MESSAGE, this)
        ()
    
    abstract onBuildingEvent : event_: RTSLayerEvent -> unit
    default this.onBuildingEvent(event_: RTSLayerEvent) : unit =
        this.paintSimpleTiledLayer <- this.simpleTiledLayer
    
    abstract onMoveEvent : scrollMapEvent: ScrollMapEvent -> unit
    default this.onMoveEvent(scrollMapEvent: ScrollMapEvent) : unit =
        this.move(scrollMapEvent.getDx(), scrollMapEvent.getDy())
        ()
    
    abstract addStationaryCellPositions : list_: BasicArrayList -> unit
    default this.addStationaryCellPositions(list_: BasicArrayList) : unit =
        let mutable index : int = list_.size() - 1
        while index >= 0 do
            let mutable cellPosition : CellPosition = (box (list_.get(index)) :?> CellPosition)
            this.stationaryVisibleCellPositions.[cellPosition.getRow()].[cellPosition.getColumn()] <- this.stationaryVisibleCellPositions.[cellPosition.getRow()].[cellPosition.getColumn()] + 1s
            index <- index - 1
    
    abstract removeStationaryCellPositions : list_: BasicArrayList -> unit
    default this.removeStationaryCellPositions(list_: BasicArrayList) : unit =
        let mutable index : int = list_.size() - 1
        while index >= 0 do
            let mutable cellPosition : CellPosition = (box (list_.get(index)) :?> CellPosition)
            this.stationaryVisibleCellPositions.[cellPosition.getRow()].[cellPosition.getColumn()] <- this.stationaryVisibleCellPositions.[cellPosition.getRow()].[cellPosition.getColumn()] - 1s
            index <- index - 1
    
    abstract update : unit -> unit
    default this.update() : unit =
        if this.currentIndex = 0 then
            let mutable temp : int16[][] = this.currentlyVisibleCellPositions
            this.currentlyVisibleCellPositions <- this.visibleCellPositions
            this.visibleCellPositions <- temp
            let mutable index : int = this.visibleCellPositions.Length - 1
            while index >= 0 do
                let mutable index2 : int = this.visibleCellPositions.[0].Length - 1
                while index2 >= 0 do
                    this.visibleCellPositions.[index].[index2] <- this.stationaryVisibleCellPositions.[index].[index2]
                    index2 <- index2 - 1
                index <- index - 1
        this.currentIndex <- this.currentIndex + 1
        if this.currentIndex > 10 then
            this.currentIndex <- 0
    
    abstract shouldProcess : unit -> bool
    default this.shouldProcess() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.currentIndex = 0 then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract addCellPositions : list_: BasicArrayList -> unit
    default this.addCellPositions(list_: BasicArrayList) : unit =
        let mutable index : int = list_.size() - 1
        while index >= 0 do
            let mutable cellPosition : CellPosition = (box (list_.get(index)) :?> CellPosition)
            this.visibleCellPositions.[cellPosition.getRow()].[cellPosition.getColumn()] <- this.visibleCellPositions.[cellPosition.getRow()].[cellPosition.getColumn()] + 1s
            index <- index - 1
    
    abstract isVisible : cellPosition: CellPosition -> bool
    default this.isVisible(cellPosition: CellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if int (int (this.visibleCellPositions.[cellPosition.getRow()].[cellPosition.getColumn()])) > 0 then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract move : dx: int * dy: int -> unit
    default this.move(dx: int, dy: int) : unit =
        ignore (this.getSimpleTiledLayer().moveDXY(dx, dy))
        ()
    
    abstract paint : graphics: Graphics -> unit
    default this.paint(graphics: Graphics) : unit =
        ignore (this.paintSimpleTiledLayer.paint(graphics, this.currentlyVisibleCellPositions))
        ()
    
    member this.setSimpleTiledLayer(simpleTiledLayer: SimpleTiledLayer) : unit =
        this.simpleTiledLayer <- simpleTiledLayer
    
    abstract getSimpleTiledLayer : unit -> SimpleTiledLayer
    default this.getSimpleTiledLayer() : SimpleTiledLayer =
        this.simpleTiledLayer
    interface BuildingEventListenerInterface with
        member this.onBuildingEvent(jp0: RTSLayerEvent) : unit = this.onBuildingEvent(jp0)
    interface ScrollMapEventListenerInterface with
        member this.onMoveEvent(jp0: ScrollMapEvent) : unit = this.onMoveEvent(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


