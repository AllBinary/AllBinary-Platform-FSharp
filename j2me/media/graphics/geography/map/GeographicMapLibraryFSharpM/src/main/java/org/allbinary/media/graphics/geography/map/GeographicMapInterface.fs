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
type GeographicMapInterface =
    abstract getId : unit -> Integer
    abstract getName : unit -> string
    abstract reset : unit -> unit
    abstract getAllBinaryTiledLayer : unit -> AllBinaryTiledLayer
    abstract getCellPositionsAt : layer: Layer * currentCellPositionArray: GeographicMapCellPosition[][] * cellPositionArray: GeographicMapCellPosition[][] -> bool
    abstract getCellPositionAtXY : x: int * y: int -> GeographicMapCellPosition
    abstract getCellPositionAtXYNoThrow : x: int * y: int -> GeographicMapCellPosition
    abstract getCellTypeFromMapCellTypeInt : cellTypeId: int -> int
    abstract getCellTypeAtXY : x: int * y: int -> GeographicMapCellType
    abstract getCellTypeAt : geographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellType
    abstract getGeographicMapCellPositionFactory : unit -> BasicGeographicMapCellPositionFactory
    abstract getGeographicMapCellPositionFactoryInterface : unit -> GeographicMapCellPositionFactoryInterface
    abstract getForegroundBasicColor : unit -> BasicColor
    abstract getBackgroundBasicColor : unit -> BasicColor


