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
type RaceTrackAdjacentDropLayerFactory =
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable basicArrayListUtil : BasicArrayListUtil
    [<DefaultValue(false)>] static val mutable private jcell_DROP_LAYER_FACTORY : RaceTrackAdjacentDropLayerFactory
    static member DROP_LAYER_FACTORY with get() : RaceTrackAdjacentDropLayerFactory = (RaceTrackAdjacentDropLayerFactory.jclinit(); RaceTrackAdjacentDropLayerFactory.jcell_DROP_LAYER_FACTORY) and set (jvalue: RaceTrackAdjacentDropLayerFactory) = (RaceTrackAdjacentDropLayerFactory.jclinit(); RaceTrackAdjacentDropLayerFactory.jcell_DROP_LAYER_FACTORY <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackAdjacentDropLayerFactory.jclinitDone then
            RaceTrackAdjacentDropLayerFactory.jclinitDone <- true
            RaceTrackAdjacentDropLayerFactory.jclinitBody()
    static member private jclinitBody() : unit =
        RaceTrackAdjacentDropLayerFactory.jcell_DROP_LAYER_FACTORY <- (new RaceTrackAdjacentDropLayerFactory())
        ()
    member this.jfields_RaceTrackAdjacentDropLayerFactory() : unit =
        this.list <- (new BasicArrayListD())
        this.basicArrayListUtil <- BasicArrayListUtil.getInstance()
        ()
    
    new () as this =
        {  }
        then
            this.jfields_RaceTrackAdjacentDropLayerFactory()
    
    abstract clear : unit -> unit
    default this.clear() : unit =
        this.list.clear()
        ()
    
    static member getInstance() : RaceTrackAdjacentDropLayerFactory =
        RaceTrackAdjacentDropLayerFactory.DROP_LAYER_FACTORY
    
    abstract getSize : unit -> int
    default this.getSize() : int =
        this.list.size()
    
    abstract getRandomInstance : unit -> LayerInterfaceFactoryInterface
    default this.getRandomInstance() : LayerInterfaceFactoryInterface =
        (box (this.basicArrayListUtil.getRandom(this.list)) :?> LayerInterfaceFactoryInterface)
    
    abstract add : layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface -> unit
    default this.add(layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface) : unit =
        ignore (this.list.add(layerInterfaceFactoryInterface))
        ()


