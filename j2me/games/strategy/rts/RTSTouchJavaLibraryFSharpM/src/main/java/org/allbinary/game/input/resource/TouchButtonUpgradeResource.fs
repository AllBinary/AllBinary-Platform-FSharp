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
type TouchButtonUpgradeResource =
    inherit TouchButtonResource
    [<DefaultValue(false)>] static val mutable private jcell_instance : TouchButtonResource
    static member instance with get() : TouchButtonResource = (TouchButtonUpgradeResource.jclinit(); TouchButtonUpgradeResource.jcell_instance) and set (jvalue: TouchButtonResource) = (TouchButtonUpgradeResource.jclinit(); TouchButtonUpgradeResource.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TouchButtonUpgradeResource.jclinitDone then
            TouchButtonUpgradeResource.jclinitDone <- true
            TouchButtonUpgradeResource.jclinitBody()
    static member private jclinitBody() : unit =
        TouchButtonUpgradeResource.jcell_instance <- (new TouchButtonUpgradeResource())
        ()
    
    static member getInstance() : TouchButtonResource =
        TouchButtonUpgradeResource.instance
    
    new () =
        { inherit TouchButtonResource("/touch_button_upgrade_64_by_64.png", "/touch_button_upgrade_hint_64_by_64.png") }


