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
type DecalAnimationInterfaceFactory =
    [<DefaultValue(false)>] static val mutable private jcell_instance : DecalAnimationInterfaceFactory
    static member instance with get() : DecalAnimationInterfaceFactory = (DecalAnimationInterfaceFactory.jclinit(); DecalAnimationInterfaceFactory.jcell_instance) and set (jvalue: DecalAnimationInterfaceFactory) = (DecalAnimationInterfaceFactory.jclinit(); DecalAnimationInterfaceFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not DecalAnimationInterfaceFactory.jclinitDone then
            DecalAnimationInterfaceFactory.jclinitDone <- true
            DecalAnimationInterfaceFactory.jclinitBody()
    static member private jclinitBody() : unit =
        DecalAnimationInterfaceFactory.jcell_instance <- (new DecalAnimationInterfaceFactory())
        ()
    new () =
        {  }
    
    static member getInstance() : DecalAnimationInterfaceFactory =
        DecalAnimationInterfaceFactory.instance
    
    abstract getAnimationFactory : basicGameResources: BasicGameResources * basicColor: BasicColor -> AnimationInterfaceFactoryInterface
    default this.getAnimationFactory(basicGameResources: BasicGameResources, basicColor: BasicColor) : AnimationInterfaceFactoryInterface =
        let mutable animationInterfaceFactoryInterface : AnimationInterfaceFactoryInterface = null
        if (JR.same(basicColor, BasicColorFactory.getInstance().RED)) then
            animationInterfaceFactoryInterface <- (box (FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().get(basicGameResources.RESOURCE)) :?> AnimationInterfaceFactoryInterface)
        else
            animationInterfaceFactoryInterface <- NullRotationAnimationFactory.getFactoryInstance()
        animationInterfaceFactoryInterface


