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
type PreGameSelectorPaintable =
    inherit InitUpdatePaintable
    [<DefaultValue(false)>] val mutable title : string
    [<DefaultValue(false)>] val mutable canvasDrawLineString : CanvasDrawLineString
    [<DefaultValue(false)>] val mutable preGameScrollSelectionForm : PreGameScrollSelectionForm
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PreGameSelectorPaintable.jclinitDone then
            PreGameSelectorPaintable.jclinitDone <- true
            PreGameSelectorPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (title: string, preGameScrollSelectionForm: PreGameScrollSelectionForm) as this =
        { inherit InitUpdatePaintable() }
        then
            this.jctor1(title, preGameScrollSelectionForm)
    member this.jctor1(title: string, preGameScrollSelectionForm: PreGameScrollSelectionForm) : unit =
        this.title <- title
        let mutable displayInfo : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        this.canvasDrawLineString <- (new CanvasDrawLineString(displayInfo.getLastHalfWidth(), 0))
        this.preGameScrollSelectionForm <- preGameScrollSelectionForm
        ()
    
    override this.update() : unit =
        let mutable displayInfo : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        this.canvasDrawLineString <- (new CanvasDrawLineString(displayInfo.getLastHalfWidth(), 0))
    
    override this.paint(graphics: Graphics) : unit =
        graphics.setColor(BasicColorFactory.getInstance().WHITE.intValue())
        this.canvasDrawLineString.paint(graphics, this.title, 0)
        this.getPreGameSelectionForm().paint(graphics)
        ()
    
    abstract getPreGameSelectionForm : unit -> PreGameScrollSelectionForm
    default this.getPreGameSelectionForm() : PreGameScrollSelectionForm =
        this.preGameScrollSelectionForm


