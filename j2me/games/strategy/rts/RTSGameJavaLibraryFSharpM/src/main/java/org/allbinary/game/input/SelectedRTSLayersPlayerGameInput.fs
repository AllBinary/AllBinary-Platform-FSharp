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
type SelectedRTSLayersPlayerGameInput =
    inherit PlayerGameInput
    [<DefaultValue(false)>] val mutable inputProcessorArray : GameInputProcessor[]
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable isSingleKeyProcessing : bool
    [<DefaultValue(false)>] val mutable selectedRTSLayersList : BasicArrayList
    [<DefaultValue(false)>] val mutable preSelectedRTSLayersList : BasicArrayList
    [<DefaultValue(false)>] val mutable paintSelectedRTSLayersList : BasicArrayList
    [<DefaultValue(false)>] val mutable rtsPlayerLayerInterface : RTSPlayerLayerInterface
    [<DefaultValue(false)>] val mutable selectRTSLayerVisitorInterface : Visitor
    [<DefaultValue(false)>] val mutable upgradeGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable noMoneyGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] val mutable downgradeGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectedRTSLayersPlayerGameInput.jclinitDone then
            SelectedRTSLayersPlayerGameInput.jclinitDone <- true
            SelectedRTSLayersPlayerGameInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_SelectedRTSLayersPlayerGameInput() : unit =
        this.inputProcessorArray <- (Array.zeroCreate<GameInputProcessor> (InputFactory.getInstance().MAX))
        this.isSingleKeyProcessing <- Features.getInstance().isFeature(InputFeatureFactory.getInstance().SINGLE_KEY_REPEAT_PRESS) || Features.getInstance().isFeature(InputFeatureFactory.getInstance().SINGLE_KEY_PRESS)
        this.selectedRTSLayersList <- (new BasicArrayListD())
        this.preSelectedRTSLayersList <- (new BasicArrayListD())
        this.paintSelectedRTSLayersList <- BasicArrayListUtil.getInstance().getImmutableInstance()
        ()
    
    new (towerInfoPaintable: RTSLayerInfoPaintable, rtsPlayerLayerInterface: RTSPlayerLayerInterface, list_: BasicArrayList, playerInputId: int, selectRTSLayerVisitorFactoryInterface: SelectRTSLayerVisitorFactoryInterface) as this =
        { inherit PlayerGameInput(list_, (new BasicArrayListD()), playerInputId) }
        then
            this.jfields_SelectedRTSLayersPlayerGameInput()
            this.jctor1(towerInfoPaintable, rtsPlayerLayerInterface, list_, playerInputId, selectRTSLayerVisitorFactoryInterface)
    member this.jctor1(towerInfoPaintable: RTSLayerInfoPaintable, rtsPlayerLayerInterface: RTSPlayerLayerInterface, list_: BasicArrayList, playerInputId: int, selectRTSLayerVisitorFactoryInterface: SelectRTSLayerVisitorFactoryInterface) : unit =
        ()
        this.initInputProcessors()
        this.rtsPlayerLayerInterface <- rtsPlayerLayerInterface
        this.list <- list_
        this.selectRTSLayerVisitorInterface <- selectRTSLayerVisitorFactoryInterface.create(this)
        let mutable smallIntegerSingletonFactory : SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        let mutable basicColorFactory : BasicColorFactory = BasicColorFactory.getInstance()
        this.upgradeGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().UPGRADE, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.noMoneyGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NO_MONEY, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        this.downgradeGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().DOWNGRADE, smallIntegerSingletonFactory.getAt(2), basicColorFactory.PINK, BooleanFactory.getInstance().FALSE))
        ()
    
    abstract setAllBinaryGameLayerManager : allBinaryGameLayerManager: AllBinaryGameLayerManager -> unit
    default this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.upgradeGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        this.downgradeGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        ()
    
    abstract isSelected : rtsLayer: RTSLayer -> bool
    default this.isSelected(rtsLayer: RTSLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.selectedRTSLayersList.contains(rtsLayer) then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract upgrade : unit -> unit
    default this.upgrade() : unit =
        let mutable anyChanged : bool = false
        let mutable index : int = this.selectedRTSLayersList.size() - 1
        while index >= 0 do
            let mutable rtsLayer : RTSLayer = (box (this.selectedRTSLayersList.get(index)) :?> RTSLayer)
            if rtsLayer.isUpgradeable() then
                let mutable capital : Capital = this.rtsPlayerLayerInterface.getCapital()
                let mutable upgradeCost : int = rtsLayer.getUpgradeCost()
                if upgradeCost <= capital.getTotalMoney() then
                    anyChanged <- true
                    ignore (this.rtsPlayerLayerInterface.add(UpgradeSound.getInstance()))
                    rtsLayer.upgrade()
                    capital.removeMoney(upgradeCost)
                    if not (this.rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                        GameNotificationEventHandler.getInstance().fireEvent(this.upgradeGameNotificationEvent)
                else
                    ignore (this.rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                    if not (this.rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                        GameNotificationEventHandler.getInstance().fireEvent(this.noMoneyGameNotificationEvent)
            index <- index - 1
        if anyChanged then
            let mutable rtsPlayerGameInput : RTSPlayerGameInput = ((box (this.rtsPlayerLayerInterface.getPlayerGameInput()) :?> RTSPlayerGameInput))
            rtsPlayerGameInput.updatePaintable()
    
    abstract downgrade : unit -> unit
    default this.downgrade() : unit =
        let mutable anyChanged : bool = false
        let mutable index : int = this.selectedRTSLayersList.size()
        while ((index <- index - 1; index)) >= 0 do
            let mutable rtsLayer : RTSLayer = (box (this.selectedRTSLayersList.get(index)) :?> RTSLayer)
            if rtsLayer.isDowngradeable() then
                anyChanged <- true
                ignore (this.rtsPlayerLayerInterface.add(DowngradeSound.getInstance()))
                let mutable downgradeCost : int = rtsLayer.getDowngradeCost()
                rtsLayer.downgrade()
                let mutable capital : Capital = this.rtsPlayerLayerInterface.getCapital()
                capital.addMoney(downgradeCost)
                if not (this.rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                    GameNotificationEventHandler.getInstance().fireEvent(this.downgradeGameNotificationEvent)
        if anyChanged then
            let mutable rtsPlayerGameInput : RTSPlayerGameInput = ((box (this.rtsPlayerLayerInterface.getPlayerGameInput()) :?> RTSPlayerGameInput))
            rtsPlayerGameInput.updatePaintable()
    
    abstract initInputProcessors : unit -> unit
    default this.initInputProcessors() : unit =
        this.inputProcessorArray.[Canvas.KEY_NUM1] <- (new SelectedRTSLayersPlayerUpgradeGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.KEY_NUM3] <- (new SelectedRTSLayersPlayerDowngradeGameInputProcessor(this))
        GameInputProcessorUtil.init(this.inputProcessorArray)
        ()
    
    abstract processInputKey : key: int -> unit
    default this.processInputKey(key: int) : unit =
        if not (JR.same(this.selectedRTSLayersList, null)) then
            this.inputProcessorArray.[key].processEvent(AllBinaryGameLayerManager.getNullInstance(), GameKeyEvent.NONE)
    
    abstract processInput : layerManager: AllBinaryLayerManager -> unit
    default this.processInput(layerManager: AllBinaryLayerManager) : unit =
        try
            let mutable size : int = this.list.size()
            let mutable key : int = 0
            let mutable index : int = 0
            while index < size do
                let mutable gameKeyEvent : GameKeyEvent = (box (this.list.get(index)) :?> GameKeyEvent)
                key <- gameKeyEvent.getKey()
                this.processInputKey(key)
                index <- index + 1
            if this.isSingleKeyProcessing then
                this.clear()
            else
                this.update()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.gameInputStrings.PROCESS_INPUT, e)
            | _ -> reraise ()
    
    abstract getSelectedBasicArrayList : unit -> BasicArrayList
    default this.getSelectedBasicArrayList() : BasicArrayList =
        this.selectedRTSLayersList
    
    abstract addSelectedRTSLayer : selectedLayer: RTSLayer -> unit
    default this.addSelectedRTSLayer(selectedLayer: RTSLayer) : unit =
        this.paintSelectedRTSLayersList <- BasicArrayListUtil.getInstance().getImmutableInstance()
        if (JR.same(selectedLayer, CollidableDestroyableDamageableLayer.getNullInstance())) then
            this.deselectAll()
            this.selectedRTSLayersList.clear()
        else
            if not (this.selectedRTSLayersList.contains(selectedLayer)) then
                ignore (this.selectedRTSLayersList.add(selectedLayer))
        this.paintSelectedRTSLayersList <- this.selectedRTSLayersList
    
    abstract setSelectedRTSLayer : selectedLayer: CollidableDestroyableDamageableLayer -> unit
    default this.setSelectedRTSLayer(selectedLayer: CollidableDestroyableDamageableLayer) : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("Selected Layer: "))
        if not (JR.same(selectedLayer, null)) then
            ignore (stringBuffer.append(selectedLayer.getName()))
        this.logUtil.putF(stringBuffer.ToString(), this, "setSelectedRTSLayer")
        this.paintSelectedRTSLayersList <- BasicArrayListUtil.getInstance().getImmutableInstance()
        ignore (this.selectRTSLayerVisitorInterface.visit(selectedLayer))
        this.deselectAll()
        if this.selectedRTSLayersList.size() > 0 then
            this.getPreSelectedRTSLayersList().clear()
            let mutable tempList : BasicArrayList = this.getPreSelectedRTSLayersList()
            this.preSelectedRTSLayersList <- this.selectedRTSLayersList
            this.selectedRTSLayersList <- tempList
            this.logUtil.putF((new StringMaker()).append("Preselected: ").append(this.preSelectedRTSLayersList.ToString()).ToString(), this, "setSelectedRTSLayer")
        if not (JR.same(selectedLayer, CollidableDestroyableDamageableLayer.getNullInstance())) then
            ignore (this.selectedRTSLayersList.add(selectedLayer))
        this.paintSelectedRTSLayersList <- this.selectedRTSLayersList
    
    abstract getLastSelectedRtsLayer : unit -> CollidableDestroyableDamageableLayer
    default this.getLastSelectedRtsLayer() : CollidableDestroyableDamageableLayer =
        let mutable jflow = 0
        let mutable jret : CollidableDestroyableDamageableLayer = Unchecked.defaultof<CollidableDestroyableDamageableLayer>
        if this.isAnyRTSLayerSelected() then
            jret <- (box (this.selectedRTSLayersList.get((this.selectedRTSLayersList.size() - 1))) :?> CollidableDestroyableDamageableLayer)
            jflow <- 1
        else
            jret <- CollidableDestroyableDamageableLayer.getNullInstance()
            jflow <- 1
        jret
    
    abstract selectAllPreselected : unit -> unit
    default this.selectAllPreselected() : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("Select all Preselected: "))
        ignore (stringBuffer.append(this.preSelectedRTSLayersList.ToString()))
        this.logUtil.putF(stringBuffer.ToString(), this, "selectAllPreselected")
        let mutable index : int = this.preSelectedRTSLayersList.size() - 1
        while index >= 0 do
            let mutable rtsLayer : RTSLayer = (box (this.preSelectedRTSLayersList.get(index)) :?> RTSLayer)
            rtsLayer.select_()
            index <- index - 1
    
    abstract deselectAllPreselected : unit -> unit
    default this.deselectAllPreselected() : unit =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("Deselect all Preselected: "))
        ignore (stringBuffer.append(this.preSelectedRTSLayersList.ToString()))
        this.logUtil.putF(stringBuffer.ToString(), this, "deselectAllPreselected")
        let mutable index : int = this.preSelectedRTSLayersList.size() - 1
        while index >= 0 do
            let mutable rtsLayer : RTSLayer = (box (this.preSelectedRTSLayersList.get(index)) :?> RTSLayer)
            rtsLayer.deselect()
            index <- index - 1
        this.preSelectedRTSLayersList.clear()
        ()
    
    abstract deselectAll : unit -> unit
    default this.deselectAll() : unit =
        let mutable index : int = this.selectedRTSLayersList.size() - 1
        while index >= 0 do
            let mutable rtsLayer : RTSLayer = (box (this.selectedRTSLayersList.get(index)) :?> RTSLayer)
            rtsLayer.deselect()
            index <- index - 1
    
    abstract isAnyRTSLayerSelected : unit -> bool
    default this.isAnyRTSLayerSelected() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.selectedRTSLayersList.size() = 0 then
            jret <- false
            jflow <- 1
        if jflow = 0 then
            jret <- true
            jflow <- 1
        jret
    
    abstract getPaintSelectedRTSLayersList : unit -> BasicArrayList
    default this.getPaintSelectedRTSLayersList() : BasicArrayList =
        this.paintSelectedRTSLayersList
    
    abstract getPreSelectedRTSLayersList : unit -> BasicArrayList
    default this.getPreSelectedRTSLayersList() : BasicArrayList =
        this.preSelectedRTSLayersList


