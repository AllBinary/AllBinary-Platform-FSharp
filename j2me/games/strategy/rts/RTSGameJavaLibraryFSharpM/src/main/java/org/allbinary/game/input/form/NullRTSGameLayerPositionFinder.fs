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
type NullRTSGameLayerPositionFinder =
    [<DefaultValue(false)>] static val mutable private jcell_instance : NullRTSGameLayerPositionFinder
    static member instance with get() : NullRTSGameLayerPositionFinder = (NullRTSGameLayerPositionFinder.jclinit(); NullRTSGameLayerPositionFinder.jcell_instance) and set (jvalue: NullRTSGameLayerPositionFinder) = (NullRTSGameLayerPositionFinder.jclinit(); NullRTSGameLayerPositionFinder.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullRTSGameLayerPositionFinder.jclinitDone then
            NullRTSGameLayerPositionFinder.jclinitDone <- true
            NullRTSGameLayerPositionFinder.jclinitBody()
    static member private jclinitBody() : unit =
        NullRTSGameLayerPositionFinder.jcell_instance <- (new NullRTSGameLayerPositionFinder())
        ()
    
    static member getInstance() : NullRTSGameLayerPositionFinder =
        NullRTSGameLayerPositionFinder.instance
    
    new () =
        {  }
    
    abstract getLayerInterface : geographicMapCellPosition: GeographicMapCellPosition -> AllBinaryLayer
    default this.getLayerInterface(geographicMapCellPosition: GeographicMapCellPosition) : AllBinaryLayer =
        let mutable layerInterface : AllBinaryLayer = DropCellPositionHistory.getInstance().getLayerInterface(geographicMapCellPosition)
        layerInterface
    interface LayerPositionFinderInterface with
        member this.getLayerInterface(jp0: GeographicMapCellPosition) : AllBinaryLayer = this.getLayerInterface(jp0)


