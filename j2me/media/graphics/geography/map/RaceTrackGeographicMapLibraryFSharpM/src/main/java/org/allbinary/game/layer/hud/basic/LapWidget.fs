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

[<JavaTypeName("org.allbinary.game.layer.hud.basic.LapWidget")>]
[<AllowNullLiteral>]
type LapWidget =
    inherit BasicHud
    [<DefaultValue(false)>] val mutable LAP_STR : string
    [<DefaultValue(false)>] val mutable OF_STR : string
    [<DefaultValue(false)>] val mutable string : string
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LapWidget.jclinitDone then
            LapWidget.jclinitDone <- true
            LapWidget.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_LapWidget() : unit =
        this.LAP_STR <- "Lap "
        this.OF_STR <- " of "
        this.string <- StringUtil.getInstance().EMPTY_STRING
        ()
    
    new (location: int, direction: int, basicColor: BasicColor) as this =
        { inherit BasicHud(location, direction, 2, basicColor) }
        then JR.javaConstructor(this, typeof<LapWidget>, fun () ->
            this.jfields_LapWidget()
            this.jctor1(location, direction, basicColor)
            ())
    member this.jctor1(location: int, direction: int, basicColor: BasicColor) : unit =
        ()
        this.updateMaxHeight <- 15
        this.updateMaxWidth <- 40
        ()
    
    abstract update : lapInfo: LapInfo -> unit
    default this.update(lapInfo: LapInfo) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.delete(0, stringBuffer.length()))
        ignore (stringBuffer.append(this.LAP_STR))
        ignore (stringBuffer.appendint(lapInfo.getCurrentLap()))
        ignore (stringBuffer.append(this.OF_STR))
        ignore (stringBuffer.appendint(lapInfo.getTotalLaps()))
        this.string <- stringBuffer.ToString()
    
    abstract paint : graphics: Graphics -> unit
    default this.paint(graphics: Graphics) : unit =
        base.paintString(graphics, this.string)
        ()


