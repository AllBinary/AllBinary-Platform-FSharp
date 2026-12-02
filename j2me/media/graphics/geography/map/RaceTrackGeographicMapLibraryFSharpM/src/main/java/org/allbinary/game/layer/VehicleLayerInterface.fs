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
type VehicleLayerInterface =
    inherit LayerInterface
    inherit VehiclePropertiesCompositeInterface
    abstract getGameKeyEventList : unit -> BasicArrayList
    abstract getSpeedBasicDecimal : unit -> BasicDecimal
    abstract isReadyForExplosion : unit -> bool
    abstract getRotationAnimationInterface : unit -> RotationAnimation
    abstract setRotationAnimationInterface : animationInterface: RotationAnimation -> unit
    abstract isDestroyed : unit -> bool
    abstract isFinish : unit -> bool
    abstract getFinalPosition : unit -> int
    abstract handleFinish : unit -> unit
    abstract getGeographicMapCellPositionTracking : unit -> GeographicMapCellPositionTracking
    abstract getGeographicMapCellHistoryArray : unit -> GeographicMapCellHistory[]
    abstract setGeographicMapCellHistoryArray : geographicMapCellHistory: GeographicMapCellHistory[] -> unit


