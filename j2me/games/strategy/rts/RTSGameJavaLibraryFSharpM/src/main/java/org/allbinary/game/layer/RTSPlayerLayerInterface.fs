namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type RTSPlayerLayerInterface =
    inherit GameNotificationHudCompositeInterface
    inherit BuildMenuCompositeInterface
    inherit PlayerGameInputCompositeInterface
    inherit DestroyedEventListenerInterface
    inherit TickableInterface
    inherit PathFindingLayerInterface
    abstract getCapital : unit -> Capital
    abstract getRTSFormInput : unit -> RTSFormInput
    abstract add : sound: Sound -> unit
    abstract getPlayerOwnedRTSLayers : unit -> PlayerOwnedRTSLayers
    abstract implmentsArtificialIntelligenceCompositeInterface : unit -> bool


