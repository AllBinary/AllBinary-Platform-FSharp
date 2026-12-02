namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2011 AllBinary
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
type PreGameScrollSelectionForm =
    inherit ScrollCurrentSelectionForm
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PreGameScrollSelectionForm.jclinitDone then
            PreGameScrollSelectionForm.jclinitDone <- true
            PreGameScrollSelectionForm.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (title: string, items: ABCustomItem[], formPaintableFactory: ItemPaintableFactory, backgroundBasicColor: BasicColor, foregroundBasicColor: BasicColor) =
        { inherit ScrollCurrentSelectionForm(title, items, formPaintableFactory, 0, 3, false, backgroundBasicColor, foregroundBasicColor) }
    
    abstract init : rectangle: Rectangle -> unit
    default this.init(rectangle: Rectangle) : unit =
        base.init(rectangle, FormTypeFactory.getInstance().TEMP_HORIZONTAL_FORM)
        ()


