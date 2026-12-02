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
type SimpleGeographicMap =
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable id : Integer
    [<DefaultValue(false)>] val mutable name : string
    [<DefaultValue(false)>] val mutable cellTypeIdToGeographicMapCellType : int[]
    [<DefaultValue(false)>] val mutable tiledLayer : AllBinaryTiledLayer
    [<DefaultValue(false)>] val mutable foregroundBasicColor : BasicColor
    [<DefaultValue(false)>] val mutable backgroundBasicColor : BasicColor
    [<DefaultValue(false)>] val mutable geographicMapCellTypeFactory : GeographicMapCellTypeFactory
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SimpleGeographicMap.jclinitDone then
            SimpleGeographicMap.jclinitDone <- true
            SimpleGeographicMap.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_SimpleGeographicMap() : unit =
        this.commonStrings <- CommonStrings.getInstance()
        this.foregroundBasicColor <- BasicColorFactory.getInstance().NULL_COLOR
        this.backgroundBasicColor <- BasicColorFactory.getInstance().NULL_COLOR
        this.geographicMapCellTypeFactory <- GeographicMapCellTypeFactory.getInstance()
        ()
    
    new (id_: Integer, name: string, cellTypeIdToGeographicMapCellType: int[], tiledLayer: AllBinaryTiledLayer, foregroundBasicColor: BasicColor, backgroundBasicColor: BasicColor) as this =
        {  }
        then
            this.jfields_SimpleGeographicMap()
            this.jctor1(id_, name, cellTypeIdToGeographicMapCellType, tiledLayer, foregroundBasicColor, backgroundBasicColor)
    member this.jctor1(id_: Integer, name: string, cellTypeIdToGeographicMapCellType: int[], tiledLayer: AllBinaryTiledLayer, foregroundBasicColor: BasicColor, backgroundBasicColor: BasicColor) : unit =
        this.id <- id_
        this.name <- name
        this.cellTypeIdToGeographicMapCellType <- cellTypeIdToGeographicMapCellType
        this.tiledLayer <- tiledLayer
        this.setBackgroundBasicColor(backgroundBasicColor)
        this.setForegroundBasicColor(foregroundBasicColor)
        ()
    
    abstract getId : unit -> Integer
    default this.getId() : Integer =
        this.id
    
    abstract getName : unit -> string
    default this.getName() : string =
        this.name
    
    abstract reset : unit -> unit
    default this.reset() : unit =
        ()
    
    abstract getAllBinaryTiledLayer : unit -> AllBinaryTiledLayer
    default this.getAllBinaryTiledLayer() : AllBinaryTiledLayer =
        this.tiledLayer
    
    abstract getCellTypeAt : cellPosition: GeographicMapCellPosition -> GeographicMapCellType
    default this.getCellTypeAt(cellPosition: GeographicMapCellPosition) : GeographicMapCellType =
        let mutable i_column : int = cellPosition.getColumn()
        let mutable i_row : int = cellPosition.getRow()
        let mutable cellTypeId : int = this.tiledLayer.getCell(i_column, i_row)
        if cellTypeId < 0 then
            cellTypeId <- this.tiledLayer.getAnimatedTile(cellTypeId)
        this.geographicMapCellTypeFactory.get(this.cellTypeIdToGeographicMapCellType.[cellTypeId])
    
    abstract getCellTypeFromMapCellTypeInt : cellTypeId: int -> int
    default this.getCellTypeFromMapCellTypeInt(cellTypeId: int) : int =
        this.cellTypeIdToGeographicMapCellType.[cellTypeId]
    
    abstract getForegroundBasicColor : unit -> BasicColor
    default this.getForegroundBasicColor() : BasicColor =
        this.foregroundBasicColor
    
    member this.setForegroundBasicColor(foregroundBasicColor: BasicColor) : unit =
        this.foregroundBasicColor <- foregroundBasicColor
    
    abstract getBackgroundBasicColor : unit -> BasicColor
    default this.getBackgroundBasicColor() : BasicColor =
        this.backgroundBasicColor
    
    member this.setBackgroundBasicColor(backgroundBasicColor: BasicColor) : unit =
        this.backgroundBasicColor <- backgroundBasicColor


