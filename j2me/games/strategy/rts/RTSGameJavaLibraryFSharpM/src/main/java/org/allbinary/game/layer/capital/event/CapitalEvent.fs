namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
 *  
 * By agreeing to this license you and any business entity you represent are 
 * legally bound to the AllBinary Open License Version 1 legal agreement. 
 *  
 * You may obtain the AllBinary Open License Version 1 legal agreement from 
 * AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
 *  
 * Created By: Travis Berthelot  
 *)

[<AllowNullLiteral>]
type CapitalEvent =
    inherit AllBinaryEventObject
    [<DefaultValue(false)>] val mutable value : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CapitalEvent.jclinitDone then
            CapitalEvent.jclinitDone <- true
            CapitalEvent.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (anyType: obj) =
        { inherit AllBinaryEventObject(anyType) }
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("CapitalEvent: Value: \n"))
        ignore (stringBuffer.appendint(this.getValue()))
        stringBuffer.ToString()
    
    abstract getValue : unit -> int
    default this.getValue() : int =
        this.value
    
    abstract setValue : value: int -> unit
    default this.setValue(value: int) : unit =
        this.value <- value


