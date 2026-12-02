namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type TopViewCharacterInterface =
    abstract terrainMove : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * x: int * y: int -> unit
    abstract terrainEvent : x: int * y: int * geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * geographicMapCellPosition: GeographicMapCellPosition -> unit
    abstract move : unit -> unit
    abstract upp : unit -> unit
    abstract leftp : unit -> unit
    abstract rightp : unit -> unit
    abstract reset : unit -> unit


