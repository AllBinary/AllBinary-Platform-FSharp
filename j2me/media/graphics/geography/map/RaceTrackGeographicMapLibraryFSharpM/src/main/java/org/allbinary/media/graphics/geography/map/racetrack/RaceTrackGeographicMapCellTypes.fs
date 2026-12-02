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
type RaceTrackGeographicMapCellTypes =
    [<DefaultValue(false)>] val mutable BOTTOM_LEFT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable TOP_LEFT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable TOP_RIGHT_TURN_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable VERTICAL_STRAIGHT_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable START_LINE_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] val mutable DEFAULT_FINISH_LINE_ROAD_CELL_TYPE : RaceTrackGeographicMapCellType
    [<DefaultValue(false)>] static val mutable private jcell_instance : RaceTrackGeographicMapCellTypes
    static member instance with get() : RaceTrackGeographicMapCellTypes = (RaceTrackGeographicMapCellTypes.jclinit(); RaceTrackGeographicMapCellTypes.jcell_instance) and set (jvalue: RaceTrackGeographicMapCellTypes) = (RaceTrackGeographicMapCellTypes.jclinit(); RaceTrackGeographicMapCellTypes.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackGeographicMapCellTypes.jclinitDone then
            RaceTrackGeographicMapCellTypes.jclinitDone <- true
            RaceTrackGeographicMapCellTypes.jclinitBody()
    static member private jclinitBody() : unit =
        RaceTrackGeographicMapCellTypes.jcell_instance <- (new RaceTrackGeographicMapCellTypes())
        ()
    
    static member getInstance() : RaceTrackGeographicMapCellTypes =
        RaceTrackGeographicMapCellTypes.instance
    
    new () as this =
        {  }
        then
            this.jctor1()
    member this.jctor1() : unit =
        this.BOTTOM_LEFT_TURN_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Bottom Left Turn", 1, 1, 0))
        this.BOTTOM_RIGHT_TURN_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Bottom Right Turn", 2, 1, 0))
        this.TOP_LEFT_TURN_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Top Left Turn", 3, 1, 0))
        this.TOP_RIGHT_TURN_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Top Right Turne", 4, 1, 0))
        this.HORIZONTAL_STRAIGHT_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Horizontal Straight", 5, 1, 0))
        this.VERTICAL_STRAIGHT_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Vertical Straight", 6, 1, 0))
        this.START_LINE_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Start Line", 7, 1, 0))
        this.DEFAULT_FINISH_LINE_ROAD_CELL_TYPE <- (new RaceTrackGeographicMapCellType("Finish Line", 8, 1, 0))
        ()


