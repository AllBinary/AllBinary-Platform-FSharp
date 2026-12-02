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
type RaceTrackGeographicMapInterface =
    inherit GeographicMapInterface
    abstract getRaceTrackInfo : unit -> RaceTrackInfo
    abstract setRaceTrackInfo : aRaceTrackInfo: RaceTrackInfo -> unit
    abstract getRaceTrackData : unit -> RaceTrackData
    abstract setRaceTrackData : raceTrackData: RaceTrackData -> unit


