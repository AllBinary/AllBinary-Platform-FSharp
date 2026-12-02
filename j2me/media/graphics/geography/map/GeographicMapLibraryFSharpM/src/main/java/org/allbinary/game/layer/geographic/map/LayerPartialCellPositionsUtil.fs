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
type LayerPartialCellPositionsUtil =
    [<DefaultValue(false)>] static val mutable private jcell_instance : LayerPartialCellPositionsUtil
    static member instance with get() : LayerPartialCellPositionsUtil = (LayerPartialCellPositionsUtil.jclinit(); LayerPartialCellPositionsUtil.jcell_instance) and set (jvalue: LayerPartialCellPositionsUtil) = (LayerPartialCellPositionsUtil.jclinit(); LayerPartialCellPositionsUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LayerPartialCellPositionsUtil.jclinitDone then
            LayerPartialCellPositionsUtil.jclinitDone <- true
            LayerPartialCellPositionsUtil.jclinitBody()
    static member private jclinitBody() : unit =
        LayerPartialCellPositionsUtil.jcell_instance <- (new LayerPartialCellPositionsUtil())
        ()
    new () =
        {  }
    
    member this.getAll(geographicMapInterface: BasicGeographicMap, layerInterface: AllBinaryLayer, reusableList: BasicArrayList) : BasicArrayList =
        reusableList.clear()
        let mutable topLeftGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow(layerInterface.getXP(), layerInterface.getYP())
        let mutable topRightGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow((layerInterface.getXP() + layerInterface.getWidth()), layerInterface.getYP())
        let mutable bottomLeftGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow(layerInterface.getXP(), (layerInterface.getYP() + layerInterface.getHeight()))
        let mutable bottomRightGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow((layerInterface.getXP() + layerInterface.getWidth()), (layerInterface.getYP() + layerInterface.getHeight()))
        if not (JR.same(topLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            ignore (reusableList.add(topLeftGeographicMapCellPosition))
        if (not (JR.same(topRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION))) && (not (JR.same(topLeftGeographicMapCellPosition, topRightGeographicMapCellPosition))) then
            ignore (reusableList.add(topRightGeographicMapCellPosition))
        if (not (JR.same(bottomLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION))) && (not (reusableList.contains(bottomLeftGeographicMapCellPosition))) then
            ignore (reusableList.add(bottomLeftGeographicMapCellPosition))
        if (not (JR.same(bottomRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION))) && (not (reusableList.contains(bottomRightGeographicMapCellPosition))) then
            ignore (reusableList.add(bottomRightGeographicMapCellPosition))
        reusableList
    
    member this.getAllDXY(geographicMapInterface: BasicGeographicMap, layerInterface: AllBinaryLayer, dx: int, dy: int, reusableList: BasicArrayList) : BasicArrayList =
        reusableList.clear()
        let mutable topLeftGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow((layerInterface.getXP() + dx), (layerInterface.getYP() + dy))
        let mutable topRightGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow(((layerInterface.getXP() + layerInterface.getWidth()) + dx), (layerInterface.getYP() + dy))
        let mutable bottomLeftGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow((layerInterface.getXP() + dx), ((layerInterface.getYP() + layerInterface.getHeight()) + dy))
        let mutable bottomRightGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXYNoThrow(((layerInterface.getXP() + layerInterface.getWidth()) + dx), ((layerInterface.getYP() + layerInterface.getHeight()) + dy))
        if not (JR.same(topLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            ignore (reusableList.add(topLeftGeographicMapCellPosition))
        if (not (JR.same(topRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION))) && (not (JR.same(topLeftGeographicMapCellPosition, topRightGeographicMapCellPosition))) then
            ignore (reusableList.add(topRightGeographicMapCellPosition))
        if (not (JR.same(bottomLeftGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION))) && (not (reusableList.contains(bottomLeftGeographicMapCellPosition))) then
            ignore (reusableList.add(bottomLeftGeographicMapCellPosition))
        if (not (JR.same(bottomRightGeographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION))) && (not (reusableList.contains(bottomRightGeographicMapCellPosition))) then
            ignore (reusableList.add(bottomRightGeographicMapCellPosition))
        reusableList
    
    static member getInstance() : LayerPartialCellPositionsUtil =
        LayerPartialCellPositionsUtil.instance


