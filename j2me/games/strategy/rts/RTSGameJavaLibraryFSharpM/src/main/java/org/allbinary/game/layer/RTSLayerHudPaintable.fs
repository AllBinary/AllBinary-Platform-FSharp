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
type RTSLayerHudPaintable =
    inherit SelectionHudPaintable
    [<DefaultValue(false)>] val mutable weaponProperties : string[]
    [<DefaultValue(false)>] val mutable rtsLayer : CollidableDestroyableDamageableLayer
    [<DefaultValue(false)>] val mutable costY : int
    [<DefaultValue(false)>] val mutable costY1 : int
    [<DefaultValue(false)>] val mutable fontHeight : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : RTSLayerHudPaintable
    static member instance with get() : RTSLayerHudPaintable = (RTSLayerHudPaintable.jclinit(); RTSLayerHudPaintable.jcell_instance) and set (jvalue: RTSLayerHudPaintable) = (RTSLayerHudPaintable.jclinit(); RTSLayerHudPaintable.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerHudPaintable.jclinitDone then
            RTSLayerHudPaintable.jclinitDone <- true
            RTSLayerHudPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        RTSLayerHudPaintable.jcell_instance <- (new RTSLayerHudPaintable())
        ()
    member this.jfields_RTSLayerHudPaintable() : unit =
        this.weaponProperties <- StringUtil.getInstance().getArrayInstance()
        this.rtsLayer <- CollidableDestroyableDamageableLayer.getNullInstance()
        ()
    
    static member getInstance() : RTSLayerHudPaintable =
        RTSLayerHudPaintable.instance
    
    new () as this =
        { inherit SelectionHudPaintable() }
        then
            this.jfields_RTSLayerHudPaintable()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        base.updateMeasurement(graphics)
        let mutable font : Font = graphics.getFont()
        this.fontHeight <- font.getHeight()
        this.costY1 <- (this.y + ((this.weaponProperties.Length + 1) * this.fontHeight))
        if not (AndroidUtil.isAndroid()) then
            this.costY <- this.costY1
        else
            this.costY <- (this.y + ((this.weaponProperties.Length + 2) * this.fontHeight))
    
    override this.updateSelectionInfo() : unit =
        this.setName(this.getRtsLayer().getName())
        let mutable partInterface : BasicWeaponPart = (box (this.getRtsLayer().getPartInterfaceArray().[0]) :?> BasicWeaponPart)
        this.weaponProperties <- partInterface.getWeaponProperties().toStringArray()
        this.myFontProcessor <- this.updateMyFontProcessor
    
    override this.paint(graphics: Graphics) : unit =
        base.paint(graphics)
        let mutable size : int = this.weaponProperties.Length
        let mutable index : int = 0
        while index < size do
            graphics.drawString(this.weaponProperties.[index], this.textX, (this.y + ((index + 1) * this.fontHeight)), 0)
            index <- index + 1
    
    abstract setRtsLayer : rtsLayer: RTSLayer -> unit
    default this.setRtsLayer(rtsLayer: RTSLayer) : unit =
        this.rtsLayer <- rtsLayer
    
    member this.getRtsLayer() : CollidableDestroyableDamageableLayer =
        this.rtsLayer
    interface UpdateMyFontInterface with
        member this.updateMeasurement(jp0: Graphics) : unit = this.updateMeasurement(jp0)


