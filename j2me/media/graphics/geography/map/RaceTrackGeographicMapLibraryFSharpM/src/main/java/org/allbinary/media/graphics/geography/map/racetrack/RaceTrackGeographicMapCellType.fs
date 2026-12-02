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
type RaceTrackGeographicMapCellType =
    inherit GeographicMapCellType
    [<DefaultValue(false)>] val mutable name : string
    [<DefaultValue(false)>] val mutable travelCost : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackGeographicMapCellType.jclinitDone then
            RaceTrackGeographicMapCellType.jclinitDone <- true
            RaceTrackGeographicMapCellType.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (name: string, type_: int, travelCost: int, reset: int) as this =
        { inherit GeographicMapCellType(type_, reset) }
        then
            this.jctor1(name, type_, travelCost, reset)
    member this.jctor1(name: string, type_: int, travelCost: int, reset: int) : unit =
        ()
        this.name <- name
        this.travelCost <- travelCost
        ()
    
    abstract getTravelCost : unit -> int
    default this.getTravelCost() : int =
        this.travelCost


