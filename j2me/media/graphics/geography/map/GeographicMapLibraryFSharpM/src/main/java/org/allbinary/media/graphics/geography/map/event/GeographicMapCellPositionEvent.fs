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
type GeographicMapCellPositionEvent =
    inherit AllBinaryEventObject
    [<DefaultValue(false)>] val mutable geographicMapCellPosition : CellPosition
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPositionEvent.jclinitDone then
            GeographicMapCellPositionEvent.jclinitDone <- true
            GeographicMapCellPositionEvent.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_GeographicMapCellPositionEvent() : unit =
        this.geographicMapCellPosition <- CellPositionFactory.getInstance().NONE
        ()
    
    new (anyType: obj, geographicMapCellPosition: CellPosition) as this =
        { inherit AllBinaryEventObject(anyType) }
        then
            this.jfields_GeographicMapCellPositionEvent()
            this.jctor1(anyType, geographicMapCellPosition)
    member this.jctor1(anyType: obj, geographicMapCellPosition: CellPosition) : unit =
        ()
        this.geographicMapCellPosition <- geographicMapCellPosition
        ()
    
    abstract init : anyType: obj -> unit
    default this.init(anyType: obj) : unit =
        this.setSource(anyType)
        ()
    
    abstract setGeographicMapCellPosition : geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setGeographicMapCellPosition(geographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.geographicMapCellPosition <- geographicMapCellPosition
    
    abstract getGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getGeographicMapCellPosition() : GeographicMapCellPosition =
        (box (this.geographicMapCellPosition) :?> GeographicMapCellPosition)
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("CellPositionEvent: "))
        ignore (stringBuffer.append("\nGeographicMapCellPosition: "))
        ignore (stringBuffer.append(StringUtil.getInstance().toString(this.getGeographicMapCellPosition())))
        stringBuffer.ToString()


