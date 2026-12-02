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
type PathAnimation =
    inherit Animation
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable linePathAnimation : LinePathAnimation
    [<DefaultValue(false)>] val mutable pathFindingLayer : PathFindingLayerInterface
    [<DefaultValue(false)>] val mutable allBinaryGameLayerManagerP : AllBinaryGameLayerManager
    [<DefaultValue(false)>] val mutable startColor : BasicColor
    [<DefaultValue(false)>] val mutable middleColor : BasicColor
    [<DefaultValue(false)>] val mutable endColor : BasicColor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathAnimation.jclinitDone then
            PathAnimation.jclinitDone <- true
            PathAnimation.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_PathAnimation() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.allBinaryGameLayerManagerP <- AllBinaryGameLayerManager.getNullInstance()
        this.startColor <- BasicColorFactory.getInstance().RED
        this.middleColor <- BasicColorFactory.getInstance().BLUE
        this.endColor <- BasicColorFactory.getInstance().GREEN
        ()
    
    new (pathFindingLayer: PathFindingLayerInterface, linePathAnimation: LinePathAnimation) as this =
        { inherit Animation() }
        then
            this.jfields_PathAnimation()
            this.jctor1(pathFindingLayer, linePathAnimation)
    member this.jctor1(pathFindingLayer: PathFindingLayerInterface, linePathAnimation: LinePathAnimation) : unit =
        this.pathFindingLayer <- pathFindingLayer
        this.linePathAnimation <- linePathAnimation
        ()
    
    abstract setAllBinaryGameLayerManager : allBinaryGameLayerManager: AllBinaryGameLayerManager -> unit
    default this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        this.allBinaryGameLayerManagerP <- allBinaryGameLayerManager
    
    override this.nextFrame() : unit =
        ()
    
    override this.paintXY(graphics: Graphics, x: int, y: int) : unit =
        try
            let mutable waypointBehaviorBase : WaypointBehaviorBase = this.pathFindingLayer.getWaypointBehavior()
            if not (JR.same(waypointBehaviorBase, null)) then
                let mutable geographicMapCellHistory : GeographicMapCellHistory = waypointBehaviorBase.getCurrentGeographicMapCellHistory()
                let mutable list_ : BasicArrayList = geographicMapCellHistory.getTracked()
                let mutable size : int = list_.size()
                if size > 0 then
                    let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (this.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
                    let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
                    let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
                    let mutable geographicMapCellPosition : GeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
                    let mutable nextPoint : GPoint = null
                    let mutable point : GPoint = null
                    let mutable start : int = size - 2
                    let mutable index : int = 0
                    while index < (size - 1) do
                        if index = start then
                            this.setBasicColorP(this.startColor)
                            this.basicSetColorUtil.setBasicColorP3(graphics, this.getBasicColorP(), this.getColor())
                        elif geographicMapCellHistory.isVisited(geographicMapCellPosition) then
                            this.setBasicColorP(this.endColor)
                            this.basicSetColorUtil.setBasicColorP3(graphics, this.getBasicColorP(), this.getColor())
                        else
                            this.setBasicColorP(this.middleColor)
                            this.basicSetColorUtil.setBasicColorP3(graphics, this.getBasicColorP(), this.getColor())
                        geographicMapCellPosition <- (box (list_.get(index)) :?> GeographicMapCellPosition)
                        point <- geographicMapCellPosition.getMidPoint()
                        geographicMapCellPosition <- (box (list_.get((index + 1))) :?> GeographicMapCellPosition)
                        nextPoint <- geographicMapCellPosition.getMidPoint()
                        this.linePathAnimation.paint(graphics, point, nextPoint, tiledLayer)
                        index <- index + 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.putF("Cleared Target", this, CanvasStrings.getInstance().PAINT)
            | _ -> reraise ()


