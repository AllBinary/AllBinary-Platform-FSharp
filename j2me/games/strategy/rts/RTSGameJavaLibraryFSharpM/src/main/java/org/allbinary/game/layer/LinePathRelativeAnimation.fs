namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type LinePathRelativeAnimation =
    inherit LinePathAnimation
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : LinePathRelativeAnimation
    static member instanceC with get() : LinePathRelativeAnimation = (LinePathRelativeAnimation.jclinit(); LinePathRelativeAnimation.jcell_instanceC) and set (jvalue: LinePathRelativeAnimation) = (LinePathRelativeAnimation.jclinit(); LinePathRelativeAnimation.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LinePathRelativeAnimation.jclinitDone then
            LinePathRelativeAnimation.jclinitDone <- true
            LinePathRelativeAnimation.jclinitBody()
    static member private jclinitBody() : unit =
        LinePathRelativeAnimation.jcell_instanceC <- (new LinePathRelativeAnimation())
        ()
    new () =
        { inherit LinePathAnimation() }
    
    static member getInstance() : LinePathAnimation =
        LinePathRelativeAnimation.instanceC
    
    override this.paint(graphics: Graphics, point: GPoint, nextPoint: GPoint, tiledLayer: Layer) : unit =
        graphics.drawLine((nextPoint.getX() - tiledLayer.getXP()), (nextPoint.getY() - tiledLayer.getYP()), (point.getX() - tiledLayer.getXP()), (point.getY() - tiledLayer.getYP()))
        ()


