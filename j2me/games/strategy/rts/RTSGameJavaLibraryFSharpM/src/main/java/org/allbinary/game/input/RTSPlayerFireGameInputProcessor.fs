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
type RTSPlayerFireGameInputProcessor =
    inherit RTSPlayerGameInputProcessor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSPlayerFireGameInputProcessor.jclinitDone then
            RTSPlayerFireGameInputProcessor.jclinitDone <- true
            RTSPlayerFireGameInputProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (rtsPlayerGameInput: RTSPlayerGameInput) =
        { inherit RTSPlayerGameInputProcessor(rtsPlayerGameInput) }
    
    override this.processEvent(allbinaryLayerManager: AllBinaryLayerManager, gameKeyEvent: GameKeyEvent) : unit =
        this.rtsPlayerGameInput.addForRemoval(gameKeyEvent)
        ()


