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

[<JavaTypeName("org.allbinary.game.layer.geographic.map.MiniMapLayer")>]
[<AllowNullLiteral>]
type MiniMapLayer =
    inherit AllBinaryLayer
    [<DefaultValue(false)>] val mutable allBinaryTiledLayer : AllBinaryTiledLayer
    [<DefaultValue(false)>] val mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable basicColorList : BasicArrayList
    [<DefaultValue(false)>] val mutable positionList : BasicArrayList
    [<DefaultValue(false)>] val mutable animationInterface : CircleFilledAnimation
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not MiniMapLayer.jclinitDone then
            MiniMapLayer.jclinitDone <- true
            MiniMapLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (geographicMapInterface: BasicGeographicMap, viewPosition: ViewPositionBase) as this =
        { inherit AllBinaryLayer(StringUtil.getInstance().EMPTY_STRING, (new Rectangle(PointFactory.getInstance().createXY(0, viewPosition.getY()), geographicMapInterface.getAllBinaryTiledLayer().getWidth(), geographicMapInterface.getAllBinaryTiledLayer().getHeight())), viewPosition) }
        then JR.javaConstructor(this, typeof<MiniMapLayer>, fun () ->
            this.jctor1(geographicMapInterface, viewPosition)
            ())
    member this.jctor1(geographicMapInterface: BasicGeographicMap, viewPosition: ViewPositionBase) : unit =
        ()
        this.allBinaryTiledLayer <- geographicMapInterface.getAllBinaryTiledLayer()
        this.geographicMapCellPositionFactory <- geographicMapInterface.getGeographicMapCellPositionFactory()
        this.animationInterface <- (new CircleFilledAnimation(this.allBinaryTiledLayer.getCellWidth(), this.allBinaryTiledLayer.getCellHeight(), BasicColorFactory.getInstance().WHITE))
        this.list <- (new BasicArrayListD())
        this.basicColorList <- (new BasicArrayListD())
        this.positionList <- (new BasicArrayListD())
        GeographicMapCellPositionEventHandler.getInstance().addListener(this)
        this.init()
        ()
    
    abstract init : unit -> unit
    default this.init() : unit =
        this.allBinaryTiledLayer.setPosition(this.x, this.y, this.z)
        ()
    
    abstract onEvent : eventObject: AllBinaryEventObject -> unit
    default this.onEvent(eventObject: AllBinaryEventObject) : unit =
        ForcedLogUtil.log(EventStrings.getInstance().PERFORMANCE_MESSAGE, this)
        ()
    
    abstract onRemoveGeographicMapCellPositionEvent : geographicMapCellPositionEvent: GeographicMapCellPositionEvent -> unit
    default this.onRemoveGeographicMapCellPositionEvent(geographicMapCellPositionEvent: GeographicMapCellPositionEvent) : unit =
        let mutable colorCompositeInterface : ColorCompositeInterface = (box (geographicMapCellPositionEvent.getSource()) :?> ColorCompositeInterface)
        let mutable index : int = this.list.indexOf(colorCompositeInterface)
        if index >= 0 then
            ignore (this.list.removeAt(index))
            ignore (this.basicColorList.removeAt(index))
            ignore (this.positionList.removeAt(index))
    
    abstract onGeographicMapCellPositionEvent : geographicMapCellPositionEvent: GeographicMapCellPositionEvent -> unit
    default this.onGeographicMapCellPositionEvent(geographicMapCellPositionEvent: GeographicMapCellPositionEvent) : unit =
        let mutable jflow = 0
        let mutable colorCompositeInterface : ColorCompositeInterface = (box (geographicMapCellPositionEvent.getSource()) :?> ColorCompositeInterface)
        let mutable layerIndex : int = -1
        let mutable size : int = this.list.size()
        let mutable nextColorCompositeInterface : ColorCompositeInterface = null
        let mutable index : int = 0
        while jflow = 0 && (index < size) do
            nextColorCompositeInterface <- (box (this.list.get(index)) :?> ColorCompositeInterface)
            if (JR.same(nextColorCompositeInterface, colorCompositeInterface)) then
                layerIndex <- index
                jflow <- 100001
            if jflow = 200001 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            let mutable geographicMapCellPosition : GeographicMapCellPosition = this.geographicMapCellPositionFactory.getInstance(geographicMapCellPositionEvent.getGeographicMapCellPosition())
            let mutable point : GPoint = geographicMapCellPosition.getPoint()
            if layerIndex = (-1) then
                ignore (this.list.add(colorCompositeInterface))
                let mutable basicColor : BasicColor = colorCompositeInterface.getBasicColorP()
                ignore (this.basicColorList.add(basicColor))
                ignore (this.positionList.add(point))
                layerIndex <- this.basicColorList.size() - 1
            else
                ignore (this.positionList.set(layerIndex, point))
    
    abstract paintDots : graphics: Graphics -> unit
    default this.paintDots(graphics: Graphics) : unit =
        let mutable localPositionList : BasicArrayList = this.positionList
        let mutable localBasicColorList : BasicArrayList = this.basicColorList
        let mutable length : int = localPositionList.size()
        let mutable point : GPoint = null
        let mutable basicColor : BasicColor = null
        let mutable index : int = length
        while ((index <- index - 1; index)) >= 0 do
            point <- (box (localPositionList.get(index)) :?> GPoint)
            basicColor <- (box (localBasicColorList.get(index)) :?> BasicColor)
            graphics.setColor(basicColor.intValue())
            this.animationInterface.setBasicColorP(basicColor)
            this.animationInterface.paintXY(graphics, (point.getX() + this.x), (point.getY() + this.y))
    
    override this.paint(graphics: Graphics) : unit =
        this.allBinaryTiledLayer.paint(graphics)
        this.paintDots(graphics)
        ()
    interface GeographicMapCellPositionEventListenerInterface with
        member this.onGeographicMapCellPositionEvent(jp0: GeographicMapCellPositionEvent) : unit = this.onGeographicMapCellPositionEvent(jp0)
        member this.onRemoveGeographicMapCellPositionEvent(jp0: GeographicMapCellPositionEvent) : unit = this.onRemoveGeographicMapCellPositionEvent(jp0)
    interface EventListenerInterface with
        member this.onEvent(jp0: AllBinaryEventObject) : unit = this.onEvent(jp0)


