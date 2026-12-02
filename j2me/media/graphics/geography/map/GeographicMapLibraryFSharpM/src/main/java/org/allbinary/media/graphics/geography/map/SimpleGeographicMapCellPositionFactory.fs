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
type SimpleGeographicMapCellPositionFactory =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_GEOGRAPHIC_MAP_CELL_POSITION : GeographicMapCellPosition
    static member NULL_GEOGRAPHIC_MAP_CELL_POSITION with get() : GeographicMapCellPosition = (SimpleGeographicMapCellPositionFactory.jclinit(); SimpleGeographicMapCellPositionFactory.jcell_NULL_GEOGRAPHIC_MAP_CELL_POSITION) and set (jvalue: GeographicMapCellPosition) = (SimpleGeographicMapCellPositionFactory.jclinit(); SimpleGeographicMapCellPositionFactory.jcell_NULL_GEOGRAPHIC_MAP_CELL_POSITION <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SimpleGeographicMapCellPositionFactory.jclinitDone then
            SimpleGeographicMapCellPositionFactory.jclinitDone <- true
            SimpleGeographicMapCellPositionFactory.jclinitBody()
    static member private jclinitBody() : unit =
        SimpleGeographicMapCellPositionFactory.jcell_NULL_GEOGRAPHIC_MAP_CELL_POSITION <- (new GeographicMapCellPosition(-1, -1, -1, -1, -1, -1))
        ()
    new () =
        {  }
    
    abstract getInstance : geographicMapInterface: BasicGeographicMap * i_column: int * i_row: int * columns: int * rows: int * width: int * height: int -> GeographicMapCellPosition
    default this.getInstance(geographicMapInterface: BasicGeographicMap, i_column: int, i_row: int, columns: int, rows: int, width: int, height: int) : GeographicMapCellPosition =
        (new GeographicMapCellPosition(i_column, i_row, columns, rows, width, height))
    interface GeographicMapCellPositionFactoryInterface with
        member this.getInstance(jp0: BasicGeographicMap, jp1: int, jp2: int, jp3: int, jp4: int, jp5: int, jp6: int) : GeographicMapCellPosition = this.getInstance(jp0, jp1, jp2, jp3, jp4, jp5, jp6)


