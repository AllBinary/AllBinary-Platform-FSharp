namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2006 AllBinary 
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
type GeologicalResource =
    [<DefaultValue(false)>] val mutable total : int
    [<DefaultValue(false)>] val mutable initTotal : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeologicalResource.jclinitDone then
            GeologicalResource.jclinitDone <- true
            GeologicalResource.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (initTotal: int) as this =
        {  }
        then
            this.jctor1(initTotal)
    member this.jctor1(initTotal: int) : unit =
        this.initTotal <- initTotal
        this.init()
        ()
    
    abstract init : unit -> unit
    default this.init() : unit =
        this.setTotal(this.initTotal)
        ()
    
    abstract add : value: int -> unit
    default this.add(value: int) : unit =
        let mutable max_ : int = Integer.MAX_VALUE
        if (this.getTotal() + value) > max_ then
            this.setTotal(max_)
        else
            this.setTotal((this.getTotal() + value))
    
    abstract remove : value: int -> unit
    default this.remove(value: int) : unit =
        if (this.getTotal() - value) < 0 then
            this.setTotal(0)
        else
            this.setTotal((this.getTotal() - value))
    
    abstract getTotal : unit -> int
    default this.getTotal() : int =
        this.total
    
    abstract setTotal : total: int -> unit
    default this.setTotal(total: int) : unit =
        this.total <- total


