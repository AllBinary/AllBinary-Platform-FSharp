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
type CollidableWaypointBehavior =
    inherit CollidableRTSBehavior
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CollidableWaypointBehavior.jclinitDone then
            CollidableWaypointBehavior.jclinitDone <- true
            CollidableWaypointBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (collidable: bool) =
        { inherit CollidableRTSBehavior(collidable) }
    
    override this.isCollision(ownerLayer: CollidableCompositeLayer, collisionLayer: CollidableCompositeLayer) : bool =
        false
    
    override this.collide(ownerLayer: CollidableCompositeLayer, collisionLayer: CollidableCompositeLayer) : unit =
        ()
    
    override this.isCollisionInterface(ownerLayer: CollidableCompositeLayer, collidableInterface: CollidableInterfaceCompositeInterface) : bool =
        false
    
    override this.collideInterface(ownerLayer: CollidableCompositeLayer, collidableInterface: CollidableInterfaceCompositeInterface) : unit =
        ()


