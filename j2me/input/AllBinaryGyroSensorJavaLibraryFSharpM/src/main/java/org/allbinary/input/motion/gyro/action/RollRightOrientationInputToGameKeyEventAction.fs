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

[<JavaTypeName("org.allbinary.input.motion.gyro.action.RollRightOrientationInputToGameKeyEventAction")>]
[<AllowNullLiteral>]
type RollRightOrientationInputToGameKeyEventAction =
    inherit GameKeyCompleteMotionGestureInputEvent
    [<DefaultValue(false)>] static val mutable private jcell_instance : obj
    static member instance with get() : obj = (RollRightOrientationInputToGameKeyEventAction.jclinit(); RollRightOrientationInputToGameKeyEventAction.jcell_instance) and set (jvalue: obj) = (RollRightOrientationInputToGameKeyEventAction.jclinit(); RollRightOrientationInputToGameKeyEventAction.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RollRightOrientationInputToGameKeyEventAction.jclinitDone then
            RollRightOrientationInputToGameKeyEventAction.jclinitDone <- true
            RollRightOrientationInputToGameKeyEventAction.jclinitBody()
    static member private jclinitBody() : unit =
        RollRightOrientationInputToGameKeyEventAction.jcell_instance <- NullUtil.getInstance().NULL_OBJECT
        ()
    
    static member getInstance() : GameKeyCompleteMotionGestureInputEvent =
        if (JR.same(RollRightOrientationInputToGameKeyEventAction.instance, NullUtil.getInstance().NULL_OBJECT)) then
            RollRightOrientationInputToGameKeyEventAction.instance <- (new RollRightOrientationInputToGameKeyEventAction())
        (box (RollRightOrientationInputToGameKeyEventAction.instance) :?> GameKeyCompleteMotionGestureInputEvent)
    
    new () as this =
        { inherit GameKeyCompleteMotionGestureInputEvent("Roll Right Action", OrientationMotionGestureFactory.getInstance().ROLL_RIGHT, PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping()) }
        then JR.javaConstructor(this, typeof<RollRightOrientationInputToGameKeyEventAction>, fun () ->
            ())


