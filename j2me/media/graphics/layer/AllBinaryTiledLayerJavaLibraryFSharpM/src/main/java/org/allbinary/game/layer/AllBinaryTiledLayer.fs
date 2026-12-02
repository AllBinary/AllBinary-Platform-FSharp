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
type AllBinaryTiledLayer =
    inherit Layer
    [<DefaultValue(false)>] val mutable cellWidth : int
    [<DefaultValue(false)>] val mutable cellHeight : int
    [<DefaultValue(false)>] val mutable halfWidth : int
    [<DefaultValue(false)>] val mutable halfHeight : int
    [<DefaultValue(false)>] val mutable halfCellWidth : int
    [<DefaultValue(false)>] val mutable halfCellHeight : int
    [<DefaultValue(false)>] val mutable dataId : Integer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AllBinaryTiledLayer.jclinitDone then
            AllBinaryTiledLayer.jclinitDone <- true
            AllBinaryTiledLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (dataId: Integer, width: int, height: int, cellWidth: int, cellHeight: int) as this =
        { inherit Layer(0, 0) }
        then
            this.jctor1(dataId, width, height, cellWidth, cellHeight)
    member this.jctor1(dataId: Integer, width: int, height: int, cellWidth: int, cellHeight: int) : unit =
        ()
        this.dataId <- dataId
        this.setLayerWidth(width)
        this.setLayerHeight(height)
        base.setPosition(0, 0, 0)
        this.cellWidth <- cellWidth
        this.cellHeight <- cellHeight
        this.halfWidth <- (this.getWidth() >>> 1)
        this.halfHeight <- (this.getHeight() >>> 1)
        this.halfCellWidth <- (cellWidth >>> 1)
        this.halfCellHeight <- (cellHeight >>> 1)
        ()
    
    abstract setCells : mapTwoDArray: int[][] -> unit
    default this.setCells(mapTwoDArray: int[][]) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("Start: r: "))
        ignore (stringBuffer.appendint(mapTwoDArray.Length))
        ignore (stringBuffer.append(" c: "))
        ignore (stringBuffer.appendint(mapTwoDArray.[0].Length))
        ignore (stringBuffer.append(" rows: "))
        ignore (stringBuffer.appendint(this.getRows()))
        ignore (stringBuffer.append(" columns: "))
        ignore (stringBuffer.appendint(this.getColumns()))
        this.logUtil.putF(stringBuffer.ToString(), this, "setCells")
        let mutable rows : int = this.getRows()
        let mutable columns : int = this.getColumns()
        let mutable col : int = 0
        while col < columns do
            let mutable row : int = 0
            while row < rows do
                this.setCell(col, row, mapTwoDArray.[row].[col])
                row <- row + 1
            col <- col + 1
    
    abstract updateCells : mapTwoDArray: int[][] * fromTileId: int * toTileId: int -> unit
    default this.updateCells(mapTwoDArray: int[][], fromTileId: int, toTileId: int) : unit =
        let mutable rows : int = this.getRows()
        let mutable columns : int = this.getColumns()
        let mutable col : int = 0
        while col < columns do
            let mutable row : int = 0
            while row < rows do
                if fromTileId = mapTwoDArray.[row].[col] then
                    mapTwoDArray.[row].[col] <- toTileId
                    this.setCell(col, row, mapTwoDArray.[row].[col])
                row <- row + 1
            col <- col + 1
    
    abstract getName : unit -> string
    default this.getName() : string =
        JR.getClass(this)
    
    override this.paint(graphics: Graphics) : unit =
        ()
    
    abstract paintThreed : graphics: Graphics -> unit
    default this.paintThreed(graphics: Graphics) : unit =
        ()
    
    abstract getX2 : unit -> int
    default this.getX2() : int =
        this.x + this.getWidth()
    
    abstract getY2 : unit -> int
    default this.getY2() : int =
        this.y + this.getHeight()
    
    abstract getZ2 : unit -> int
    default this.getZ2() : int =
        int ((int64 (this.z) + this.getDepth()))
    
    abstract getCellWidth : unit -> int
    default this.getCellWidth() : int =
        this.cellWidth
    
    abstract getCellHeight : unit -> int
    default this.getCellHeight() : int =
        this.cellHeight
    
    abstract getCell : col: int * row: int -> int
    default this.getCell(col: int, row: int) : int =
        -1
    
    abstract getColumns : unit -> int
    default this.getColumns() : int =
        -1
    
    abstract getRows : unit -> int
    default this.getRows() : int =
        -1
    
    abstract setCell : col: int * row: int * tileIndex: int -> unit
    default this.setCell(col: int, row: int, tileIndex: int) : unit =
        ()
    
    abstract getHalfWidth : unit -> int
    default this.getHalfWidth() : int =
        this.halfWidth
    
    abstract getHalfHeight : unit -> int
    default this.getHalfHeight() : int =
        this.halfHeight
    
    abstract getDataId : unit -> Integer
    default this.getDataId() : Integer =
        this.dataId
    
    abstract getHalfCellWidth : unit -> int
    default this.getHalfCellWidth() : int =
        this.halfCellWidth
    
    abstract getHalfCellHeight : unit -> int
    default this.getHalfCellHeight() : int =
        this.halfCellHeight
    
    abstract isOnTileLayer : column: int * row: int -> bool
    default this.isOnTileLayer(column: int, row: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if (((this.getColumns() > column) && (this.getRows() > row)) && (row >= 0)) && (column >= 0) then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract getAnimatedTile : animationTileIndex: int -> int
    default this.getAnimatedTile(animationTileIndex: int) : int =
        animationTileIndex
    interface NamedInterface with
        member this.getName() : string = this.getName()
    interface PaintableInterface with
        member this.paint(jp0: Graphics) : unit = this.paint(jp0)
        member this.paintThreed(jp0: Graphics) : unit = this.paintThreed(jp0)


