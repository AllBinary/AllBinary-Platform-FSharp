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
type RTSInterface =
    abstract isSelfUpgradeable : unit -> bool
    abstract isCompleted : unit -> bool
    abstract getPercentComplete : unit -> int
    abstract getLevel : unit -> int
    abstract getMaxLevel : unit -> int
    abstract getCost : unit -> int
    abstract downgrade : unit -> unit
    abstract getDowngradeCost : unit -> int
    abstract isDowngradeable : unit -> bool
    abstract getUpgradeCost : unit -> int
    abstract isUpgradeable : unit -> bool
    abstract upgrade : unit -> unit


