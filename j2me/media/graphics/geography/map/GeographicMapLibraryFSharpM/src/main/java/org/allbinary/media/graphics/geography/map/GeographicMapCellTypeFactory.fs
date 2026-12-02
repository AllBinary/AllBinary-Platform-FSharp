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
type GeographicMapCellTypeFactory =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable geographicMapCellTypeArray : GeographicMapCellType[]
    [<DefaultValue(false)>] static val mutable private jcell_instance : GeographicMapCellTypeFactory
    static member instance with get() : GeographicMapCellTypeFactory = (GeographicMapCellTypeFactory.jclinit(); GeographicMapCellTypeFactory.jcell_instance) and set (jvalue: GeographicMapCellTypeFactory) = (GeographicMapCellTypeFactory.jclinit(); GeographicMapCellTypeFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellTypeFactory.jclinitDone then
            GeographicMapCellTypeFactory.jclinitDone <- true
            GeographicMapCellTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapCellTypeFactory.jcell_instance <- (new GeographicMapCellTypeFactory())
        ()
    new () as this =
        {  }
        then
            this.jfields_GeographicMapCellTypeFactory()
    member this.jfields_GeographicMapCellTypeFactory() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.geographicMapCellTypeArray <- (Array.zeroCreate<GeographicMapCellType> (512))
        ()
    
    static member getInstance() : GeographicMapCellTypeFactory =
        GeographicMapCellTypeFactory.instance
    
    abstract get : type_: int -> GeographicMapCellType
    default this.get(type_: int) : GeographicMapCellType =
        this.geographicMapCellTypeArray.[type_]
    
    abstract getGeographicMapCellTypeArray : unit -> GeographicMapCellType[]
    default this.getGeographicMapCellTypeArray() : GeographicMapCellType[] =
        this.geographicMapCellTypeArray
    
    abstract getStartType : unit -> int
    default this.getStartType() : int =
        raise ((new JRuntimeException()))
    
    abstract getEndType : unit -> int
    default this.getEndType() : int =
        raise ((new JRuntimeException()))
    
    abstract getEmptyType : unit -> int
    default this.getEmptyType() : int =
        raise ((new JRuntimeException()))
    
    abstract isPath : cellType: GeographicMapCellType -> bool
    default this.isPath(cellType: GeographicMapCellType) : bool =
        raise ((new JRuntimeException()))


