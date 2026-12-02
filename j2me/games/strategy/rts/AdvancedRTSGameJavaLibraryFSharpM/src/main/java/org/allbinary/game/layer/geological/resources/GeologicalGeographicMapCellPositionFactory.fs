namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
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
type GeologicalGeographicMapCellPositionFactory =
    [<DefaultValue(false)>] val mutable resourcePerMapCellType : int[]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeologicalGeographicMapCellPositionFactory.jclinitDone then
            GeologicalGeographicMapCellPositionFactory.jclinitDone <- true
            GeologicalGeographicMapCellPositionFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (resourcePerMapCellType: int[]) as this =
        {  }
        then
            this.jctor1(resourcePerMapCellType)
    member this.jctor1(resourcePerMapCellType: int[]) : unit =
        this.resourcePerMapCellType <- resourcePerMapCellType
        ()
    
    abstract getInstance : geographicMapInterface: BasicGeographicMap * i_column: int * i_row: int * columns: int * rows: int * width: int * height: int -> GeographicMapCellPosition
    default this.getInstance(geographicMapInterface: BasicGeographicMap, i_column: int, i_row: int, columns: int, rows: int, width: int, height: int) : GeographicMapCellPosition =
        let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable resources : int = this.resourcePerMapCellType.[tiledLayer.getCell(i_column, i_row)] + MyRandomFactory.getInstance().getAbsoluteNextInt(1000)
        (new GeologicalGeographicMapCellPosition(i_column, i_row, columns, rows, width, height, (new GeologicalResource(resources))))
    interface GeographicMapCellPositionFactoryInterface with
        member this.getInstance(jp0: BasicGeographicMap, jp1: int, jp2: int, jp3: int, jp4: int, jp5: int, jp6: int) : GeographicMapCellPosition = this.getInstance(jp0, jp1, jp2, jp3, jp4, jp5, jp6)


