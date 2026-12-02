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
type BasicGeographicMapCellPositionFactory =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable geographicMapCellPositionArray : GeographicMapCellPosition[][]
    [<DefaultValue(false)>] val mutable geographicMapInterface : BasicGeographicMap
    [<DefaultValue(false)>] val mutable geographicMapCellPositionFactoryInterface : GeographicMapCellPositionFactoryInterface
    [<DefaultValue(false)>] val mutable columns : int
    [<DefaultValue(false)>] val mutable rows : int
    [<DefaultValue(false)>] val mutable tiledLayer : AllBinaryTiledLayer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicGeographicMapCellPositionFactory.jclinitDone then
            BasicGeographicMapCellPositionFactory.jclinitDone <- true
            BasicGeographicMapCellPositionFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BasicGeographicMapCellPositionFactory() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new (geographicMapInterface: BasicGeographicMap) as this =
        {  }
        then
            this.jfields_BasicGeographicMapCellPositionFactory()
            this.jctor1(geographicMapInterface)
    member this.jctor1(geographicMapInterface: BasicGeographicMap) : unit =
        this.geographicMapInterface <- geographicMapInterface
        this.geographicMapCellPositionFactoryInterface <- this.geographicMapInterface.getGeographicMapCellPositionFactoryInterface()
        this.tiledLayer <- this.geographicMapInterface.getAllBinaryTiledLayer()
        this.columns <- this.tiledLayer.getColumns()
        this.rows <- this.tiledLayer.getRows()
        this.geographicMapCellPositionArray <- (JR.newArray2<GeographicMapCellPosition>(this.rows, this.columns))
        this.init()
        ()
    
    member this.init() : unit =
        let mutable tiledLayer : AllBinaryTiledLayer = this.tiledLayer
        let mutable columns : int = this.getColumns()
        let mutable rows : int = this.getRows()
        let mutable width : int = tiledLayer.getCellWidth()
        let mutable height : int = tiledLayer.getCellHeight()
        let mutable column : int = 0
        while column < columns do
            let mutable row : int = 0
            while row < rows do
                ignore (this.createInstance(column, row, width, height))
                row <- row + 1
            column <- column + 1
    
    abstract visit : geographicMapCelPositionFactoryInitVisitorInterface: GeographicMapCellPositionFactoryInitVisitorInterface -> unit
    default this.visit(geographicMapCelPositionFactoryInitVisitorInterface: GeographicMapCellPositionFactoryInitVisitorInterface) : unit =
        let mutable tiledLayer : AllBinaryTiledLayer = this.tiledLayer
        let mutable columns : int = this.getColumns()
        let mutable rows : int = this.getRows()
        try
            let mutable cellPosition : GeographicMapCellPosition = null
            let mutable column : int = 0
            while column < columns do
                let mutable row : int = 0
                while row < rows do
                    cellPosition <- this.getAt(column, row)
                    geographicMapCelPositionFactoryInitVisitorInterface.visit(tiledLayer, cellPosition)
                    row <- row + 1
                column <- column + 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonSeps : CommonSeps = CommonSeps.getInstance()
                this.logUtil.put((new StringMaker()).append(commonSeps.BRACKET_OPEN).appendint(rows).append(commonSeps.BRACKET_CLOSE).append(commonSeps.BRACKET_OPEN).appendint(columns).append(commonSeps.BRACKET_CLOSE).ToString(), this, "visit", e)
                raise (e)
            | _ -> reraise ()
    
    abstract getAt : i_column: int * i_row: int -> GeographicMapCellPosition
    default this.getAt(i_column: int, i_row: int) : GeographicMapCellPosition =
        this.geographicMapCellPositionArray.[i_row].[i_column]
    
    abstract getInstance : anotherMapGeographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellPosition
    default this.getInstance(anotherMapGeographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellPosition =
        this.getAt(anotherMapGeographicMapCellPosition.getColumn(), anotherMapGeographicMapCellPosition.getRow())
    
    abstract createInstance : i_column: int * i_row: int * width: int * height: int -> GeographicMapCellPosition
    default this.createInstance(i_column: int, i_row: int, width: int, height: int) : GeographicMapCellPosition =
        let mutable cellPositionCanBeNull : obj = this.geographicMapCellPositionArray.[i_row].[i_column]
        if (JR.same(cellPositionCanBeNull, null)) then
            cellPositionCanBeNull <- this.geographicMapCellPositionFactoryInterface.getInstance(this.geographicMapInterface, i_column, i_row, this.columns, this.rows, width, height)
            this.geographicMapCellPositionArray.[i_row].[i_column] <- (box (cellPositionCanBeNull) :?> GeographicMapCellPosition)
        (box (cellPositionCanBeNull) :?> GeographicMapCellPosition)
    
    abstract getColumns : unit -> int
    default this.getColumns() : int =
        this.columns
    
    abstract getRows : unit -> int
    default this.getRows() : int =
        this.rows


