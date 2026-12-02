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
type RaceTrackRoadsGeographicMapCellHistoryFactory =
    [<DefaultValue(false)>] static val mutable private jcell_geographicMapCellHistory : GeographicMapCellHistory
    static member geographicMapCellHistory with get() : GeographicMapCellHistory = (RaceTrackRoadsGeographicMapCellHistoryFactory.jclinit(); RaceTrackRoadsGeographicMapCellHistoryFactory.jcell_geographicMapCellHistory) and set (jvalue: GeographicMapCellHistory) = (RaceTrackRoadsGeographicMapCellHistoryFactory.jclinit(); RaceTrackRoadsGeographicMapCellHistoryFactory.jcell_geographicMapCellHistory <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackRoadsGeographicMapCellHistoryFactory.jclinitDone then
            RaceTrackRoadsGeographicMapCellHistoryFactory.jclinitDone <- true
            RaceTrackRoadsGeographicMapCellHistoryFactory.jclinitBody()
    static member private jclinitBody() : unit =
        RaceTrackRoadsGeographicMapCellHistoryFactory.jcell_geographicMapCellHistory <- (new GeographicMapCellHistory())
        ()
    
    new () =
        {  }
    
    static member getInstance() : GeographicMapCellHistory =
        RaceTrackRoadsGeographicMapCellHistoryFactory.geographicMapCellHistory


