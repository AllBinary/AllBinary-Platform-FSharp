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
type ColorFillPaintable =
    inherit ColorFillBasePaintable
    [<DefaultValue(false)>] val mutable displayInfoSingleton : DisplayInfoSingleton
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ColorFillPaintable.jclinitDone then
            ColorFillPaintable.jclinitDone <- true
            ColorFillPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_ColorFillPaintable() : unit =
        this.displayInfoSingleton <- DisplayInfoSingleton.getInstance()
        ()
    
    new (basicColor: BasicColor) as this =
        { inherit ColorFillBasePaintable(basicColor) }
        then
            this.jfields_ColorFillPaintable()
    
    override this.paint(graphics: Graphics) : unit =
        graphics.setColor(this.colorP)
        graphics.fillRect(0, 0, this.displayInfoSingleton.getLastWidth(), this.displayInfoSingleton.getLastHeight())
        ()


