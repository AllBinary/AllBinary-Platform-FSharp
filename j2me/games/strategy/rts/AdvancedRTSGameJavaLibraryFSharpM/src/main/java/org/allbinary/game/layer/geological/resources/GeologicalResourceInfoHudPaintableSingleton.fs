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
type GeologicalResourceInfoHudPaintableSingleton =
    [<DefaultValue(false)>] static val mutable private jcell_instance : GeologicalResourceInfoHudPaintable
    static member instance with get() : GeologicalResourceInfoHudPaintable = (GeologicalResourceInfoHudPaintableSingleton.jclinit(); GeologicalResourceInfoHudPaintableSingleton.jcell_instance) and set (jvalue: GeologicalResourceInfoHudPaintable) = (GeologicalResourceInfoHudPaintableSingleton.jclinit(); GeologicalResourceInfoHudPaintableSingleton.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeologicalResourceInfoHudPaintableSingleton.jclinitDone then
            GeologicalResourceInfoHudPaintableSingleton.jclinitDone <- true
            GeologicalResourceInfoHudPaintableSingleton.jclinitBody()
    static member private jclinitBody() : unit =
        GeologicalResourceInfoHudPaintableSingleton.jcell_instance <- (new GeologicalResourceInfoHudPaintable())
        ()
    new () =
        {  }
    
    static member getInstance() : GeologicalResourceInfoHudPaintable =
        GeologicalResourceInfoHudPaintableSingleton.instance


