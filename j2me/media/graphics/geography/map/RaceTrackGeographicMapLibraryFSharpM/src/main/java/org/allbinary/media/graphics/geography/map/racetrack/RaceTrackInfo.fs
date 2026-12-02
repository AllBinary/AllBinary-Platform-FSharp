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
type RaceTrackInfo =
    [<DefaultValue(false)>] val mutable id : Integer
    [<DefaultValue(false)>] val mutable name : string
    [<DefaultValue(false)>] val mutable raceTrackFrictionProperties : RaceTrackFrictionProperties
    [<DefaultValue(false)>] val mutable foregroundBasicColor : BasicColor
    [<DefaultValue(false)>] val mutable backgroundBasicColor : BasicColor
    [<DefaultValue(false)>] val mutable qualifyTime : int
    [<DefaultValue(false)>] val mutable worstContinuePosition : int
    [<DefaultValue(false)>] val mutable totalLaps : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackInfo.jclinitDone then
            RaceTrackInfo.jclinitDone <- true
            RaceTrackInfo.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (id_: Integer, name: string, raceTrackFrictionProperties: RaceTrackFrictionProperties, foregroundBasicColor: BasicColor, backgroundBasicColor: BasicColor, qualifyTime: int, worstContinuePosition: int, totalLaps: int) as this =
        {  }
        then
            this.jctor1(id_, name, raceTrackFrictionProperties, foregroundBasicColor, backgroundBasicColor, qualifyTime, worstContinuePosition, totalLaps)
    member this.jctor1(id_: Integer, name: string, raceTrackFrictionProperties: RaceTrackFrictionProperties, foregroundBasicColor: BasicColor, backgroundBasicColor: BasicColor, qualifyTime: int, worstContinuePosition: int, totalLaps: int) : unit =
        this.id <- id_
        this.name <- name
        this.raceTrackFrictionProperties <- raceTrackFrictionProperties
        this.backgroundBasicColor <- backgroundBasicColor
        this.foregroundBasicColor <- foregroundBasicColor
        this.qualifyTime <- qualifyTime
        this.worstContinuePosition <- worstContinuePosition
        this.totalLaps <- totalLaps
        ()
    
    abstract getId : unit -> Integer
    default this.getId() : Integer =
        this.id
    
    member this.setId(id_: Integer) : unit =
        this.id <- id_
    
    abstract getName : unit -> string
    default this.getName() : string =
        this.name
    
    abstract setName : name: string -> unit
    default this.setName(name: string) : unit =
        this.name <- name
    
    abstract getQualifyTime : unit -> int
    default this.getQualifyTime() : int =
        this.qualifyTime
    
    abstract setQualifyTime : qualifyTime: int -> unit
    default this.setQualifyTime(qualifyTime: int) : unit =
        this.qualifyTime <- qualifyTime
    
    abstract getWorstContinuePosition : unit -> int
    default this.getWorstContinuePosition() : int =
        this.worstContinuePosition
    
    abstract setWorstContinuePosition : worstContinuePosition: int -> unit
    default this.setWorstContinuePosition(worstContinuePosition: int) : unit =
        this.worstContinuePosition <- worstContinuePosition
    
    abstract getTotalLaps : unit -> int
    default this.getTotalLaps() : int =
        this.totalLaps
    
    abstract setTotalLaps : totalLaps: int -> unit
    default this.setTotalLaps(totalLaps: int) : unit =
        this.totalLaps <- totalLaps
    
    abstract getForegroundBasicColor : unit -> BasicColor
    default this.getForegroundBasicColor() : BasicColor =
        this.foregroundBasicColor
    
    abstract setForegroundBasicColor : foregroundBasicColor: BasicColor -> unit
    default this.setForegroundBasicColor(foregroundBasicColor: BasicColor) : unit =
        this.foregroundBasicColor <- foregroundBasicColor
    
    abstract getBackgroundBasicColor : unit -> BasicColor
    default this.getBackgroundBasicColor() : BasicColor =
        this.backgroundBasicColor
    
    abstract setBackgroundBasicColor : backgroundBasicColor: BasicColor -> unit
    default this.setBackgroundBasicColor(backgroundBasicColor: BasicColor) : unit =
        this.backgroundBasicColor <- backgroundBasicColor
    
    abstract getRaceTrackFrictionProperties : unit -> RaceTrackFrictionProperties
    default this.getRaceTrackFrictionProperties() : RaceTrackFrictionProperties =
        this.raceTrackFrictionProperties
    
    abstract setRaceTrackFrictionProperties : raceTrackFrictionProperties: RaceTrackFrictionProperties -> unit
    default this.setRaceTrackFrictionProperties(raceTrackFrictionProperties: RaceTrackFrictionProperties) : unit =
        this.raceTrackFrictionProperties <- raceTrackFrictionProperties


