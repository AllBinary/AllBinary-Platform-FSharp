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
type RTSLayerInfoPaintable =
    inherit InitUpdatePaintable
    [<DefaultValue(false)>] val mutable initUpdatePaintable : InitUpdatePaintable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerInfoPaintable.jclinitDone then
            RTSLayerInfoPaintable.jclinitDone <- true
            RTSLayerInfoPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSLayerInfoPaintable() : unit =
        this.initUpdatePaintable <- NullInitUpdatePaintable.getInstance()
        ()
    
    new () as this =
        { inherit InitUpdatePaintable() }
        then
            this.jfields_RTSLayerInfoPaintable()
    
    override this.update() : unit =
        this.initUpdatePaintable.update()
        ()
    
    override this.paint(graphics: Graphics) : unit =
        this.initUpdatePaintable.paint(graphics)
        ()
    
    abstract updateRTSLayerInfoInit : hudPaintable: InitUpdatePaintable -> unit
    default this.updateRTSLayerInfoInit(hudPaintable: InitUpdatePaintable) : unit =
        this.initUpdatePaintable <- hudPaintable
    
    abstract updateRTSLayerInfoSelection : hudPaintable: SelectionHudPaintable -> unit
    default this.updateRTSLayerInfoSelection(hudPaintable: SelectionHudPaintable) : unit =
        hudPaintable.updateSelectionInfo()
        this.initUpdatePaintable <- hudPaintable


