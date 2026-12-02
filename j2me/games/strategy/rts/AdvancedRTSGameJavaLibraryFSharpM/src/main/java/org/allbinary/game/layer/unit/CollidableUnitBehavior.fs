namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2006 AllBinary 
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
type CollidableUnitBehavior =
    inherit CollidableRTSBehavior
    [<DefaultValue(false)>] val mutable layerPartialCellPositionsUtil : LayerPartialCellPositionsUtil
    [<DefaultValue(false)>] val mutable simpleSteeringVisitor : SimpleSteeringVisitor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CollidableUnitBehavior.jclinitDone then
            CollidableUnitBehavior.jclinitDone <- true
            CollidableUnitBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_CollidableUnitBehavior() : unit =
        this.layerPartialCellPositionsUtil <- LayerPartialCellPositionsUtil.getInstance()
        this.simpleSteeringVisitor <- (new SimpleSteeringVisitor(this))
        ()
    
    new (collidable: bool) as this =
        { inherit CollidableRTSBehavior(collidable) }
        then
            this.jfields_CollidableUnitBehavior()
    
    override this.collideNone(ownerLayer: CollidableCompositeLayer, collidableInterfaceCompositeInterface: CollidableCompositeLayer) : unit =
        this.chase(ownerLayer, collidableInterfaceCompositeInterface)
        let mutable rtsLayer : AdvancedRTSGameLayer = (box (collidableInterfaceCompositeInterface) :?> AdvancedRTSGameLayer)
        if rtsLayer.getType() = UnitLayer.getStaticType() then
            this.collideUnit(ownerLayer, (box (rtsLayer) :?> UnitLayer))
    
    member this.steer(ownerLayer: CollidableCompositeLayer, collidableInterfaceCompositeInterface: CollidableCompositeLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable ownerUnitLayer : UnitLayer = (box (ownerLayer) :?> UnitLayer)
        let mutable unitLayer : UnitLayer = (box (collidableInterfaceCompositeInterface) :?> UnitLayer)
        let mutable angleInfo2 : AngleInfo = unitLayer.getRotationAnimationInterface().getAngleInfoP()
        let mutable angleInfo : AngleInfo = ownerUnitLayer.getRotationAnimationInterface().getAngleInfoP()
        let mutable angle : int = int (angleInfo.getAngle()) - int (angleInfo2.getAngle())
        if (angle < 90) || (angle > 270) then
            jret <- true
            jflow <- 1
        elif (angle >= 90) || (angle <= 270) then
            ignore (ownerUnitLayer.getGameKeyEventList().add(GameKeyEventFactory.getInstance().getInstanceForKey(ownerUnitLayer, Canvas.RIGHT)))
            jret <- false
            jflow <- 1
        if jflow = 0 then
            raise ((new JException("Error")))
        jret
    
    member this.chase(ownerLayer: CollidableCompositeLayer, collidableInterfaceCompositeInterface: CollidableCompositeLayer) : unit =
        let mutable rtsLayer : AdvancedRTSGameLayer = (box (collidableInterfaceCompositeInterface) :?> AdvancedRTSGameLayer)
        if rtsLayer.getType() = UnitLayer.getStaticType() then
            if not (this.simpleSteeringVisitor.getList().contains(collidableInterfaceCompositeInterface)) then
                ignore (this.simpleSteeringVisitor.getList().add(collidableInterfaceCompositeInterface))
            let mutable ownerUnitLayer : UnitLayer = (box (ownerLayer) :?> UnitLayer)
            let mutable list_ : BasicArrayList = ownerUnitLayer.getUnitWaypointBehavior().getSteeringVisitorList()
            if not (list_.contains(this.simpleSteeringVisitor)) then
                ignore (list_.add(this.simpleSteeringVisitor))
    
    abstract collideUnit : ownerLayer: CollidableCompositeLayer * unitLayer: UnitLayer -> unit
    default this.collideUnit(ownerLayer: CollidableCompositeLayer, unitLayer: UnitLayer) : unit =
        let mutable ownerUnitLayer : UnitLayer = (box (ownerLayer) :?> UnitLayer)
        let mutable partialPositionList : BasicArrayList = UnitLayer.getPartialpositionlist()
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (ownerUnitLayer.allBinaryGameLayerManagerP) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        let mutable basicGeographicMap : BasicGeographicMap = geographicMapInterface
        let mutable dropCellPositionHistory : DropCellPositionHistory = DropCellPositionHistory.getInstance()
        let mutable tiledLayerUtil : TiledLayerUtil = TiledLayerUtil.getInstance()
        let mutable tiledLayer : AllBinaryTiledLayer = basicGeographicMap.getAllBinaryTiledLayer()
        if (ownerLayer.getXP() < unitLayer.getXP()) && (ownerLayer.getX2() > unitLayer.getXP()) then
            let mutable diff : int = ownerLayer.getWidth() + 1
            ignore (this.layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, ownerLayer, -(diff), 0, partialPositionList))
            if not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) then
                let mutable x : int = unitLayer.getXP() - diff
                let mutable y : int = ownerLayer.getYP()
                x <- tiledLayerUtil.keepOnMapX(tiledLayer, x, ownerLayer.getWidth())
                y <- tiledLayerUtil.keepOnMapY(tiledLayer, y, ownerLayer.getHeight())
                ownerLayer.setPosition(x, y, ownerLayer.getZP())
            ignore (this.layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, unitLayer, diff, 0, partialPositionList))
            if not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) then
                let mutable x : int = unitLayer.getXP() + diff
                let mutable y : int = unitLayer.getYP()
                x <- tiledLayerUtil.keepOnMapX(tiledLayer, x, unitLayer.getWidth())
                y <- tiledLayerUtil.keepOnMapY(tiledLayer, y, unitLayer.getHeight())
                unitLayer.setPosition(x, y, unitLayer.getZP())
        if (ownerLayer.getYP() < unitLayer.getYP()) && (ownerLayer.getY2() > unitLayer.getYP()) then
            let mutable diff : int = ownerLayer.getHeight() + 1
            ignore (this.layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, ownerLayer, 0, -(diff), partialPositionList))
            if not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) then
                let mutable x : int = ownerLayer.getXP()
                let mutable y : int = unitLayer.getYP() - diff
                x <- tiledLayerUtil.keepOnMapX(tiledLayer, x, ownerLayer.getWidth())
                y <- tiledLayerUtil.keepOnMapY(tiledLayer, y, ownerLayer.getHeight())
                ownerLayer.setPosition(x, y, ownerLayer.getZP())
            ignore (this.layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, unitLayer, 0, diff, partialPositionList))
            if not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) then
                let mutable x : int = unitLayer.getXP()
                let mutable y : int = unitLayer.getYP() + diff
                x <- tiledLayerUtil.keepOnMapX(tiledLayer, x, unitLayer.getWidth())
                y <- tiledLayerUtil.keepOnMapY(tiledLayer, y, unitLayer.getHeight())
                unitLayer.setPosition(x, y, unitLayer.getZP())


[<AllowNullLiteral>]
type SimpleSteeringVisitor =
    inherit SteeringVisitor
    [<DefaultValue(false)>] val mutable jouter : CollidableUnitBehavior
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SimpleSteeringVisitor.jclinitDone then
            SimpleSteeringVisitor.jclinitDone <- true
            SimpleSteeringVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new (jouter: CollidableUnitBehavior) as this =
        { inherit SteeringVisitor() }
        then
            this.jouter <- jouter
    
    override this.visit(anyType: obj) : obj =
        let mutable jflow = 0
        let mutable jret : obj = Unchecked.defaultof<obj>
        let mutable logUtil : LogUtil = LogUtil.getInstance()
        try
            let mutable ownerLayer : CollidableCompositeLayer = (box (anyType) :?> CollidableCompositeLayer)
            if this.getList().size() > 0 then
                let mutable allbinaryLayer : CollidableCompositeLayer = (box (this.getList().get(0)) :?> CollidableCompositeLayer)
                let mutable clear : bool = this.jouter.steer(ownerLayer, allbinaryLayer)
                if clear then
                    this.getList().clear()
                    jret <- box (NullUtil.getInstance().NULL_OBJECT)
                    jflow <- 1
                if jflow = 0 then
                    jret <- box (BooleanFactory.getInstance().TRUE)
                    jflow <- 1
            if jflow = 0 then
                jret <- box (NullUtil.getInstance().NULL_OBJECT)
                jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                logUtil.put(commonStrings.EXCEPTION, this, "visit", e)
                jret <- box (NullUtil.getInstance().NULL_OBJECT)
                jflow <- 1
            | _ -> reraise ()
        jret


