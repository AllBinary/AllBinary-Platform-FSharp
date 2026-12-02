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
type GDLazyResources =
    [<DefaultValue(false)>] val mutable imageResourceWidthArray : int[]
    [<DefaultValue(false)>] val mutable imageResourceHeightArray : int[]
    [<DefaultValue(false)>] val mutable requiredResourcesBeforeLoadingArray : string[]
    [<DefaultValue(false)>] static val mutable private jcell_instance : GDLazyResources
    static member instance with get() : GDLazyResources = (GDLazyResources.jclinit(); GDLazyResources.jcell_instance) and set (jvalue: GDLazyResources) = (GDLazyResources.jclinit(); GDLazyResources.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GDLazyResources.jclinitDone then
            GDLazyResources.jclinitDone <- true
            GDLazyResources.jclinitBody()
    static member private jclinitBody() : unit =
        GDLazyResources.jcell_instance <- (new GDLazyResources())
        ()
    new () as this =
        {  }
        then
            this.jfields_GDLazyResources()
    member this.jfields_GDLazyResources() : unit =
        this.imageResourceWidthArray <- ([|  |] : int[])
        this.imageResourceHeightArray <- ([|  |] : int[])
        this.requiredResourcesBeforeLoadingArray <- ([|  |] : string[])
        ()
    
    static member getInstance() : GDLazyResources =
        GDLazyResources.instance


