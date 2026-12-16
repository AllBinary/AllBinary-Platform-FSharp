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

[<JavaTypeName("org.allbinary.game.layer.pickup.RaceTrackPickupLayer")>]
[<AllowNullLiteral>]
type RaceTrackPickupLayer =
    inherit PickupLayer
    [<DefaultValue(false)>] val mutable viewPositionEventHandler : ViewPositionEventHandler
    static member NAME : string = "RaceTrackPickupLayer"
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackPickupLayer.jclinitDone then
            RaceTrackPickupLayer.jclinitDone <- true
            RaceTrackPickupLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RaceTrackPickupLayer() : unit =
        this.viewPositionEventHandler <- ViewPositionEventHandler.getInstance()
        ()
    
    new () as this =
        { inherit PickupLayer(RaceTrackPickupLayer.NAME, RemoteInfo.REMOTE_INFO, 0, CountedPickedUpLayerInterfaceFactory.NULL_COUNTED_PICKUP_LAYER_FACTORY, NullAnimationFactory.getFactoryInstance().getInstance(0), (new Rectangle(PointFactory.getInstance().ZERO_ZERO, 0, 0)), (new TileLayerPositionIntoViewPosition())) }
        then JR.javaConstructor(this, typeof<RaceTrackPickupLayer>, fun () ->
            this.jfields_RaceTrackPickupLayer()
            ())
    
    abstract setTiledLayer : tiledLayer: AllBinaryTiledLayer -> unit
    default this.setTiledLayer(tiledLayer: AllBinaryTiledLayer) : unit =
        let mutable viewPosition : TileLayerPositionIntoViewPosition = (box (this.getViewPosition()) :?> TileLayerPositionIntoViewPosition)
        viewPosition.setTiledLayer(tiledLayer)
        this.viewPositionEventHandler.addListener((box (this) :?> AllBinaryLayer))
        ()
    
    override this.setDestroyed(destroyed: bool) : unit =
        base.setDestroyed(destroyed)
        if this.isDestroyed() then
            this.viewPositionEventHandler.removeListener(this)


