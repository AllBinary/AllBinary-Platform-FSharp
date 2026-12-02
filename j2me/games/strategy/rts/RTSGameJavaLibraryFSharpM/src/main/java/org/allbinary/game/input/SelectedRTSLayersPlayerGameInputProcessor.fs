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
type SelectedRTSLayersPlayerGameInputProcessor =
    inherit GameInputProcessor
    [<DefaultValue(false)>] val mutable selectedRTSLayersPlayerGameInput : SelectedRTSLayersPlayerGameInput
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectedRTSLayersPlayerGameInputProcessor.jclinitDone then
            SelectedRTSLayersPlayerGameInputProcessor.jclinitDone <- true
            SelectedRTSLayersPlayerGameInputProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput) as this =
        { inherit GameInputProcessor() }
        then
            this.jctor1(selectedRTSLayersPlayerGameInput)
    member this.jctor1(selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput) : unit =
        this.selectedRTSLayersPlayerGameInput <- selectedRTSLayersPlayerGameInput
        ()


