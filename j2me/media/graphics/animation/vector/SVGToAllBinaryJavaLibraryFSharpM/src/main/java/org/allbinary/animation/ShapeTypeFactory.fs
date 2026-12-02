namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2026 AllBinary 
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
type ShapeTypeFactory =
    [<DefaultValue(false)>] val mutable KEY_LINE : string
    [<DefaultValue(false)>] val mutable KEY_CIRCLE : string
    [<DefaultValue(false)>] val mutable KEY_RECTANGLE : string
    [<DefaultValue(false)>] val mutable KEY_RECT : string
    [<DefaultValue(false)>] val mutable LINE : ShapeType
    [<DefaultValue(false)>] val mutable CIRCLE : ShapeType
    [<DefaultValue(false)>] val mutable RECTANGLE : ShapeType
    [<DefaultValue(false)>] static val mutable private jcell_instance : ShapeTypeFactory
    static member instance with get() : ShapeTypeFactory = (ShapeTypeFactory.jclinit(); ShapeTypeFactory.jcell_instance) and set (jvalue: ShapeTypeFactory) = (ShapeTypeFactory.jclinit(); ShapeTypeFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ShapeTypeFactory.jclinitDone then
            ShapeTypeFactory.jclinitDone <- true
            ShapeTypeFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ShapeTypeFactory.jcell_instance <- (new ShapeTypeFactory())
        ()
    member this.jfields_ShapeTypeFactory() : unit =
        this.KEY_LINE <- "line"
        this.KEY_CIRCLE <- "circle"
        this.KEY_RECTANGLE <- "rectangle"
        this.KEY_RECT <- "rect"
        ()
    
    static member getInstance() : ShapeTypeFactory =
        ShapeTypeFactory.instance
    
    new () as this =
        {  }
        then
            this.jfields_ShapeTypeFactory()
            this.jctor1()
    member this.jctor1() : unit =
        this.LINE <- (new ShapeType(this.KEY_LINE))
        this.CIRCLE <- (new ShapeType(this.KEY_CIRCLE))
        this.RECTANGLE <- (new ShapeType(this.KEY_RECTANGLE))
        ()


