namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type NonPlayerTopViewCharacterBehavior =
    inherit TopViewCharacterBehavior
    [<DefaultValue(false)>] val mutable geographicMapBehavior : MultiGeographicMapBehavior
    [<DefaultValue(false)>] val mutable CLIFF : BasicTerrainInfo
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NonPlayerTopViewCharacterBehavior.jclinitDone then
            NonPlayerTopViewCharacterBehavior.jclinitDone <- true
            NonPlayerTopViewCharacterBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit TopViewCharacterBehavior() }
        then
            this.jfields_NonPlayerTopViewCharacterBehavior()
    member this.jfields_NonPlayerTopViewCharacterBehavior() : unit =
        this.geographicMapBehavior <- (new MultiGeographicMapBehavior())
        this.CLIFF <- (new BasicTerrainInfo(AngleFactory.getInstance().DOWN))
        ()
    
    abstract terrainEvent : layer: AllBinaryLayer * direction: Direction * x: int * y: int * geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.terrainEvent(layer: AllBinaryLayer, direction: Direction, x: int, y: int, geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition) : unit =
        let mutable maxColumns : int = geographicMapInterfaceArray.[0].getAllBinaryTiledLayer().getColumns()
        if (geographicMapCellPosition.getColumn() > 0) && (geographicMapCellPosition.getColumn() < maxColumns) then
            let mutable nextTerrainGeographicMapCellPosition : GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
            let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterfaceArray.[0].getGeographicMapCellPositionFactory()
            if (JR.same(direction, DirectionFactory.getInstance().LEFT)) then
                nextTerrainGeographicMapCellPosition <- geographicMapCellPositionFactory.getAt((geographicMapCellPosition.getColumn() - 1), geographicMapCellPosition.getRow())
            elif (JR.same(direction, DirectionFactory.getInstance().RIGHT)) then
                nextTerrainGeographicMapCellPosition <- geographicMapCellPositionFactory.getAt((geographicMapCellPosition.getColumn() + 1), geographicMapCellPosition.getRow())
            ignore (this.geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, nextTerrainGeographicMapCellPosition))
            let mutable hasSolidBlock : bool = this.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            if not (hasSolidBlock) then
                let mutable terrainEvent : TerrainEvent = TerrainEventCircularStaticPool.getInstance().getNext(this.CLIFF)
                TerrainEventHandler.getInstance(layer).fireEvent(terrainEvent)
    
    override this.terrainMove(layer: AllBinaryLayer, geographicMapInterfaceArray: BasicGeographicMap[], x: int, y: int) : unit =
        layer.moveDXY(x, y)
        ()


