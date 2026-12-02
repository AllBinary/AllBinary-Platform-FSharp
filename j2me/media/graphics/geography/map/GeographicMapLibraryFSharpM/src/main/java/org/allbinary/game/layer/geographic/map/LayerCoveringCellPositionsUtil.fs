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
type LayerCoveringCellPositionsUtil =
    [<DefaultValue(false)>] val mutable cellPositionsUtil : CellPositionsUtil
    [<DefaultValue(false)>] static val mutable private jcell_instance : LayerCoveringCellPositionsUtil
    static member instance with get() : LayerCoveringCellPositionsUtil = (LayerCoveringCellPositionsUtil.jclinit(); LayerCoveringCellPositionsUtil.jcell_instance) and set (jvalue: LayerCoveringCellPositionsUtil) = (LayerCoveringCellPositionsUtil.jclinit(); LayerCoveringCellPositionsUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LayerCoveringCellPositionsUtil.jclinitDone then
            LayerCoveringCellPositionsUtil.jclinitDone <- true
            LayerCoveringCellPositionsUtil.jclinitBody()
    static member private jclinitBody() : unit =
        LayerCoveringCellPositionsUtil.jcell_instance <- (new LayerCoveringCellPositionsUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_LayerCoveringCellPositionsUtil()
    member this.jfields_LayerCoveringCellPositionsUtil() : unit =
        this.cellPositionsUtil <- CellPositionsUtil.getInstance()
        ()
    
    static member getInstance() : LayerCoveringCellPositionsUtil =
        LayerCoveringCellPositionsUtil.instance
    
    member this.getAllXY(geographicMapInterface: BasicGeographicMap, layerInterface: AllBinaryLayer, x: int, y: int, reusableList: BasicArrayList) : BasicArrayList =
        let mutable topLeftGeographicMapCellPosition : GeographicMapCellPosition = geographicMapInterface.getCellPositionAtXY(x, y)
        this.getAll(geographicMapInterface, topLeftGeographicMapCellPosition, layerInterface, reusableList)
    
    member this.getAll(geographicMapInterface: BasicGeographicMap, topLeftGeographicMapCellPosition: GeographicMapCellPosition, layerInterface: AllBinaryLayer, reusableList: BasicArrayList) : BasicArrayList =
        reusableList.clear()
        let mutable columns : int = layerInterface.getWidth() / geographicMapInterface.getAllBinaryTiledLayer().getCellWidth()
        let mutable rows : int = layerInterface.getHeight() / geographicMapInterface.getAllBinaryTiledLayer().getCellHeight()
        if columns = 0 then
            columns <- 1
        if rows = 0 then
            rows <- 1
        this.cellPositionsUtil.getAll(geographicMapInterface, topLeftGeographicMapCellPosition, columns, rows, reusableList)


