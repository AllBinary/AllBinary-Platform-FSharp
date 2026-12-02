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
type RTSGameLayerPositionFinder =
    [<DefaultValue(false)>] static val mutable private jcell_instance : RTSGameLayerPositionFinder
    static member instance with get() : RTSGameLayerPositionFinder = (RTSGameLayerPositionFinder.jclinit(); RTSGameLayerPositionFinder.jcell_instance) and set (jvalue: RTSGameLayerPositionFinder) = (RTSGameLayerPositionFinder.jclinit(); RTSGameLayerPositionFinder.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSGameLayerPositionFinder.jclinitDone then
            RTSGameLayerPositionFinder.jclinitDone <- true
            RTSGameLayerPositionFinder.jclinitBody()
    static member private jclinitBody() : unit =
        RTSGameLayerPositionFinder.jcell_instance <- (new RTSGameLayerPositionFinder())
        ()
    
    static member getInstance() : RTSGameLayerPositionFinder =
        RTSGameLayerPositionFinder.instance
    
    new () =
        {  }
    
    abstract getLayerInterface : geographicMapCellPosition: GeographicMapCellPosition -> AllBinaryLayer
    default this.getLayerInterface(geographicMapCellPosition: GeographicMapCellPosition) : AllBinaryLayer =
        DropCellPositionHistory.getInstance().getLayerInterface(geographicMapCellPosition)
    interface LayerPositionFinderInterface with
        member this.getLayerInterface(jp0: GeographicMapCellPosition) : AllBinaryLayer = this.getLayerInterface(jp0)


