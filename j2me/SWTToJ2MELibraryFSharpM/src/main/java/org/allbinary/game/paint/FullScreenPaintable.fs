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
type FullScreenPaintable =
    inherit Paintable
    [<DefaultValue(false)>] val mutable displayInfo : DisplayInfoSingleton
    [<DefaultValue(false)>] val mutable myFontProcessor : MyFontProcessor
    [<DefaultValue(false)>] val mutable FULLSCREEN_TEXT : string
    [<DefaultValue(false)>] val mutable anchor : int
    [<DefaultValue(false)>] val mutable Y : int
    [<DefaultValue(false)>] val mutable beginWidth : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not FullScreenPaintable.jclinitDone then
            FullScreenPaintable.jclinitDone <- true
            FullScreenPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_FullScreenPaintable() : unit =
        this.displayInfo <- DisplayInfoSingleton.getInstance()
        this.myFontProcessor <- (new UpdateMyFontProcessor(this))
        this.FULLSCREEN_TEXT <- "F11 - Toggle Fullscreen"
        this.anchor <- Anchor.TOP_LEFT
        ()
    
    static member getInstance() : FullScreenPaintable =
        (new FullScreenPaintable())
    
    new () as this =
        { inherit Paintable() }
        then
            this.jfields_FullScreenPaintable()
    
    abstract updateMeasurement : graphics: Graphics -> unit
    default this.updateMeasurement(graphics: Graphics) : unit =
        let mutable font : Font = graphics.getFont()
        this.Y <- 4 * font.getHeight()
        this.beginWidth <- (font.stringWidth(this.FULLSCREEN_TEXT) >>> 1)
        this.myFontProcessor <- MyFontProcessor.getInstance()
    
    override this.paint(graphics: Graphics) : unit =
        this.myFontProcessor.process_(graphics)
        let mutable halfWidth : int = this.displayInfo.getLastHalfWidth()
        let mutable height : int = this.displayInfo.getLastHeight()
        graphics.drawString(this.FULLSCREEN_TEXT, (halfWidth - this.beginWidth), (height - this.Y), this.anchor)
        ()
    interface UpdateMyFontInterface with
        member this.updateMeasurement(jp0: Graphics) : unit = this.updateMeasurement(jp0)


