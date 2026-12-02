namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2007 AllBinary 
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
type TouchButtonsListBuilder =
    inherit BaseTouchInput
    [<DefaultValue(false)>] val mutable baseTouchInputList : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TouchButtonsListBuilder.jclinitDone then
            TouchButtonsListBuilder.jclinitDone <- true
            TouchButtonsListBuilder.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit BaseTouchInput() }
        then
            this.jfields_TouchButtonsListBuilder()
    member this.jfields_TouchButtonsListBuilder() : unit =
        this.baseTouchInputList <- (new BasicArrayListD())
        ()
    
    abstract addList : list_: BasicArrayList -> unit
    default this.addList(list_: BasicArrayList) : unit =
        let mutable size : int = this.baseTouchInputList.size()
        let mutable baseTouchInput : BaseTouchInput = null
        let mutable index : int = 0
        while index < size do
            baseTouchInput <- (box (this.baseTouchInputList.get(index)) :?> BaseTouchInput)
            ignore (list_.addAllList(baseTouchInput.getList()))
            index <- index + 1
    
    abstract add : baseTouchInput: BaseTouchInput -> unit
    default this.add(baseTouchInput: BaseTouchInput) : unit =
        ignore (this.baseTouchInputList.add(baseTouchInput))
        ()


