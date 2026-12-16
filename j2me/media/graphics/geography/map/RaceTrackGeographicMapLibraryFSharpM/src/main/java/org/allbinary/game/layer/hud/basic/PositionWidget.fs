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

[<JavaTypeName("org.allbinary.game.layer.hud.basic.PositionWidget")>]
[<AllowNullLiteral>]
type PositionWidget =
    inherit BasicHud
    [<DefaultValue(false)>] val mutable position : int
    [<DefaultValue(false)>] val mutable positionString : string
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PositionWidget.jclinitDone then
            PositionWidget.jclinitDone <- true
            PositionWidget.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_PositionWidget() : unit =
        this.positionString <- StringUtil.getInstance().EMPTY_STRING
        ()
    
    new (position: int, location: int, direction: int, basicColor: BasicColor) as this =
        { inherit BasicHud(location, direction, 2, basicColor) }
        then JR.javaConstructor(this, typeof<PositionWidget>, fun () ->
            this.jfields_PositionWidget()
            this.jctor1(position, location, direction, basicColor)
            ())
    member this.jctor1(position: int, location: int, direction: int, basicColor: BasicColor) : unit =
        ()
        this.updateMaxHeight <- 10
        this.updateMaxWidth <- 40
        ()
    
    abstract get : unit -> int
    default this.get() : int =
        this.position
    
    abstract set : position: int -> unit
    default this.set(position: int) : unit =
        this.position <- position
        this.positionString <- PositionWidget.toString(this.get())
    
    abstract paint : graphics: Graphics -> unit
    default this.paint(graphics: Graphics) : unit =
        base.paintString(graphics, this.positionString)
        ()
    
    static member toString(position: int) : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(Integer.toString(position)))
        if position = 1 then
            ignore (stringBuffer.append("st"))
        elif position = 2 then
            ignore (stringBuffer.append("nd"))
        elif position = 3 then
            ignore (stringBuffer.append("rd"))
        else
            ignore (stringBuffer.append("th"))
        stringBuffer.ToString()


