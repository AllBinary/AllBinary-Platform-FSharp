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
type CloseLoopRaceTrackGeographicMapCellTypeFactory =
    inherit RaceTrackGeographicMapCellTypeFactory
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : CloseLoopRaceTrackGeographicMapCellTypeFactory
    static member instanceC with get() : CloseLoopRaceTrackGeographicMapCellTypeFactory = (CloseLoopRaceTrackGeographicMapCellTypeFactory.jclinit(); CloseLoopRaceTrackGeographicMapCellTypeFactory.jcell_instanceC) and set (jvalue: CloseLoopRaceTrackGeographicMapCellTypeFactory) = (CloseLoopRaceTrackGeographicMapCellTypeFactory.jclinit(); CloseLoopRaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CloseLoopRaceTrackGeographicMapCellTypeFactory.jclinitDone then
            CloseLoopRaceTrackGeographicMapCellTypeFactory.jclinitDone <- true
            CloseLoopRaceTrackGeographicMapCellTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        CloseLoopRaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- (new CloseLoopRaceTrackGeographicMapCellTypeFactory())
        ()
    
    static member getInstance() : CloseLoopRaceTrackGeographicMapCellTypeFactory =
        CloseLoopRaceTrackGeographicMapCellTypeFactory.instanceC
    
    new () as this =
        { inherit RaceTrackGeographicMapCellTypeFactory() }
        then
            this.jctor1()
    member this.jctor1() : unit =
        this.EMPTY_CELL_TYPE <- EmptyRaceRaceTrackGeographicMapCellTypeFactory.getInstance().EMPTY_CELL_TYPE
        this.EASY_CELL_TYPE <- this.EMPTY_CELL_TYPE
        this.FINISH_LINE_ROAD_CELL_TYPE <- this.START_LINE_ROAD_CELL_TYPE
        ()


