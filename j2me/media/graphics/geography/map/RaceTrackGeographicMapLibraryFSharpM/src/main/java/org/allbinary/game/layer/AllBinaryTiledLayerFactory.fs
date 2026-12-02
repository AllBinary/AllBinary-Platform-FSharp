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
type AllBinaryTiledLayerFactory =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AllBinaryTiledLayerFactory.jclinitDone then
            AllBinaryTiledLayerFactory.jclinitDone <- true
            AllBinaryTiledLayerFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getInstance : raceTrackInfo: RaceTrackInfo * raceTrackData: RaceTrackData -> AllBinaryTiledLayer
    default this.getInstance(raceTrackInfo: RaceTrackInfo, raceTrackData: RaceTrackData) : AllBinaryTiledLayer =
        let mutable allbinaryTiledLayer : AllBinaryTiledLayer = null
        let mutable tiledLayer : TiledLayer = (new TiledLayerFactory()).getInstance(raceTrackData)
        allbinaryTiledLayer <- (new AllBinaryJ2METiledLayer(raceTrackData.getId(), tiledLayer, raceTrackData.getMapArray(), BasicColorFactory.getInstance().RED.intValue()))
        allbinaryTiledLayer.setCells(raceTrackData.getMapArray())
        allbinaryTiledLayer
    
    abstract getMiniInstance : raceTrackData: RaceTrackData -> AllBinaryTiledLayer
    default this.getMiniInstance(raceTrackData: RaceTrackData) : AllBinaryTiledLayer =
        let mutable smallIntegerSingletonFactory : SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        let mutable tiledLayer : TiledLayer = (new TiledLayerFactory()).getMiniInstance(raceTrackData)
        let mutable allbinaryTiledLayer : AllBinaryTiledLayer = (new AllBinaryJ2METiledLayer(smallIntegerSingletonFactory.getAt(((raceTrackData.getId().intValue() + 100) + 1)), tiledLayer, raceTrackData.getMapArray(), BasicColorFactory.getInstance().RED.intValue()))
        allbinaryTiledLayer.setCells(raceTrackData.getMapArray())
        allbinaryTiledLayer
    interface AllBinaryTiledLayerFactoryInterface with
        member this.getInstance(jp0: RaceTrackInfo, jp1: RaceTrackData) : AllBinaryTiledLayer = this.getInstance(jp0, jp1)
        member this.getMiniInstance(jp0: RaceTrackData) : AllBinaryTiledLayer = this.getMiniInstance(jp0)


