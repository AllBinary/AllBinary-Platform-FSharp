namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
 *  
 * By agreeing to this license you and any business entity you represent are 
 * legally bound to the AllBinary Open License Version 1 legal agreement. 
 *  
 * You may obtain the AllBinary Open License Version 1 legal agreement from 
 * AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
 *  
 * Created By: Travis Berthelot  
 *)

[<AllowNullLiteral>]
type FakeLayerManager =
    inherit AllBinaryGameLayerManager
    [<DefaultValue(false)>] val mutable geographicMapInterfaceArray : BasicGeographicMap[]
    [<DefaultValue(false)>] val mutable cachedGeographicMapCellTypes : GeographicMapCellType[]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not FakeLayerManager.jclinitDone then
            FakeLayerManager.jclinitDone <- true
            FakeLayerManager.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_FakeLayerManager() : unit =
        this.geographicMapInterfaceArray <- BasicGeographicMap.NULL_BASIC_GEOGRAPHIC_MAP_ARRAY
        this.cachedGeographicMapCellTypes <- GeographicMapCellType.NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY
        ()
    
    new (gameInfo: GameInfo) as this =
        { inherit AllBinaryGameLayerManager(BasicColorFactory.getInstance().BLACK, BasicColorFactory.getInstance().WHITE, gameInfo) }
        then
            this.jfields_FakeLayerManager()
    
    abstract getGeographicMapInterface : unit -> BasicGeographicMap[]
    default this.getGeographicMapInterface() : BasicGeographicMap[] =
        this.geographicMapInterfaceArray
    
    abstract setGeographicMapInterface : geographicMapInterfaceArray: BasicGeographicMap[] -> unit
    default this.setGeographicMapInterface(geographicMapInterfaceArray: BasicGeographicMap[]) : unit =
        this.geographicMapInterfaceArray <- geographicMapInterfaceArray
        this.cachedGeographicMapCellTypes <- (Array.zeroCreate<GeographicMapCellType> (this.geographicMapInterfaceArray.Length))
    
    abstract geographicMapCellTypeArray : unit -> GeographicMapCellType[]
    default this.geographicMapCellTypeArray() : GeographicMapCellType[] =
        this.cachedGeographicMapCellTypes
    interface GeographicMapCompositeInterface with
        member this.geographicMapCellTypeArray() : GeographicMapCellType[] = this.geographicMapCellTypeArray()
        member this.getGeographicMapInterface() : BasicGeographicMap[] = this.getGeographicMapInterface()
        member this.setGeographicMapInterface(jp0: BasicGeographicMap[]) : unit = this.setGeographicMapInterface(jp0)


