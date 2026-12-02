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
type RTSPlayerGameInput =
    inherit PlayerGameInput
    [<DefaultValue(false)>] val mutable inputProcessorArray : GameInputProcessor[]
    [<DefaultValue(false)>] val mutable removeInputProcessorArray : GameInputProcessor[]
    [<DefaultValue(false)>] val mutable inputList : BasicArrayList
    [<DefaultValue(false)>] val mutable isSingleKeyProcessing : bool
    [<DefaultValue(false)>] val mutable gameCanvas : AllBinaryGameCanvas
    [<DefaultValue(false)>] val mutable motionGestureInputList : BasicArrayList
    [<DefaultValue(false)>] val mutable scrollPlayerGameInput : ScrollMapPlayerGameInput
    [<DefaultValue(false)>] val mutable selectedRTSLayerPlayerGameInput : SelectedRTSLayersPlayerGameInput
    [<DefaultValue(false)>] val mutable towerInfoPaintable : RTSLayerInfoPaintable
    [<DefaultValue(false)>] val mutable rtsPlayerLayerInterface : RTSPlayerLayerInterface
    [<DefaultValue(false)>] val mutable layerPositionFinderInterface : LayerPositionFinderInterface
    [<DefaultValue(false)>] val mutable selectedRtsFormInput : RTSFormInput
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSPlayerGameInput.jclinitDone then
            RTSPlayerGameInput.jclinitDone <- true
            RTSPlayerGameInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSPlayerGameInput() : unit =
        this.inputProcessorArray <- (Array.zeroCreate<GameInputProcessor> (InputFactory.getInstance().MAX))
        this.removeInputProcessorArray <- (Array.zeroCreate<GameInputProcessor> (InputFactory.getInstance().MAX))
        this.isSingleKeyProcessing <- Features.getInstance().isFeature(InputFeatureFactory.getInstance().SINGLE_KEY_REPEAT_PRESS) || Features.getInstance().isFeature(InputFeatureFactory.getInstance().SINGLE_KEY_PRESS)
        this.motionGestureInputList <- (new BasicArrayListD())
        this.selectedRtsFormInput <- NullRTSFormInputFactory.getInstance()
        ()
    
    new (gameCanvas: AllBinaryGameCanvas, inputList: BasicArrayList, playerInputId: int, towerInfoPaintable: RTSLayerInfoPaintable, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerPositionFinderInterface: LayerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface: SelectRTSLayerVisitorFactoryInterface) as this =
        { inherit PlayerGameInput(inputList, (new BasicArrayListD()), playerInputId) }
        then
            this.jfields_RTSPlayerGameInput()
            this.jctor1(gameCanvas, inputList, playerInputId, towerInfoPaintable, rtsPlayerLayerInterface, layerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface)
    member this.jctor1(gameCanvas: AllBinaryGameCanvas, inputList: BasicArrayList, playerInputId: int, towerInfoPaintable: RTSLayerInfoPaintable, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerPositionFinderInterface: LayerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface: SelectRTSLayerVisitorFactoryInterface) : unit =
        ()
        this.initInputProcessors()
        this.gameCanvas <- gameCanvas
        this.inputList <- inputList
        this.towerInfoPaintable <- towerInfoPaintable
        this.rtsPlayerLayerInterface <- rtsPlayerLayerInterface
        this.selectedRTSLayerPlayerGameInput <- (new SelectedRTSLayersPlayerGameInput(this.getRTSLayerInfoPaintable(), this.getRtsPlayerLayerInterface(), this.inputList, playerInputId, selectRTSLayerVisitorFactoryInterface))
        if not (JR.same(this.rtsPlayerLayerInterface, NullRTSLayer.NULL_RTS_LAYER)) then
            this.setSelectedRtsFormInput(this.rtsPlayerLayerInterface.getRTSFormInput())
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.gameCanvas.getLayerManager()) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.scrollPlayerGameInput <- (new ScrollMapPlayerGameInput(geographicMapInterface, this.inputList, playerInputId))
        this.layerPositionFinderInterface <- layerPositionFinderInterface
        ()
    
    abstract setAllBinaryGameLayerManager : allBinaryGameLayerManager: AllBinaryGameLayerManager -> unit
    default this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        this.selectedRTSLayerPlayerGameInput.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        if not (JR.same(this.selectedRtsFormInput, NullRTSFormInputFactory.getInstance())) then
            this.selectedRtsFormInput.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
    
    abstract onDisplayChangeEvent : displayChangeEvent: DisplayChangeEvent -> unit
    default this.onDisplayChangeEvent(displayChangeEvent: DisplayChangeEvent) : unit =
        try
            this.logUtil.putF(this.commonStrings.START, this, "onDisplayChangeEvent")
            this.getRTSLayerInfoPaintable().update()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, "onDisplayChangeEvent", e)
            | _ -> reraise ()
    
    abstract left : unit -> unit
    default this.left() : unit =
        ignore (this.rtsPlayerLayerInterface.getCurrentScrollSelectionForm().processInputKey(Canvas.LEFT))
        ()
    
    abstract right : unit -> unit
    default this.right() : unit =
        ignore (this.rtsPlayerLayerInterface.getCurrentScrollSelectionForm().processInputKey(Canvas.RIGHT))
        ()
    
    abstract initInputProcessors : unit -> unit
    default this.initInputProcessors() : unit =
        this.inputProcessorArray.[Canvas.LEFT] <- (new RTSPlayerLeftGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.KEY_NUM0] <- this.inputProcessorArray.[Canvas.LEFT]
        this.inputProcessorArray.[Canvas.RIGHT] <- (new RTSPlayerRightGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.KEY_POUND] <- this.inputProcessorArray.[Canvas.RIGHT]
        this.removeInputProcessorArray.[Canvas.KEY_NUM1] <- (new RTSPlayerFireGameInputProcessor(this))
        this.removeInputProcessorArray.[Canvas.KEY_NUM3] <- this.removeInputProcessorArray.[Canvas.KEY_NUM1]
        this.removeInputProcessorArray.[Canvas.KEY_NUM3] <- this.removeInputProcessorArray.[Canvas.KEY_NUM1]
        this.removeInputProcessorArray.[Canvas.LEFT] <- this.removeInputProcessorArray.[Canvas.KEY_NUM1]
        this.removeInputProcessorArray.[Canvas.RIGHT] <- this.removeInputProcessorArray.[Canvas.KEY_NUM1]
        this.removeInputProcessorArray.[Canvas.KEY_NUM0] <- this.removeInputProcessorArray.[Canvas.KEY_NUM1]
        this.removeInputProcessorArray.[Canvas.KEY_POUND] <- this.removeInputProcessorArray.[Canvas.KEY_NUM1]
        GameInputProcessorUtil.init(this.inputProcessorArray)
        GameInputProcessorUtil.init(this.removeInputProcessorArray)
        ()
    
    abstract processInput : layerManager: AllBinaryLayerManager -> unit
    default this.processInput(layerManager: AllBinaryLayerManager) : unit =
        try
            this.processMotionInput(layerManager)
            let mutable size : int = this.inputList.size()
            let mutable key : int = 0
            let mutable index : int = 0
            while index < size do
                let mutable gameKeyEvent : GameKeyEvent = (box (this.inputList.get(index)) :?> GameKeyEvent)
                key <- gameKeyEvent.getKey()
                ignore (this.getScrollPlayerGameInput().processInputKey(key))
                ignore (this.getSelectedBuildingPlayerGameInput().processInputKey(key))
                this.inputProcessorArray.[key].processEvent(layerManager, gameKeyEvent)
                this.removeInputProcessorArray.[key].processEvent(layerManager, gameKeyEvent)
                index <- index + 1
            if this.isIsSingleKeyProcessing() then
                this.clear()
            else
                this.update()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.gameInputStrings.PROCESS_INPUT, e)
            | _ -> reraise ()
    
    abstract processMotionInput : layerManager: AllBinaryLayerManager -> unit
    default this.processMotionInput(layerManager: AllBinaryLayerManager) : unit =
        ()
    
    abstract select_ : motionGestureEvent: MotionGestureEvent -> unit
    default this.select_(motionGestureEvent: MotionGestureEvent) : unit =
        let mutable point : GPoint = motionGestureEvent.getCurrentPoint()
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.gameCanvas.getLayerManager()) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable x : int = point.getX() + allBinaryTiledLayer.getXP()
        let mutable y : int = point.getY() + allBinaryTiledLayer.getYP()
        let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow(x, y)
        if not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            ignore (SecondaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance()))
            let mutable layer : AllBinaryLayer = this.layerPositionFinderInterface.getLayerInterface(geographicMapCellPosition)
            if (JR.same(layer, AllBinaryLayer.NULL_ALLBINARY_LAYER)) then
                layer <- CollidableDestroyableDamageableLayer.getNullInstance()
            else
                geographicMapCellPosition <- geographicMapInterface.getCellPositionAtXY(layer.getXP(), layer.getYP())
            let mutable foundRTSLayer : CollidableDestroyableDamageableLayer = (box (layer) :?> CollidableDestroyableDamageableLayer)
            this.setSelectedRTSLayer(foundRTSLayer, geographicMapCellPosition)
        else
            let mutable commonLabels : CommonLabels = CommonLabels.getInstance()
            this.logUtil.putF((new StringMaker()).append("Off Of Map -").append(commonLabels.WIDTH_LABEL).appendint(allBinaryTiledLayer.getWidth()).append(commonLabels.HEIGHT_LABEL).appendint(allBinaryTiledLayer.getHeight()).ToString(), this, "select")
    
    abstract setSelectedRTSLayer : rtsLayer: CollidableDestroyableDamageableLayer * geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setSelectedRTSLayer(rtsLayer: CollidableDestroyableDamageableLayer, geographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(rtsLayer)
        ()
    
    abstract paint : graphics: Graphics -> unit
    default this.paint(graphics: Graphics) : unit =
        let mutable geographicMapCellPosition : GeographicMapCellPosition = this.getSelectedRtsFormInput().getSelectedGeographicCellPosition()
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.gameCanvas.getLayerManager()) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        graphics.setColor(BasicColorFactory.getInstance().GREEN.intValue())
        let mutable list_ : BasicArrayList = this.getSelectedBuildingPlayerGameInput().getPaintSelectedRTSLayersList()
        let mutable width : int = 0
        let mutable height : int = 0
        if list_.size() > 0 then
            let mutable index : int = list_.size() - 1
            while index >= 0 do
                let mutable rtsLayer : RTSLayer = (box (list_.get(index)) :?> RTSLayer)
                width <- rtsLayer.getWidth()
                height <- rtsLayer.getHeight()
                graphics.drawRect((rtsLayer.getXP() - allBinaryTiledLayer.getXP()), (rtsLayer.getYP() - allBinaryTiledLayer.getYP()), width, height)
                index <- index - 1
        elif not (JR.same(geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            let mutable point : GPoint = geographicMapCellPosition.getPoint()
            width <- allBinaryTiledLayer.getCellWidth()
            height <- allBinaryTiledLayer.getCellHeight()
            graphics.drawRect((point.getX() - allBinaryTiledLayer.getXP()), (point.getY() - allBinaryTiledLayer.getYP()), width, height)
    
    abstract updatePaintable : unit -> unit
    default this.updatePaintable() : unit =
        ()
    
    abstract getSelectedBuildingPlayerGameInput : unit -> SelectedRTSLayersPlayerGameInput
    default this.getSelectedBuildingPlayerGameInput() : SelectedRTSLayersPlayerGameInput =
        this.selectedRTSLayerPlayerGameInput
    
    abstract getSelectedRtsFormInput : unit -> RTSFormInput
    default this.getSelectedRtsFormInput() : RTSFormInput =
        this.selectedRtsFormInput
    
    abstract setSelectedRtsFormInput : selectedRtsFormInput: RTSFormInput -> unit
    default this.setSelectedRtsFormInput(selectedRtsFormInput: RTSFormInput) : unit =
        this.logUtil.putF((new StringMaker()).append("RTSFormInput: ").append(StringUtil.getInstance().toString(selectedRtsFormInput)).ToString(), this, "setSelectedRtsFormInput")
        this.selectedRtsFormInput <- selectedRtsFormInput
    
    abstract getRtsPlayerLayerInterface : unit -> RTSPlayerLayerInterface
    default this.getRtsPlayerLayerInterface() : RTSPlayerLayerInterface =
        this.rtsPlayerLayerInterface
    
    abstract getRTSLayerInfoPaintable : unit -> RTSLayerInfoPaintable
    default this.getRTSLayerInfoPaintable() : RTSLayerInfoPaintable =
        this.towerInfoPaintable
    
    abstract getMotionGestureInputList : unit -> BasicArrayList
    default this.getMotionGestureInputList() : BasicArrayList =
        this.motionGestureInputList
    
    abstract getGameCanvas : unit -> AllBinaryGameCanvas
    default this.getGameCanvas() : AllBinaryGameCanvas =
        this.gameCanvas
    
    abstract isIsSingleKeyProcessing : unit -> bool
    default this.isIsSingleKeyProcessing() : bool =
        this.isSingleKeyProcessing
    
    abstract getScrollPlayerGameInput : unit -> ScrollMapPlayerGameInput
    default this.getScrollPlayerGameInput() : ScrollMapPlayerGameInput =
        this.scrollPlayerGameInput


