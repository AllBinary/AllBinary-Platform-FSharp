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
type ShaderStrings =
    [<DefaultValue(false)>] val mutable NO_PROGRAM_HANDLE : string
    [<DefaultValue(false)>] val mutable UNIFORM_BLOCK_HANDLE : string
    [<DefaultValue(false)>] val mutable UNIFORM_HANDLE : string
    [<DefaultValue(false)>] val mutable UNIFORM_ATTRIBUTE_HANDLE : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : ShaderStrings
    static member instance with get() : ShaderStrings = (ShaderStrings.jclinit(); ShaderStrings.jcell_instance) and set (jvalue: ShaderStrings) = (ShaderStrings.jclinit(); ShaderStrings.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ShaderStrings.jclinitDone then
            ShaderStrings.jclinitDone <- true
            ShaderStrings.jclinitBody()
    static member private jclinitBody() : unit =
        ShaderStrings.jcell_instance <- (new ShaderStrings())
        ()
    new () as this =
        {  }
        then
            this.jfields_ShaderStrings()
    member this.jfields_ShaderStrings() : unit =
        this.NO_PROGRAM_HANDLE <- "No program handle"
        this.UNIFORM_BLOCK_HANDLE <- "Uniform Block Handle: "
        this.UNIFORM_HANDLE <- "Uniform Handle: "
        this.UNIFORM_ATTRIBUTE_HANDLE <- "Uniform Attribute Handle: "
        ()
    
    static member getInstance() : ShaderStrings =
        ShaderStrings.instance


