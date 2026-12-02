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
type RaceTrackStartPointUtil =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackStartPointUtil.jclinitDone then
            RaceTrackStartPointUtil.jclinitDone <- true
            RaceTrackStartPointUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    static member get(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, index: int) : GPoint =
        let mutable list_ : BasicArrayList = pathFindingInfo.getStartPathFindingNodeList()
        let mutable startPathFindingNode : PathFindingNode = (box (list_.get(index)) :?> PathFindingNode)
        let mutable geographicMapCellPosition : GeographicMapCellPosition = startPathFindingNode.geographicMapCellPosition
        let mutable point : GPoint = geographicMapCellPosition.getPoint()
        PointFactory.getInstance().createXY(point.getX(), (point.getY() + geographicMapInterface.getAllBinaryTiledLayer().getHalfCellHeight()))


