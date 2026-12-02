namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2006 AllBinary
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
type PathFindingNodeCostInfoFactory =
    inherit PathFindingNodeCostInfoFactoryBase
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingNodeCostInfoFactory.jclinitDone then
            PathFindingNodeCostInfoFactory.jclinitDone <- true
            PathFindingNodeCostInfoFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (max_: int) =
        { inherit PathFindingNodeCostInfoFactoryBase() }
    
    override this.create(geographicMapInterface: BasicGeographicMap, goingToGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition, costFromStart: int64, costToEnd: int64) : unit =
        ()
    
    override this.getTotalCost(geographicMapInterface: BasicGeographicMap, comingFromGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition) : int64 =
        let mutable geographicMapCellType : GeographicMapCellType = geographicMapInterface.getCellTypeAt(comingFromGeographicMapCellPosition)
        let mutable geographicMapCellType2 : GeographicMapCellType = geographicMapInterface.getCellTypeAt(geographicMapCellPosition)
        let mutable raceTrackGeographicMapCellType : RaceTrackGeographicMapCellType = (box (geographicMapCellType) :?> RaceTrackGeographicMapCellType)
        let mutable raceTrackGeographicMapCellType2 : RaceTrackGeographicMapCellType = (box (geographicMapCellType2) :?> RaceTrackGeographicMapCellType)
        int64 (raceTrackGeographicMapCellType.getTravelCost()) + int64 (int64 (raceTrackGeographicMapCellType2.getTravelCost()))


