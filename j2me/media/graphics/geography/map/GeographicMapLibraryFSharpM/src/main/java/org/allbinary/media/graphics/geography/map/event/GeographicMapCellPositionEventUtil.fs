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
type GeographicMapCellPositionEventUtil =
    [<DefaultValue(false)>] val mutable geographicMapCellPositionEvent : GeographicMapCellPositionEvent
    [<DefaultValue(false)>] val mutable geographicMapCellPositionEventHandler : GeographicMapCellPositionEventHandler
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPositionEventUtil.jclinitDone then
            GeographicMapCellPositionEventUtil.jclinitDone <- true
            GeographicMapCellPositionEventUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_GeographicMapCellPositionEventUtil() : unit =
        this.geographicMapCellPositionEventHandler <- GeographicMapCellPositionEventHandler.getInstance()
        ()
    
    new (anyType: obj) as this =
        {  }
        then
            this.jfields_GeographicMapCellPositionEventUtil()
            this.jctor1(anyType)
    member this.jctor1(anyType: obj) : unit =
        this.geographicMapCellPositionEvent <- (new GeographicMapCellPositionEvent(anyType, CellPositionFactory.getInstance().NONE))
        ()
    
    abstract update : geographicMapCellPositionTracking: GeographicMapCellPositionTracking -> unit
    default this.update(geographicMapCellPositionTracking: GeographicMapCellPositionTracking) : unit =
        this.geographicMapCellPositionEvent.setGeographicMapCellPosition(geographicMapCellPositionTracking.getCurrentGeographicMapCellPosition())
        this.geographicMapCellPositionEventHandler.fireEvent(this.geographicMapCellPositionEvent)
        ()
    
    abstract remove : geographicMapCellPositionTracking: GeographicMapCellPositionTracking -> unit
    default this.remove(geographicMapCellPositionTracking: GeographicMapCellPositionTracking) : unit =
        this.geographicMapCellPositionEvent.setGeographicMapCellPosition(geographicMapCellPositionTracking.getCurrentGeographicMapCellPosition())
        this.geographicMapCellPositionEventHandler.fireRemoveEvent(this.geographicMapCellPositionEvent)
        ()


