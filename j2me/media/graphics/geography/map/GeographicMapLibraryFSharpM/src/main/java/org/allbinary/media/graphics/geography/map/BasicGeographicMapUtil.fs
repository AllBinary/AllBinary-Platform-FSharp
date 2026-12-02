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
type BasicGeographicMapUtil =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] static val mutable private jcell_instance : BasicGeographicMapUtil
    static member instance with get() : BasicGeographicMapUtil = (BasicGeographicMapUtil.jclinit(); BasicGeographicMapUtil.jcell_instance) and set (jvalue: BasicGeographicMapUtil) = (BasicGeographicMapUtil.jclinit(); BasicGeographicMapUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicGeographicMapUtil.jclinitDone then
            BasicGeographicMapUtil.jclinitDone <- true
            BasicGeographicMapUtil.jclinitBody()
    static member private jclinitBody() : unit =
        BasicGeographicMapUtil.jcell_instance <- (new BasicGeographicMapUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_BasicGeographicMapUtil()
    member this.jfields_BasicGeographicMapUtil() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    static member getInstance() : BasicGeographicMapUtil =
        BasicGeographicMapUtil.instance
    
    abstract getBorderingRow : direction: int * oldGeographicMapCellPosition: GeographicMapCellPosition -> int
    default this.getBorderingRow(direction: int, oldGeographicMapCellPosition: GeographicMapCellPosition) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable LOCATION_CHANGE : int = 1
        let jsw1 = direction
        let mutable jfall1 = false
        if jflow = 0 && (jfall1 || jsw1 = 0) then
            jret <- oldGeographicMapCellPosition.getRow()
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || jsw1 = 1) then
            jret <- oldGeographicMapCellPosition.getRow()
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || jsw1 = 2) then
            jret <- oldGeographicMapCellPosition.getRow() + LOCATION_CHANGE
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || jsw1 = 3) then
            jret <- oldGeographicMapCellPosition.getRow() - LOCATION_CHANGE
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || not (false || jsw1 = 0 || jsw1 = 1 || jsw1 = 2 || jsw1 = 3)) then
            raise ((new JException("Only Four Directions")))
            jfall1 <- true
        if jflow = 100001 then jflow <- 0
        jret
    
    abstract getBorderingColumn : direction: int * oldGeographicMapCellPosition: GeographicMapCellPosition -> int
    default this.getBorderingColumn(direction: int, oldGeographicMapCellPosition: GeographicMapCellPosition) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable LOCATION_CHANGE : int = 1
        let jsw2 = direction
        let mutable jfall2 = false
        if jflow = 0 && (jfall2 || jsw2 = 0) then
            jret <- oldGeographicMapCellPosition.getColumn() - LOCATION_CHANGE
            jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || jsw2 = 1) then
            jret <- oldGeographicMapCellPosition.getColumn() + LOCATION_CHANGE
            jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || jsw2 = 2) then
            jret <- oldGeographicMapCellPosition.getColumn()
            jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || jsw2 = 3) then
            jret <- oldGeographicMapCellPosition.getColumn()
            jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || not (false || jsw2 = 0 || jsw2 = 1 || jsw2 = 2 || jsw2 = 3)) then
            raise ((new JException("Only Four Directions")))
            jfall2 <- true
        if jflow = 100002 then jflow <- 0
        jret
    
    abstract isSameCellPosition : fromGeographicMapCellPosition: GeographicMapCellPosition * toGeographicMapCellPosition: GeographicMapCellPosition -> bool
    default this.isSameCellPosition(fromGeographicMapCellPosition: GeographicMapCellPosition, toGeographicMapCellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable fromColumn : int = fromGeographicMapCellPosition.getColumn()
        let mutable fromRow : int = fromGeographicMapCellPosition.getRow()
        let mutable goColumn : int = toGeographicMapCellPosition.getColumn()
        let mutable goRow : int = toGeographicMapCellPosition.getRow()
        if (fromColumn = goColumn) && (fromRow = goRow) then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract createAllBinaryTiledLayerArray : geographicMapInterfaceArray: BasicGeographicMap[] -> Layer[]
    default this.createAllBinaryTiledLayerArray(geographicMapInterfaceArray: BasicGeographicMap[]) : Layer[] =
        let mutable tiledLayerArray : Layer[] = (Array.zeroCreate<Layer> (geographicMapInterfaceArray.Length))
        this.getAllBinaryTiledLayerArray(geographicMapInterfaceArray, tiledLayerArray, 0)
    
    abstract getAllBinaryTiledLayerArray : geographicMapInterfaceArray: BasicGeographicMap[] * tiledLayerArray: Layer[] * startIndex: int -> Layer[]
    default this.getAllBinaryTiledLayerArray(geographicMapInterfaceArray: BasicGeographicMap[], tiledLayerArray: Layer[], startIndex: int) : Layer[] =
        let mutable geographicMapInterface : BasicGeographicMap = null
        let mutable size : int = geographicMapInterfaceArray.Length
        let mutable count : int = 0
        let mutable index : int = size + startIndex
        while ((index <- index - 1; index)) >= startIndex do
            geographicMapInterface <- geographicMapInterfaceArray.[index]
            tiledLayerArray.[(let jt = count in count <- count + 1; jt)] <- geographicMapInterface.getAllBinaryTiledLayer()
        tiledLayerArray
    
    abstract move : geographicMapInterfaceArray: BasicGeographicMap[] * dx: int * dy: int -> unit
    default this.move(geographicMapInterfaceArray: BasicGeographicMap[], dx: int, dy: int) : unit =
        let mutable geographicMapInterface : BasicGeographicMap = null
        let mutable size : int = geographicMapInterfaceArray.Length
        let mutable index : int = size
        while ((index <- index - 1; index)) >= 0 do
            geographicMapInterface <- geographicMapInterfaceArray.[index]
            geographicMapInterface.getAllBinaryTiledLayer().moveDXY(dx, dy)
    
    abstract setPosition : geographicMapInterfaceArray: BasicGeographicMap[] * x: int * y: int -> unit
    default this.setPosition(geographicMapInterfaceArray: BasicGeographicMap[], x: int, y: int) : unit =
        let mutable geographicMapInterface : BasicGeographicMap = null
        let mutable size : int = geographicMapInterfaceArray.Length
        let mutable index : int = size
        while ((index <- index - 1; index)) >= 0 do
            geographicMapInterface <- geographicMapInterfaceArray.[index]
            geographicMapInterface.getAllBinaryTiledLayer().setPosition(x, y, geographicMapInterface.getAllBinaryTiledLayer().getZP())


