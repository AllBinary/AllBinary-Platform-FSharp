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
 *   
 *)

[<AllowNullLiteral>]
type Capital =
    [<DefaultValue(false)>] val mutable value : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not Capital.jclinitDone then
            Capital.jclinitDone <- true
            Capital.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new () =
        {  }
    
    abstract getTotalMoney : unit -> int
    default this.getTotalMoney() : int =
        this.value
    
    abstract removeMoney : points: int -> unit
    default this.removeMoney(points: int) : unit =
        this.value <- this.value - points
    
    abstract addMoney : points: int -> unit
    default this.addMoney(points: int) : unit =
        this.value <- this.value + points


