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
type SelectedRTSLayersPlayerDowngradeGameInputProcessor =
    inherit SelectedRTSLayersPlayerGameInputProcessor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectedRTSLayersPlayerDowngradeGameInputProcessor.jclinitDone then
            SelectedRTSLayersPlayerDowngradeGameInputProcessor.jclinitDone <- true
            SelectedRTSLayersPlayerDowngradeGameInputProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput) =
        { inherit SelectedRTSLayersPlayerGameInputProcessor(selectedRTSLayersPlayerGameInput) }
    
    override this.processEvent(allbinaryLayerManager: AllBinaryLayerManager, gameKeyEvent: GameKeyEvent) : unit =
        this.selectedRTSLayersPlayerGameInput.downgrade()
        ()


