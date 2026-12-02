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
type EmptyRaceRaceTrackGeographicMapCellTypeFactory =
    inherit RaceTrackGeographicMapCellTypeFactory
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : EmptyRaceRaceTrackGeographicMapCellTypeFactory
    static member instanceC with get() : EmptyRaceRaceTrackGeographicMapCellTypeFactory = (EmptyRaceRaceTrackGeographicMapCellTypeFactory.jclinit(); EmptyRaceRaceTrackGeographicMapCellTypeFactory.jcell_instanceC) and set (jvalue: EmptyRaceRaceTrackGeographicMapCellTypeFactory) = (EmptyRaceRaceTrackGeographicMapCellTypeFactory.jclinit(); EmptyRaceRaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not EmptyRaceRaceTrackGeographicMapCellTypeFactory.jclinitDone then
            EmptyRaceRaceTrackGeographicMapCellTypeFactory.jclinitDone <- true
            EmptyRaceRaceTrackGeographicMapCellTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        EmptyRaceRaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- (new EmptyRaceRaceTrackGeographicMapCellTypeFactory())
        ()
    
    static member getInstance() : EmptyRaceRaceTrackGeographicMapCellTypeFactory =
        EmptyRaceRaceTrackGeographicMapCellTypeFactory.instanceC
    
    new () as this =
        { inherit RaceTrackGeographicMapCellTypeFactory() }
        then
            this.jctor1()
    member this.jctor1() : unit =
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        this.EMPTY_CELL_TYPE <- (new RaceTrackGeographicMapCellType(commonStrings.EMPTY, 0, PathFindingNodeCostInfoData.getInstance().MAX_NODE_COST, 1))
        this.EASY_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Easy", 19, 1, 0))
        this.FINISH_LINE_ROAD_CELL_TYPE <- this.DEFAULT_FINISH_LINE_ROAD_CELL_TYPE
        ()


