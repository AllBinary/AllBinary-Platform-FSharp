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
type AllBinaryJ2METiledLayer =
    inherit AllBinaryTiledLayer
    [<DefaultValue(false)>] val mutable tiledLayerP : TiledLayer
    [<DefaultValue(false)>] val mutable debugColor : int
    [<DefaultValue(false)>] val mutable font2 : Font
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AllBinaryJ2METiledLayer.jclinitDone then
            AllBinaryJ2METiledLayer.jclinitDone <- true
            AllBinaryJ2METiledLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_AllBinaryJ2METiledLayer() : unit =
        this.font2 <- Font.getFont(Font.FACE_SYSTEM, Font.STYLE_PLAIN, 4)
        ()
    
    new (dataId: Integer, tiledLayer: TiledLayer, mapTwoDArray: int[][], debugColor: int) as this =
        { inherit AllBinaryTiledLayer(dataId, tiledLayer.getWidth(), tiledLayer.getHeight(), tiledLayer.getCellWidth(), tiledLayer.getCellHeight()) }
        then
            this.jfields_AllBinaryJ2METiledLayer()
            this.jctor1(dataId, tiledLayer, mapTwoDArray, debugColor)
    member this.jctor1(dataId: Integer, tiledLayer: TiledLayer, mapTwoDArray: int[][], debugColor: int) : unit =
        ()
        this.tiledLayerP <- tiledLayer
        this.debugColor <- debugColor
        this.setCells(mapTwoDArray)
        ()
    
    override this.paint(graphics: Graphics) : unit =
        this.tiledLayerP.paint(graphics)
        ()
    
    abstract paintDebug : graphics: Graphics -> unit
    default this.paintDebug(graphics: Graphics) : unit =
        let mutable jflow = 0
        let mutable font : Font = graphics.getFont()
        graphics.setFont(this.font2)
        graphics.setColor(this.debugColor)
        let mutable x : int = this.tiledLayerP.getX()
        let mutable y : int = this.tiledLayerP.getY()
        let mutable firstColumn : int = 0
        let mutable firstRow : int = 0
        let mutable totalColumns : int = this.tiledLayerP.getColumns()
        let mutable totalRows : int = this.tiledLayerP.getRows()
        let mutable x0 : int = x
        let mutable tile : int = 0
        let mutable tileHeight : int = this.tiledLayerP.getCellHeight()
        let mutable tileWidth : int = this.tiledLayerP.getCellWidth()
        let mutable commonSeps : CommonSeps = CommonSeps.getInstance()
        let mutable stringMaker : StringMaker = (new StringMaker())
        let mutable rowIndex : int = firstRow
        while jflow = 0 && (rowIndex < totalRows) do
            x <- x0
            let mutable columnIndex : int = firstColumn
            while jflow = 0 && (columnIndex < totalColumns) do
                tile <- this.tiledLayerP.getCell(columnIndex, rowIndex)
                if tile < 0 then
                    tile <- this.tiledLayerP.getAnimatedTile(tile)
                if tile = 0 then
                    jflow <- 200002
                if jflow = 0 then
                    tile <- tile - 1
                    ignore (stringMaker.delete(0, stringMaker.length()))
                    graphics.drawString(stringMaker.appendint(columnIndex).append(commonSeps.COMMA).appendint(rowIndex).append(commonSeps.COLON).appendint(tile).ToString(), (x + 5), (y + 10), 0)
                if jflow = 200002 then jflow <- 0
                if jflow = 0 then columnIndex <- columnIndex + 1
                if jflow = 0 then x <- x + tileWidth
            if jflow = 100002 then jflow <- 0
            if jflow = 200001 then jflow <- 0
            if jflow = 0 then rowIndex <- rowIndex + 1
            if jflow = 0 then y <- y + tileHeight
        if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            graphics.setFont(font)
        ()
    
    override this.moveDXY(dx: int, dy: int) : unit =
        this.tiledLayerP.move(dx, dy)
        base.moveDXY(-(dx), -(dy))
        ()
    
    override this.setPosition(x: int, y: int, z: int) : unit =
        this.tiledLayerP.setPosition(x, y)
        base.setPosition(-(x), -(y), z)
        ()
    
    abstract getTiledLayer : unit -> TiledLayer
    default this.getTiledLayer() : TiledLayer =
        this.tiledLayerP
    
    override this.getCellWidth() : int =
        this.tiledLayerP.getCellWidth()
    
    override this.getCellHeight() : int =
        this.tiledLayerP.getCellHeight()
    
    override this.getCell(col: int, row: int) : int =
        this.tiledLayerP.getCell(col, row)
    
    override this.getColumns() : int =
        this.tiledLayerP.getColumns()
    
    override this.getRows() : int =
        this.tiledLayerP.getRows()
    
    override this.setCell(col: int, row: int, index: int) : unit =
        this.tiledLayerP.setCell(col, row, index)
        ()
    
    override this.getAnimatedTile(animationTileIndex: int) : int =
        this.tiledLayerP.getAnimatedTile(animationTileIndex)


