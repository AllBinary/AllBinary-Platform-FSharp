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
type GeologicalGeographicMapCellPosition =
    inherit GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable geologicalResource : GeologicalResource
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeologicalGeographicMapCellPosition.jclinitDone then
            GeologicalGeographicMapCellPosition.jclinitDone <- true
            GeologicalGeographicMapCellPosition.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (column: int, row: int, columns: int, rows: int, width: int, height: int, geologicalResource: GeologicalResource) as this =
        { inherit GeographicMapCellPosition(column, row, columns, rows, width, height) }
        then
            this.jctor1(column, row, columns, rows, width, height, geologicalResource)
    member this.jctor1(column: int, row: int, columns: int, rows: int, width: int, height: int, geologicalResource: GeologicalResource) : unit =
        ()
        this.geologicalResource <- geologicalResource
        ()
    
    abstract getGeologicalResource : unit -> GeologicalResource
    default this.getGeologicalResource() : GeologicalResource =
        this.geologicalResource


