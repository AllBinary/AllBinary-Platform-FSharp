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
type LoadedShaderManager =
    [<DefaultValue(false)>] static val mutable private jcell_instance : ShaderManager
    static member instance with get() : ShaderManager = (LoadedShaderManager.jclinit(); LoadedShaderManager.jcell_instance) and set (jvalue: ShaderManager) = (LoadedShaderManager.jclinit(); LoadedShaderManager.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LoadedShaderManager.jclinitDone then
            LoadedShaderManager.jclinitDone <- true
            LoadedShaderManager.jclinitBody()
    static member private jclinitBody() : unit =
        LoadedShaderManager.jcell_instance <- (new ShaderManager(-1, -1))
        ()
    new () =
        {  }
    
    static member getInstance() : ShaderManager =
        LoadedShaderManager.instance


