namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type AdvancedRTSProperties =
    [<DefaultValue(false)>] val mutable shakeListener : ShakeAnimationListener
    [<DefaultValue(false)>] val mutable vibration : AllBinaryVibrationME
    [<DefaultValue(false)>] val mutable duration : int
    [<DefaultValue(false)>] val mutable waypointBehaviorBase : TickableInterface
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AdvancedRTSProperties.jclinitDone then
            AdvancedRTSProperties.jclinitDone <- true
            AdvancedRTSProperties.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    static member createPropertiesSimulated() : AdvancedRTSProperties =
        (new AdvancedRTSProperties(NoShakeAnimationListener.NO_SHAKE_ANIMATION_LISTENER, AllBinaryNoVibration.NO_VIBRATION, 0, (new WaypointBehaviorBase())))
    
    static member createProperties() : AdvancedRTSProperties =
        (new AdvancedRTSProperties(ShakeAnimationListenerFactory.getInstance(), AllBinaryVibration.getInstance(), (GameConfigurationCentral.getInstance().VIBRATION.getValue().intValue() * 100), (new WaypointBehaviorBase())))
    
    new (shakeListener: ShakeAnimationListener, vibration: AllBinaryVibrationME, duration: int, waypointBehaviorBase: TickableInterface) as this =
        {  }
        then
            this.jctor1(shakeListener, vibration, duration, waypointBehaviorBase)
    member this.jctor1(shakeListener: ShakeAnimationListener, vibration: AllBinaryVibrationME, duration: int, waypointBehaviorBase: TickableInterface) : unit =
        this.shakeListener <- shakeListener
        this.vibration <- vibration
        this.duration <- duration
        this.waypointBehaviorBase <- waypointBehaviorBase
        ()


