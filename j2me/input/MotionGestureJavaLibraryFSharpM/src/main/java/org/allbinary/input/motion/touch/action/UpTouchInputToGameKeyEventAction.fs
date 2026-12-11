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

[<JavaTypeName("org.allbinary.input.motion.touch.action.UpTouchInputToGameKeyEventAction")>]
[<AllowNullLiteral>]
type UpTouchInputToGameKeyEventAction =
    inherit GameKeyCompleteMotionGestureInputEvent
    [<DefaultValue(false)>] static val mutable private jcell_instance : obj
    static member instance with get() : obj = (UpTouchInputToGameKeyEventAction.jclinit(); UpTouchInputToGameKeyEventAction.jcell_instance) and set (jvalue: obj) = (UpTouchInputToGameKeyEventAction.jclinit(); UpTouchInputToGameKeyEventAction.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UpTouchInputToGameKeyEventAction.jclinitDone then
            UpTouchInputToGameKeyEventAction.jclinitDone <- true
            UpTouchInputToGameKeyEventAction.jclinitBody()
    static member private jclinitBody() : unit =
        UpTouchInputToGameKeyEventAction.jcell_instance <- NullUtil.getInstance().NULL_OBJECT
        ()
    
    static member getInstance() : GameKeyCompleteMotionGestureInputEvent =
        if (JR.same(UpTouchInputToGameKeyEventAction.instance, NullUtil.getInstance().NULL_OBJECT)) then
            UpTouchInputToGameKeyEventAction.instance <- (new UpTouchInputToGameKeyEventAction())
        (box (UpTouchInputToGameKeyEventAction.instance) :?> GameKeyCompleteMotionGestureInputEvent)
    
    new () as this =
        { inherit GameKeyCompleteMotionGestureInputEvent("Up Action", TouchMotionGestureFactory.getInstance().UP, PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping()) }
        then JR.javaConstructor(this, typeof<UpTouchInputToGameKeyEventAction>, fun () ->
            ())


