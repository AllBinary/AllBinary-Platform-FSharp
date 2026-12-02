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
type MultiGeographicMapBehavior =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not MultiGeographicMapBehavior.jclinitDone then
            MultiGeographicMapBehavior.jclinitDone <- true
            MultiGeographicMapBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getCellTypeAt : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * geographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellType[]
    default this.getCellTypeAt(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellType[] =
        let mutable size : int = geographicMapInterfaceArray.Length
        let mutable cellType : GeographicMapCellType = GeographicMapCellType.NULL_GEOGRAPHIC_MAP_CELL_TYPE
        let mutable index : int = size
        while ((index <- index - 1; index)) >= 0 do
            cellType <- geographicMapInterfaceArray.[index].getCellTypeAt(geographicMapCellPosition)
            geographicMapCellTypeArray.[index] <- cellType
        geographicMapCellTypeArray


