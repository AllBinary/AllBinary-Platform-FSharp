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
type RTSLayerFormFactory =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerFormFactory.jclinitDone then
            RTSLayerFormFactory.jclinitDone <- true
            RTSLayerFormFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getInstance : rtsLayer: RTSLayer -> ScrollSelectionForm
    default this.getInstance(rtsLayer: RTSLayer) : ScrollSelectionForm =
        raise ((new JRuntimeException()))
    interface RTSLayerFormFactoryInterface with
        member this.getInstance(jp0: RTSLayer) : ScrollSelectionForm = this.getInstance(jp0)


