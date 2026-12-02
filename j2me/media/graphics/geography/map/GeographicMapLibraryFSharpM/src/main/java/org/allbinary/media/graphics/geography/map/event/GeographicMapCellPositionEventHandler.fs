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
type GeographicMapCellPositionEventHandler =
    inherit BasicEventHandler
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jcell_instance : GeographicMapCellPositionEventHandler
    static member instance with get() : GeographicMapCellPositionEventHandler = (GeographicMapCellPositionEventHandler.jclinit(); GeographicMapCellPositionEventHandler.jcell_instance) and set (jvalue: GeographicMapCellPositionEventHandler) = (GeographicMapCellPositionEventHandler.jclinit(); GeographicMapCellPositionEventHandler.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPositionEventHandler.jclinitDone then
            GeographicMapCellPositionEventHandler.jclinitDone <- true
            GeographicMapCellPositionEventHandler.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapCellPositionEventHandler.jcell_instance <- (new GeographicMapCellPositionEventHandler())
        ()
    member this.jfields_GeographicMapCellPositionEventHandler() : unit =
        this.list <- (new BasicArrayListD())
        ()
    
    static member getInstance() : GeographicMapCellPositionEventHandler =
        GeographicMapCellPositionEventHandler.instance
    
    new () as this =
        { inherit BasicEventHandler() }
        then
            this.jfields_GeographicMapCellPositionEventHandler()
    
    abstract addListener : miniMapLayer: MiniMapLayer -> unit
    default this.addListener(miniMapLayer: MiniMapLayer) : unit =
        if not (this.list.contains(miniMapLayer)) then
            ignore (this.list.add(miniMapLayer))
    
    override this.removeAllListeners() : unit =
        this.list.clear()
        base.removeAllListeners()
        ()
    
    override this.removeListener(eventListenerInterface: EventListenerInterface) : unit =
        ignore (this.list.remove(eventListenerInterface))
        base.removeListener(eventListenerInterface)
        ()
    
    override this.fireEvent(eventObject: AllBinaryEventObject) : unit =
        let mutable index : int = this.list.size()
        while ((index <- index - 1; index)) >= 0 do
            try
                let mutable miniMapLayer : MiniMapLayer = (box (this.list.get(index)) :?> MiniMapLayer)
                miniMapLayer.onGeographicMapCellPositionEvent((box (eventObject) :?> GeographicMapCellPositionEvent))
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    this.logUtil.put(this.commonStrings.EXCEPTION, this, EventStrings.getInstance().FIRE_EVENT, e)
                | _ -> reraise ()
        base.fireEvent(eventObject)
        ()
    
    abstract fireRemoveEvent : eventObject: AllBinaryEventObject -> unit
    default this.fireRemoveEvent(eventObject: AllBinaryEventObject) : unit =
        let mutable list_ : BasicArrayList = this.eventListenerInterfaceList
        let mutable index : int = this.list.size()
        while ((index <- index - 1; index)) >= 0 do
            try
                let mutable miniMapLayer : MiniMapLayer = (box (this.list.get(index)) :?> MiniMapLayer)
                miniMapLayer.onRemoveGeographicMapCellPositionEvent((box (eventObject) :?> GeographicMapCellPositionEvent))
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    this.logUtil.put(this.commonStrings.EXCEPTION, this, EventStrings.getInstance().FIRE_EVENT, e)
                | _ -> reraise ()
        let mutable eventListenerInterface : EventListenerInterface = null
        let mutable geographicMapCellPositionEventListenerInterface : GeographicMapCellPositionEventListenerInterface = null
        let mutable size : int = list_.size()
        let mutable index : int = 0
        while index < size do
            try
                eventListenerInterface <- (box (list_.get(index)) :?> EventListenerInterface)
                geographicMapCellPositionEventListenerInterface <- ((box (eventListenerInterface) :?> GeographicMapCellPositionEventListenerInterface))
                geographicMapCellPositionEventListenerInterface.onRemoveGeographicMapCellPositionEvent((box (eventObject) :?> GeographicMapCellPositionEvent))
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    this.logUtil.put(this.commonStrings.EXCEPTION, this, EventStrings.getInstance().FIRE_EVENT, e)
                | _ -> reraise ()
            index <- index + 1
    
    override this.process_(eventObject: AllBinaryEventObject, eventListenerInterface: EventListenerInterface) : unit =
        let mutable geographicMapCellPositionEventListenerInterface : GeographicMapCellPositionEventListenerInterface = ((box (eventListenerInterface) :?> GeographicMapCellPositionEventListenerInterface))
        geographicMapCellPositionEventListenerInterface.onGeographicMapCellPositionEvent((box (eventObject) :?> GeographicMapCellPositionEvent))
        ()


