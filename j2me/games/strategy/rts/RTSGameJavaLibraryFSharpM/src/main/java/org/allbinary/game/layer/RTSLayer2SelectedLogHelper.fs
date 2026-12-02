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
type RTSLayer2SelectedLogHelper =
    inherit RTSLayer2LogHelper
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable TRACK_TO_FIRE_OR_MOVE : string
    [<DefaultValue(false)>] val mutable BUILDING_CHASE : string
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : RTSLayer2SelectedLogHelper
    static member instanceC with get() : RTSLayer2SelectedLogHelper = (RTSLayer2SelectedLogHelper.jclinit(); RTSLayer2SelectedLogHelper.jcell_instanceC) and set (jvalue: RTSLayer2SelectedLogHelper) = (RTSLayer2SelectedLogHelper.jclinit(); RTSLayer2SelectedLogHelper.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayer2SelectedLogHelper.jclinitDone then
            RTSLayer2SelectedLogHelper.jclinitDone <- true
            RTSLayer2SelectedLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        RTSLayer2SelectedLogHelper.jcell_instanceC <- (new RTSLayer2SelectedLogHelper())
        ()
    new () as this =
        { inherit RTSLayer2LogHelper() }
        then
            this.jfields_RTSLayer2SelectedLogHelper()
    member this.jfields_RTSLayer2SelectedLogHelper() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.TRACK_TO_FIRE_OR_MOVE <- "trackTo:fireOrMove"
        this.BUILDING_CHASE <- "buildingChase"
        ()
    
    static member getInstance() : RTSLayer2SelectedLogHelper =
        RTSLayer2SelectedLogHelper.instanceC
    
    override this.steeringUp(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" steering - Up").ToString(), this, this.TRACK_TO_FIRE_OR_MOVE)
        ()
    
    override this.steeringFireOrStop(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" steering - Fire/All Stop").ToString(), this, this.TRACK_TO_FIRE_OR_MOVE)
        ()
    
    override this.buildingAbove(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" Building Above").ToString(), this, this.BUILDING_CHASE)
        ()
    
    override this.buildingChaseLeft(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" steering - Going Left: ").appendint(angle).ToString(), this, this.BUILDING_CHASE)
        ()
    
    override this.buildingChaseRight(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" steering - Going Right: ").appendint(angle).ToString(), this, this.BUILDING_CHASE)
        ()
    
    override this.buildingDown(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" Building Below").ToString(), this, this.BUILDING_CHASE)
        ()
    
    override this.buildingChaseDown(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" steering - Going Down: ").appendint(angle).ToString(), this, this.BUILDING_CHASE)
        ()
    
    override this.buildingChaseUp(pathFindingLayerInterface: PathFindingLayerInterface, angle: int) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" steering - Going Up: ").appendint(angle).ToString(), this, this.BUILDING_CHASE)
        ()
    
    abstract buildingLeft : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.buildingLeft(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" Building Left").ToString(), this, this.BUILDING_CHASE)
        ()
    
    abstract buildingRight : pathFindingLayerInterface: PathFindingLayerInterface -> unit
    default this.buildingRight(pathFindingLayerInterface: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(pathFindingLayerInterface.getName()).append(" Building Right").ToString(), this, this.BUILDING_CHASE)
        ()


