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
type TiledLayerFactory =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TiledLayerFactory.jclinitDone then
            TiledLayerFactory.jclinitDone <- true
            TiledLayerFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getInstance : raceTrackData: RaceTrackData -> TiledLayer
    default this.getInstance(raceTrackData: RaceTrackData) : TiledLayer =
        let mutable mapArray : int[][] = raceTrackData.getMapArray()
        (new TiledLayer(mapArray.[0].Length, mapArray.Length, raceTrackData.getTileSetImage(), raceTrackData.getCellWidth(), raceTrackData.getCellHeight()))
    
    abstract getMiniInstance : raceTrackData: RaceTrackData -> TiledLayer
    default this.getMiniInstance(raceTrackData: RaceTrackData) : TiledLayer =
        let mutable mapArray : int[][] = raceTrackData.getMapArray()
        (new TiledLayer(mapArray.[0].Length, mapArray.Length, raceTrackData.getMiniTileSetImage(), raceTrackData.getMiniCellWidth(), raceTrackData.getMiniCellHeight()))


