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

[<JavaTypeName("org.allbinary.media.graphics.geography.map.racetrack.RaceTrackGeographicMap")>]
[<AllowNullLiteral>]
type RaceTrackGeographicMap =
    inherit BaseRaceTrackGeographicMap
    [<DefaultValue(false)>] val mutable customMapGenerator : CustomMapGeneratorBase
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackGeographicMap.jclinitDone then
            RaceTrackGeographicMap.jclinitDone <- true
            RaceTrackGeographicMap.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (raceTrackInfo: RaceTrackInfo, raceTrackData: RaceTrackData, tiledLayerFactoryInterface: AllBinaryTiledLayerFactoryInterface, geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory: GeographicMapCellPositionBaseFactory, geographicMapCellTypeFactory: GeographicMapCellTypeFactory, customMapGeneratorBaseFactory: CustomMapGeneratorBaseFactory) as this =
        { inherit BaseRaceTrackGeographicMap(raceTrackInfo, raceTrackData, tiledLayerFactoryInterface.getInstance(raceTrackInfo, raceTrackData), (new BasicGeographicMapFactory()).getInstance(raceTrackInfo, raceTrackData, tiledLayerFactoryInterface, geographicMapCellPositionFactoryInterface, geographicMapCellTypeFactory), geographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory, geographicMapCellTypeFactory) }
        then JR.javaConstructor(this, typeof<RaceTrackGeographicMap>, fun () ->
            this.jctor1(raceTrackInfo, raceTrackData, tiledLayerFactoryInterface, geographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory, geographicMapCellTypeFactory, customMapGeneratorBaseFactory)
            ())
    member this.jctor1(raceTrackInfo: RaceTrackInfo, raceTrackData: RaceTrackData, tiledLayerFactoryInterface: AllBinaryTiledLayerFactoryInterface, geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory: GeographicMapCellPositionBaseFactory, geographicMapCellTypeFactory: GeographicMapCellTypeFactory, customMapGeneratorBaseFactory: CustomMapGeneratorBaseFactory) : unit =
        ()
        this.customMapGenerator <- customMapGeneratorBaseFactory.create(this)
        ()
    
    abstract getCustomMapGenerator : unit -> CustomMapGeneratorBase
    default this.getCustomMapGenerator() : CustomMapGeneratorBase =
        this.customMapGenerator
    
    abstract isValid : geographicMapCellPosition: GeographicMapCellPosition -> bool
    default this.isValid(geographicMapCellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable customMapArray : int[][] = this.customMapGenerator.getCustomMapArray()
        if geographicMapCellPosition.getColumn() >= customMapArray.[0].Length then
            let mutable stringBuffer : StringMaker = (new StringMaker())
            ignore (stringBuffer.append("Column: "))
            ignore (stringBuffer.appendint(geographicMapCellPosition.getColumn()))
            ignore (stringBuffer.append(" not in: "))
            ignore (stringBuffer.appendint(customMapArray.[0].Length))
            this.logUtil.putF(stringBuffer.ToString(), this, this.commonStrings.IS_VALID)
            if geographicMapCellPosition.getColumn() = customMapArray.[0].Length then
                jret <- true
                jflow <- 1
            else
                jret <- false
                jflow <- 1
        elif geographicMapCellPosition.getRow() > customMapArray.Length then
            let mutable stringBuffer : StringMaker = (new StringMaker())
            ignore (stringBuffer.append("Row: "))
            ignore (stringBuffer.appendint(geographicMapCellPosition.getRow()))
            ignore (stringBuffer.append(" not in: "))
            ignore (stringBuffer.appendint(customMapArray.Length))
            this.logUtil.putF(stringBuffer.ToString(), this, this.commonStrings.IS_VALID)
            if geographicMapCellPosition.getRow() = customMapArray.Length then
                jret <- true
                jflow <- 1
            else
                jret <- false
                jflow <- 1
        if jflow = 0 then
            jret <- true
            jflow <- 1
        jret


