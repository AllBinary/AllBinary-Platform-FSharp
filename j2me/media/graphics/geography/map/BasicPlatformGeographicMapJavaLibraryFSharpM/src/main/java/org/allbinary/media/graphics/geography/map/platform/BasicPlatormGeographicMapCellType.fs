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
type BasicPlatormGeographicMapCellType =
    [<DefaultValue(false)>] val mutable types : int[]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicPlatormGeographicMapCellType.jclinitDone then
            BasicPlatormGeographicMapCellType.jclinitDone <- true
            BasicPlatormGeographicMapCellType.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    static member createType(type_: int) : BasicPlatormGeographicMapCellType =
        let mutable types : BasicArrayList = (new BasicArrayListS(1))
        ignore (types.add(SmallIntegerSingletonFactory.getInstance().getAt(type_)))
        let mutable basicPlatormGeographicMapCellType : BasicPlatormGeographicMapCellType = (new BasicPlatormGeographicMapCellType(types))
        basicPlatormGeographicMapCellType
    
    new (types: BasicArrayList) as this =
        {  }
        then
            this.jctor1(types)
    member this.jctor1(types: BasicArrayList) : unit =
        let mutable size : int = types.size()
        let mutable typeArray : int[] = (Array.zeroCreate<int> (size))
        let mutable typeAsInteger : Integer = null
        let mutable type_ : int = 0
        let mutable index : int = 0
        while index < size do
            typeAsInteger <- ((box (types.get(index)) :?> Integer))
            type_ <- typeAsInteger.intValue()
            ignore ((new GeographicMapCellType(type_, 0)))
            typeArray.[index] <- type_
            index <- index + 1
        this.types <- typeArray
        ()
    
    abstract isType : type_: GeographicMapCellType -> bool
    default this.isType(type_: GeographicMapCellType) : bool =
        this.hasType(type_.getType())
    
    abstract hasType : type_: int -> bool
    default this.hasType(type_: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable size : int = this.types.Length
        let mutable index : int = 0
        while jflow = 0 && (index < size) do
            if this.types.[index] = type_ then
                jret <- true
                jflow <- 1
            if jflow = 200002 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100002 then jflow <- 0
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret


