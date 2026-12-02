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
type MapSelectionGameInputProcessor =
    inherit Processor
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable gameCanvas : AllBinaryGameCanvas
    [<DefaultValue(false)>] val mutable raceTrackGeographicMapInterfaceFactoryInterface : MultiLevelRaceTrackGeographicMapInterfaceFactoryInterface
    [<DefaultValue(false)>] val mutable preGameSelectorPaintable : PreGameSelectorPaintable
    [<DefaultValue(false)>] val mutable inputTimeHelper : TimeDelayHelper
    [<DefaultValue(false)>] val mutable playerGameInput : PlayerGameInput
    [<DefaultValue(false)>] val mutable lockedIndex : int
    [<DefaultValue(false)>] val mutable abRunnable : ABRunnable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not MapSelectionGameInputProcessor.jclinitDone then
            MapSelectionGameInputProcessor.jclinitDone <- true
            MapSelectionGameInputProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_MapSelectionGameInputProcessor() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.inputTimeHelper <- (new TimeDelayHelper(650))
        this.abRunnable <- (new MapSelectionRunnable(this, this))
        ()
    
    new (gameCanvas: AllBinaryGameCanvas, raceTrackGeographicMapInterfaceFactoryInterface: MultiLevelRaceTrackGeographicMapInterfaceFactoryInterface, mapSelectorPaintable: PreGameSelectorPaintable, lockedIndex: int) as this =
        { inherit Processor() }
        then
            this.jfields_MapSelectionGameInputProcessor()
            this.jctor1(gameCanvas, raceTrackGeographicMapInterfaceFactoryInterface, mapSelectorPaintable, lockedIndex)
    member this.jctor1(gameCanvas: AllBinaryGameCanvas, raceTrackGeographicMapInterfaceFactoryInterface: MultiLevelRaceTrackGeographicMapInterfaceFactoryInterface, mapSelectorPaintable: PreGameSelectorPaintable, lockedIndex: int) : unit =
        this.gameCanvas <- gameCanvas
        this.raceTrackGeographicMapInterfaceFactoryInterface <- raceTrackGeographicMapInterfaceFactoryInterface
        this.preGameSelectorPaintable <- mapSelectorPaintable
        this.playerGameInput <- (new GameInputProcessorComposite("Map Selection", this))
        this.lockedIndex <- lockedIndex
        ()
    
    override this.process_() : unit =
        this.getPlayerGameInput().update()
        ()
    
    abstract onInput : list_: BasicArrayList -> unit
    default this.onInput(list_: BasicArrayList) : unit =
        let mutable jflow = 0
        let mutable size : int = list_.size()
        let mutable index : int = 0
        while jflow = 0 && (index < size) do
            let mutable anyType : obj = list_.get(index)
            let mutable key : int = GameKeyEventUtil.getKey(anyType)
            if (((key = Canvas.LEFT) || (key = Canvas.RIGHT)) || (key = Canvas.UP)) || (key = Canvas.DOWN) then
                if this.inputTimeHelper.isTimeTNT() then
                    ignore (SecondaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance()))
                    ignore (this.preGameSelectorPaintable.getPreGameSelectionForm().processInputKey(key))
                    jflow <- 100001
            elif key = Canvas.KEY_NUM0 then
                let mutable selectedIndex : int = this.preGameSelectorPaintable.getPreGameSelectionForm().getSelectedIndex()
                if (selectedIndex < this.lockedIndex) || (not (LockedUtil.getInstance().isLocked())) then
                    if not (this.abRunnable.isRunning()) then
                        this.abRunnable.setRunning(true)
                        ThreadObjectUtil.getInstance().processThread(this.abRunnable)
                    jflow <- 100001
                else
                    LockedFeatureNotificationUtil.getInstance().fire()
            if jflow = 0 then
                list_.clear()
            if jflow = 200001 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100001 then jflow <- 0
    
    abstract processInput : layerManager: AllBinaryLayerManager -> unit
    default this.processInput(layerManager: AllBinaryLayerManager) : unit =
        ()
    
    abstract initInputProcessors : unit -> unit
    default this.initInputProcessors() : unit =
        ()
    
    abstract getName : unit -> string
    default this.getName() : string =
        this.ToString()
    
    abstract getPlayerGameInput : unit -> PlayerGameInput
    default this.getPlayerGameInput() : PlayerGameInput =
        this.playerGameInput
    interface GameInputProcessorInterface with
        member this.onInput(jp0: BasicArrayList) : unit = this.onInput(jp0)
    interface PlayerGameInputCompositeInterface with
        member this.getPlayerGameInput() : PlayerGameInput = this.getPlayerGameInput()
    interface GameInputInterface with
        member this.processInput(jp0: AllBinaryLayerManager) : unit = this.processInput(jp0)
        member this.initInputProcessors() : unit = this.initInputProcessors()
    interface NamedInterface with
        member this.getName() : string = this.getName()


[<AllowNullLiteral>]
type MapSelectionRunnable =
    inherit ABRunnable
    [<DefaultValue(false)>] val mutable inputProcessor : MapSelectionGameInputProcessor
    [<DefaultValue(false)>] val mutable jouter : MapSelectionGameInputProcessor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not MapSelectionRunnable.jclinitDone then
            MapSelectionRunnable.jclinitDone <- true
            MapSelectionRunnable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (jouter: MapSelectionGameInputProcessor, inputProcessor: MapSelectionGameInputProcessor) as this =
        { inherit ABRunnable() }
        then
            this.jouter <- jouter
            this.jctor1(inputProcessor)
    member this.jctor1(inputProcessor: MapSelectionGameInputProcessor) : unit =
        this.inputProcessor <- inputProcessor
        ()
    
    override this.run() : unit =
        try
            this.setRunning(true)
            ignore (SecondaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance()))
            let mutable track : int = this.inputProcessor.preGameSelectorPaintable.getPreGameSelectionForm().getSelectedIndex() + 1
            let mutable wave : int = this.inputProcessor.raceTrackGeographicMapInterfaceFactoryInterface.getFirstWaveWithTrack(track)
            ignore (this.inputProcessor.gameCanvas.getLayerManager().getGameInfo().setCurrentLevel(wave))
            this.inputProcessor.gameCanvas.buildGameInit(false)
            GameKeyEventHandler.getInstance().removeListener(this.inputProcessor.getPlayerGameInput())
            this.setRunning(false)
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.setRunning(false)
                let mutable logUtil : LogUtil = LogUtil.getInstance()
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                logUtil.put(commonStrings.EXCEPTION, this, commonStrings.RUN, e)
            | _ -> reraise ()


