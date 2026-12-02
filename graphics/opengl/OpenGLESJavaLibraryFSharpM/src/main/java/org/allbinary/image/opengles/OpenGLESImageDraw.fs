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
type OpenGLESImageDraw =
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLESImageDraw
    static member instance with get() : OpenGLESImageDraw = (OpenGLESImageDraw.jclinit(); OpenGLESImageDraw.jcell_instance) and set (jvalue: OpenGLESImageDraw) = (OpenGLESImageDraw.jclinit(); OpenGLESImageDraw.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLESImageDraw.jclinitDone then
            OpenGLESImageDraw.jclinitDone <- true
            OpenGLESImageDraw.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLESImageDraw.jcell_instance <- (new OpenGLESImageDraw())
        ()
    new () =
        {  }
    
    static member getInstance() : OpenGLESImageDraw =
        OpenGLESImageDraw.instance
    
    abstract drawRegion : gl: GL10 * viewHeight: int * x_src: float32 * y_src: float32 * width: float32 * height: float32 * x: int * y: int * z: int -> unit
    default this.drawRegion(gl: GL10, viewHeight: int, x_src: float32, y_src: float32, width: float32, height: float32, x: int, y: int, z: int) : unit =
        ()
    
    abstract draw : gl: GL10 * x: int * y: int * z: int -> unit
    default this.draw(gl: GL10, x: int, y: int, z: int) : unit =
        ()


