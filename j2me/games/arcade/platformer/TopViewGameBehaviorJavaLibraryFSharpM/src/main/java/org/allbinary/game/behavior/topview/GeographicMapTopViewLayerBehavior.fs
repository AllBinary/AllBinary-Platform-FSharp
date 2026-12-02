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
type GeographicMapTopViewLayerBehavior =
    inherit TopViewGameLayerBehavior
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapTopViewLayerBehavior.jclinitDone then
            GeographicMapTopViewLayerBehavior.jclinitDone <- true
            GeographicMapTopViewLayerBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (maxGravityActionIndex: int) =
        { inherit TopViewGameLayerBehavior(maxGravityActionIndex) }
    
    abstract getGeographicMapCellPositionIfNotSolidBlockOrOffMapLocation : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * velocityProperties: VelocityProperties * layer: AllBinaryLayer * x: int * y: int -> GeographicMapCellPosition
    default this.getGeographicMapCellPositionIfNotSolidBlockOrOffMapLocation(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer, x: int, y: int) : GeographicMapCellPosition =
        SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
    
    abstract getGeographicMapCellPositionIfNotSolidBlockOrOffMap : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * geographicMapCellPosition: GeographicMapCellPosition * velocityProperties: VelocityProperties * layer: AllBinaryLayer -> GeographicMapCellPosition
    default this.getGeographicMapCellPositionIfNotSolidBlockOrOffMap(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition, velocityProperties: VelocityProperties, layer: AllBinaryLayer) : GeographicMapCellPosition =
        SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
    
    abstract getGeographicMapCellPositionFromListIfNotSolidBlockOrOffMap : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * geographicMapCellPositionList: BasicArrayList * velocityProperties: VelocityProperties * layer: AllBinaryLayer -> GeographicMapCellPosition
    default this.getGeographicMapCellPositionFromListIfNotSolidBlockOrOffMap(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPositionList: BasicArrayList, velocityProperties: VelocityProperties, layer: AllBinaryLayer) : GeographicMapCellPosition =
        SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
    
    abstract gravity : velocityProperties: VelocityProperties * geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.gravity(velocityProperties: VelocityProperties, geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition) : unit =
        ()
    
    abstract left : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * velocityProperties: VelocityProperties * layer: AllBinaryLayer -> unit
    default this.left(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer) : unit =
        ()
    
    abstract move : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * velocityProperties: VelocityProperties * layer: AllBinaryLayer * x: int * y: int -> bool
    default this.move(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer, x: int, y: int) : bool =
        false
    
    abstract moveAndLand : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * geographicMapCellPosition: GeographicMapCellPosition * velocityProperties: VelocityProperties * layer: AllBinaryLayer * x: int * y: int -> unit
    default this.moveAndLand(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], geographicMapCellPosition: GeographicMapCellPosition, velocityProperties: VelocityProperties, layer: AllBinaryLayer, x: int, y: int) : unit =
        ()
    
    abstract right : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] * velocityProperties: VelocityProperties * layer: AllBinaryLayer -> unit
    default this.right(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[], velocityProperties: VelocityProperties, layer: AllBinaryLayer) : unit =
        ()
    
    abstract hasSolidBlock : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] -> bool
    default this.hasSolidBlock(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[]) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable size : int = geographicMapInterfaceArray.Length
        let mutable basicTopViewGeographicMapCellTypeFactory : BasicTopViewGeographicMapCellTypeFactory = null
        let mutable index : int = 0
        while jflow = 0 && (index < size) do
            basicTopViewGeographicMapCellTypeFactory <- (box (geographicMapInterfaceArray.[index].getGeographicMapCellTypeFactory()) :?> BasicTopViewGeographicMapCellTypeFactory)
            if basicTopViewGeographicMapCellTypeFactory.BLOCK_CELL_TYPE.isType(geographicMapCellTypeArray.[index]) then
                jret <- true
                jflow <- 1
            if jflow = 200001 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract isOffMap : geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellTypeArray: GeographicMapCellType[] -> bool
    default this.isOffMap(geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellTypeArray: GeographicMapCellType[]) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable size : int = geographicMapInterfaceArray.Length
        let mutable basicTopViewGeographicMapCellTypeFactory : BasicTopViewGeographicMapCellTypeFactory = null
        let mutable index : int = 0
        while jflow = 0 && (index < size) do
            basicTopViewGeographicMapCellTypeFactory <- (box (geographicMapInterfaceArray.[index].getGeographicMapCellTypeFactory()) :?> BasicTopViewGeographicMapCellTypeFactory)
            if basicTopViewGeographicMapCellTypeFactory.OFF_MAP_CELL_TYPE.isType(geographicMapCellTypeArray.[index]) then
                jret <- true
                jflow <- 1
            if jflow = 200002 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100002 then jflow <- 0
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret


