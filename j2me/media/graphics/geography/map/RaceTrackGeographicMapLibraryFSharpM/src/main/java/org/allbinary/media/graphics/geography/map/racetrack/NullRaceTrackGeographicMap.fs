namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type NullRaceTrackGeographicMap =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_RACE_TRACK_GEOGRAPHIC_MAP : NullRaceTrackGeographicMap
    static member NULL_RACE_TRACK_GEOGRAPHIC_MAP with get() : NullRaceTrackGeographicMap = (NullRaceTrackGeographicMap.jclinit(); NullRaceTrackGeographicMap.jcell_NULL_RACE_TRACK_GEOGRAPHIC_MAP) and set (jvalue: NullRaceTrackGeographicMap) = (NullRaceTrackGeographicMap.jclinit(); NullRaceTrackGeographicMap.jcell_NULL_RACE_TRACK_GEOGRAPHIC_MAP <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullRaceTrackGeographicMap.jclinitDone then
            NullRaceTrackGeographicMap.jclinitDone <- true
            NullRaceTrackGeographicMap.jclinitBody()
    static member private jclinitBody() : unit =
        NullRaceTrackGeographicMap.jcell_NULL_RACE_TRACK_GEOGRAPHIC_MAP <- (new NullRaceTrackGeographicMap())
        ()
    new () =
        {  }
    
    abstract getId : unit -> Integer
    default this.getId() : Integer =
        raise ((new JRuntimeException()))
    
    abstract getName : unit -> string
    default this.getName() : string =
        raise ((new JRuntimeException()))
    
    abstract reset : unit -> unit
    default this.reset() : unit =
        raise ((new JRuntimeException()))
    
    abstract getAllBinaryTiledLayer : unit -> AllBinaryTiledLayer
    default this.getAllBinaryTiledLayer() : AllBinaryTiledLayer =
        raise ((new JRuntimeException()))
    
    abstract getCellPositionsAt : layer: Layer * currentCellPositionArray: GeographicMapCellPosition[][] * cellPositionArray: GeographicMapCellPosition[][] -> bool
    default this.getCellPositionsAt(layer: Layer, currentCellPositionArray: GeographicMapCellPosition[][], cellPositionArray: GeographicMapCellPosition[][]) : bool =
        raise ((new JRuntimeException()))
    
    abstract getCellPositionAtXY : x: int * y: int -> GeographicMapCellPosition
    default this.getCellPositionAtXY(x: int, y: int) : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getCellPositionAtXYNoThrow : x: int * y: int -> GeographicMapCellPosition
    default this.getCellPositionAtXYNoThrow(x: int, y: int) : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getCellTypeFromMapCellTypeInt : cellTypeId: int -> int
    default this.getCellTypeFromMapCellTypeInt(cellTypeId: int) : int =
        raise ((new JRuntimeException()))
    
    abstract getCellTypeAtXY : x: int * y: int -> GeographicMapCellType
    default this.getCellTypeAtXY(x: int, y: int) : GeographicMapCellType =
        raise ((new JRuntimeException()))
    
    abstract getCellTypeAt : geographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellType
    default this.getCellTypeAt(geographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellType =
        raise ((new JRuntimeException()))
    
    abstract getGeographicMapCellPositionFactory : unit -> BasicGeographicMapCellPositionFactory
    default this.getGeographicMapCellPositionFactory() : BasicGeographicMapCellPositionFactory =
        raise ((new JRuntimeException()))
    
    abstract getGeographicMapCellPositionFactoryInterface : unit -> GeographicMapCellPositionFactoryInterface
    default this.getGeographicMapCellPositionFactoryInterface() : GeographicMapCellPositionFactoryInterface =
        raise ((new JRuntimeException()))
    
    abstract getForegroundBasicColor : unit -> BasicColor
    default this.getForegroundBasicColor() : BasicColor =
        raise ((new JRuntimeException()))
    
    abstract getBackgroundBasicColor : unit -> BasicColor
    default this.getBackgroundBasicColor() : BasicColor =
        raise ((new JRuntimeException()))
    
    abstract getRaceTrackInfo : unit -> RaceTrackInfo
    default this.getRaceTrackInfo() : RaceTrackInfo =
        raise ((new JRuntimeException()))
    
    abstract setRaceTrackInfo : aRaceTrackInfo: RaceTrackInfo -> unit
    default this.setRaceTrackInfo(aRaceTrackInfo: RaceTrackInfo) : unit =
        raise ((new JRuntimeException()))
    
    abstract getRaceTrackData : unit -> RaceTrackData
    default this.getRaceTrackData() : RaceTrackData =
        raise ((new JRuntimeException()))
    
    abstract setRaceTrackData : raceTrackData: RaceTrackData -> unit
    default this.setRaceTrackData(raceTrackData: RaceTrackData) : unit =
        raise ((new JRuntimeException()))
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


