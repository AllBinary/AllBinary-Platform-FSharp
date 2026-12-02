namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2007 AllBinary 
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
type TouchButtonDowngradeResource =
    inherit TouchButtonResource
    [<DefaultValue(false)>] static val mutable private jcell_instance : TouchButtonResource
    static member instance with get() : TouchButtonResource = (TouchButtonDowngradeResource.jclinit(); TouchButtonDowngradeResource.jcell_instance) and set (jvalue: TouchButtonResource) = (TouchButtonDowngradeResource.jclinit(); TouchButtonDowngradeResource.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TouchButtonDowngradeResource.jclinitDone then
            TouchButtonDowngradeResource.jclinitDone <- true
            TouchButtonDowngradeResource.jclinitBody()
    static member private jclinitBody() : unit =
        TouchButtonDowngradeResource.jcell_instance <- (new TouchButtonDowngradeResource())
        ()
    
    static member getInstance() : TouchButtonResource =
        TouchButtonDowngradeResource.instance
    
    new () =
        { inherit TouchButtonResource("/touch_button_downgrade_64_by_64.png", "/touch_button_downgrade_hint_64_by_64.png") }


