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
type GeographicMapCellPositionTracking =
    [<DefaultValue(false)>] val mutable currentGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable previousGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable newGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable currentCellType : GeographicMapCellType
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPositionTracking.jclinitDone then
            GeographicMapCellPositionTracking.jclinitDone <- true
            GeographicMapCellPositionTracking.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_GeographicMapCellPositionTracking() : unit =
        this.currentGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.previousGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.newGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.currentCellType <- GeographicMapCellType.NULL_GEOGRAPHIC_MAP_CELL_TYPE
        ()
    
    new () as this =
        {  }
        then
            this.jfields_GeographicMapCellPositionTracking()
    
    abstract getCurrentOverCellType : geographicMap: BasicGeographicMap -> GeographicMapCellType
    default this.getCurrentOverCellType(geographicMap: BasicGeographicMap) : GeographicMapCellType =
        let mutable geographicMapCellPosition : GeographicMapCellPosition = this.currentGeographicMapCellPosition
        if not (JR.same(geographicMapCellPosition, this.previousGeographicMapCellPosition)) then
            this.currentCellType <- geographicMap.getCellTypeAt(geographicMapCellPosition)
        this.currentCellType
    
    abstract updateStart : gameCanvasInterface: AllBinaryGameCanvasInterface * layer: AllBinaryLayer -> bool
    default this.updateStart(gameCanvasInterface: AllBinaryGameCanvasInterface, layer: AllBinaryLayer) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if not (JR.same(gameCanvasInterface, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (gameCanvasInterface.getLayerManager()) :?> GeographicMapCompositeInterface)
            let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
            this.newGeographicMapCellPosition <- geographicMapInterface.getCellPositionAtXY((layer.getXP() + layer.getHalfWidth()), (layer.getYP() + layer.getHalfHeight()))
            if not (JR.same(this.newGeographicMapCellPosition, this.currentGeographicMapCellPosition)) then
                this.currentGeographicMapCellPosition <- this.newGeographicMapCellPosition
                jret <- true
                jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract updateEnd : unit -> bool
    default this.updateEnd() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if not (JR.same(this.currentGeographicMapCellPosition, this.previousGeographicMapCellPosition)) then
            this.previousGeographicMapCellPosition <- this.currentGeographicMapCellPosition
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract getPreviousGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getPreviousGeographicMapCellPosition() : GeographicMapCellPosition =
        this.previousGeographicMapCellPosition
    
    abstract getCurrentGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getCurrentGeographicMapCellPosition() : GeographicMapCellPosition =
        this.currentGeographicMapCellPosition


