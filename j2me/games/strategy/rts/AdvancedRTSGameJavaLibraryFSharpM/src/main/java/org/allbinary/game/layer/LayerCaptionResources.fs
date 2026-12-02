namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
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
type LayerCaptionResources =
    [<DefaultValue(false)>] val mutable RESOURCE : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : LayerCaptionResources
    static member instance with get() : LayerCaptionResources = (LayerCaptionResources.jclinit(); LayerCaptionResources.jcell_instance) and set (jvalue: LayerCaptionResources) = (LayerCaptionResources.jclinit(); LayerCaptionResources.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LayerCaptionResources.jclinitDone then
            LayerCaptionResources.jclinitDone <- true
            LayerCaptionResources.jclinitBody()
    static member private jclinitBody() : unit =
        LayerCaptionResources.jcell_instance <- (new LayerCaptionResources())
        ()
    member this.jfields_LayerCaptionResources() : unit =
        this.RESOURCE <- "/unit_message_bubbled_box.png"
        ()
    
    static member getInstance() : LayerCaptionResources =
        LayerCaptionResources.instance
    
    new () as this =
        {  }
        then
            this.jfields_LayerCaptionResources()


