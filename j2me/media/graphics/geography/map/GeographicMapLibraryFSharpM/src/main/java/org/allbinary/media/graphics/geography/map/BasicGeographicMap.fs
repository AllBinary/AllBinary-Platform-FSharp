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

[<JavaTypeName("org.allbinary.media.graphics.geography.map.BasicGeographicMap")>]
[<AllowNullLiteral>]
type BasicGeographicMap =
    inherit SimpleGeographicMap
    [<DefaultValue(false)>] val mutable mathUtil : MathUtil
    [<DefaultValue(false)>] val mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory
    [<DefaultValue(false)>] val mutable geographicMapCellPositionFactoryInterface : GeographicMapCellPositionFactoryInterface
    [<DefaultValue(false)>] val mutable geographicMapCellTypeFactory : GeographicMapCellTypeFactory
    [<DefaultValue(false)>] static val mutable private jcell_NULL_BASIC_GEOGRAPHIC_MAP_ARRAY : BasicGeographicMap[]
    static member NULL_BASIC_GEOGRAPHIC_MAP_ARRAY with get() : BasicGeographicMap[] = (BasicGeographicMap.jclinit(); BasicGeographicMap.jcell_NULL_BASIC_GEOGRAPHIC_MAP_ARRAY) and set (jvalue: BasicGeographicMap[]) = (BasicGeographicMap.jclinit(); BasicGeographicMap.jcell_NULL_BASIC_GEOGRAPHIC_MAP_ARRAY <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicGeographicMap.jclinitDone then
            BasicGeographicMap.jclinitDone <- true
            BasicGeographicMap.jclinitBody()
    static member private jclinitBody() : unit =
        BasicGeographicMap.jcell_NULL_BASIC_GEOGRAPHIC_MAP_ARRAY <- (Array.zeroCreate<BasicGeographicMap> (0))
        ()
    member this.jfields_BasicGeographicMap() : unit =
        this.mathUtil <- MathUtil.getInstance()
        ()
    
    new (id_: Integer, name: string, cellTypeIdToGeographicMapCellType: int[], tiledLayer: AllBinaryTiledLayer, foregroundBasicColor: BasicColor, backgroundBasicColor: BasicColor, geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory: GeographicMapCellPositionBaseFactory, geographicMapCellTypeFactory: GeographicMapCellTypeFactory) as this =
        { inherit SimpleGeographicMap(id_, name, cellTypeIdToGeographicMapCellType, tiledLayer, foregroundBasicColor, backgroundBasicColor) }
        then JR.javaConstructor(this, typeof<BasicGeographicMap>, fun () ->
            this.jfields_BasicGeographicMap()
            this.jctor1(id_, name, cellTypeIdToGeographicMapCellType, tiledLayer, foregroundBasicColor, backgroundBasicColor, geographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory, geographicMapCellTypeFactory)
            ())
    member this.jctor1(id_: Integer, name: string, cellTypeIdToGeographicMapCellType: int[], tiledLayer: AllBinaryTiledLayer, foregroundBasicColor: BasicColor, backgroundBasicColor: BasicColor, geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory: GeographicMapCellPositionBaseFactory, geographicMapCellTypeFactory: GeographicMapCellTypeFactory) : unit =
        ()
        this.geographicMapCellPositionFactoryInterface <- geographicMapCellPositionFactoryInterface
        this.geographicMapCellPositionFactory <- geographicMapCellPositionBaseFactory.getInstance(this)
        this.geographicMapCellTypeFactory <- geographicMapCellTypeFactory
        ()
    
    abstract getCellPosition : direction: int * oldGeographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellPosition
    default this.getCellPosition(direction: int, oldGeographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let jsw1 = direction
        let mutable jfall1 = false
        if jflow = 0 && (jfall1 || jsw1 = 0) then
            jret <- this.geographicMapCellPositionFactory.getAt((oldGeographicMapCellPosition.getColumn() - 1), oldGeographicMapCellPosition.getRow())
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || jsw1 = 1) then
            jret <- this.geographicMapCellPositionFactory.getAt((oldGeographicMapCellPosition.getColumn() + 1), oldGeographicMapCellPosition.getRow())
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || jsw1 = 2) then
            jret <- this.geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), (oldGeographicMapCellPosition.getRow() - 1))
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || jsw1 = 3) then
            jret <- this.geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), (oldGeographicMapCellPosition.getRow() + 1))
            jflow <- 1
            jfall1 <- true
        if jflow = 0 && (jfall1 || not (false || jsw1 = 0 || jsw1 = 1 || jsw1 = 2 || jsw1 = 3)) then
            raise ((new JException("Only Four Directions")))
            jfall1 <- true
        if jflow = 100001 then jflow <- 0
        jret
    
    abstract getCellPositionNoThrow : direction: int * oldGeographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellPosition
    default this.getCellPositionNoThrow(direction: int, oldGeographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let jsw2 = direction
        let mutable jfall2 = false
        if jflow = 0 && (jfall2 || jsw2 = 0) then
            if (oldGeographicMapCellPosition.getColumn() - 1) >= 0 then
                jret <- this.geographicMapCellPositionFactory.getAt((oldGeographicMapCellPosition.getColumn() - 1), oldGeographicMapCellPosition.getRow())
                jflow <- 1
            else
                jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || jsw2 = 1) then
            if (oldGeographicMapCellPosition.getColumn() + 1) < this.getAllBinaryTiledLayer().getColumns() then
                jret <- this.geographicMapCellPositionFactory.getAt((oldGeographicMapCellPosition.getColumn() + 1), oldGeographicMapCellPosition.getRow())
                jflow <- 1
            else
                jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || jsw2 = 2) then
            if (oldGeographicMapCellPosition.getRow() - 1) >= 0 then
                jret <- this.geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), (oldGeographicMapCellPosition.getRow() - 1))
                jflow <- 1
            else
                jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || jsw2 = 3) then
            if (oldGeographicMapCellPosition.getRow() + 1) < this.getAllBinaryTiledLayer().getRows() then
                jret <- this.geographicMapCellPositionFactory.getAt(oldGeographicMapCellPosition.getColumn(), (oldGeographicMapCellPosition.getRow() + 1))
                jflow <- 1
            else
                jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                jflow <- 1
            jfall2 <- true
        if jflow = 0 && (jfall2 || not (false || jsw2 = 0 || jsw2 = 1 || jsw2 = 2 || jsw2 = 3)) then
            jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
            jflow <- 1
            jfall2 <- true
        if jflow = 100002 then jflow <- 0
        jret
    
    abstract isOfFourDirections : oldGeographicMapCellPosition: GeographicMapCellPosition * newGeographicMapCellPosition: GeographicMapCellPosition -> bool
    default this.isOfFourDirections(oldGeographicMapCellPosition: GeographicMapCellPosition, newGeographicMapCellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable index : int = 0
        while jflow = 0 && (index < 4) do
            if (JR.same(newGeographicMapCellPosition, this.getCellPositionNoThrow(index, oldGeographicMapCellPosition))) then
                jret <- true
                jflow <- 1
            if jflow = 200003 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100003 then jflow <- 0
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract getCellPositionAtXY : x: int * y: int -> GeographicMapCellPosition
    default this.getCellPositionAtXY(x: int, y: int) : GeographicMapCellPosition =
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = this.getAllBinaryTiledLayer()
        let mutable i_column : int = this.mathUtil.abs((x / allBinaryTiledLayer.getCellHeight()))
        let mutable i_row : int = this.mathUtil.abs((y / allBinaryTiledLayer.getCellWidth()))
        this.geographicMapCellPositionFactory.getAt(i_column, i_row)
    
    abstract getCellPositionAtXYNoThrow : x: int * y: int -> GeographicMapCellPosition
    default this.getCellPositionAtXYNoThrow(x: int, y: int) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = this.getAllBinaryTiledLayer()
        let mutable i_column : int = this.mathUtil.abs((x / allBinaryTiledLayer.getCellHeight()))
        let mutable i_row : int = this.mathUtil.abs((y / allBinaryTiledLayer.getCellWidth()))
        if (allBinaryTiledLayer.getColumns() > i_column) && (allBinaryTiledLayer.getRows() > i_row) then
            try
                jret <- this.geographicMapCellPositionFactory.getAt(i_column, i_row)
                jflow <- 1
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                    jflow <- 1
                | _ -> reraise ()
        else
            jret <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
            jflow <- 1
        jret
    
    abstract isOnMap : geographicMapCellPosition: GeographicMapCellPosition -> bool
    default this.isOnMap(geographicMapCellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = this.getAllBinaryTiledLayer()
        let mutable i_column : int = geographicMapCellPosition.getColumn()
        let mutable i_row : int = geographicMapCellPosition.getRow()
        if (allBinaryTiledLayer.getColumns() > i_column) && (allBinaryTiledLayer.getRows() > i_row) then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract getCellPositionAtNoThrow : x: int * y: int * x2: int * y2: int * geographicMapCellPositionList: BasicArrayList -> BasicArrayList
    default this.getCellPositionAtNoThrow(x: int, y: int, x2: int, y2: int, geographicMapCellPositionList: BasicArrayList) : BasicArrayList =
        geographicMapCellPositionList.clear()
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = this.getAllBinaryTiledLayer()
        let mutable i_columnMin : int = this.mathUtil.abs((x / allBinaryTiledLayer.getCellHeight()))
        let mutable i_rowMin : int = this.mathUtil.abs((y / allBinaryTiledLayer.getCellWidth()))
        let mutable i_columnMax : int = this.mathUtil.abs((x2 / allBinaryTiledLayer.getCellHeight())) + 1
        let mutable i_rowMax : int = this.mathUtil.abs((y2 / allBinaryTiledLayer.getCellWidth())) + 1
        let mutable columnIndex : int = i_columnMin
        while columnIndex < i_columnMax do
            let mutable rowIndex : int = i_rowMin
            while rowIndex < i_rowMax do
                if (allBinaryTiledLayer.getColumns() > columnIndex) && (allBinaryTiledLayer.getRows() > rowIndex) then
                    ignore (geographicMapCellPositionList.add(this.geographicMapCellPositionFactory.getAt(columnIndex, rowIndex)))
                rowIndex <- rowIndex + 1
            columnIndex <- columnIndex + 1
        geographicMapCellPositionList
    
    abstract getCellPositionsAt : layer: Layer * currentCellPositionArray: GeographicMapCellPosition[][] * cellPositionArray: GeographicMapCellPosition[][] -> bool
    default this.getCellPositionsAt(layer: Layer, currentCellPositionArray: GeographicMapCellPosition[][], cellPositionArray: GeographicMapCellPosition[][]) : bool =
        let mutable hasChanged : bool = false
        let mutable size : int = cellPositionArray.Length
        let mutable size2 : int = cellPositionArray.[0].Length
        let mutable xPortion : int = layer.getXP() / (size - 1)
        let mutable yPortion : int = layer.getYP() / (size - 1)
        let mutable index : int = 0
        while index < size do
            let mutable index2 : int = 0
            while index2 < size2 do
                let mutable x : int = xPortion * index
                let mutable y : int = yPortion * index
                cellPositionArray.[index].[index2] <- this.getCellPositionAtXY(x, y)
                if not (JR.same(currentCellPositionArray.[index].[index2], cellPositionArray.[index].[index2])) then
                    hasChanged <- true
                index2 <- index2 + 1
            index <- index + 1
        hasChanged
    
    abstract getCellTypeAtXY : x: int * y: int -> GeographicMapCellType
    default this.getCellTypeAtXY(x: int, y: int) : GeographicMapCellType =
        let mutable cellPosition : GeographicMapCellPosition = this.getCellPositionAtXY(x, y)
        this.getCellTypeAt(cellPosition)
    
    abstract getGeographicMapCellPositionFactory : unit -> BasicGeographicMapCellPositionFactory
    default this.getGeographicMapCellPositionFactory() : BasicGeographicMapCellPositionFactory =
        this.geographicMapCellPositionFactory
    
    abstract getGeographicMapCellPositionFactoryInterface : unit -> GeographicMapCellPositionFactoryInterface
    default this.getGeographicMapCellPositionFactoryInterface() : GeographicMapCellPositionFactoryInterface =
        this.geographicMapCellPositionFactoryInterface
    
    abstract getGeographicMapCellTypeFactory : unit -> GeographicMapCellTypeFactory
    default this.getGeographicMapCellTypeFactory() : GeographicMapCellTypeFactory =
        this.geographicMapCellTypeFactory
    
    override this.getId() : Integer =
        base.getId()
    
    override this.getName() : string =
        base.getName()
    
    override this.reset() : unit =
        base.reset()
        ()
    
    override this.getAllBinaryTiledLayer() : AllBinaryTiledLayer =
        base.getAllBinaryTiledLayer()
    
    override this.getCellTypeFromMapCellTypeInt(cellTypeId: int) : int =
        base.getCellTypeFromMapCellTypeInt(cellTypeId)
    
    override this.getCellTypeAt(cellPosition: GeographicMapCellPosition) : GeographicMapCellType =
        base.getCellTypeAt(cellPosition)
    
    override this.getForegroundBasicColor() : BasicColor =
        base.getForegroundBasicColor()
    
    override this.getBackgroundBasicColor() : BasicColor =
        base.getBackgroundBasicColor()
    interface GeographicMapInterface with
        member this.getId() : Integer = this.getId()
        member this.getName() : string = this.getName()
        member this.reset() : unit = this.reset()
        member this.getAllBinaryTiledLayer() : AllBinaryTiledLayer = this.getAllBinaryTiledLayer()
        member this.getCellPositionsAt(jp0: Layer, jp1: GeographicMapCellPosition[][], jp2: GeographicMapCellPosition[][]) : bool = this.getCellPositionsAt(jp0, jp1, jp2)
        member this.getCellPositionAtXY(jp0: int, jp1: int) : GeographicMapCellPosition = this.getCellPositionAtXY(jp0, jp1)
        member this.getCellPositionAtXYNoThrow(jp0: int, jp1: int) : GeographicMapCellPosition = this.getCellPositionAtXYNoThrow(jp0, jp1)
        member this.getCellTypeFromMapCellTypeInt(jp0: int) : int = this.getCellTypeFromMapCellTypeInt(jp0)
        member this.getCellTypeAtXY(jp0: int, jp1: int) : GeographicMapCellType = this.getCellTypeAtXY(jp0, jp1)
        member this.getCellTypeAt(jp0: GeographicMapCellPosition) : GeographicMapCellType = this.getCellTypeAt(jp0)
        member this.getGeographicMapCellPositionFactory() : BasicGeographicMapCellPositionFactory = this.getGeographicMapCellPositionFactory()
        member this.getGeographicMapCellPositionFactoryInterface() : GeographicMapCellPositionFactoryInterface = this.getGeographicMapCellPositionFactoryInterface()
        member this.getForegroundBasicColor() : BasicColor = this.getForegroundBasicColor()
        member this.getBackgroundBasicColor() : BasicColor = this.getBackgroundBasicColor()


