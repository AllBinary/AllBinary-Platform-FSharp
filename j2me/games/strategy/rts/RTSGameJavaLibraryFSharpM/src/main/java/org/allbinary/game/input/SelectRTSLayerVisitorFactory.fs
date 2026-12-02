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
type SelectRTSLayerVisitorFactory =
    [<DefaultValue(false)>] static val mutable private jcell_instance : SelectRTSLayerVisitorFactory
    static member instance with get() : SelectRTSLayerVisitorFactory = (SelectRTSLayerVisitorFactory.jclinit(); SelectRTSLayerVisitorFactory.jcell_instance) and set (jvalue: SelectRTSLayerVisitorFactory) = (SelectRTSLayerVisitorFactory.jclinit(); SelectRTSLayerVisitorFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectRTSLayerVisitorFactory.jclinitDone then
            SelectRTSLayerVisitorFactory.jclinitDone <- true
            SelectRTSLayerVisitorFactory.jclinitBody()
    static member private jclinitBody() : unit =
        SelectRTSLayerVisitorFactory.jcell_instance <- (new SelectRTSLayerVisitorFactory())
        ()
    
    static member getInstance() : SelectRTSLayerVisitorFactory =
        SelectRTSLayerVisitorFactory.instance
    
    new () =
        {  }
    
    abstract create : selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput -> Visitor
    default this.create(selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput) : Visitor =
        (new SelectRTSLayerVisitor())
    interface SelectRTSLayerVisitorFactoryInterface with
        member this.create(jp0: SelectedRTSLayersPlayerGameInput) : Visitor = this.create(jp0)


