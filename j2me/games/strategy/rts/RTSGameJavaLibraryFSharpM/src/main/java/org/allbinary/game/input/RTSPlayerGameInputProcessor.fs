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
type RTSPlayerGameInputProcessor =
    inherit GameInputProcessor
    [<DefaultValue(false)>] val mutable rtsPlayerGameInput : RTSPlayerGameInput
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSPlayerGameInputProcessor.jclinitDone then
            RTSPlayerGameInputProcessor.jclinitDone <- true
            RTSPlayerGameInputProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (rtsPlayerGameInput: RTSPlayerGameInput) as this =
        { inherit GameInputProcessor() }
        then
            this.jctor1(rtsPlayerGameInput)
    member this.jctor1(rtsPlayerGameInput: RTSPlayerGameInput) : unit =
        this.rtsPlayerGameInput <- rtsPlayerGameInput
        ()


