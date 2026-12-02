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
type OpenGLVUtil =
    inherit OpenGLVUtilBase
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLVUtil
    static member instance with get() : OpenGLVUtil = (OpenGLVUtil.jclinit(); OpenGLVUtil.jcell_instance) and set (jvalue: OpenGLVUtil) = (OpenGLVUtil.jclinit(); OpenGLVUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLVUtil.jclinitDone then
            OpenGLVUtil.jclinitDone <- true
            OpenGLVUtil.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLVUtil.jcell_instance <- (new OpenGLVUtil())
        ()
    new () =
        { inherit OpenGLVUtilBase() }
    
    static member getInstance() : OpenGLVUtil =
        OpenGLVUtil.instance


