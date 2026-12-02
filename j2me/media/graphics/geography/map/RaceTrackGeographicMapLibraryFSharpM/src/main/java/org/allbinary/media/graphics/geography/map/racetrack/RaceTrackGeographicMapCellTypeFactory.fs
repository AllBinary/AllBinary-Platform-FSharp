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
type RaceTrackGeographicMapCellTypeFactory =
    inherit GeographicMapCellTypeFactory
    [<DefaultValue(false)>] val mutable EMPTY_CELL_TYPE : GeographicMapCellType
    [<DefaultValue(false)>] val mutable EASY_CELL_TYPE : GeographicMapCellType
    [<DefaultValue(false)>] val mutable BOTTOM_LEFT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable TOP_LEFT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable TOP_RIGHT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable VERTICAL_STRAIGHT_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable START_LINE_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable DEFAULT_FINISH_LINE_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable FINISH_LINE_ROAD_CELL_TYPE : GeographicMapCellType
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : RaceTrackGeographicMapCellTypeFactory
    static member instanceC with get() : RaceTrackGeographicMapCellTypeFactory = (RaceTrackGeographicMapCellTypeFactory.jclinit(); RaceTrackGeographicMapCellTypeFactory.jcell_instanceC) and set (jvalue: RaceTrackGeographicMapCellTypeFactory) = (RaceTrackGeographicMapCellTypeFactory.jclinit(); RaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackGeographicMapCellTypeFactory.jclinitDone then
            RaceTrackGeographicMapCellTypeFactory.jclinitDone <- true
            RaceTrackGeographicMapCellTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        RaceTrackGeographicMapCellTypeFactory.jcell_instanceC <- (new RaceTrackGeographicMapCellTypeFactory())
        ()
    member this.jfields_RaceTrackGeographicMapCellTypeFactory() : unit =
        this.EMPTY_CELL_TYPE <- (new GeographicMapCellType(0, -1))
        this.EASY_CELL_TYPE <- this.EMPTY_CELL_TYPE
        this.FINISH_LINE_ROAD_CELL_TYPE <- GeographicMapCellType.NULL_GEOGRAPHIC_MAP_CELL_TYPE
        ()
    
    static member getInstance() : RaceTrackGeographicMapCellTypeFactory =
        RaceTrackGeographicMapCellTypeFactory.instanceC
    
    new () as this =
        { inherit GeographicMapCellTypeFactory() }
        then
            this.jfields_RaceTrackGeographicMapCellTypeFactory()
            this.jctor1()
    member this.jctor1() : unit =
        let mutable raceTrackGeographicMapCellTypes : RaceTrackGeographicMapCellTypes = RaceTrackGeographicMapCellTypes.getInstance()
        this.BOTTOM_LEFT_TURN_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.BOTTOM_LEFT_TURN_ROAD_CELL_TYPE
        this.BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE
        this.TOP_LEFT_TURN_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.TOP_LEFT_TURN_ROAD_CELL_TYPE
        this.TOP_RIGHT_TURN_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.TOP_RIGHT_TURN_ROAD_CELL_TYPE
        this.HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE
        this.VERTICAL_STRAIGHT_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.VERTICAL_STRAIGHT_ROAD_CELL_TYPE
        this.START_LINE_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.START_LINE_ROAD_CELL_TYPE
        this.DEFAULT_FINISH_LINE_ROAD_CELL_TYPE <- raceTrackGeographicMapCellTypes.DEFAULT_FINISH_LINE_ROAD_CELL_TYPE
        ()
    
    override this.getStartType() : int =
        this.START_LINE_ROAD_CELL_TYPE.getType()
    
    override this.getEndType() : int =
        this.FINISH_LINE_ROAD_CELL_TYPE.getType()
    
    override this.getEmptyType() : int =
        this.EMPTY_CELL_TYPE.getType()
    
    override this.isPath(cellType: GeographicMapCellType) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if (not (JR.same(cellType, this.EMPTY_CELL_TYPE))) && (not (JR.same(cellType, this.EASY_CELL_TYPE))) then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret


