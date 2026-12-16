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

[<JavaTypeName("org.allbinary.game.layer.hud.basic.VelocityWidget")>]
[<AllowNullLiteral>]
type VelocityWidget =
    inherit BasicHud
    [<DefaultValue(false)>] val mutable KILOMETERS_PER_HOUR_STR : char[]
    [<DefaultValue(false)>] val mutable totalChars : int
    [<DefaultValue(false)>] val mutable velocity : int
    [<DefaultValue(false)>] val mutable maxVelocity : int
    [<DefaultValue(false)>] val mutable string : char[]
    [<DefaultValue(false)>] val mutable totalDigits : int
    [<DefaultValue(false)>] val mutable powerOfTenVelocity : int
    [<DefaultValue(false)>] val mutable primitiveLongUtil : PrimitiveLongUtil
    [<DefaultValue(false)>] val mutable offset : int
    [<DefaultValue(false)>] val mutable offset2 : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not VelocityWidget.jclinitDone then
            VelocityWidget.jclinitDone <- true
            VelocityWidget.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_VelocityWidget() : unit =
        this.KILOMETERS_PER_HOUR_STR <- ([| ' '; 'k'; 'm'; '/'; 'h' |] : char[])
        this.totalChars <- this.KILOMETERS_PER_HOUR_STR.Length
        this.string <- PrimitiveLongSingleton.getInstance().ZERO
        this.totalDigits <- 1
        this.offset <- 0
        this.offset2 <- 0
        ()
    
    new (powerOfTenVelocity: int, location: int, direction: int, basicColor: BasicColor) as this =
        { inherit BasicHud(location, direction, 2, basicColor) }
        then JR.javaConstructor(this, typeof<VelocityWidget>, fun () ->
            this.jfields_VelocityWidget()
            this.jctor1(powerOfTenVelocity, location, direction, basicColor)
            ())
    member this.jctor1(powerOfTenVelocity: int, location: int, direction: int, basicColor: BasicColor) : unit =
        ()
        this.powerOfTenVelocity <- powerOfTenVelocity
        this.maxVelocity <- powerOfTenVelocity
        this.velocity <- 0
        this.primitiveLongUtil <- PrimitiveLongUtil.createPowerOfTen(powerOfTenVelocity)
        this.updateMaxHeight <- 14
        ()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        let mutable font : Font = graphics.getFont()
        this.updateMaxWidth <- font.getSize() * ((5 + MathUtil.getInstance().getTotalDigits(this.powerOfTenVelocity)) + 1)
        base.updateMeasurement(graphics)
        this.offset <- MyFontProcessor.defaultStringWidth(font, this.primitiveLongUtil.getMaxDigits()) + MyFontProcessor.defaultStringWidth(font, 2)
        this.offset2 <- (this.offset - MyFontProcessor.defaultStringWidth(font, this.totalDigits)) - MyFontProcessor.defaultStringWidth(font, 2)
    
    abstract get : unit -> int
    default this.get() : int =
        this.velocity
    
    abstract add : value: int -> unit
    default this.add(value: int) : unit =
        this.set((this.velocity + value))
        ()
    
    abstract set : value: int -> unit
    default this.set(value: int) : unit =
        let mutable lastVelocity : int = this.velocity
        this.velocity <- value
        if this.velocity > this.maxVelocity then
            this.velocity <- 0
        if lastVelocity <> this.velocity then
            this.string <- this.primitiveLongUtil.getCharArray((this.velocity * 18))
            if OpenGLFeatureUtil.getInstance().isAnyThreed() then
                this.totalDigits <- this.primitiveLongUtil.getCurrentTotalDigits() + 1
            else
                this.totalDigits <- this.primitiveLongUtil.getCurrentTotalDigits()
            this.myFontProcessor <- this.updateMyFontProcessor
    
    abstract reduce : value: int -> unit
    default this.reduce(value: int) : unit =
        this.set((this.velocity - value))
        ()
    
    abstract paint : graphics: Graphics -> unit
    default this.paint(graphics: Graphics) : unit =
        base.paintDXY(graphics, this.string, 0, this.totalDigits, this.KILOMETERS_PER_HOUR_STR, 0, this.totalChars, this.offset2, this.offset)
        ()


