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
type CollidableRTSBehavior =
    inherit CollidableDestroyableDamageableBehavior
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CollidableRTSBehavior.jclinitDone then
            CollidableRTSBehavior.jclinitDone <- true
            CollidableRTSBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (collidable: bool) =
        { inherit CollidableDestroyableDamageableBehavior(collidable) }
    
    override this.isCollision(ownerLayer: CollidableCompositeLayer, collidableInterfaceCompositeInterface: CollidableCompositeLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable collisionTypeFactory : CollisionTypeFactory = CollisionTypeFactory.getInstance()
        let mutable collisionType : CollisionType = collidableInterfaceCompositeInterface.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        if (JR.same(collisionType, collisionTypeFactory.PICKUP)) then
            ()
        elif (JR.same(collisionType, collisionTypeFactory.COLLISION)) then
            jret <- base.isCollision(ownerLayer, collidableInterfaceCompositeInterface)
            jflow <- 1
        else
            if (((collidableInterfaceCompositeInterface.getX2() <= ownerLayer.getXP()) || (collidableInterfaceCompositeInterface.getY2() <= ownerLayer.getYP())) || (collidableInterfaceCompositeInterface.getYP() >= ownerLayer.getY2())) || (collidableInterfaceCompositeInterface.getXP() >= ownerLayer.getX2()) then
                jret <- false
                jflow <- 1
            else
                jret <- true
                jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.collide(ownerLayer: CollidableCompositeLayer, collidableInterfaceCompositeInterface: CollidableCompositeLayer) : unit =
        let mutable collisionTypeFactory : CollisionTypeFactory = CollisionTypeFactory.getInstance()
        let mutable collisionType : CollisionType = collidableInterfaceCompositeInterface.getCollidableInferface().getCollisionTypeWith(ownerLayer)
        if (JR.same(collisionType, collisionTypeFactory.PICKUP)) then
            ()
        elif (JR.same(collisionType, collisionTypeFactory.COLLISION)) then
            base.collide(ownerLayer, collidableInterfaceCompositeInterface)
        else
            this.collideNone(ownerLayer, collidableInterfaceCompositeInterface)
    
    abstract collideNone : ownerLayer: CollidableCompositeLayer * collidableInterface: CollidableCompositeLayer -> unit
    default this.collideNone(ownerLayer: CollidableCompositeLayer, collidableInterface: CollidableCompositeLayer) : unit =
        ()


