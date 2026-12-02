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
type BasicTopViewGeographicMapCellType =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable name : string
    [<DefaultValue(false)>] val mutable cost : int
    [<DefaultValue(false)>] val mutable types : int[]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicTopViewGeographicMapCellType.jclinitDone then
            BasicTopViewGeographicMapCellType.jclinitDone <- true
            BasicTopViewGeographicMapCellType.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BasicTopViewGeographicMapCellType() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    static member createType(name: string, type_: int, cost: int) : BasicTopViewGeographicMapCellType =
        let mutable types : BasicArrayList = (new BasicArrayListS(1))
        ignore (types.add(type_))
        (new BasicTopViewGeographicMapCellType(name, types, cost))
    
    new (name: string, types: BasicArrayList, cost: int) as this =
        {  }
        then
            this.jfields_BasicTopViewGeographicMapCellType()
            this.jctor1(name, types, cost)
    member this.jctor1(name: string, types: BasicArrayList, cost: int) : unit =
        let mutable size : int = types.size()
        let mutable typeArray : int[] = (Array.zeroCreate<int> (size))
        let mutable typeAsInteger : Integer = null
        let mutable type_ : int = 0
        let mutable index : int = 0
        while index < size do
            typeAsInteger <- ((box (types.get(index)) :?> Integer))
            type_ <- typeAsInteger.intValue()
            if (JR.same(GeographicMapCellTypeFactory.getInstance().getGeographicMapCellTypeArray().[type_], null)) then
                ignore ((new RaceTrackGeographicMapCellType(name, type_, cost, 0)))
            else
                ()
            typeArray.[index] <- type_
            index <- index + 1
        this.name <- name
        this.cost <- cost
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
    
    abstract getTypes : unit -> int[]
    default this.getTypes() : int[] =
        this.types
    
    override this.ToString() : string =
        let mutable stringMaker : StringMaker = (new StringMaker())
        let mutable size : int = this.types.Length
        let mutable index : int = 0
        while index < size do
            ignore (stringMaker.appendint(this.types.[index]).append(CommonSeps.getInstance().COMMA))
            index <- index + 1
        stringMaker.ToString()


