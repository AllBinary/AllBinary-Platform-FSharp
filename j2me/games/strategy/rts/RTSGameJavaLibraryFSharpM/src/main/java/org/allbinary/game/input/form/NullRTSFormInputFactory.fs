namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type NullRTSFormInputFactory =
    [<DefaultValue(false)>] static val mutable private jcell_SINGLETON : RTSFormInput
    static member SINGLETON with get() : RTSFormInput = (NullRTSFormInputFactory.jclinit(); NullRTSFormInputFactory.jcell_SINGLETON) and set (jvalue: RTSFormInput) = (NullRTSFormInputFactory.jclinit(); NullRTSFormInputFactory.jcell_SINGLETON <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullRTSFormInputFactory.jclinitDone then
            NullRTSFormInputFactory.jclinitDone <- true
            NullRTSFormInputFactory.jclinitBody()
    static member private jclinitBody() : unit =
        NullRTSFormInputFactory.jcell_SINGLETON <- (new RTSFormInput(BasicGroupFactory.getInstance().NONE_ARRAY))
        ()
    new () =
        {  }
    
    static member getInstance() : RTSFormInput =
        NullRTSFormInputFactory.SINGLETON


