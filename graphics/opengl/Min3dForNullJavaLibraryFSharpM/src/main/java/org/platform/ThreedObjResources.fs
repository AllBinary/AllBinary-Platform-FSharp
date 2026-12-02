namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type ThreedObjResources =
    [<DefaultValue(false)>] val mutable hashtable : ABHashtable
    [<DefaultValue(false)>] static val mutable private jcell_instance : ThreedObjResources
    static member instance with get() : ThreedObjResources = (ThreedObjResources.jclinit(); ThreedObjResources.jcell_instance) and set (jvalue: ThreedObjResources) = (ThreedObjResources.jclinit(); ThreedObjResources.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ThreedObjResources.jclinitDone then
            ThreedObjResources.jclinitDone <- true
            ThreedObjResources.jclinitBody()
    static member private jclinitBody() : unit =
        ThreedObjResources.jcell_instance <- (new ThreedObjResources())
        ()
    new () as this =
        {  }
        then
            this.jfields_ThreedObjResources()
    member this.jfields_ThreedObjResources() : unit =
        this.hashtable <- StdUtil.getInstance().createHashtable()
        ()
    
    static member getInstance() : ThreedObjResources =
        ThreedObjResources.instance
    
    abstract get : resourceName: string -> string
    default this.get(resourceName: string) : string =
        let mutable jflow = 0
        let mutable jret : string = Unchecked.defaultof<string>
        let mutable resourceName2 : string = (box (this.hashtable.get(resourceName)) :?> string)
        if not (JR.same(resourceName2, null)) then
            jret <- resourceName2
            jflow <- 1
        if jflow = 0 then
            jret <- resourceName
            jflow <- 1
        jret


