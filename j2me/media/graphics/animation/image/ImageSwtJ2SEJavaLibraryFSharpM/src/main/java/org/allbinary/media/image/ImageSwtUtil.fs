namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type ImageSwtUtil =
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageSwtUtil
    static member instance with get() : ImageSwtUtil = (ImageSwtUtil.jclinit(); ImageSwtUtil.jcell_instance) and set (jvalue: ImageSwtUtil) = (ImageSwtUtil.jclinit(); ImageSwtUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageSwtUtil.jclinitDone then
            ImageSwtUtil.jclinitDone <- true
            ImageSwtUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageSwtUtil.jcell_instance <- (new ImageSwtUtil())
        ()
    new () =
        {  }
    
    static member getInstance() : ImageSwtUtil =
        ImageSwtUtil.instance


