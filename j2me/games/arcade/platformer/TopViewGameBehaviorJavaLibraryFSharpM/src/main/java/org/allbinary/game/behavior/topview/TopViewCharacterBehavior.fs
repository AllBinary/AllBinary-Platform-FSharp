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
type TopViewCharacterBehavior =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TopViewCharacterBehavior.jclinitDone then
            TopViewCharacterBehavior.jclinitDone <- true
            TopViewCharacterBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract terrainEvent : layer: AllBinaryLayer * direction: Direction * x: int * y: int * geographicMapInterfaceArray: BasicGeographicMap[] * geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.terrainEvent(layer: AllBinaryLayer, direction: Direction, x: int, y: int, geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellPosition: GeographicMapCellPosition) : unit =
        ()
    
    abstract terrainMove : layer: AllBinaryLayer * geographicMapInterfaceArray: BasicGeographicMap[] * x: int * y: int -> unit
    default this.terrainMove(layer: AllBinaryLayer, geographicMapInterfaceArray: BasicGeographicMap[], x: int, y: int) : unit =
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


