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
type BasicPlatormGeographicMapCellTypeFactory =
    inherit GeographicMapCellTypeFactory
    [<DefaultValue(false)>] val mutable enumerationUtil : EnumerationUtil
    [<DefaultValue(false)>] val mutable BLOCK_CELL_TYPE : BasicPlatormGeographicMapCellType
    [<DefaultValue(false)>] val mutable JUMP_THRU_CELL_TYPE : BasicPlatormGeographicMapCellType
    [<DefaultValue(false)>] val mutable LADDER_CELL_TYPE : BasicPlatormGeographicMapCellType
    [<DefaultValue(false)>] val mutable maxTileId : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicPlatormGeographicMapCellTypeFactory.jclinitDone then
            BasicPlatormGeographicMapCellTypeFactory.jclinitDone <- true
            BasicPlatormGeographicMapCellTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BasicPlatormGeographicMapCellTypeFactory() : unit =
        this.enumerationUtil <- EnumerationUtil.getInstance()
        ()
    
    new (tileTypeToTileIdsMap: ABHashtable, maxTileId: int) as this =
        { inherit GeographicMapCellTypeFactory() }
        then
            this.jfields_BasicPlatormGeographicMapCellTypeFactory()
            this.jctor1(tileTypeToTileIdsMap, maxTileId)
    member this.jctor1(tileTypeToTileIdsMap: ABHashtable, maxTileId: int) : unit =
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        this.logUtil.putF(commonStrings.START, this, commonStrings.INIT)
        this.maxTileId <- maxTileId
        ignore ((new GeographicMapCellType(0, 0)))
        let mutable BLOCK_CELL_TYPE : BasicPlatormGeographicMapCellType = BasicPlatormGeographicMapCellType.createType(1)
        let mutable JUMP_THRU_CELL_TYPE : BasicPlatormGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable LADDER_CELL_TYPE : BasicPlatormGeographicMapCellType = BLOCK_CELL_TYPE
        let mutable PLATFORM : string = "Platform"
        let mutable JUMP_TRHU : string = "JumpThru"
        let mutable LADDER : string = "Ladder"
        let mutable enumeration : Enumeration = tileTypeToTileIdsMap.keys()
        let mutable idsWithTypeList : BasicArrayList = null
        let mutable key : string = null
        let mutable basicPlatormGeographicMapCellType : BasicPlatormGeographicMapCellType = null
        while this.enumerationUtil.hasMoreElements(enumeration) do
            key <- (box (this.enumerationUtil.nextElement(enumeration)) :?> string)
            this.logUtil.putF(key, this, commonStrings.INIT)
            idsWithTypeList <- (box (tileTypeToTileIdsMap.get(key)) :?> BasicArrayList)
            basicPlatormGeographicMapCellType <- (new BasicPlatormGeographicMapCellType(idsWithTypeList))
            if JString.equals(key, PLATFORM) then
                BLOCK_CELL_TYPE <- basicPlatormGeographicMapCellType
            if JString.equals(key, JUMP_TRHU) then
                JUMP_THRU_CELL_TYPE <- basicPlatormGeographicMapCellType
            if JString.equals(key, LADDER) then
                LADDER_CELL_TYPE <- basicPlatormGeographicMapCellType
        this.BLOCK_CELL_TYPE <- BLOCK_CELL_TYPE
        this.JUMP_THRU_CELL_TYPE <- JUMP_THRU_CELL_TYPE
        this.LADDER_CELL_TYPE <- LADDER_CELL_TYPE
        ignore ((new GeographicMapCellType((this.maxTileId - 1), 0)))
        ignore ((new GeographicMapCellType((this.maxTileId - 2), 0)))
        ()
    
    override this.getStartType() : int =
        this.maxTileId - 1
    
    override this.getEndType() : int =
        this.maxTileId - 2
    
    override this.getEmptyType() : int =
        0
    
    override this.isPath(cellType: GeographicMapCellType) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if cellType.getType() = 0 then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret


