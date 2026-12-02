namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type WaypointRunnableSelectedLogHelper =
    inherit WaypointRunnableLogHelper
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : WaypointRunnableSelectedLogHelper
    static member instanceC with get() : WaypointRunnableSelectedLogHelper = (WaypointRunnableSelectedLogHelper.jclinit(); WaypointRunnableSelectedLogHelper.jcell_instanceC) and set (jvalue: WaypointRunnableSelectedLogHelper) = (WaypointRunnableSelectedLogHelper.jclinit(); WaypointRunnableSelectedLogHelper.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not WaypointRunnableSelectedLogHelper.jclinitDone then
            WaypointRunnableSelectedLogHelper.jclinitDone <- true
            WaypointRunnableSelectedLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        WaypointRunnableSelectedLogHelper.jcell_instanceC <- (new WaypointRunnableSelectedLogHelper())
        ()
    new () as this =
        { inherit WaypointRunnableLogHelper() }
        then
            this.jfields_WaypointRunnableSelectedLogHelper()
    member this.jfields_WaypointRunnableSelectedLogHelper() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonStrings <- CommonStrings.getInstance()
        ()
    
    static member getInstance() : WaypointRunnableSelectedLogHelper =
        WaypointRunnableSelectedLogHelper.instanceC
    
    override this.start(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(this.commonStrings.START_RUNNABLE).ToString(), this, this.commonStrings.RUN)
        ()
    
    override this.end_(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(this.commonStrings.END_RUNNABLE).ToString(), this, this.commonStrings.RUN)
        ()


