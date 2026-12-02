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
type SingleLayerLayerProcessor =
    inherit LayerProcessor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SingleLayerLayerProcessor.jclinitDone then
            SingleLayerLayerProcessor.jclinitDone <- true
            SingleLayerLayerProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new () =
        { inherit LayerProcessor((new SingleLayerLayerManager())) }
    
    override this.process_(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        let mutable layerManager : LayerManager = this.getLayerManager()
        this.processAt(allBinaryLayerManager, (box (layerManager.getLayerAt(0)) :?> AllBinaryLayer), 0)
        ()


