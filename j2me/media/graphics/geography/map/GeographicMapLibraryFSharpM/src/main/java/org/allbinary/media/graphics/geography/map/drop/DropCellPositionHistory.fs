namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2011 AllBinary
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
type DropCellPositionHistory =
    [<DefaultValue(false)>] val mutable cellPositionFactory : CellPositionFactory
    [<DefaultValue(false)>] val mutable positionList : BasicArrayList
    [<DefaultValue(false)>] val mutable layerList : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jcell_SINGLETON : DropCellPositionHistory
    static member SINGLETON with get() : DropCellPositionHistory = (DropCellPositionHistory.jclinit(); DropCellPositionHistory.jcell_SINGLETON) and set (jvalue: DropCellPositionHistory) = (DropCellPositionHistory.jclinit(); DropCellPositionHistory.jcell_SINGLETON <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not DropCellPositionHistory.jclinitDone then
            DropCellPositionHistory.jclinitDone <- true
            DropCellPositionHistory.jclinitBody()
    static member private jclinitBody() : unit =
        DropCellPositionHistory.jcell_SINGLETON <- (new DropCellPositionHistory())
        ()
    new () as this =
        {  }
        then
            this.jfields_DropCellPositionHistory()
    member this.jfields_DropCellPositionHistory() : unit =
        this.cellPositionFactory <- CellPositionFactory.getInstance()
        this.positionList <- (new BasicArrayListD())
        this.layerList <- (new BasicArrayListD())
        ()
    
    static member getInstance() : DropCellPositionHistory =
        DropCellPositionHistory.SINGLETON
    
    abstract add : cellPosition: CellPosition * layerInterface: AllBinaryLayer -> unit
    default this.add(cellPosition: CellPosition, layerInterface: AllBinaryLayer) : unit =
        ignore (this.positionList.add(cellPosition))
        ignore (this.layerList.add(layerInterface))
        ()
    
    abstract addAll : list_: BasicArrayList * layerInterface: AllBinaryLayer -> unit
    default this.addAll(list_: BasicArrayList, layerInterface: AllBinaryLayer) : unit =
        let mutable index : int = list_.size() - 1
        while index >= 0 do
            this.add((box (list_.get(index)) :?> CellPosition), layerInterface)
            index <- index - 1
    
    abstract remove : cellPosition: CellPosition -> unit
    default this.remove(cellPosition: CellPosition) : unit =
        let mutable index : int = this.positionList.indexOf(cellPosition)
        if index >= 0 then
            ignore (this.positionList.removeAt(index))
            ignore (this.layerList.removeAt(index))
    
    abstract removeAll : layerInterface: AllBinaryLayer -> unit
    default this.removeAll(layerInterface: AllBinaryLayer) : unit =
        let mutable index : int = 0
        while index <> (-1) do
            index <- this.layerList.indexOf(layerInterface)
            if index >= 0 then
                ignore (this.positionList.removeAt(index))
                ignore (this.layerList.removeAt(index))
    
    abstract clear : unit -> unit
    default this.clear() : unit =
        this.positionList.clear()
        this.layerList.clear()
        ()
    
    abstract isCellPositionWithDrop : cellPosition: CellPosition -> bool
    default this.isCellPositionWithDrop(cellPosition: CellPosition) : bool =
        this.positionList.contains(cellPosition)
    
    abstract anyCellPositionWithDrop : list_: BasicArrayList -> bool
    default this.anyCellPositionWithDrop(list_: BasicArrayList) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable index : int = list_.size() - 1
        while jflow = 0 && (index >= 0) do
            if this.isCellPositionWithDrop((box (list_.get(index)) :?> CellPosition)) then
                jret <- true
                jflow <- 1
            if jflow = 200003 then jflow <- 0
            if jflow = 0 then index <- index - 1
        if jflow = 100003 then jflow <- 0
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract getCellPositionWithDrop : list_: BasicArrayList -> CellPosition
    default this.getCellPositionWithDrop(list_: BasicArrayList) : CellPosition =
        let mutable jflow = 0
        let mutable jret : CellPosition = Unchecked.defaultof<CellPosition>
        let mutable cellPosition : CellPosition = null
        let mutable index : int = list_.size() - 1
        while jflow = 0 && (index >= 0) do
            cellPosition <- (box (list_.get(index)) :?> CellPosition)
            if this.isCellPositionWithDrop(cellPosition) then
                jret <- cellPosition
                jflow <- 1
            if jflow = 200004 then jflow <- 0
            if jflow = 0 then index <- index - 1
        if jflow = 100004 then jflow <- 0
        if jflow = 0 then
            jret <- this.cellPositionFactory.NONE
            jflow <- 1
        jret
    
    abstract getLayerInterface : cellPosition: CellPosition -> AllBinaryLayer
    default this.getLayerInterface(cellPosition: CellPosition) : AllBinaryLayer =
        let mutable jflow = 0
        let mutable jret : AllBinaryLayer = Unchecked.defaultof<AllBinaryLayer>
        let mutable index : int = this.positionList.indexOf(cellPosition)
        if index >= 0 then
            jret <- (box (this.layerList.get(index)) :?> AllBinaryLayer)
            jflow <- 1
        else
            jret <- AllBinaryLayer.NULL_ALLBINARY_LAYER
            jflow <- 1
        jret


