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
type CachingGeographicMapCellPositionFactory =
    inherit BasicGeographicMapCellPositionFactory
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CachingGeographicMapCellPositionFactory.jclinitDone then
            CachingGeographicMapCellPositionFactory.jclinitDone <- true
            CachingGeographicMapCellPositionFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (geographicMapInterface: BasicGeographicMap) =
        { inherit BasicGeographicMapCellPositionFactory(geographicMapInterface) }
    
    override this.createInstance(i_column: int, i_row: int, width: int, height: int) : GeographicMapCellPosition =
        let mutable hashtable : ABHashtable = GeographicMapCellPositionFactory.getHashtable()
        let mutable cellPositionKey : string = CellPosition.toStringColRow(i_column, i_row)
        let mutable cellPositionCanBeNull : obj = hashtable.get(cellPositionKey)
        if (JR.same(cellPositionCanBeNull, null)) then
            cellPositionCanBeNull <- this.geographicMapCellPositionFactoryInterface.getInstance(this.geographicMapInterface, i_column, i_row, this.getColumns(), this.getRows(), width, height)
            this.geographicMapCellPositionArray.[i_row].[i_column] <- (box (cellPositionCanBeNull) :?> GeographicMapCellPosition)
            ignore (hashtable.put(cellPositionKey, cellPositionCanBeNull))
        (box (cellPositionCanBeNull) :?> GeographicMapCellPosition)


