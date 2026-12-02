namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
 *  
 * By agreeing to this license you and any business entity you represent are 
 * legally bound to the AllBinary Open License Version 1 legal agreement. 
 *  
 * You may obtain the AllBinary Open License Version 1 legal agreement from 
 * AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
 *  
 * Created By: Travis Berthelot  
 *)

[<AllowNullLiteral>]
type UnitRTSFormInput =
    inherit RTSFormInput
    [<DefaultValue(false)>] val mutable noMoneyGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable newUnitGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] static val mutable private jcell_DECAL_ID : Integer
    static member DECAL_ID with get() : Integer = (UnitRTSFormInput.jclinit(); UnitRTSFormInput.jcell_DECAL_ID) and set (jvalue: Integer) = (UnitRTSFormInput.jclinit(); UnitRTSFormInput.jcell_DECAL_ID <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitRTSFormInput.jclinitDone then
            UnitRTSFormInput.jclinitDone <- true
            UnitRTSFormInput.jclinitBody()
    static member private jclinitBody() : unit =
        UnitRTSFormInput.jcell_DECAL_ID <- SmallIntegerSingletonFactory.getInstance().getAt(23)
        ()
    
    new (groupInterface: Group[]) as this =
        { inherit RTSFormInput(groupInterface) }
        then
            this.jctor1(groupInterface)
    member this.jctor1(groupInterface: Group[]) : unit =
        ()
        let mutable smallIntegerSingletonFactory : SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        let mutable basicColorFactory : BasicColorFactory = BasicColorFactory.getInstance()
        this.noMoneyGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NO_MONEY, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        this.newUnitGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NEW_UNIT, smallIntegerSingletonFactory.getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        ignore (this.getHashtable().put(WorkWaypoint.ID, smallIntegerSingletonFactory.getAt(50)))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.newUnitGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        ()
    
    override this.processGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, itemIndex: int) : unit =
        base.process_(layerManager)
        let mutable associatedRtsLayer2 : RTSLayer = (box (associatedRtsLayer) :?> RTSLayer)
        let mutable geographicMapCellPositionArea : GeographicMapCellPositionAreaBase = associatedRtsLayer2.geographicMapCellPositionAreaBase
        let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapCellPositionArea.getNextSurroundingGeographicMapCellPosition()
        ignore (this.getHashtable().put(Layer.ID, associatedRtsLayer))
        ignore (this.getHashtable().put(UnitRTSFormInput.DECAL_ID, ((box (rtsPlayerLayerInterface) :?> AdvancedRTSPlayerLayerInterface)).getDecalBasicColor()))
        if this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] = CollidableDestroyableDamageableLayer.getNullInstance() then
            this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] <- this.getInstance(layerManager, item, geographicMapCellPosition)
        else
            let mutable selectedCellPoint : GPoint = geographicMapCellPosition.getPoint()
            let mutable positionedLayer : RTSLayer = (box (this.newUnconstructedRTSLayerInterfaceArray.[itemIndex]) :?> RTSLayer)
            positionedLayer.setPosition(selectedCellPoint.getX(), selectedCellPoint.getY(), positionedLayer.getZP())
            let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (positionedLayer.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
            let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
            positionedLayer.geographicMapCellPositionAreaBase.update(geographicMapInterface)
        let mutable cellPoint : GPoint = geographicMapCellPosition.getMidPoint()
        let mutable rtsLayer : RTSLayer = (box (this.newUnconstructedRTSLayerInterfaceArray.[itemIndex]) :?> RTSLayer)
        rtsLayer.setPosition((cellPoint.getX() - rtsLayer.getHalfWidth()), (cellPoint.getY() - rtsLayer.getHalfHeight()), rtsLayer.getZP())
        this.attemptBuild(associatedRtsLayer2, rtsPlayerLayerInterface, layerManager, (box (rtsLayer) :?> RTSLayer), itemIndex)
        ()
    
    member this.attemptBuild(associatedRtsLayer: RTSLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, layerInterface: RTSLayer, itemIndex: int) : unit =
        let mutable cost : int = layerInterface.getCost()
        let mutable capital : Capital = rtsPlayerLayerInterface.getCapital()
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("Trying to Build: "))
        ignore (stringBuffer.append(layerInterface.getName()))
        ignore (stringBuffer.append(" for: $"))
        ignore (stringBuffer.appendint(cost))
        ignore (stringBuffer.append(" with "))
        ignore (stringBuffer.appendint(capital.getTotalMoney()))
        this.logUtil.putF(stringBuffer.ToString(), this, "attemptBuild")
        if cost <= capital.getTotalMoney() then
            layerInterface.construct(rtsPlayerLayerInterface)
            this.newUnconstructedRTSLayerInterfaceArray.[itemIndex] <- CollidableDestroyableDamageableLayer.getNullInstance()
            ignore (rtsPlayerLayerInterface.add(BuildingSound.getInstance()))
            capital.removeMoney(cost)
            ignore (AssignWaypointsUtil.getInstance().set((box (layerInterface) :?> UnitLayer), (box (associatedRtsLayer) :?> AdvancedRTSGameLayer)))
            layerManager.appendAt(layerInterface, PlayersSingletonFactory.total)
            let mutable advancedRTSPlayerLayerInterface : AdvancedRTSPlayerLayerInterface = (box (rtsPlayerLayerInterface) :?> AdvancedRTSPlayerLayerInterface)
            let mutable advancedPlayerOwnedRTSLayers : AdvancedPlayerOwnedRTSLayers = advancedRTSPlayerLayerInterface.getAdvancedPlayerOwnedRTSLayers()
            advancedPlayerOwnedRTSLayers.addUnit(layerInterface)
            if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                GameNotificationEventHandler.getInstance().fireEvent(this.newUnitGameNotificationEvent)
        else
            ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
            if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                GameNotificationEventHandler.getInstance().fireEvent(this.noMoneyGameNotificationEvent)


