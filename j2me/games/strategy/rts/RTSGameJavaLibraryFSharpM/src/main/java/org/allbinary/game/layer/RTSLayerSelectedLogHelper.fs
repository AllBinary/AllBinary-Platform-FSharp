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
type RTSLayerSelectedLogHelper =
    inherit RTSLayerLogHelper
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonSeps : CommonSeps
    [<DefaultValue(false)>] val mutable positionStrings : PositionStrings
    [<DefaultValue(false)>] val mutable TRACKTO_TURNTO : string
    [<DefaultValue(false)>] static val mutable private jcell_instanceC : RTSLayerSelectedLogHelper
    static member instanceC with get() : RTSLayerSelectedLogHelper = (RTSLayerSelectedLogHelper.jclinit(); RTSLayerSelectedLogHelper.jcell_instanceC) and set (jvalue: RTSLayerSelectedLogHelper) = (RTSLayerSelectedLogHelper.jclinit(); RTSLayerSelectedLogHelper.jcell_instanceC <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSLayerSelectedLogHelper.jclinitDone then
            RTSLayerSelectedLogHelper.jclinitDone <- true
            RTSLayerSelectedLogHelper.jclinitBody()
    static member private jclinitBody() : unit =
        RTSLayerSelectedLogHelper.jcell_instanceC <- (new RTSLayerSelectedLogHelper())
        ()
    new () as this =
        { inherit RTSLayerLogHelper() }
        then
            this.jfields_RTSLayerSelectedLogHelper()
    member this.jfields_RTSLayerSelectedLogHelper() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonSeps <- CommonSeps.getInstance()
        this.positionStrings <- PositionStrings.getInstance()
        this.TRACKTO_TURNTO <- "trackTo:turnTo"
        ()
    
    static member getInstance() : RTSLayerSelectedLogHelper =
        RTSLayerSelectedLogHelper.instanceC
    
    override this.setClosestGeographicMapCellHistory(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, pathsList: BasicArrayList) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(CommonLabels.getInstance().START))
        ignore (stringBuffer.appendint(pathsList.size()))
        ignore (stringBuffer.append(" -> "))
        ignore (stringBuffer.append(StringUtil.getInstance().toString(pathsList)))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: setClosestGeographicMapCellHistory")
        ()
    
    override this.trackTo(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, nextUnvisitedPathGeographicMapCellPosition: GeographicMapCellPosition, dx: int, dy: int, reason: string) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(StringUtil.getInstance().toString(nextUnvisitedPathGeographicMapCellPosition)))
        ignore (stringBuffer.append(this.positionStrings.DX_LABEL))
        ignore (stringBuffer.appendint(dx))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(this.positionStrings.DY_LABEL))
        ignore (stringBuffer.appendint(dy))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(reason))
        this.logUtil.putF(stringBuffer.ToString(), this, "selected: trackTo")
        ()
    
    override this.turnTo(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, dx: int, dy: int, angleInfo: AngleInfo, angle: int, movementAngle: NamedAngle, evading: bool, targetAngle: int) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(associatedAdvancedRTSGameLayer.getName()))
        ignore (stringBuffer.append(" steering - "))
        ignore (stringBuffer.append(this.positionStrings.DX_LABEL))
        ignore (stringBuffer.appendint(dx))
        ignore (stringBuffer.append(this.commonSeps.SPACE))
        ignore (stringBuffer.append(this.positionStrings.DY_LABEL))
        ignore (stringBuffer.appendint(dy))
        ignore (stringBuffer.append(" angle: "))
        ignore (stringBuffer.appendint(angle))
        ignore (stringBuffer.append(" movementAngle: "))
        ignore (stringBuffer.append(movementAngle.name))
        ignore (stringBuffer.append(this.commonSeps.FORWARD_SLASH))
        ignore (stringBuffer.appendshort(movementAngle.getValue()))
        if not (JR.same(angleInfo, null)) then
            let mutable angleIncrement : int16 = angleInfo.getAngleIncrementInfo().getAngleIncrement()
            ignore (stringBuffer.append(" angleIncrement: "))
            ignore (stringBuffer.appendshort(angleIncrement))
        ignore (stringBuffer.append(" Evading: "))
        ignore (stringBuffer.appendboolean(evading))
        this.logUtil.putF(stringBuffer.ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.doneMoving(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - done moving 0,0").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.closeEnough(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - close enough").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.movingLeft(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingLeft").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.movingRight(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingRight").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.movingUp(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingUp").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.movingDown(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - allow movingDown").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.currentMoveEnded(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - correct angle, but movement not needed for current deltas so reseting movement angle").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.evade(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - evade").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.rotateLeft(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - rotating left").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.rotateRight(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - rotating right").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.handle(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, movementAngle: NamedAngle) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - movementAngle: ").append(movementAngle.name).append(this.commonSeps.FORWARD_SLASH).appendshort(movementAngle.getValue()).ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.noRotation(associatedAdvancedRTSGameLayer: PathFindingLayerInterface) : unit =
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(" steering - Do not rotate").ToString(), this, this.TRACKTO_TURNTO)
        ()
    
    override this.notOnPath(associatedAdvancedRTSGameLayer: PathFindingLayerInterface, geographicMapCellHistory: GeographicMapCellHistory, currentGeographicMapCellPosition: GeographicMapCellPosition, pathList: BasicArrayList) : unit =
        let mutable stringUtil : StringUtil = StringUtil.getInstance()
        this.logUtil.putF((new StringMaker()).append(associatedAdvancedRTSGameLayer.getName()).append(CommonSeps.getInstance().SPACE).appendint(geographicMapCellHistory.getTotalVisited()).append(CommonSeps.getInstance().SPACE).append(stringUtil.toString(currentGeographicMapCellPosition)).append(" - trying to move but not on path: ").append(stringUtil.toString(pathList)).ToString(), this, "turnTo")
        ()


