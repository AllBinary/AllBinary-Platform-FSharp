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
type SteeringVisitor =
    inherit Visitor
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SteeringVisitor.jclinitDone then
            SteeringVisitor.jclinitDone <- true
            SteeringVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit Visitor() }
        then
            this.jfields_SteeringVisitor()
    member this.jfields_SteeringVisitor() : unit =
        this.list <- (new BasicArrayListD())
        ()
    
    abstract getList : unit -> BasicArrayList
    default this.getList() : BasicArrayList =
        this.list


