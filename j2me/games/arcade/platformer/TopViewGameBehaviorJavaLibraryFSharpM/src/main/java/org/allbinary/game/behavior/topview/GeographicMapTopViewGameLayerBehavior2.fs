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
type GeographicMapTopViewGameLayerBehavior2 =
    inherit GeographicMapTopViewLayerBehavior
    [<DefaultValue(false)>] val mutable gravityUtil : GravityUtil
    [<DefaultValue(false)>] val mutable geographicMapBehavior : MultiGeographicMapBehavior
    [<DefaultValue(false)>] val mutable autoStepBlocks : bool
    [<DefaultValue(false)>] val mutable offsetY : int
    [<DefaultValue(false)>] val mutable previousGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapTopViewGameLayerBehavior2.jclinitDone then
            GeographicMapTopViewGameLayerBehavior2.jclinitDone <- true
            GeographicMapTopViewGameLayerBehavior2.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_GeographicMapTopViewGameLayerBehavior2() : unit =
        this.gravityUtil <- GravityUtil.getInstance()
        this.geographicMapBehavior <- (new MultiGeographicMapBehavior())
        this.previousGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        ()
    
    new (maxGravityActionIndex: int, autoStepBlocks: bool, offsetY: int) as this =
        { inherit GeographicMapTopViewLayerBehavior(maxGravityActionIndex) }
        then
            this.jfields_GeographicMapTopViewGameLayerBehavior2()
            this.jctor1(maxGravityActionIndex, autoStepBlocks, offsetY)
    member this.jctor1(maxGravityActionIndex: int, autoStepBlocks: bool, offsetY: int) : unit =
        ()
        this.autoStepBlocks <- autoStepBlocks
        this.offsetY <- offsetY
        ()
    
    override this.gravity(velocityProperties: VelocityProperties, geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition) : unit =
        if not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            ignore (this.geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, geographicMapCellPosition))
            let mutable hasSolidBlock : bool = this.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            if not (hasSolidBlock) then
                this.gravityUtil.process_(velocityProperties, this.gravityUtil.GAME_GRAVITY_VELOCITY)
                velocityProperties.limitXYToForwardAndReverseMaxVelocity()
                this.gravity()
            else
                ()
    
    member this.getPositionTopLeft(geographicMapInterfaceArray: BasicGeographicMap[], layer: AllBinaryLayer, x: int, y: int) : GeographicMapCellPosition =
        let mutable xCellPosition : int = layer.getXP() + (-(x))
        let mutable yCellPosition : int = layer.getYP() + (-(y))
        geographicMapInterfaceArray.[0].getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
    
    member this.getPositionTopRight(geographicMapInterfaceArray: BasicGeographicMap[], layer: AllBinaryLayer, x: int, y: int) : GeographicMapCellPosition =
        let mutable xCellPosition : int = (layer.getXP() + (-(x))) + layer.getWidth()
        let mutable yCellPosition : int = layer.getYP() + (-(y))
        geographicMapInterfaceArray.[0].getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
    
    member this.getPositionBottomLeft(geographicMapInterfaceArray: BasicGeographicMap[], layer: AllBinaryLayer, x: int, y: int) : GeographicMapCellPosition =
        let mutable xCellPosition : int = layer.getXP() + (-(x))
        let mutable yCellPosition : int = (layer.getYP() + (-(y))) + layer.getHeight()
        geographicMapInterfaceArray.[0].getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
    
    member this.getPositionBottomRight(geographicMapInterfaceArray: BasicGeographicMap[], layer: AllBinaryLayer, x: int, y: int) : GeographicMapCellPosition =
        let mutable xCellPosition : int = (layer.getXP() + (-(x))) + layer.getWidth()
        let mutable yCellPosition : int = (layer.getYP() + (-(y))) + layer.getHeight()
        geographicMapInterfaceArray.[0].getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
    
    member this.getLeftPosition(geographicMapInterfaceArray: BasicGeographicMap[], layer: AllBinaryLayer) : GeographicMapCellPosition =
        let mutable xCellPosition : int = layer.getXP()
        let mutable yCellPosition : int = layer.getYP() + layer.getHeight()
        geographicMapInterfaceArray.[0].getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
    
    member this.getRightPosition(geographicMapInterfaceArray: BasicGeographicMap[], layer: AllBinaryLayer) : GeographicMapCellPosition =
        let mutable xCellPosition : int = layer.getXP() + layer.getWidth()
        let mutable yCellPosition : int = layer.getYP() + layer.getHeight()
        geographicMapInterfaceArray.[0].getCellPositionAtXYNoThrow(xCellPosition, yCellPosition)
    
    override this.getGeographicMapCellPositionIfNotSolidBlockOrOffMapLocation(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer, x: int, y: int) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let mutable geographicMapCellPosition : GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        let mutable topLeftGeographicMapCellPosition : GeographicMapCellPosition = this.getPositionTopLeft(geographicMapInterfaceArray, layer, x, y)
        geographicMapCellPosition <- this.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, topLeftGeographicMapCellPosition, velocityProperties, layer)
        if (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
            jflow <- 1
        if jflow = 0 then
            let mutable topRightGeographicMapCellPosition : GeographicMapCellPosition = this.getPositionTopRight(geographicMapInterfaceArray, layer, x, y)
            geographicMapCellPosition <- this.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, topRightGeographicMapCellPosition, velocityProperties, layer)
            if (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
                jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                jflow <- 1
            if jflow = 0 then
                let mutable bottomLeftGeographicMapCellPosition : GeographicMapCellPosition = this.getPositionBottomLeft(geographicMapInterfaceArray, layer, x, y)
                geographicMapCellPosition <- this.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, bottomLeftGeographicMapCellPosition, velocityProperties, layer)
                if (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
                    jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                    jflow <- 1
                if jflow = 0 then
                    let mutable bottomRightGeographicMapCellPosition : GeographicMapCellPosition = this.getPositionBottomRight(geographicMapInterfaceArray, layer, x, y)
                    geographicMapCellPosition <- this.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray, bottomRightGeographicMapCellPosition, velocityProperties, layer)
                    if (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
                        ()
                    else
                        ()
                    jret <- geographicMapCellPosition
                    jflow <- 1
        jret
    
    override this.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition, velocityProperties: VelocityProperties, layer: AllBinaryLayer) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        if not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            let mutable possibleStepGeographicMapCellPosition : GeographicMapCellPosition = geographicMapCellPosition
            let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterfaceArray.[0].getAllBinaryTiledLayer()
            if (((possibleStepGeographicMapCellPosition.getColumn() > 0) && (possibleStepGeographicMapCellPosition.getRow() > 0)) && (possibleStepGeographicMapCellPosition.getColumn() < tiledLayer.getColumns())) && (possibleStepGeographicMapCellPosition.getRow() < tiledLayer.getRows()) then
                ignore (this.geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, possibleStepGeographicMapCellPosition))
                let mutable hasSolidBlock : bool = this.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
                let mutable hasOffMap : bool = this.isOffMap(geographicMapInterfaceArray, geographicMapCellTypeArray)
                if hasSolidBlock || hasOffMap then
                    this.previousGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                    jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                    jflow <- 1
                else
                    this.previousGeographicMapCellPosition <- possibleStepGeographicMapCellPosition
                    jret <- possibleStepGeographicMapCellPosition
                    jflow <- 1
        else
            ()
        if jflow = 0 then
            this.previousGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
            jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
            jflow <- 1
        jret
    
    override this.moveAndLand(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition, velocityProperties: VelocityProperties, layer: AllBinaryLayer, x: int, y: int) : unit =
        if not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            let mutable topViewCharacterInterface : TopViewCharacterInterface = ((box (layer) :?> TopViewCharacterInterface))
            topViewCharacterInterface.terrainMove(geographicMapInterfaceArray, geographicMapCellTypeArray, x, y)
        else
            ()
    
    override this.move(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer, x: int, y: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable geographicMapCellPosition : GeographicMapCellPosition = this.getGeographicMapCellPositionIfNotSolidBlockOrOffMapLocation(geographicMapInterfaceArray, geographicMapCellTypeArray, velocityProperties, layer, x, y)
        this.moveAndLand(geographicMapInterfaceArray, geographicMapCellTypeArray, geographicMapCellPosition, velocityProperties, layer, x, y)
        if (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            jret <- false
            jflow <- 1
        else
            jret <- true
            jflow <- 1
        jret
    
    override this.left(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer) : unit =
        let mutable geographicMapCellPosition : GeographicMapCellPosition = this.getLeftPosition(geographicMapInterfaceArray, layer)
        if not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            let mutable possibleStepGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterfaceArray.[0].getGeographicMapCellPositionFactory().getAt(geographicMapCellPosition.getColumn(), (geographicMapCellPosition.getRow() - 1))
            ignore (this.geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, possibleStepGeographicMapCellPosition))
            let mutable hasSolidBlock : bool = this.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            if hasSolidBlock then
                if this.autoStepBlocks then
                    let mutable topViewCharacterInterface : TopViewCharacterInterface = ((box (layer) :?> TopViewCharacterInterface))
                    topViewCharacterInterface.leftp()
                else
                    velocityProperties.getVelocityXBasicDecimalP().setint(0)
            else
                let mutable topViewCharacterInterface : TopViewCharacterInterface = ((box (layer) :?> TopViewCharacterInterface))
                topViewCharacterInterface.leftp()
    
    override this.right(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer) : unit =
        let mutable geographicMapCellPosition : GeographicMapCellPosition = this.getRightPosition(geographicMapInterfaceArray, layer)
        if not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            let mutable possibleStepGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterfaceArray.[0].getGeographicMapCellPositionFactory().getAt(geographicMapCellPosition.getColumn(), (geographicMapCellPosition.getRow() - 1))
            ignore (this.geographicMapBehavior.getCellTypeAt(geographicMapInterfaceArray, geographicMapCellTypeArray, possibleStepGeographicMapCellPosition))
            let mutable hasSolidBlock : bool = this.hasSolidBlock(geographicMapInterfaceArray, geographicMapCellTypeArray)
            if hasSolidBlock then
                if this.autoStepBlocks then
                    let mutable topViewCharacterInterface : TopViewCharacterInterface = ((box (layer) :?> TopViewCharacterInterface))
                    topViewCharacterInterface.rightp()
                else
                    velocityProperties.getVelocityXBasicDecimalP().setint(0)
            else
                let mutable topViewCharacterInterface : TopViewCharacterInterface = ((box (layer) :?> TopViewCharacterInterface))
                topViewCharacterInterface.rightp()


