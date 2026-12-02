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
type ScrollMapPlayerGameInput =
    inherit PlayerGameInput
    [<DefaultValue(false)>] val mutable inputProcessorArray : GameInputProcessor[]
    [<DefaultValue(false)>] val mutable border : int
    [<DefaultValue(false)>] val mutable inputList : BasicArrayList
    [<DefaultValue(false)>] val mutable isSingleKeyProcessing : bool
    [<DefaultValue(false)>] val mutable geographicMapInterface : BasicGeographicMap
    [<DefaultValue(false)>] val mutable maxBottom : int
    [<DefaultValue(false)>] val mutable maxRight : int
    [<DefaultValue(false)>] val mutable scrollMapEvent : ScrollMapEvent
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ScrollMapPlayerGameInput.jclinitDone then
            ScrollMapPlayerGameInput.jclinitDone <- true
            ScrollMapPlayerGameInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_ScrollMapPlayerGameInput() : unit =
        this.inputProcessorArray <- (Array.zeroCreate<GameInputProcessor> (InputFactory.getInstance().MAX))
        this.border <- 150
        this.isSingleKeyProcessing <- Features.getInstance().isFeature(InputFeatureFactory.getInstance().SINGLE_KEY_REPEAT_PRESS) || Features.getInstance().isFeature(InputFeatureFactory.getInstance().SINGLE_KEY_PRESS)
        this.scrollMapEvent <- (new ScrollMapEvent(this))
        ()
    
    new (geographicMapInterface: BasicGeographicMap, list_: BasicArrayList, playerInputId: int) as this =
        { inherit PlayerGameInput(list_, (new BasicArrayListD()), playerInputId) }
        then
            this.jfields_ScrollMapPlayerGameInput()
            this.jctor1(geographicMapInterface, list_, playerInputId)
    member this.jctor1(geographicMapInterface: BasicGeographicMap, list_: BasicArrayList, playerInputId: int) : unit =
        ()
        this.initInputProcessors()
        this.geographicMapInterface <- geographicMapInterface
        this.inputList <- list_
        this.init()
        ()
    
    member this.move(dx: int, dy: int) : unit =
        let mutable terrainTiledLayer : AllBinaryTiledLayer = this.geographicMapInterface.getAllBinaryTiledLayer()
        terrainTiledLayer.moveDXY(-(dx), -(dy))
        this.scrollMapEvent.setDxDy(-(dx), -(dy))
        ScrollMapEventHandler.getInstance().fireEvent(this.scrollMapEvent)
        ()
    
    abstract init : unit -> unit
    default this.init() : unit =
        this.maxBottom <- this.getSpecialHeight()
        this.maxRight <- this.getSpecialWidth()
    
    abstract scrollMiddleX : unit -> unit
    default this.scrollMiddleX() : unit =
        let mutable terrainTiledLayer : AllBinaryTiledLayer = this.geographicMapInterface.getAllBinaryTiledLayer()
        let mutable displayInfo : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        this.move(-(terrainTiledLayer.getXP()), 0)
        if terrainTiledLayer.getWidth() < displayInfo.getLastWidth() then
            let mutable diffX : int = ((displayInfo.getLastWidth() - terrainTiledLayer.getWidth()) >>> 1)
            this.move(-(diffX), 0)
        else
            let mutable diffX : int = ((terrainTiledLayer.getWidth() - displayInfo.getLastWidth()) >>> 1)
            this.move(diffX, 0)
    
    abstract scrollY : anchor: int -> unit
    default this.scrollY(anchor: int) : unit =
        let mutable terrainTiledLayer : AllBinaryTiledLayer = this.geographicMapInterface.getAllBinaryTiledLayer()
        let mutable displayInfo : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        if anchor = Graphics.TOP then
            this.logUtil.putF("Top", this, "scrollY")
        elif anchor = Graphics.BOTTOM then
            this.logUtil.putF("Bottom", this, "scrollY")
            let mutable diffY : int = (terrainTiledLayer.getHeight() - displayInfo.getLastHeight())
            this.move(0, diffY)
        elif anchor = Graphics.VCENTER then
            this.logUtil.putF("Center", this, "scrollY")
            let mutable diffY : int = (terrainTiledLayer.getHeight() - displayInfo.getLastHeight()) / 2
            this.move(0, diffY)
        else
            raise ((new JException("No Such Anchor Supported")))
    
    abstract up : unit -> unit
    default this.up() : unit =
        let mutable y : int = this.geographicMapInterface.getAllBinaryTiledLayer().getYP() - 10
        if this.keepOnMapMinY(y) then
            this.move(0, -10)
    
    abstract down : unit -> unit
    default this.down() : unit =
        let mutable y : int = (-(this.geographicMapInterface.getAllBinaryTiledLayer().getYP())) + 10
        if this.keepOnMapMaxY(y) then
            this.move(0, 10)
    
    abstract right : unit -> unit
    default this.right() : unit =
        let mutable x : int = this.geographicMapInterface.getAllBinaryTiledLayer().getYP() + 10
        if this.keepOnMapMinX(x) then
            this.move(10, 0)
    
    abstract left : unit -> unit
    default this.left() : unit =
        let mutable x : int = (-(this.geographicMapInterface.getAllBinaryTiledLayer().getYP())) - 10
        if this.keepOnMapMaxX(x) then
            this.move(-10, 0)
    
    abstract initInputProcessors : unit -> unit
    default this.initInputProcessors() : unit =
        this.inputProcessorArray.[Canvas.UP] <- (new ScrollMapUpGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.DOWN] <- (new ScrollMapDownGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.KEY_NUM9] <- (new ScrollMapRightGameInputProcessor(this))
        this.inputProcessorArray.[Canvas.KEY_NUM7] <- (new ScrollMapLeftGameInputProcessor(this))
        GameInputProcessorUtil.init(this.inputProcessorArray)
        ()
    
    abstract processInputKey : key: int -> unit
    default this.processInputKey(key: int) : unit =
        this.inputProcessorArray.[key].processEvent(AllBinaryGameLayerManager.getNullInstance(), GameKeyEvent.NONE)
        ()
    
    abstract processInput : layerManager: AllBinaryLayerManager -> unit
    default this.processInput(layerManager: AllBinaryLayerManager) : unit =
        try
            let mutable size : int = this.inputList.size()
            let mutable key : int = 0
            let mutable index : int = 0
            while index < size do
                let mutable gameKeyEvent : GameKeyEvent = (box (this.inputList.get(index)) :?> GameKeyEvent)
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
    
    member this.getSpecialHeight() : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable terrainTiledLayer : AllBinaryTiledLayer = this.geographicMapInterface.getAllBinaryTiledLayer()
        let mutable displayInfo : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        if terrainTiledLayer.getHeight() > displayInfo.getLastHeight() then
            jret <- terrainTiledLayer.getHeight() - displayInfo.getLastHeight()
            jflow <- 1
        else
            jret <- (displayInfo.getLastHeight() - terrainTiledLayer.getHeight()) + terrainTiledLayer.getCellHeight()
            jflow <- 1
        jret
    
    member this.getSpecialWidth() : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable terrainTiledLayer : AllBinaryTiledLayer = this.geographicMapInterface.getAllBinaryTiledLayer()
        let mutable displayInfo : DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        if terrainTiledLayer.getWidth() > displayInfo.getLastWidth() then
            jret <- terrainTiledLayer.getWidth() - displayInfo.getLastWidth()
            jflow <- 1
        else
            jret <- (displayInfo.getLastWidth() - terrainTiledLayer.getWidth()) + terrainTiledLayer.getCellWidth()
            jflow <- 1
        jret
    
    abstract keepOnMapMaxY : newY: int -> bool
    default this.keepOnMapMaxY(newY: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable y : int = this.geographicMapInterface.getAllBinaryTiledLayer().getYP()
        if y > (this.maxBottom + this.border) then
            jret <- false
            jflow <- 1
        else
            jret <- true
            jflow <- 1
        jret
    
    abstract keepOnMapMinY : newY: int -> bool
    default this.keepOnMapMinY(newY: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable y : int = this.geographicMapInterface.getAllBinaryTiledLayer().getYP()
        if y < (-(this.border)) then
            jret <- false
            jflow <- 1
        else
            jret <- true
            jflow <- 1
        jret
    
    abstract keepOnMapMaxX : newX: int -> bool
    default this.keepOnMapMaxX(newX: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable x : int = this.geographicMapInterface.getAllBinaryTiledLayer().getXP()
        if x < ((-(this.maxRight)) - this.border) then
            jret <- false
            jflow <- 1
        else
            jret <- true
            jflow <- 1
        jret
    
    abstract keepOnMapMinX : newX: int -> bool
    default this.keepOnMapMinX(newX: int) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable x : int = this.geographicMapInterface.getAllBinaryTiledLayer().getXP()
        if x > this.border then
            jret <- false
            jflow <- 1
        else
            jret <- true
            jflow <- 1
        jret


