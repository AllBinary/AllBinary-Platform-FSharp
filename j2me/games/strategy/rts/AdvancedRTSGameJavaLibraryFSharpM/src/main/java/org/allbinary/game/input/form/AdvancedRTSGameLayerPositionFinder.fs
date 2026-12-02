namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2006 AllBinary 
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
type AdvancedRTSGameLayerPositionFinder =
    [<DefaultValue(false)>] static val mutable private jcell_instance : AdvancedRTSGameLayerPositionFinder
    static member instance with get() : AdvancedRTSGameLayerPositionFinder = (AdvancedRTSGameLayerPositionFinder.jclinit(); AdvancedRTSGameLayerPositionFinder.jcell_instance) and set (jvalue: AdvancedRTSGameLayerPositionFinder) = (AdvancedRTSGameLayerPositionFinder.jclinit(); AdvancedRTSGameLayerPositionFinder.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AdvancedRTSGameLayerPositionFinder.jclinitDone then
            AdvancedRTSGameLayerPositionFinder.jclinitDone <- true
            AdvancedRTSGameLayerPositionFinder.jclinitBody()
    static member private jclinitBody() : unit =
        AdvancedRTSGameLayerPositionFinder.jcell_instance <- (new AdvancedRTSGameLayerPositionFinder())
        ()
    
    static member getInstance() : AdvancedRTSGameLayerPositionFinder =
        AdvancedRTSGameLayerPositionFinder.instance
    
    new () =
        {  }
    
    abstract getLayerInterface : geographicMapCellPosition: GeographicMapCellPosition -> AllBinaryLayer
    default this.getLayerInterface(geographicMapCellPosition: GeographicMapCellPosition) : AllBinaryLayer =
        let mutable layerInterface : AllBinaryLayer = DropCellPositionHistory.getInstance().getLayerInterface(geographicMapCellPosition)
        if (JR.same(layerInterface, AllBinaryLayer.NULL_ALLBINARY_LAYER)) then
            layerInterface <- WaypointCellPositionHistory.getInstance().getLayerInterface(geographicMapCellPosition)
        layerInterface
    interface LayerPositionFinderInterface with
        member this.getLayerInterface(jp0: GeographicMapCellPosition) : AllBinaryLayer = this.getLayerInterface(jp0)


