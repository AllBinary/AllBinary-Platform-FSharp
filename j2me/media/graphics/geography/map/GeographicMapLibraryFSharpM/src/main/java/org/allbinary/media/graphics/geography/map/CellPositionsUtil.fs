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
type CellPositionsUtil =
    [<DefaultValue(false)>] val mutable reusableSingleThreadedSurroundingList : BasicArrayList
    [<DefaultValue(false)>] val mutable surroundArray : int[][]
    [<DefaultValue(false)>] static val mutable private jcell_instance : CellPositionsUtil
    static member instance with get() : CellPositionsUtil = (CellPositionsUtil.jclinit(); CellPositionsUtil.jcell_instance) and set (jvalue: CellPositionsUtil) = (CellPositionsUtil.jclinit(); CellPositionsUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CellPositionsUtil.jclinitDone then
            CellPositionsUtil.jclinitDone <- true
            CellPositionsUtil.jclinitBody()
    static member private jclinitBody() : unit =
        CellPositionsUtil.jcell_instance <- (new CellPositionsUtil())
        ()
    new () as this =
        {  }
        then
            this.jfields_CellPositionsUtil()
    member this.jfields_CellPositionsUtil() : unit =
        this.reusableSingleThreadedSurroundingList <- (new BasicArrayListS(8))
        this.surroundArray <- ([| ([| -1; -1 |] : int[]); ([| 0; -1 |] : int[]); ([| 1; -1 |] : int[]); ([| -1; 1 |] : int[]); ([| 0; 1 |] : int[]); ([| 1; 1 |] : int[]); ([| 1; 0 |] : int[]); ([| -1; 0 |] : int[]) |] : int[][])
        ()
    
    static member getInstance() : CellPositionsUtil =
        CellPositionsUtil.instance
    
    member this.getAll(geographicMapInterface: BasicGeographicMap, topRightGeographicMapCellPosition: GeographicMapCellPosition, columns: int, rows: int, reusableList: BasicArrayList) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        reusableList.clear()
        let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
        let mutable lastColumn : int = topRightGeographicMapCellPosition.getColumn() + columns
        let mutable lastRow : int = topRightGeographicMapCellPosition.getRow() + rows
        if ((columns > 1) && (lastColumn > geographicMapInterface.getAllBinaryTiledLayer().getColumns())) || ((rows > 1) && (lastRow > geographicMapInterface.getAllBinaryTiledLayer().getRows())) then
            jret <- reusableList
            jflow <- 1
        if jflow = 0 then
            let mutable rowIndex : int = 0
            while rowIndex < rows do
                let mutable columnIndex : int = 0
                while columnIndex < columns do
                    let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapCellPositionFactory.getAt((topRightGeographicMapCellPosition.getColumn() + columnIndex), (topRightGeographicMapCellPosition.getRow() + rowIndex))
                    ignore (reusableList.add(geographicMapCellPosition))
                    columnIndex <- columnIndex + 1
                rowIndex <- rowIndex + 1
            jret <- reusableList
            jflow <- 1
        jret
    
    member this.getAllSurrounding(geographicMapInterface: BasicGeographicMap, occupyList: BasicArrayList, reusableList: BasicArrayList) : BasicArrayList =
        reusableList.clear()
        let mutable index : int = occupyList.size() - 1
        while index >= 0 do
            let mutable layerGeographicMapCellPosition : GeographicMapCellPosition = (box (occupyList.get(index)) :?> GeographicMapCellPosition)
            let mutable surroundingGeographicMapCellPositionList : BasicArrayList = this.getAllSurroundingAt(geographicMapInterface, layerGeographicMapCellPosition, this.reusableSingleThreadedSurroundingList)
            let mutable index2 : int = surroundingGeographicMapCellPositionList.size() - 1
            while index2 >= 0 do
                let mutable geographicMapCellPosition : GeographicMapCellPosition = (box (surroundingGeographicMapCellPositionList.get(index2)) :?> GeographicMapCellPosition)
                if (not (reusableList.contains(geographicMapCellPosition))) && (not (occupyList.contains(geographicMapCellPosition))) then
                    ignore (reusableList.add(geographicMapCellPosition))
                index2 <- index2 - 1
            index <- index - 1
        reusableList
    
    member this.getAllSurroundingAt(geographicMapInterface: BasicGeographicMap, layerGeographicMapCellPosition: GeographicMapCellPosition, reusableSurroundingList: BasicArrayList) : BasicArrayList =
        reusableSurroundingList.clear()
        let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
        let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable row : int = 0
        let mutable column : int = 0
        let mutable index : int = 0
        while index < 8 do
            column <- layerGeographicMapCellPosition.getColumn() + this.surroundArray.[index].[0]
            row <- layerGeographicMapCellPosition.getRow() + this.surroundArray.[index].[1]
            if tiledLayer.isOnTileLayer(column, row) then
                let mutable geographicMapCellPosition : GeographicMapCellPosition = geographicMapCellPositionFactory.getAt(column, row)
                ignore (reusableSurroundingList.add(geographicMapCellPosition))
            index <- index + 1
        reusableSurroundingList


