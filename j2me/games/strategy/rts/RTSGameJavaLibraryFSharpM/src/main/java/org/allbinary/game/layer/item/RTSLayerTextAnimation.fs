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
type RTSLayerTextAnimation =
    inherit Animation
    [<DefaultValue(false)>] val mutable image : Image
    [<DefaultValue(false)>] val mutable text : string
    [<DefaultValue(false)>] val mutable myFontProcessor : MyFontProcessor
    [<DefaultValue(false)>] val mutable fontHeight : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerTextAnimation.jclinitDone then
            RTSLayerTextAnimation.jclinitDone <- true
            RTSLayerTextAnimation.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSLayerTextAnimation() : unit =
        this.myFontProcessor <- (new UpdateMyFontProcessor(this))
        this.fontHeight <- 0
        ()
    
    new (text: string, image: Image) as this =
        { inherit Animation() }
        then
            this.jfields_RTSLayerTextAnimation()
            this.jctor1(text, image)
    member this.jctor1(text: string, image: Image) : unit =
        this.text <- text
        this.image <- image
        ()
    
    abstract updateMeasurement : graphics: Graphics -> unit
    default this.updateMeasurement(graphics: Graphics) : unit =
        let mutable font : Font = graphics.getFont()
        this.fontHeight <- font.getHeight()
        this.myFontProcessor <- MyFontProcessor.getInstance()
    
    override this.paintXY(graphics: Graphics, x: int, y: int) : unit =
        this.myFontProcessor.process_(graphics)
        base.paintXY(graphics, x, y)
        let mutable adjustedCostY : int = this.image.getHeight() - this.fontHeight
        graphics.drawString(this.text, x, (y + adjustedCostY), 0)
        ()
    interface UpdateMyFontInterface with
        member this.updateMeasurement(jp0: Graphics) : unit = this.updateMeasurement(jp0)


