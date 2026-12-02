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
type CustomMapGenerator =
    inherit CustomMapGeneratorBase
    [<DefaultValue(false)>] val mutable customMapArray : int[][]
    [<DefaultValue(false)>] val mutable raceTrackGeographicMap : RaceTrackGeographicMap
    [<DefaultValue(false)>] val mutable geographicMapCellTypeFactory : GeographicMapCellTypeFactory
    [<DefaultValue(false)>] val mutable dropCellPositionHistory : DropCellPositionHistory
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CustomMapGenerator.jclinitDone then
            CustomMapGenerator.jclinitDone <- true
            CustomMapGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_CustomMapGenerator() : unit =
        this.dropCellPositionHistory <- DropCellPositionHistory.getInstance()
        ()
    
    new (raceTrackGeographicMap: RaceTrackGeographicMap) as this =
        { inherit CustomMapGeneratorBase() }
        then
            this.jfields_CustomMapGenerator()
            this.jctor1(raceTrackGeographicMap)
    member this.jctor1(raceTrackGeographicMap: RaceTrackGeographicMap) : unit =
        this.raceTrackGeographicMap <- raceTrackGeographicMap
        this.geographicMapCellTypeFactory <- this.raceTrackGeographicMap.getGeographicMapCellTypeFactory()
        let mutable mapArray : int[][] = raceTrackGeographicMap.getRaceTrackData().getMapArray()
        let mutable size2 : int = mapArray.[0].Length
        this.customMapArray <- (JR.newArray2<int>(mapArray.Length, size2))
        if (mapArray.Length <> this.customMapArray.Length) || (mapArray.[0].Length <> this.customMapArray.[0].Length) then
            raise ((new JException("Array Incorrect")))
        ()
    
    override this.copyMapIntoCustomMap() : unit =
        let mutable mapArray : int[][] = this.raceTrackGeographicMap.getRaceTrackData().getMapArray()
        let mutable startIndex2 : int = mapArray.[0].Length - 1
        let mutable index : int = mapArray.Length - 1
        while index >= 0 do
            let mutable index2 : int = startIndex2
            while index2 >= 0 do
                this.customMapArray.[index].[index2] <- this.getCustomType(index2, index, mapArray.[index].[index2])
                index2 <- index2 - 1
            index <- index - 1
    
    override this.getCustomType(column: int, row: int, currentType: int) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable emptyType : int = this.geographicMapCellTypeFactory.getEmptyType()
        let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = this.raceTrackGeographicMap.getGeographicMapCellPositionFactory()
        let mutable cellPosition : CellPosition = geographicMapCellPositionFactory.getAt(column, row)
        if this.dropCellPositionHistory.isCellPositionWithDrop(cellPosition) then
            let mutable layer : AllBinaryLayer = this.dropCellPositionHistory.getLayerInterface(cellPosition)
            if (JR.same(layer, AllBinaryLayer.NULL_ALLBINARY_LAYER)) then
                jret <- emptyType
                jflow <- 1
            if jflow = 0 then
                let mutable rtsLayer : AdvancedRTSGameLayer = (box (layer) :?> AdvancedRTSGameLayer)
                if not ((rtsLayer.getType() = WaypointLayer.getStaticType())) then
                    jret <- emptyType
                    jflow <- 1
        if jflow = 0 then
            jret <- currentType
            jflow <- 1
        jret
    
    override this.getCustomMapArray() : int[][] =
        this.customMapArray


