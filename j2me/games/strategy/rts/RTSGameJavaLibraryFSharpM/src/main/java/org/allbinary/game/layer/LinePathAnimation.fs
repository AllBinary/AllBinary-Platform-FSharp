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
type LinePathAnimation =
    [<DefaultValue(false)>] static val mutable private jcell_instance : LinePathAnimation
    static member instance with get() : LinePathAnimation = (LinePathAnimation.jclinit(); LinePathAnimation.jcell_instance) and set (jvalue: LinePathAnimation) = (LinePathAnimation.jclinit(); LinePathAnimation.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LinePathAnimation.jclinitDone then
            LinePathAnimation.jclinitDone <- true
            LinePathAnimation.jclinitBody()
    static member private jclinitBody() : unit =
        LinePathAnimation.jcell_instance <- (new LinePathAnimation())
        ()
    new () =
        {  }
    
    static member getInstance() : LinePathAnimation =
        LinePathAnimation.instance
    
    abstract paint : graphics: Graphics * point: GPoint * nextPoint: GPoint * tiledLayer: Layer -> unit
    default this.paint(graphics: Graphics, point: GPoint, nextPoint: GPoint, tiledLayer: Layer) : unit =
        graphics.drawLine(nextPoint.getX(), nextPoint.getY(), point.getX(), point.getY())
        ()


