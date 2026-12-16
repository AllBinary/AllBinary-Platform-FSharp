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

[<JavaTypeName("org.allbinary.media.graphics.geography.map.racetrack.BaseRaceTrackGeographicMap")>]
[<AllowNullLiteral>]
type BaseRaceTrackGeographicMap =
    inherit BasicGeographicMap
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable raceTrackInfo : RaceTrackInfo
    [<DefaultValue(false)>] val mutable raceTrackData : RaceTrackData
    [<DefaultValue(false)>] val mutable miniGeographicMap : BasicGeographicMap
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BaseRaceTrackGeographicMap.jclinitDone then
            BaseRaceTrackGeographicMap.jclinitDone <- true
            BaseRaceTrackGeographicMap.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BaseRaceTrackGeographicMap() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new (raceTrackInfo: RaceTrackInfo, raceTrackData: RaceTrackData, tiledLayer: AllBinaryTiledLayer, miniGeographicMap: BasicGeographicMap, geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory: GeographicMapCellPositionBaseFactory, geographicMapCellTypeFactory: GeographicMapCellTypeFactory) as this =
        { inherit BasicGeographicMap(raceTrackInfo.getId(), raceTrackInfo.getName(), raceTrackData.getCellTypeIdToGeographicMapCellTypeArray(), tiledLayer, raceTrackInfo.getForegroundBasicColor(), raceTrackInfo.getBackgroundBasicColor(), geographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory, geographicMapCellTypeFactory) }
        then JR.javaConstructor(this, typeof<BaseRaceTrackGeographicMap>, fun () ->
            this.jfields_BaseRaceTrackGeographicMap()
            this.jctor1(raceTrackInfo, raceTrackData, tiledLayer, miniGeographicMap, geographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory, geographicMapCellTypeFactory)
            ())
    member this.jctor1(raceTrackInfo: RaceTrackInfo, raceTrackData: RaceTrackData, tiledLayer: AllBinaryTiledLayer, miniGeographicMap: BasicGeographicMap, geographicMapCellPositionFactoryInterface: GeographicMapCellPositionFactoryInterface, geographicMapCellPositionBaseFactory: GeographicMapCellPositionBaseFactory, geographicMapCellTypeFactory: GeographicMapCellTypeFactory) : unit =
        ()
        this.raceTrackInfo <- raceTrackInfo
        this.raceTrackData <- raceTrackData
        this.miniGeographicMap <- miniGeographicMap
        let mutable miniTiledLayer : AllBinaryTiledLayer = this.miniGeographicMap.getAllBinaryTiledLayer()
        if miniTiledLayer.getColumns() <> this.getGeographicMapCellPositionFactory().getColumns() then
            let mutable error : string = (new StringMaker()).append("RaceTrackMap has incorrect Mini Map columns: ").appendint(miniTiledLayer.getColumns()).append(" != ").appendint(this.getGeographicMapCellPositionFactory().getColumns()).ToString()
            let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
            this.logUtil.putF(commonStrings.EXCEPTION, this, commonStrings.CONSTRUCTOR)
            raise ((new JException(error)))
        if miniTiledLayer.getRows() <> this.getGeographicMapCellPositionFactory().getRows() then
            let mutable error : string = "RaceTrackMap has incorrect Mini Map rows"
            let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
            this.logUtil.putF(commonStrings.EXCEPTION, this, commonStrings.CONSTRUCTOR)
            raise ((new JException(error)))
        ()
    
    abstract getRaceTrackInfo : unit -> RaceTrackInfo
    default this.getRaceTrackInfo() : RaceTrackInfo =
        this.raceTrackInfo
    
    abstract setRaceTrackInfo : aRaceTrackInfo: RaceTrackInfo -> unit
    default this.setRaceTrackInfo(aRaceTrackInfo: RaceTrackInfo) : unit =
        this.raceTrackInfo <- aRaceTrackInfo
    
    abstract setMiniBasicGeographicMap : miniBasicGeographicMap: BasicGeographicMap -> unit
    default this.setMiniBasicGeographicMap(miniBasicGeographicMap: BasicGeographicMap) : unit =
        this.miniGeographicMap <- miniBasicGeographicMap
    
    abstract getMiniBasicGeographicMap : unit -> BasicGeographicMap
    default this.getMiniBasicGeographicMap() : BasicGeographicMap =
        this.miniGeographicMap
    
    abstract getRaceTrackData : unit -> RaceTrackData
    default this.getRaceTrackData() : RaceTrackData =
        this.raceTrackData
    
    abstract setRaceTrackData : raceTrackData: RaceTrackData -> unit
    default this.setRaceTrackData(raceTrackData: RaceTrackData) : unit =
        this.raceTrackData <- raceTrackData
    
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
    interface RaceTrackGeographicMapInterface with
        member this.getRaceTrackInfo() : RaceTrackInfo = this.getRaceTrackInfo()
        member this.setRaceTrackInfo(jp0: RaceTrackInfo) : unit = this.setRaceTrackInfo(jp0)
        member this.getRaceTrackData() : RaceTrackData = this.getRaceTrackData()
        member this.setRaceTrackData(jp0: RaceTrackData) : unit = this.setRaceTrackData(jp0)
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


