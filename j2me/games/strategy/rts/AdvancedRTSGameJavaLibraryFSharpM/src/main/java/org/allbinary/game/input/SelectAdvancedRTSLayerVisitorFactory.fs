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
type SelectAdvancedRTSLayerVisitorFactory =
    [<DefaultValue(false)>] static val mutable private jcell_instance : SelectAdvancedRTSLayerVisitorFactory
    static member instance with get() : SelectAdvancedRTSLayerVisitorFactory = (SelectAdvancedRTSLayerVisitorFactory.jclinit(); SelectAdvancedRTSLayerVisitorFactory.jcell_instance) and set (jvalue: SelectAdvancedRTSLayerVisitorFactory) = (SelectAdvancedRTSLayerVisitorFactory.jclinit(); SelectAdvancedRTSLayerVisitorFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectAdvancedRTSLayerVisitorFactory.jclinitDone then
            SelectAdvancedRTSLayerVisitorFactory.jclinitDone <- true
            SelectAdvancedRTSLayerVisitorFactory.jclinitBody()
    static member private jclinitBody() : unit =
        SelectAdvancedRTSLayerVisitorFactory.jcell_instance <- (new SelectAdvancedRTSLayerVisitorFactory())
        ()
    
    static member getInstance() : SelectAdvancedRTSLayerVisitorFactory =
        SelectAdvancedRTSLayerVisitorFactory.instance
    
    new () =
        {  }
    
    abstract create : selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput -> Visitor
    default this.create(selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput) : Visitor =
        (new SelectAdvancedRTSLayerVisitor(selectedRTSLayersPlayerGameInput))
    interface SelectRTSLayerVisitorFactoryInterface with
        member this.create(jp0: SelectedRTSLayersPlayerGameInput) : Visitor = this.create(jp0)


