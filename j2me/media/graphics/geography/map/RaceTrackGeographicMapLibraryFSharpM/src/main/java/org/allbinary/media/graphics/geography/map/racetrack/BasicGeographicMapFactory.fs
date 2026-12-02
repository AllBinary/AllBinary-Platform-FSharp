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
type BasicGeographicMapFactory =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicGeographicMapFactory.jclinitDone then
            BasicGeographicMapFactory.jclinitDone <- true
            BasicGeographicMapFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getInstance : raceTrackInfo: RaceTrackInfo * raceTrackData: RaceTrackData * tiledLayerFactoryInterface: AllBinaryTiledLayerFactoryInterface * geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface * geographicMapCellTypeFactory: GeographicMapCellTypeFactory -> BasicGeographicMap
    default this.getInstance(raceTrackInfo: RaceTrackInfo, raceTrackData: RaceTrackData, tiledLayerFactoryInterface: AllBinaryTiledLayerFactoryInterface, geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface, geographicMapCellTypeFactory: GeographicMapCellTypeFactory) : BasicGeographicMap =
        (new BasicGeographicMap(SmallIntegerSingletonFactory.getInstance().getAt(((raceTrackInfo.getId().intValue() + 100) + 1)), raceTrackInfo.getName(), raceTrackData.getCellTypeIdToGeographicMapCellTypeArray(), tiledLayerFactoryInterface.getMiniInstance(raceTrackData), BasicColorFactory.getInstance().CLEAR_COLOR, BasicColorFactory.getInstance().CLEAR_COLOR, geographicMapCellPositionFactoryInterface, (new GeographicMapCellPositionBaseFactory()), geographicMapCellTypeFactory))


