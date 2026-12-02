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
type ColorFromEventUtil =
    [<DefaultValue(false)>] val mutable YELLOW : BasicColor
    [<DefaultValue(false)>] val mutable COLOR_INT : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : ColorFromEventUtil
    static member instance with get() : ColorFromEventUtil = (ColorFromEventUtil.jclinit(); ColorFromEventUtil.jcell_instance) and set (jvalue: ColorFromEventUtil) = (ColorFromEventUtil.jclinit(); ColorFromEventUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ColorFromEventUtil.jclinitDone then
            ColorFromEventUtil.jclinitDone <- true
            ColorFromEventUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ColorFromEventUtil.jcell_instance <- (new ColorFromEventUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_ColorFromEventUtil()
    member this.jfields_ColorFromEventUtil() : unit =
        this.YELLOW <- BasicColorFactory.getInstance().YELLOW
        this.COLOR_INT <- this.YELLOW.intValue()
        ()
    
    static member getInstance() : ColorFromEventUtil =
        ColorFromEventUtil.instance
    
    abstract getForegroundColor : gameCanvasInterface: AllBinaryGameCanvas -> BasicColor
    default this.getForegroundColor(gameCanvasInterface: AllBinaryGameCanvas) : BasicColor =
        let mutable color : BasicColor = this.YELLOW
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (gameCanvasInterface.getLayerManager()) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        if not (JR.same(geographicMapInterface, null)) then
            let mutable foregroundBasicColor : BasicColor = geographicMapInterface.getForegroundBasicColor()
            color <- foregroundBasicColor
        color


