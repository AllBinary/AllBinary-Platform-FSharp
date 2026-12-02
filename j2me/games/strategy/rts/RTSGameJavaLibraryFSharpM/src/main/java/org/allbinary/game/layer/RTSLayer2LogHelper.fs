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
type RTSLayer2LogHelper =
    [<DefaultValue(false)>] static val mutable private jcell_instance : RTSLayer2LogHelper
    static member instance with get() : RTSLayer2LogHelper = (RTSLayer2LogHelper.jclinit(); RTSLayer2LogHelper.jcell_instance) and set (jvalue: RTSLayer2LogHelper) = (RTSLayer2LogHelper.jclinit(); RTSLayer2LogHelper.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayer2LogHelper.jclinitDone then
            RTSLayer2LogHelper.jclinitDone <- true
            RTSLayer2LogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        RTSLayer2LogHelper.jcell_instance <- (new RTSLayer2LogHelper())
        ()
    new () =
        {  }
    
    static member getInstance() : RTSLayer2LogHelper =
        RTSLayer2LogHelper.instance
    
    abstract steeringUp : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.steeringUp(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        ()
    
    abstract steeringFireOrStop : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.steeringFireOrStop(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        ()
    
    abstract buildingAbove : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.buildingAbove(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        ()
    
    abstract buildingChaseLeft : pathFindingLayerInterface: PathFindingLayerInterface * angle: int -> unit
    default this.buildingChaseLeft(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        ()
    
    abstract buildingChaseRight : pathFindingLayerInterface: PathFindingLayerInterface * angle: int -> unit
    default this.buildingChaseRight(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        ()
    
    abstract buildingDown : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.buildingDown(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        ()
    
    abstract buildingChaseDown : pathFindingLayerInterface: PathFindingLayerInterface * angle: int -> unit
    default this.buildingChaseDown(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        ()
    
    abstract buildingChaseUp : pathFindingLayerInterface: PathFindingLayerInterface * angle: int -> unit
    default this.buildingChaseUp(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        ()
    
    abstract buildingLeft : unit -> unit
    default this.buildingLeft() : unit =
        ()
    
    abstract buildingRight : unit -> unit
    default this.buildingRight() : unit =
        ()


