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
type NormalRaceTrackGeographicMapCellTypeFactory =
    inherit RaceTrackGeographicMapCellTypeFactory
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : NormalRaceTrackGeographicMapCellTypeFactory
    static member instanceC with get() : NormalRaceTrackGeographicMapCellTypeFactory = (NormalRaceTrackGeographicMapCellTypeFactory.jclinit(); NormalRaceTrackGeographicMapCellTypeFactory.jcell_instanceC) and set (jvalue: NormalRaceTrackGeographicMapCellTypeFactory) = (NormalRaceTrackGeographicMapCellTypeFactory.jclinit(); NormalRaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NormalRaceTrackGeographicMapCellTypeFactory.jclinitDone then
            NormalRaceTrackGeographicMapCellTypeFactory.jclinitDone <- true
            NormalRaceTrackGeographicMapCellTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        NormalRaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- (new NormalRaceTrackGeographicMapCellTypeFactory())
        ()
    
    static member getInstance() : NormalRaceTrackGeographicMapCellTypeFactory =
        NormalRaceTrackGeographicMapCellTypeFactory.instanceC
    
    new () as this =
        { inherit RaceTrackGeographicMapCellTypeFactory() }
        then
            this.jctor1()
    member this.jctor1() : unit =
        this.EMPTY_CELL_TYPE <- EmptyRaceRaceTrackGeographicMapCellTypeFactory.getInstance().EMPTY_CELL_TYPE
        this.EASY_CELL_TYPE <- this.EMPTY_CELL_TYPE
        this.FINISH_LINE_ROAD_CELL_TYPE <- this.DEFAULT_FINISH_LINE_ROAD_CELL_TYPE
        ()


