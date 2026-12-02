namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2006 AllBinary 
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
type WaypointLayer =
    inherit AdvancedRTSGameLayer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointLayer.jclinitDone then
            WaypointLayer.jclinitDone <- true
            WaypointLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (remoteInfo: RemoteInfo, parentLayer: PathFindingLayerInterface, groupInterface: Group[], rootName: string, name: string, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int) as this =
        { inherit AdvancedRTSGameLayer(remoteInfo, parentLayer, AdvancedRTSProperties.createProperties(), groupInterface, rootName, name, (new Health(1000)), NullRTSFormInputFactory.getInstance(), animationInterfaceFactoryInterface, animationInterfaceFactoryInterface, animationInterfaceFactoryInterface, animationInterfaceFactoryInterface, animationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y, (new TileLayerPositionIntoViewPosition())) }
        then
            this.jctor1(remoteInfo, parentLayer, groupInterface, rootName, name, animationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface, rectangle, x, y)
    member this.jctor1(remoteInfo: RemoteInfo, parentLayer: PathFindingLayerInterface, groupInterface: Group[], rootName: string, name: string, animationInterfaceFactoryInterface: AnimationInterfaceFactoryInterface, proceduralAnimationInterfaceFactoryInterface: ProceduralAnimationInterfaceFactoryInterface, rectangle: Rectangle, x: int, y: int) : unit =
        ()
        this.setCollidableInferface((new CollidableWaypointBehavior(true)))
        this.getWaypointBehavior().setWaypoint((new Waypoint(this, AttackSound.getInstance())))
        this.setAnimationInterface(this.indexedButShouldBeRotationAnimationInterface)
        ()
    
    override this.construct(rtsPlayerLayerInterface: RTSPlayerLayerInterface) : unit =
        this.percentCompleteP <- 100
        this.initVisibility(rtsPlayerLayerInterface)
        ()
    
    override this.paint(graphics: Graphics) : unit =
        if this.isVisible() then
            base.paint(graphics)
    
    override this.processTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        try
            this.indexedButShouldBeRotationAnimationInterface.nextFrame()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "processTick", e)
            | _ -> reraise ()
    
    override this.damage(damage: int, damageType: int) : unit =
        ()
    
    override this.getDamage(damageType: int) : int =
        0
    
    override this.setDestroyed(destroyed: bool) : unit =
        base.setDestroyed(destroyed)
        if this.isDestroyed() then
            ignore (WaypointCellPositionHistory.getInstance().removeLayer(this))
    
    override this.getType() : int =
        WaypointLayer.getStaticType()
    
    static member getStaticType() : int =
        4
    
    override this.isSelfUpgradeable() : bool =
        false


