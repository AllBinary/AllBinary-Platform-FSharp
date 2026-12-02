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
type GeographicMapCellPosition =
    inherit CellPosition
    [<DefaultValue(false)>] val mutable point : GPoint
    [<DefaultValue(false)>] val mutable midPoint : GPoint
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPosition.jclinitDone then
            GeographicMapCellPosition.jclinitDone <- true
            GeographicMapCellPosition.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (column: int, row: int, columns: int, rows: int, width: int, height: int) as this =
        { inherit CellPosition(column, row, columns, rows) }
        then
            this.jctor1(column, row, columns, rows, width, height)
    member this.jctor1(column: int, row: int, columns: int, rows: int, width: int, height: int) : unit =
        ()
        let mutable x : int = this.getColumn() * width
        let mutable y : int = this.getRow() * height
        let mutable pointFactory : PointFactory = PointFactory.getInstance()
        this.point <- pointFactory.createXY(x, y)
        this.midPoint <- pointFactory.createXY((x + (width >>> 1)), (y + (height >>> 1)))
        ()
    
    abstract getPoint : unit -> GPoint
    default this.getPoint() : GPoint =
        this.point
    
    abstract getMidPoint : unit -> GPoint
    default this.getMidPoint() : GPoint =
        this.midPoint
    
    abstract setMidPoint : midPoint: GPoint -> unit
    default this.setMidPoint(midPoint: GPoint) : unit =
        this.midPoint <- midPoint


