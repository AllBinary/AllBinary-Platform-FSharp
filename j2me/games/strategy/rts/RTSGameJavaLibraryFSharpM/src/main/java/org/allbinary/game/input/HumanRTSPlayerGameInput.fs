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
type HumanRTSPlayerGameInput =
    inherit RTSPlayerGameInput
    [<DefaultValue(false)>] val mutable isDragging : bool
    [<DefaultValue(false)>] val mutable gameStateFactory : GameStateFactory
    [<DefaultValue(false)>] val mutable rectangleCollisionUtil : RectangleCollisionUtil
    [<DefaultValue(false)>] val mutable touchMotionGestureFactory : TouchMotionGestureFactory
    [<DefaultValue(false)>] val mutable PRESSED : MotionGestureInput
    [<DefaultValue(false)>] val mutable RELEASED : MotionGestureInput
    [<DefaultValue(false)>] val mutable touchButtonsBuilderFactory : TouchButtonsBuilderFactory
    [<DefaultValue(false)>] val mutable notYoursGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable selectedRtsLayer : CollidableDestroyableDamageableLayer
    [<DefaultValue(false)>] val mutable startPoint : GPoint
    [<DefaultValue(false)>] val mutable endPoint : GPoint
    [<DefaultValue(false)>] val mutable POSSIBLE : string
    [<DefaultValue(false)>] val mutable AT : string
    [<DefaultValue(false)>] val mutable METHOD : string
    [<DefaultValue(false)>] val mutable ADDING : string
    [<DefaultValue(false)>] val mutable SPACE : string
    [<DefaultValue(false)>] val mutable multiSelectPaintable : MultiSelectPaintable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not HumanRTSPlayerGameInput.jclinitDone then
            HumanRTSPlayerGameInput.jclinitDone <- true
            HumanRTSPlayerGameInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_HumanRTSPlayerGameInput() : unit =
        this.isDragging <- false
        this.gameStateFactory <- GameStateFactory.getInstance()
        this.rectangleCollisionUtil <- RectangleCollisionUtil.getInstance()
        this.touchMotionGestureFactory <- TouchMotionGestureFactory.getInstance()
        this.PRESSED <- this.touchMotionGestureFactory.PRESSED
        this.RELEASED <- this.touchMotionGestureFactory.RELEASED
        this.selectedRtsLayer <- CollidableDestroyableDamageableLayer.getNullInstance()
        this.startPoint <- PointFactory.getInstance().ZERO_ZERO
        this.endPoint <- PointFactory.getInstance().ZERO_ZERO
        this.POSSIBLE <- "Possible: "
        this.AT <- "At: "
        this.METHOD <- "makeSelection"
        this.ADDING <- "Adding: "
        this.SPACE <- CommonSeps.getInstance().SPACE
        this.multiSelectPaintable <- (new MultiSelectPaintable())
        ()
    
    new (gameCanvas: AllBinaryGameCanvas, inputList: BasicArrayList, playerInputId: int, towerInfoPaintable: RTSLayerInfoPaintable, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerPositionFinderInterface: LayerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface: SelectRTSLayerVisitorFactoryInterface, touchButtonsBuilderFactory: TouchButtonsBuilderFactory) as this =
        { inherit RTSPlayerGameInput(gameCanvas, inputList, playerInputId, towerInfoPaintable, rtsPlayerLayerInterface, layerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface) }
        then
            this.jfields_HumanRTSPlayerGameInput()
            this.jctor1(gameCanvas, inputList, playerInputId, towerInfoPaintable, rtsPlayerLayerInterface, layerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface, touchButtonsBuilderFactory)
    member this.jctor1(gameCanvas: AllBinaryGameCanvas, inputList: BasicArrayList, playerInputId: int, towerInfoPaintable: RTSLayerInfoPaintable, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerPositionFinderInterface: LayerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface: SelectRTSLayerVisitorFactoryInterface, touchButtonsBuilderFactory: TouchButtonsBuilderFactory) : unit =
        ()
        this.touchButtonsBuilderFactory <- touchButtonsBuilderFactory
        let mutable basicColorFactory : BasicColorFactory = BasicColorFactory.getInstance()
        this.notYoursGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NOT_YOURS, SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        BasicMotionGesturesHandler.getInstance().addListenerInterface(this)
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.notYoursGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        ()
    
    member this.processDraggingMotionInput(layerManager: AllBinaryLayerManager) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable motionGestureEvent : MotionGestureEvent = (box (this.getMotionGestureInputList().get((this.getMotionGestureInputList().size() - 1))) :?> MotionGestureEvent)
        let mutable motionGestureInput : MotionGestureInput = motionGestureEvent.getMotionGesture()
        let mutable rtsFormInput : RTSFormInput = this.getSelectedRtsFormInput()
        if (JR.same(motionGestureInput, this.PRESSED)) then
            let mutable point : GPoint = motionGestureEvent.getCurrentPoint()
            if this.getRtsPlayerLayerInterface().getCurrentScrollSelectionForm().isInForm(point) then
                this.isDragging <- rtsFormInput.processSticky(this.getSelectedRtsLayer(), this.getRtsPlayerLayerInterface(), layerManager, point)
        elif (JR.same(motionGestureInput, this.RELEASED)) then
            let mutable point : GPoint = motionGestureEvent.getCurrentPoint()
            if this.getRtsPlayerLayerInterface().getCurrentScrollSelectionForm().isInForm(point) then
                rtsFormInput.processAtPoint(this.getSelectedRtsLayer(), this.getRtsPlayerLayerInterface(), layerManager, point)
            elif rtsFormInput.isStickyItemSelected() then
                let mutable previousRtsFormInput : RTSFormInput = rtsFormInput
                this.select_(motionGestureEvent)
                this.getSelectedBuildingPlayerGameInput().selectAllPreselected()
                previousRtsFormInput.processAtPoint(this.getSelectedRtsLayer(), this.getRtsPlayerLayerInterface(), layerManager, point)
                this.getSelectedBuildingPlayerGameInput().deselectAllPreselected()
            else
                this.select_(motionGestureEvent)
            rtsFormInput.setStickyItemSelected(false)
            rtsFormInput.setSelectedStickyItem(ABCustomItem.getNullInstance())
            rtsFormInput.setSelectedStickyItemIndex(-1)
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    member this.makeSelection() : unit =
        let mutable rtsLayerList : BasicArrayList = this.getRtsPlayerLayerInterface().getPlayerOwnedRTSLayers().rtsLayerList
        let mutable rectX1 : int = this.startPoint.getX()
        let mutable rectY1 : int = this.startPoint.getY()
        let mutable rectX2 : int = this.endPoint.getX()
        let mutable rectY2 : int = this.endPoint.getY()
        if rectX1 > rectX2 then
            rectX2 <- rectX1
            rectX1 <- this.endPoint.getX()
        if rectY1 > rectY2 then
            rectY2 <- rectY1
            rectY1 <- this.endPoint.getY()
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(this.AT))
        ignore (stringBuffer.appendint(rectX1))
        ignore (stringBuffer.append(this.SPACE))
        ignore (stringBuffer.appendint(rectY1))
        ignore (stringBuffer.append(this.SPACE))
        ignore (stringBuffer.appendint(rectX2))
        ignore (stringBuffer.append(this.SPACE))
        ignore (stringBuffer.appendint(rectY2))
        this.logUtil.putF(stringBuffer.ToString(), this, this.METHOD)
        let mutable rtsLayer : RTSLayer = null
        let mutable index : int = rtsLayerList.size() - 1
        while index >= 0 do
            rtsLayer <- (box (rtsLayerList.get(index)) :?> RTSLayer)
            ignore (stringBuffer.delete(0, stringBuffer.length()))
            let mutable viewPosition : ViewPositionBase = rtsLayer.getViewPosition()
            ignore (stringBuffer.append(this.POSSIBLE))
            ignore (stringBuffer.append(rtsLayer.getName()))
            ignore (stringBuffer.append(this.SPACE))
            ignore (stringBuffer.append(this.AT))
            ignore (stringBuffer.appendint((viewPosition.getX() + rtsLayer.getHalfWidth())))
            ignore (stringBuffer.append(this.SPACE))
            ignore (stringBuffer.appendint((viewPosition.getY() + rtsLayer.getHalfHeight())))
            this.logUtil.putF(stringBuffer.ToString(), this, this.METHOD)
            if this.rectangleCollisionUtil.isInside(rectX1, rectY1, rectX2, rectY2, (viewPosition.getX() + rtsLayer.getHalfWidth()), (viewPosition.getY() + rtsLayer.getHalfHeight())) then
                this.logUtil.putF((new StringMaker()).append(this.ADDING).append(rtsLayer.getName()).ToString(), this, this.METHOD)
                rtsLayer.select_()
                this.getSelectedBuildingPlayerGameInput().addSelectedRTSLayer(rtsLayer)
            index <- index - 1
        let mutable gameLayer : CollidableDestroyableDamageableLayer = this.getSelectedBuildingPlayerGameInput().getLastSelectedRtsLayer()
        if not (JR.same(gameLayer, CollidableDestroyableDamageableLayer.getNullInstance())) then
            let mutable lastRTSLayer : RTSLayer = (box (gameLayer) :?> RTSLayer)
            if not (JR.same(lastRTSLayer.getScrollSelectionForm(), ScrollSelectionForm.getNullScrollSelectionForm())) then
                this.updateForm(lastRTSLayer.getScrollSelectionForm(), lastRTSLayer.getRTSFormInput())
                this.setSelectedRtsLayer(lastRTSLayer)
        this.updatePaintable()
        ()
    
    member this.processSelectionBoxMotionInput(layerManager: AllBinaryLayerManager) : unit =
        let mutable index : int = this.getMotionGestureInputList().size() - 1
        while index >= 0 do
            let mutable motionGestureEvent : MotionGestureEvent = (box (this.getMotionGestureInputList().get(index)) :?> MotionGestureEvent)
            let mutable motionGestureInput : MotionGestureInput = motionGestureEvent.getMotionGesture()
            let mutable point : GPoint = motionGestureEvent.getCurrentPoint()
            if (JR.same(motionGestureInput, this.touchMotionGestureFactory.PRESSED)) then
                this.startPoint <- point
                this.endPoint <- point
            elif (JR.same(motionGestureInput, this.touchMotionGestureFactory.RELEASED)) then
                this.endPoint <- point
                this.makeSelection()
                this.startPoint <- PointFactory.getInstance().ZERO_ZERO
                this.endPoint <- PointFactory.getInstance().ZERO_ZERO
            else
                this.endPoint <- point
            index <- index - 1
    
    override this.processMotionInput(layerManager: AllBinaryLayerManager) : unit =
        if this.getMotionGestureInputList().size() > 0 then
            let mutable endDrag : bool = this.processDraggingMotionInput(layerManager)
            if not (this.isDragging) then
                this.processSelectionBoxMotionInput(layerManager)
            if endDrag then
                this.isDragging <- false
        this.getMotionGestureInputList().clear()
        ()
    
    override this.setSelectedRtsFormInput(selectedRtsFormInput: RTSFormInput) : unit =
        let mutable logUtil : LogUtil = LogUtil.getInstance()
        this.logUtil.putF((new StringMaker()).append(CommonLabels.getInstance().START).append(StringUtil.getInstance().toString(selectedRtsFormInput)).ToString(), this, "setSelectedRtsFormInput")
        base.setSelectedRtsFormInput(selectedRtsFormInput)
        this.setSelectedRtsLayer(CollidableDestroyableDamageableLayer.getNullInstance())
        ()
    
    member this.updateFormForLayer(rtsLayer: RTSLayer) : unit =
        let mutable scrollSelectionForm : ScrollSelectionForm = rtsLayer.getScrollSelectionForm()
        if (not (JR.same(scrollSelectionForm, ScrollSelectionForm.getNullScrollSelectionForm()))) && (this.getRtsPlayerLayerInterface().getGroupInterface().[0] = rtsLayer.getGroupInterface().[0]) then
            this.updateForm(scrollSelectionForm, rtsLayer.getRTSFormInput())
            this.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
            this.setSelectedRtsLayer(rtsLayer)
        else
            this.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(this.getRtsPlayerLayerInterface().getBuildingScrollSelectionForm())
            this.setSelectedRtsFormInput(this.getRtsPlayerLayerInterface().getRTSFormInput())
            this.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
    
    member this.updateForm(scrollSelectionForm: ScrollSelectionForm, rtfFormInput: RTSFormInput) : unit =
        this.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(scrollSelectionForm)
        this.setSelectedRtsFormInput(rtfFormInput)
        ()
    
    override this.setSelectedRTSLayer(rtSLayer: CollidableDestroyableDamageableLayer, geographicMapCellPosition: GeographicMapCellPosition) : unit =
        let mutable jflow = 0
        if (not (JR.same(rtSLayer, CollidableDestroyableDamageableLayer.getNullInstance()))) && (this.getRtsPlayerLayerInterface().getGroupInterface().[0] <> rtSLayer.getGroupInterface().[0]) then
            ignore (this.getRtsPlayerLayerInterface().add(ErrorSound.getInstance()))
            GameNotificationEventHandler.getInstance().fireEvent(this.notYoursGameNotificationEvent)
            jflow <- 1
        if jflow = 0 then
            let mutable gameCanvas : AllBinaryGameCanvas = this.getGameCanvas()
            if not (JR.same(rtSLayer, CollidableDestroyableDamageableLayer.getNullInstance())) then
                ignore (this.getRtsPlayerLayerInterface().add(SelectBuildingSound.getInstance()))
                let mutable rtsLayer : RTSLayer = (box (rtSLayer) :?> RTSLayer)
                rtsLayer.select_()
                this.updateFormForLayer(rtsLayer)
                if (JR.same(gameCanvas.getGameState(), this.gameStateFactory.PLAYING_GAME_STATE)) then
                    if rtsLayer.isSelfUpgradeable() then
                        gameCanvas.updateCurrentTouchInputFactory((new RTSTouchButtonsBuilder()))
                    else
                        gameCanvas.updateCurrentTouchInputFactory((new NoBuildingSelectedTouchButtonsBuilder()))
                else
                    let mutable endLevelTouchButtonsBuilder : EndLevelTouchButtonsBuilder = (new EndLevelTouchButtonsBuilder())
                    if not (JR.same(this.touchButtonsBuilderFactory, null)) then
                        ignore (endLevelTouchButtonsBuilder.add(this.touchButtonsBuilderFactory.getInstance()))
                    gameCanvas.updateCurrentTouchInputFactory(endLevelTouchButtonsBuilder)
            else
                this.logUtil.putF("Set Player Default Form", this, "setSelectedRTSLayer")
                this.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(this.getRtsPlayerLayerInterface().getBuildingScrollSelectionForm())
                this.setSelectedRtsFormInput(this.getRtsPlayerLayerInterface().getRTSFormInput())
                this.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
                if (JR.same(gameCanvas.getGameState(), this.gameStateFactory.PLAYING_GAME_STATE)) then
                    gameCanvas.updateCurrentTouchInputFactory((new NoBuildingSelectedTouchButtonsBuilder()))
                else
                    let mutable endLevelNoBuildingSelectedTouchButtonsBuilder : EndLevelNoBuildingSelectedTouchButtonsBuilder = (new EndLevelNoBuildingSelectedTouchButtonsBuilder())
                    if not (JR.same(this.touchButtonsBuilderFactory, null)) then
                        ignore (endLevelNoBuildingSelectedTouchButtonsBuilder.add(this.touchButtonsBuilderFactory.getInstance()))
                    gameCanvas.updateCurrentTouchInputFactory(endLevelNoBuildingSelectedTouchButtonsBuilder)
            this.getSelectedRtsFormInput().setSelectedGeographicCellPosition(geographicMapCellPosition)
            this.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(rtSLayer)
            this.updatePaintable()
        ()
    
    override this.updatePaintable() : unit =
        let mutable list_ : BasicArrayList = this.getSelectedBuildingPlayerGameInput().getSelectedBasicArrayList()
        if list_.size() > 1 then
            let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.getGameCanvas()) :?> GeographicMapCompositeInterface)
            let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
            this.multiSelectPaintable.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
            this.multiSelectPaintable.update(list_)
            this.getRTSLayerInfoPaintable().updateRTSLayerInfoSelection(this.multiSelectPaintable)
        elif list_.size() = 1 then
            let mutable rtsLayer : RTSLayer = (box (list_.get(0)) :?> RTSLayer)
            this.getRTSLayerInfoPaintable().updateRTSLayerInfoSelection(rtsLayer.createHudPaintable())
        else
            this.getRTSLayerInfoPaintable().updateRTSLayerInfoInit(NullInitUpdatePaintable.getInstance())
    
    override this.paint(graphics: Graphics) : unit =
        base.paint(graphics)
        if (not (JR.same(this.startPoint, PointFactory.getInstance().ZERO_ZERO))) && (not (JR.same(this.endPoint, PointFactory.getInstance().ZERO_ZERO))) then
            graphics.setColor(BasicColorFactory.getInstance().RED.intValue())
            let mutable rectX1 : int = this.startPoint.getX()
            let mutable rectY1 : int = this.startPoint.getY()
            let mutable rectX2 : int = this.endPoint.getX()
            let mutable rectY2 : int = this.endPoint.getY()
            if rectX1 > rectX2 then
                rectX2 <- rectX1
                rectX1 <- this.endPoint.getX()
            if rectY1 > rectY2 then
                rectY2 <- rectY1
                rectY1 <- this.endPoint.getY()
            graphics.drawRect(rectX1, rectY1, (rectX2 - rectX1), (rectY2 - rectY1))
    
    abstract onMotionGestureEvent : motionGestureEvent: MotionGestureEvent -> unit
    default this.onMotionGestureEvent(motionGestureEvent: MotionGestureEvent) : unit =
        ignore (this.getMotionGestureInputList().add(motionGestureEvent))
        ()
    
    abstract onScrolledMotionGestureEvent : motionGestureEvent: MotionGestureEvent -> unit
    default this.onScrolledMotionGestureEvent(motionGestureEvent: MotionGestureEvent) : unit =
        ()
    
    member this.getSelectedRtsLayer() : CollidableDestroyableDamageableLayer =
        this.selectedRtsLayer
    
    member this.setSelectedRtsLayer(selectedRtsLayer: CollidableDestroyableDamageableLayer) : unit =
        this.selectedRtsLayer <- selectedRtsLayer
    interface BaseMotionGestureEventListener with
        member this.onMotionGestureEvent(jp0: MotionGestureEvent) : unit = this.onMotionGestureEvent(jp0)
        member this.onScrolledMotionGestureEvent(jp0: MotionGestureEvent) : unit = this.onScrolledMotionGestureEvent(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


