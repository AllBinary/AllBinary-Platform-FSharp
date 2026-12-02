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
type PreGameSelectionGameInputProcessor =
    inherit Processor
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable gameCanvas : AllBinaryGameCanvas
    [<DefaultValue(false)>] val mutable preGameSelectorPaintable : PreGameSelectorPaintable
    [<DefaultValue(false)>] val mutable inputTimeHelper : TimeDelayHelper
    [<DefaultValue(false)>] val mutable nextGameState : GameState
    [<DefaultValue(false)>] val mutable playerGameInput : PlayerGameInput
    [<DefaultValue(false)>] val mutable lockedIndex : int
    [<DefaultValue(false)>] val mutable abRunnable : ABRunnable
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PreGameSelectionGameInputProcessor.jclinitDone then
            PreGameSelectionGameInputProcessor.jclinitDone <- true
            PreGameSelectionGameInputProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_PreGameSelectionGameInputProcessor() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.inputTimeHelper <- (new TimeDelayHelper(650))
        this.abRunnable <- (new PreGameSelectionRunnable(this, this))
        ()
    
    new (gameCanvas: AllBinaryGameCanvas, preGameSelectorPaintable: PreGameSelectorPaintable, nextGameState: GameState, lockedIndex: int) as this =
        { inherit Processor() }
        then
            this.jfields_PreGameSelectionGameInputProcessor()
            this.jctor1(gameCanvas, preGameSelectorPaintable, nextGameState, lockedIndex)
    member this.jctor1(gameCanvas: AllBinaryGameCanvas, preGameSelectorPaintable: PreGameSelectorPaintable, nextGameState: GameState, lockedIndex: int) : unit =
        this.gameCanvas <- gameCanvas
        this.preGameSelectorPaintable <- preGameSelectorPaintable
        this.nextGameState <- nextGameState
        this.playerGameInput <- (new GameInputProcessorComposite("Pre Game Selection", this))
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
                    ignore (this.getPreGameSelectorPaintable().getPreGameSelectionForm().processInputKey(key))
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
            if jflow = 200001 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            list_.clear()
        ()
    
    abstract getPreGameSelectorPaintable : unit -> PreGameSelectorPaintable
    default this.getPreGameSelectorPaintable() : PreGameSelectorPaintable =
        this.preGameSelectorPaintable
    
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
type PreGameSelectionRunnable =
    inherit ABRunnable
    [<DefaultValue(false)>] val mutable inputProcessor : PreGameSelectionGameInputProcessor
    [<DefaultValue(false)>] val mutable jouter : PreGameSelectionGameInputProcessor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PreGameSelectionRunnable.jclinitDone then
            PreGameSelectionRunnable.jclinitDone <- true
            PreGameSelectionRunnable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (jouter: PreGameSelectionGameInputProcessor, inputProcessor: PreGameSelectionGameInputProcessor) as this =
        { inherit ABRunnable() }
        then
            this.jouter <- jouter
            this.jctor1(inputProcessor)
    member this.jctor1(inputProcessor: PreGameSelectionGameInputProcessor) : unit =
        this.inputProcessor <- inputProcessor
        ()
    
    override this.run() : unit =
        try
            this.setRunning(true)
            ignore (SecondaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance()))
            this.inputProcessor.gameCanvas.setGameState(this.inputProcessor.nextGameState)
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


