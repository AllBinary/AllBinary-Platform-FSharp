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
type BasicTopViewGeographicMapCellTypeFactory =
    inherit GeographicMapCellTypeFactory
    [<DefaultValue(false)>] val mutable BLOCK_CELL_TYPE : BasicTopViewGeographicMapCellType
    [<DefaultValue(false)>] val mutable OFF_MAP_CELL_TYPE : BasicTopViewGeographicMapCellType
    [<DefaultValue(false)>] val mutable FLOOR_CELL_TYPE : BasicTopViewGeographicMapCellType
    [<DefaultValue(false)>] val mutable DOOR_CELL_TYPE : BasicTopViewGeographicMapCellType
    [<DefaultValue(false)>] val mutable STAIRS_UP_CELL_TYPE : BasicTopViewGeographicMapCellType
    [<DefaultValue(false)>] val mutable STAIRS_DOWN_CELL_TYPE : BasicTopViewGeographicMapCellType
    [<DefaultValue(false)>] val mutable OTHER_CELL_TYPE : BasicTopViewGeographicMapCellType
    [<DefaultValue(false)>] val mutable maxTileId : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicTopViewGeographicMapCellTypeFactory.jclinitDone then
            BasicTopViewGeographicMapCellTypeFactory.jclinitDone <- true
            BasicTopViewGeographicMapCellTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (tileTypeToTileIdsMap: ABHashtable, maxTileId: int) as this =
        { inherit GeographicMapCellTypeFactory() }
        then
            this.jctor1(tileTypeToTileIdsMap, maxTileId)
    member this.jctor1(tileTypeToTileIdsMap: ABHashtable, maxTileId: int) : unit =
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        this.logUtil.putF(commonStrings.START, this, commonStrings.CONSTRUCTOR)
        this.maxTileId <- maxTileId
        let mutable basicTopViewGeographicMapStrings : BasicTopViewGeographicMapStrings = BasicTopViewGeographicMapStrings.getInstance()
        let mutable geographicMapCellTypeFactory : GeographicMapCellTypeFactory = GeographicMapCellTypeFactory.getInstance()
        let mutable geographicMapCellTypeArray : GeographicMapCellType[] = geographicMapCellTypeFactory.getGeographicMapCellTypeArray()
        let mutable type_ : int = 0
        if (JR.same(geographicMapCellTypeArray.[type_], null)) then
            ignore ((new RaceTrackGeographicMapCellType(CommonStrings.getInstance().UNKNOWN, type_, 999, 0)))
        else
            ()
        let mutable BLOCK_CELL_TYPE : BasicTopViewGeographicMapCellType = BasicTopViewGeographicMapCellType.createType(basicTopViewGeographicMapStrings.DEFAULT, 1, 1)
        let mutable OFF_MAP_CELL_TYPE : BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable FLOOR_CELL_TYPE : BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable DOOR_CELL_TYPE : BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable STAIRS_UP_CELL_TYPE : BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable STAIRS_DOWN_CELL_TYPE : BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable OTHER_CELL_TYPE : BasicTopViewGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable keyArray : obj[] = HashtableUtil.getInstance().getKeysAsArray(tileTypeToTileIdsMap)
        let mutable size : int = keyArray.Length
        let mutable idsWithTypeList : BasicArrayList = null
        let mutable key : string = null
        let mutable basicPlatormGeographicMapCellType : BasicTopViewGeographicMapCellType = null
        let mutable index : int = 0
        while index < size do
            key <- (box (keyArray.[index]) :?> string)
            idsWithTypeList <- (box (tileTypeToTileIdsMap.get(key)) :?> BasicArrayList)
            if JString.equals(key, basicTopViewGeographicMapStrings.WALL) then
                basicPlatormGeographicMapCellType <- (new BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings.WALL, idsWithTypeList, 1000))
                BLOCK_CELL_TYPE <- basicPlatormGeographicMapCellType
            elif JString.equals(key, basicTopViewGeographicMapStrings.OFF_MAP) then
                basicPlatormGeographicMapCellType <- (new BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings.OFF_MAP, idsWithTypeList, 1001))
                OFF_MAP_CELL_TYPE <- basicPlatormGeographicMapCellType
            elif JString.equals(key, basicTopViewGeographicMapStrings.FLOOR) then
                basicPlatormGeographicMapCellType <- (new BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings.FLOOR, idsWithTypeList, 1))
                FLOOR_CELL_TYPE <- basicPlatormGeographicMapCellType
            elif JString.equals(key, basicTopViewGeographicMapStrings.DOOR) then
                basicPlatormGeographicMapCellType <- (new BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings.DOOR, idsWithTypeList, 1))
                DOOR_CELL_TYPE <- basicPlatormGeographicMapCellType
            elif JString.equals(key, basicTopViewGeographicMapStrings.STAIRS_UP) then
                basicPlatormGeographicMapCellType <- (new BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings.STAIRS_UP, idsWithTypeList, 1))
                STAIRS_UP_CELL_TYPE <- basicPlatormGeographicMapCellType
            elif JString.equals(key, basicTopViewGeographicMapStrings.STAIRS_DOWN) then
                basicPlatormGeographicMapCellType <- (new BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings.STAIRS_DOWN, idsWithTypeList, 1))
                STAIRS_DOWN_CELL_TYPE <- basicPlatormGeographicMapCellType
            elif JString.equals(key, basicTopViewGeographicMapStrings.OTHER) then
                basicPlatormGeographicMapCellType <- (new BasicTopViewGeographicMapCellType(basicTopViewGeographicMapStrings.OTHER, idsWithTypeList, 1))
                OTHER_CELL_TYPE <- basicPlatormGeographicMapCellType
            index <- index + 1
        this.BLOCK_CELL_TYPE <- BLOCK_CELL_TYPE
        this.OFF_MAP_CELL_TYPE <- OFF_MAP_CELL_TYPE
        this.FLOOR_CELL_TYPE <- FLOOR_CELL_TYPE
        this.DOOR_CELL_TYPE <- DOOR_CELL_TYPE
        this.STAIRS_UP_CELL_TYPE <- STAIRS_UP_CELL_TYPE
        this.STAIRS_DOWN_CELL_TYPE <- STAIRS_DOWN_CELL_TYPE
        this.OTHER_CELL_TYPE <- OTHER_CELL_TYPE
        type_ <- this.maxTileId - 1
        if (JR.same(geographicMapCellTypeArray.[type_], null)) then
            ignore ((new RaceTrackGeographicMapCellType(commonStrings.START, type_, 1, 0)))
        else
            ()
        type_ <- this.maxTileId - 2
        if (JR.same(geographicMapCellTypeArray.[type_], null)) then
            ignore ((new RaceTrackGeographicMapCellType(commonStrings.START, type_, 1, 0)))
        else
            ()
        ()
    
    override this.getStartType() : int =
        this.maxTileId - 1
    
    override this.getEndType() : int =
        this.maxTileId - 2
    
    override this.getEmptyType() : int =
        this.FLOOR_CELL_TYPE.getTypes().[0]
    
    override this.isPath(cellType: GeographicMapCellType) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.FLOOR_CELL_TYPE.isType(cellType) then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.ToString() : string =
        (new StringMaker()).append("key: WALL/BLOCK_CELL_TYPE: ").append(this.BLOCK_CELL_TYPE.ToString()).append("key: FLOOR_CELL_TYPE: ").append(this.FLOOR_CELL_TYPE.ToString()).append("key: OTHER_CELL_TYPE: ").append(this.OTHER_CELL_TYPE.ToString()).append("key: OFF_MAP_CELL_TYPE: ").append(this.OFF_MAP_CELL_TYPE.ToString()).append("key: DOOR_CELL_TYPE: ").append(this.DOOR_CELL_TYPE.ToString()).append("key: STAIRS_DOWN_CELL_TYPE: ").append(this.STAIRS_DOWN_CELL_TYPE.ToString()).append("key: STAIRS_UP_CELL_TYPE: ").append(this.STAIRS_UP_CELL_TYPE.ToString()).ToString()


