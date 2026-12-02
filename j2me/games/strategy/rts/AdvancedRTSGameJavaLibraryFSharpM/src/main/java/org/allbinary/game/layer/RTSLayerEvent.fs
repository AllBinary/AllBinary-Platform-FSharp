namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
 *  
 * By agreeing to this license you and any business entity you represent are 
 * legally bound to the AllBinary Open License Version 1 legal agreement. 
 *  
 * You may obtain the AllBinary Open License Version 1 legal agreement from 
 * AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
 *  
 * Created By: Travis Berthelot  
 *)

[<AllowNullLiteral>]
type RTSLayerEvent =
    inherit AllBinaryEventObject
    [<DefaultValue(false)>] val mutable rtsLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerEvent.jclinitDone then
            RTSLayerEvent.jclinitDone <- true
            RTSLayerEvent.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSLayerEvent() : unit =
        this.rtsLayer <- NullPathFindingLayer.NULL_PATH_FINDING_LAYER
        ()
    
    new (rtsLayer: PathFindingLayerInterface) as this =
        { inherit AllBinaryEventObject(rtsLayer) }
        then
            this.jfields_RTSLayerEvent()
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("RTSLayerEvent: \n"))
        ignore (stringBuffer.append("RTSLayer: "))
        ignore (stringBuffer.append(this.getRtsLayer().ToString()))
        stringBuffer.ToString()
    
    abstract getRtsLayer : unit -> PathFindingLayerInterface
    default this.getRtsLayer() : PathFindingLayerInterface =
        this.rtsLayer
    
    abstract setRtsLayer : rtsLayer: PathFindingLayerInterface -> unit
    default this.setRtsLayer(rtsLayer: PathFindingLayerInterface) : unit =
        this.rtsLayer <- rtsLayer


