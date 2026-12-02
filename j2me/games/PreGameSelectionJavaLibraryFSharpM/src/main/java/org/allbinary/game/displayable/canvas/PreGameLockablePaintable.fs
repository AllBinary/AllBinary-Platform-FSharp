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

[<AllowNullLiteral>]
type PreGameLockablePaintable =
    inherit LockablePaintable
    [<DefaultValue(false)>] val mutable halfWidth : int
    [<DefaultValue(false)>] val mutable paintableForm : ScrollCurrentSelectionForm
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PreGameLockablePaintable.jclinitDone then
            PreGameLockablePaintable.jclinitDone <- true
            PreGameLockablePaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (paintableForm: ScrollCurrentSelectionForm, lockedIndex: int) as this =
        { inherit LockablePaintable(lockedIndex) }
        then
            this.jctor1(paintableForm, lockedIndex)
    member this.jctor1(paintableForm: ScrollCurrentSelectionForm, lockedIndex: int) : unit =
        ()
        this.paintableForm <- paintableForm
        this.halfWidth <- GameFeatureImageCacheFactory.getInstance().getWithKey(LockedResources.getInstance().LOCKED_DEMO_GAME_FEATURE_RESOURCE).getWidth() / 2
        ()
    
    override this.paint(graphics: Graphics, currentIndex: int, x: int, y: int) : unit =
        if LockedUtil.getInstance().isLocked() && (this.getPaintableForm().getSelectedIndex() >= this.getLockedIndex()) then
            this.getAnimation().paintXY(graphics, (this.getPaintableForm().getDx() - this.halfWidth), (this.getPaintableForm().getDy() + 34))
    
    abstract getPaintableForm : unit -> ScrollCurrentSelectionForm
    default this.getPaintableForm() : ScrollCurrentSelectionForm =
        this.paintableForm


