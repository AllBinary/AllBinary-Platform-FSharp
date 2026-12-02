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
type GeographicMapEventHandler =
    inherit BasicEventHandler
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jcell_instance : GeographicMapEventHandler
    static member instance with get() : GeographicMapEventHandler = (GeographicMapEventHandler.jclinit(); GeographicMapEventHandler.jcell_instance) and set (jvalue: GeographicMapEventHandler) = (GeographicMapEventHandler.jclinit(); GeographicMapEventHandler.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapEventHandler.jclinitDone then
            GeographicMapEventHandler.jclinitDone <- true
            GeographicMapEventHandler.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapEventHandler.jcell_instance <- (new GeographicMapEventHandler())
        ()
    member this.jfields_GeographicMapEventHandler() : unit =
        this.list <- (new BasicArrayListD())
        ()
    
    static member getInstance() : GeographicMapEventHandler =
        GeographicMapEventHandler.instance
    
    new () as this =
        { inherit BasicEventHandler() }
        then
            this.jfields_GeographicMapEventHandler()
    
    abstract addListener : gameLayer: AllBinaryGameLayer -> unit
    default this.addListener(gameLayer: AllBinaryGameLayer) : unit =
        if not (this.list.contains(gameLayer)) then
            ignore (this.list.add(gameLayer))
    
    override this.removeAllListeners() : unit =
        this.list.clear()
        base.removeAllListeners()
        ()
    
    override this.removeListener(eventListenerInterface: EventListenerInterface) : unit =
        ignore (this.list.remove(eventListenerInterface))
        base.removeListener(eventListenerInterface)
        ()
    
    abstract fireEvent : unit -> unit
    default this.fireEvent() : unit =
        let mutable index : int = this.list.size()
        while ((index <- index - 1; index)) >= 0 do
            try
                let mutable gameLayer : AllBinaryGameLayer = (box (this.list.get(index)) :?> AllBinaryGameLayer)
                gameLayer.move()
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    this.logUtil.put(this.commonStrings.EXCEPTION, this, EventStrings.getInstance().FIRE_EVENT, e)
                | _ -> reraise ()


