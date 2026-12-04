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
type BasePathFindingInfoFactory =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasePathFindingInfoFactory.jclinitDone then
            BasePathFindingInfoFactory.jclinitDone <- true
            BasePathFindingInfoFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        {  }
        then
            this.jfields_BasePathFindingInfoFactory()
    member this.jfields_BasePathFindingInfoFactory() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    abstract init : geographicMapInterface: BasicGeographicMap * pathFindingInfo: PathFindingInfo * mapArray: int[][] -> unit
    default this.init(geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, mapArray: int[][]) : unit =
        () (* Java local class RaceTrackGeographicMapCellPositionFactoryInitVisitor is not converted *)
        ignore (geographicMapInterface.getGeographicMapCellPositionFactory().visit((let jlocal = new RaceTrackGeographicMapCellPositionFactoryInitVisitor(this, geographicMapInterface, pathFindingInfo, mapArray) in (jlocal.jc_geographicMapInterface <- geographicMapInterface; jlocal.jc_pathFindingInfo <- pathFindingInfo; jlocal.jc_mapArray <- mapArray; jlocal))))
        ()
    
    member this.addStartPathFindingNode(pathFindingInfo: PathFindingInfo, startGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        pathFindingInfo.addStartPathFindingNode((new PathFindingNode(NullUtil.getInstance().NULL_OBJECT, startGeographicMapCellPosition)))
        ()
    
    member this.addEndPathFindingNode(pathFindingInfo: PathFindingInfo, endGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        pathFindingInfo.addEndPathFindingNode((new PathFindingNode(NullUtil.getInstance().NULL_OBJECT, endGeographicMapCellPosition)))
        ()
    
    abstract getInstancePathFindingInfo : geographicMapInterface: BasicGeographicMap * graphArray: int[][] -> PathFindingInfo
    default this.getInstancePathFindingInfo(geographicMapInterface: BasicGeographicMap, graphArray: int[][]) : PathFindingInfo =
        raise ((new JRuntimeException()))


[<AllowNullLiteral>]
type RaceTrackGeographicMapCellPositionFactoryInitVisitor =
    [<DefaultValue(false)>] val mutable startLineId : int
    [<DefaultValue(false)>] val mutable finishLineId : int
    [<DefaultValue(false)>] val mutable pathFindingInfoFactory : BasePathFindingInfoFactory
    [<DefaultValue(false)>] val mutable geographicMapInterface : BasicGeographicMap
    [<DefaultValue(false)>] val mutable pathFindingInfo : PathFindingInfo
    [<DefaultValue(false)>] val mutable mapArray : int[][]
    [<DefaultValue(false)>] val mutable jc_geographicMapInterface : BasicGeographicMap
    [<DefaultValue(false)>] val mutable jc_pathFindingInfo : PathFindingInfo
    [<DefaultValue(false)>] val mutable jc_mapArray : int[][]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackGeographicMapCellPositionFactoryInitVisitor.jclinitDone then
            RaceTrackGeographicMapCellPositionFactoryInitVisitor.jclinitDone <- true
            RaceTrackGeographicMapCellPositionFactoryInitVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (pathFindingInfoFactory: BasePathFindingInfoFactory, geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, mapArray: int[][]) as this =
        {  }
        then
            this.jctor1(pathFindingInfoFactory, geographicMapInterface, pathFindingInfo, mapArray)
    member this.jctor1(pathFindingInfoFactory: BasePathFindingInfoFactory, geographicMapInterface: BasicGeographicMap, pathFindingInfo: PathFindingInfo, mapArray: int[][]) : unit =
        this.pathFindingInfoFactory <- pathFindingInfoFactory
        this.geographicMapInterface <- geographicMapInterface
        this.pathFindingInfo <- pathFindingInfo
        this.mapArray <- mapArray
        let mutable raceTrackGeographicMapCellTypeFactory : GeographicMapCellTypeFactory = geographicMapInterface.getGeographicMapCellTypeFactory()
        this.startLineId <- raceTrackGeographicMapCellTypeFactory.getStartType()
        this.finishLineId <- raceTrackGeographicMapCellTypeFactory.getEndType()
        ()
    
    abstract visit : tiledLayer: AllBinaryTiledLayer * cellPosition: GeographicMapCellPosition -> unit
    default this.visit(tiledLayer: AllBinaryTiledLayer, cellPosition: GeographicMapCellPosition) : unit =
        let mutable row : int = cellPosition.getRow()
        let mutable column : int = cellPosition.getColumn()
        try
            let mutable cellTypeId : int = this.mapArray.[row].[column]
            let mutable geographicCellType : int = this.geographicMapInterface.getCellTypeFromMapCellTypeInt(cellTypeId)
            if geographicCellType = this.startLineId then
                this.pathFindingInfoFactory.addStartPathFindingNode(this.pathFindingInfo, cellPosition)
            if geographicCellType = this.finishLineId then
                if geographicCellType = this.startLineId then
                    this.pathFindingInfoFactory.addEndPathFindingNode(this.pathFindingInfo, this.geographicMapInterface.getGeographicMapCellPositionFactoryInterface().getInstance(this.geographicMapInterface, cellPosition.getColumn(), cellPosition.getRow(), tiledLayer.getColumns(), tiledLayer.getRows(), tiledLayer.getCellWidth(), tiledLayer.getCellHeight()))
                else
                    this.pathFindingInfoFactory.addEndPathFindingNode(this.pathFindingInfo, cellPosition)
            let mutable raceTrackGeographicMapCellTypeFactory : GeographicMapCellTypeFactory = this.geographicMapInterface.getGeographicMapCellTypeFactory()
            let mutable geographicMapCellTypeFactory : GeographicMapCellTypeFactory = GeographicMapCellTypeFactory.getInstance()
            if raceTrackGeographicMapCellTypeFactory.isPath(geographicMapCellTypeFactory.get(geographicCellType)) then
                RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance().track(cellPosition)
            else
                ()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonSeps : CommonSeps = CommonSeps.getInstance()
                this.pathFindingInfoFactory.logUtil.put((new StringMaker()).append(commonSeps.BRACKET_OPEN).appendint(row).append(commonSeps.BRACKET_CLOSE).append(commonSeps.BRACKET_OPEN).appendint(column).append("] in [").appendint(this.mapArray.Length).append(commonSeps.BRACKET_CLOSE).append(commonSeps.BRACKET_OPEN).appendint(this.mapArray.[0].Length).append(commonSeps.BRACKET_CLOSE).ToString(), this, "visit", e)
                raise (e)
            | _ -> reraise ()
    interface GeographicMapCellPositionFactoryInitVisitorInterface with
        member this.visit(jp0: AllBinaryTiledLayer, jp1: GeographicMapCellPosition) : unit = this.visit(jp0, jp1)


