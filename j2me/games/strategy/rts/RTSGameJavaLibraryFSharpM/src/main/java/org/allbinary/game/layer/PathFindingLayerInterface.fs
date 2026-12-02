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
type PathFindingLayerInterface =
    inherit WaypointLayerInterface
    inherit GameKeyEventSourceInterface
    inherit GroupInterfaceCompositeInterface
    inherit DestroyableInterface
    abstract getEndGeographicMapCellPositionList : unit -> BasicArrayList
    abstract shouldHandleStartSameAsEnd : unit -> bool
    abstract getGeographicMapCellPositionArea : unit -> GeographicMapCellPositionAreaBase
    abstract getHudPaintable : unit -> SelectionHudPaintable
    abstract handleCost : ownerLayer: PathFindingLayerInterface -> unit
    abstract getParentLayer : unit -> PathFindingLayerInterface
    abstract getRTSLayer2LogHelper : unit -> RTSLayer2LogHelper
    abstract setTarget : targetGameLayer: PathFindingLayerInterface -> unit


