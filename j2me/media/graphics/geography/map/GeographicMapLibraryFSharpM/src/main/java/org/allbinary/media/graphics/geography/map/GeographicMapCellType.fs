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

[<AllowNullLiteral>]
type GeographicMapCellType =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable type_ : int
    [<DefaultValue(false)>] static val mutable private jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY : GeographicMapCellType[]
    static member NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY with get() : GeographicMapCellType[] = (GeographicMapCellType.jclinit(); GeographicMapCellType.jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY) and set (jvalue: GeographicMapCellType[]) = (GeographicMapCellType.jclinit(); GeographicMapCellType.jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY <- jvalue)
    [<DefaultValue(false)>] static val mutable private jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE : GeographicMapCellType
    static member NULL_GEOGRAPHIC_MAP_CELL_TYPE with get() : GeographicMapCellType = (GeographicMapCellType.jclinit(); GeographicMapCellType.jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE) and set (jvalue: GeographicMapCellType) = (GeographicMapCellType.jclinit(); GeographicMapCellType.jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellType.jclinitDone then
            GeographicMapCellType.jclinitDone <- true
            GeographicMapCellType.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapCellType.jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE_ARRAY <- (Array.zeroCreate<GeographicMapCellType> (0))
        GeographicMapCellType.jcell_NULL_GEOGRAPHIC_MAP_CELL_TYPE <- (new GeographicMapCellType(Integer.MIN_VALUE, 0))
        ()
    member this.jfields_GeographicMapCellType() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new (type_: int, reset: int) as this =
        {  }
        then
            this.jfields_GeographicMapCellType()
            this.jctor1(type_, reset)
    member this.jctor1(type_: int, reset: int) : unit =
        this.type_ <- type_
        if type_ <> Integer.MIN_VALUE then
            let mutable geographicMapCellTypeFactory : GeographicMapCellTypeFactory = GeographicMapCellTypeFactory.getInstance()
            let mutable geographicMapCellTypeArray : GeographicMapCellType[] = geographicMapCellTypeFactory.getGeographicMapCellTypeArray()
            if ((JR.same(geographicMapCellTypeArray.[type_], null))) || (reset = 1) then
                geographicMapCellTypeArray.[type_] <- this
            else
                if reset <> (-1) then
                    raise ((new JRuntimeException()))
        ()
    
    abstract getType : unit -> int
    default this.getType() : int =
        this.type_
    
    override this.ToString() : string =
        SmallIntegerSingletonFactory.getInstance().getAt(this.type_).ToString()


