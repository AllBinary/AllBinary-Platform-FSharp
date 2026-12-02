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
type RaceTrackData =
    [<DefaultValue(false)>] val mutable tileSetImage : Image
    [<DefaultValue(false)>] val mutable miniTileSetImage : Image
    [<DefaultValue(false)>] val mutable cellWidth : int
    [<DefaultValue(false)>] val mutable cellHeight : int
    [<DefaultValue(false)>] val mutable miniCellWidth : int
    [<DefaultValue(false)>] val mutable miniCellHeight : int
    [<DefaultValue(false)>] val mutable mapArray : int[][]
    [<DefaultValue(false)>] val mutable cellTypeIdToGeographicMapCellTypeArray : int[]
    [<DefaultValue(false)>] val mutable NO_OVER_PASSES_ARRAY : CellPosition[]
    [<DefaultValue(false)>] val mutable overPassGeographicMapCellPositionArray : CellPosition[]
    [<DefaultValue(false)>] val mutable id : Integer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackData.jclinitDone then
            RaceTrackData.jclinitDone <- true
            RaceTrackData.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RaceTrackData() : unit =
        this.tileSetImage <- NullImage.NULL_IMAGE
        this.miniTileSetImage <- NullImage.NULL_IMAGE
        this.cellWidth <- 0
        this.cellHeight <- 0
        this.miniCellWidth <- 0
        this.miniCellHeight <- 0
        this.mapArray <- NullUtil.getInstance().NULL_INT_ARRAY_ARRAY
        this.cellTypeIdToGeographicMapCellTypeArray <- NullUtil.getInstance().NULL_INT_ARRAY
        this.NO_OVER_PASSES_ARRAY <- (Array.zeroCreate<CellPosition> (0))
        this.overPassGeographicMapCellPositionArray <- this.NO_OVER_PASSES_ARRAY
        ()
    
    new (id_: Integer, cellWidth: int, cellHeight: int, miniCellWidth: int, miniCellHeight: int, cellTypeIdToGeographicMapCellTypeArray: int[], mapArray: int[][]) as this =
        {  }
        then
            this.jfields_RaceTrackData()
            this.jctor1(id_, cellWidth, cellHeight, miniCellWidth, miniCellHeight, cellTypeIdToGeographicMapCellTypeArray, mapArray)
    member this.jctor1(id_: Integer, cellWidth: int, cellHeight: int, miniCellWidth: int, miniCellHeight: int, cellTypeIdToGeographicMapCellTypeArray: int[], mapArray: int[][]) : unit =
        this.id <- id_
        this.cellWidth <- cellWidth
        this.cellHeight <- cellHeight
        this.miniCellWidth <- miniCellWidth
        this.miniCellHeight <- miniCellHeight
        this.mapArray <- mapArray
        this.cellTypeIdToGeographicMapCellTypeArray <- cellTypeIdToGeographicMapCellTypeArray
        ()
    
    abstract setMapArray : mapArray: int[][] -> unit
    default this.setMapArray(mapArray: int[][]) : unit =
        this.mapArray <- mapArray
    
    abstract getMapArray : unit -> int[][]
    default this.getMapArray() : int[][] =
        this.mapArray
    
    abstract setCellTypeIdToGeographicMapCellTypeArray : cellTypeIdToGeographicMapCellTypeArray: int[] -> unit
    default this.setCellTypeIdToGeographicMapCellTypeArray(cellTypeIdToGeographicMapCellTypeArray: int[]) : unit =
        this.cellTypeIdToGeographicMapCellTypeArray <- cellTypeIdToGeographicMapCellTypeArray
    
    abstract getCellTypeIdToGeographicMapCellTypeArray : unit -> int[]
    default this.getCellTypeIdToGeographicMapCellTypeArray() : int[] =
        this.cellTypeIdToGeographicMapCellTypeArray
    
    member this.setCellWidth(cellWidth: int) : unit =
        this.cellWidth <- cellWidth
    
    abstract getCellWidth : unit -> int
    default this.getCellWidth() : int =
        this.cellWidth
    
    member this.setCellHeight(cellHeight: int) : unit =
        this.cellHeight <- cellHeight
    
    abstract getCellHeight : unit -> int
    default this.getCellHeight() : int =
        this.cellHeight
    
    abstract getOverPassGeographicMapCellPositionArray : unit -> CellPosition[]
    default this.getOverPassGeographicMapCellPositionArray() : CellPosition[] =
        this.overPassGeographicMapCellPositionArray
    
    abstract setOverPassGeographicMapCellPositionArray : overPassGeographicMapCellPositionArray: CellPosition[] -> unit
    default this.setOverPassGeographicMapCellPositionArray(overPassGeographicMapCellPositionArray: CellPosition[]) : unit =
        this.overPassGeographicMapCellPositionArray <- overPassGeographicMapCellPositionArray
    
    abstract getTileSetImage : unit -> Image
    default this.getTileSetImage() : Image =
        this.tileSetImage
    
    abstract setTileSetImage : tileSetImage: Image -> unit
    default this.setTileSetImage(tileSetImage: Image) : unit =
        this.tileSetImage <- tileSetImage
    
    abstract getMiniTileSetImage : unit -> Image
    default this.getMiniTileSetImage() : Image =
        this.miniTileSetImage
    
    abstract setMiniTileSetImage : miniTileSetImage: Image -> unit
    default this.setMiniTileSetImage(miniTileSetImage: Image) : unit =
        this.miniTileSetImage <- miniTileSetImage
    
    abstract getMiniCellWidth : unit -> int
    default this.getMiniCellWidth() : int =
        this.miniCellWidth
    
    abstract setMiniCellWidth : miniCellWidth: int -> unit
    default this.setMiniCellWidth(miniCellWidth: int) : unit =
        this.miniCellWidth <- miniCellWidth
    
    abstract getMiniCellHeight : unit -> int
    default this.getMiniCellHeight() : int =
        this.miniCellHeight
    
    abstract setMiniCellHeight : miniCellHeight: int -> unit
    default this.setMiniCellHeight(miniCellHeight: int) : unit =
        this.miniCellHeight <- miniCellHeight
    
    abstract setId : id_: Integer -> unit
    default this.setId(id_: Integer) : unit =
        this.id <- id_
    
    abstract getId : unit -> Integer
    default this.getId() : Integer =
        this.id


