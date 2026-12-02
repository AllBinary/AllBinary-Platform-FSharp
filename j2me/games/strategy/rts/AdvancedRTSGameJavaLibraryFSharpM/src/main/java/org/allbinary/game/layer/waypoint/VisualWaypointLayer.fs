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
type VisualWaypointLayer =
    inherit WaypointLayer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not VisualWaypointLayer.jclinitDone then
            VisualWaypointLayer.jclinitDone <- true
            VisualWaypointLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (remoteInfo: RemoteInfo, parentLayer: PathFindingLayerInterface, groupInterface: Group[], rootName: string, name: string, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int) =
        { inherit WaypointLayer(remoteInfo, parentLayer, groupInterface, rootName, name, animationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y) }
    
    override this.createHudPaintable() : SelectionHudPaintable =
        let mutable rtsLayerHudPaintable : WaypointInfoHudPaintable = WaypointInfoHudPaintableSingleton.getInstance()
        rtsLayerHudPaintable.setBasicColorP(this.allBinaryGameLayerManagerP.getForegroundBasicColor())
        rtsLayerHudPaintable.setRtsLayer(this)
        rtsLayerHudPaintable
    
    override this.getHudPaintable() : SelectionHudPaintable =
        let mutable rtsLayerHudPaintable : WaypointInfoHudPaintable = WaypointInfoHudPaintableSingleton.getInstance()
        rtsLayerHudPaintable


