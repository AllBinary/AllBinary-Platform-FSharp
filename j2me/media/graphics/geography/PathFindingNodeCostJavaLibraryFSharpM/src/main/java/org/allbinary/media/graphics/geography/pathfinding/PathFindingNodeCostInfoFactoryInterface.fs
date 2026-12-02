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
type PathFindingNodeCostInfoFactoryInterface =
    inherit PathFindingNodeCostInfoFactoryBaseInterface
    abstract getInstance : comingFromGeographicMapCellPosition: GeographicMapCellPosition * geographicMapCellPosition: GeographicMapCellPosition * costFromStart: int64 * costToEnd: int64 -> PathFindingNodeCostInfo
    abstract getInstance : comingFromGeographicMapCellPosition: GeographicMapCellPosition * geographicMapCellPosition: GeographicMapCellPosition -> PathFindingNodeCostInfo
    abstract getTotalCost : comingFromGeographicMapCellPosition: GeographicMapCellPosition * geographicMapCellPosition: GeographicMapCellPosition -> int64


