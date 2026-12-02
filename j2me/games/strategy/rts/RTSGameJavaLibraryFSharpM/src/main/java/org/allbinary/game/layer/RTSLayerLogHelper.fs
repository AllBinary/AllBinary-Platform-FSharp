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
type RTSLayerLogHelper =
    [<DefaultValue(false)>] static val mutable private jcell_instance : RTSLayerLogHelper
    static member instance with get() : RTSLayerLogHelper = (RTSLayerLogHelper.jclinit(); RTSLayerLogHelper.jcell_instance) and set (jvalue: RTSLayerLogHelper) = (RTSLayerLogHelper.jclinit(); RTSLayerLogHelper.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerLogHelper.jclinitDone then
            RTSLayerLogHelper.jclinitDone <- true
            RTSLayerLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        RTSLayerLogHelper.jcell_instance <- (new RTSLayerLogHelper())
        ()
    new () =
        {  }
    
    static member getInstance() : RTSLayerLogHelper =
        RTSLayerLogHelper.instance
    
    abstract setClosestGeographicMapCellHistory : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * pathsList: BasicArrayList -> unit
    default this.setClosestGeographicMapCellHistory(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, pathsList: BasicArrayList) : unit =
        ()
    
    abstract trackTo : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * nextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition * dx: int * dy: int * reason: string -> unit
    default this.trackTo(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, nextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition, dx: int, dy: int, reason: string) : unit =
        ()
    
    abstract turnTo : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * dx: int * dy: int * angleInfo: AngleInfo * angle: int * movementAngle: NamedAngle * evading: bool * targetAngle: int -> unit
    default this.turnTo(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, dx: int, dy: int, angleInfo: AngleInfo, angle: int, movementAngle: NamedAngle, evading: bool, targetAngle: int) : unit =
        ()
    
    abstract doneMoving : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.doneMoving(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract closeEnough : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.closeEnough(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract movingLeft : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.movingLeft(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract movingRight : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.movingRight(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract movingUp : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.movingUp(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract movingDown : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.movingDown(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract currentMoveEnded : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.currentMoveEnded(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract evade : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.evade(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract rotateLeft : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.rotateLeft(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract rotateRight : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.rotateRight(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract handle : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * movementAngle: NamedAngle -> unit
    default this.handle(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, movementAngle: NamedAngle) : unit =
        ()
    
    abstract noRotation : associatedAdvancedRTSGameLayer: PathFindingLayerInterface -> unit
    default this.noRotation(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        ()
    
    abstract notOnPath : associatedAdvancedRTSGameLayer: PathFindingLayerInterface * geographicMapCellHistory: GeographicMapCellHistory * currentGeographicMapCellPosition: GeographicMapCellPosition * pathList: BasicArrayList -> unit
    default this.notOnPath(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, geographicMapCellHistory: GeographicMapCellHistory, currentGeographicMapCellPosition: GeographicMapCellPosition, pathList: BasicArrayList) : unit =
        ()


