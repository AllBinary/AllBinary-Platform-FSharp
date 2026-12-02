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
type RaceTrackRandomDropCellPositionGenerator =
    inherit RaceTrackDropCellPositionGenerator
    [<DefaultValue(false)>] val mutable myRandomFactory : MyRandomFactory
    [<DefaultValue(false)>] val mutable cellsPerRowOrColumn : int
    [<DefaultValue(false)>] val mutable totalCells : int
    [<DefaultValue(false)>] val mutable rowArray : int[]
    [<DefaultValue(false)>] val mutable columnArray : int[]
    [<DefaultValue(false)>] val mutable cellWidth : int
    [<DefaultValue(false)>] val mutable cellHeight : int
    [<DefaultValue(false)>] static val mutable private jcell_SINGLETON : RaceTrackRandomDropCellPositionGenerator
    static member SINGLETON with get() : RaceTrackRandomDropCellPositionGenerator = (RaceTrackRandomDropCellPositionGenerator.jclinit(); RaceTrackRandomDropCellPositionGenerator.jcell_SINGLETON) and set (jvalue: RaceTrackRandomDropCellPositionGenerator) = (RaceTrackRandomDropCellPositionGenerator.jclinit(); RaceTrackRandomDropCellPositionGenerator.jcell_SINGLETON <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceTrackRandomDropCellPositionGenerator.jclinitDone then
            RaceTrackRandomDropCellPositionGenerator.jclinitDone <- true
            RaceTrackRandomDropCellPositionGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        RaceTrackRandomDropCellPositionGenerator.jcell_SINGLETON <- (new RaceTrackRandomDropCellPositionGenerator())
        ()
    member this.jfields_RaceTrackRandomDropCellPositionGenerator() : unit =
        this.myRandomFactory <- MyRandomFactory.getInstance()
        this.cellsPerRowOrColumn <- 3
        this.totalCells <- this.cellsPerRowOrColumn * this.cellsPerRowOrColumn
        this.rowArray <- ([| 0; 1; 2; 0; 1; 2; 0; 1; 2 |] : int[])
        this.columnArray <- ([| 0; 0; 0; 1; 1; 1; 2; 2; 2 |] : int[])
        ()
    
    static member getInstance() : RaceTrackRandomDropCellPositionGenerator =
        RaceTrackRandomDropCellPositionGenerator.SINGLETON
    
    new () as this =
        { inherit RaceTrackDropCellPositionGenerator() }
        then
            this.jfields_RaceTrackRandomDropCellPositionGenerator()
    
    override this.update(allBinaryGameLayerManager: AllBinaryGameLayerManager, geographicMapInterface: BasicGeographicMap) : unit =
        base.update(allBinaryGameLayerManager, geographicMapInterface)
        let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        this.cellWidth <- tiledLayer.getCellWidth() / this.cellsPerRowOrColumn
        this.cellHeight <- tiledLayer.getCellHeight() / this.cellsPerRowOrColumn
    
    override this.drop(allBinaryLayerManager: AllBinaryLayerManager, index: int) : unit =
        let mutable geographicMapCellPosition : GeographicMapCellPosition = (box (this.list.get(index)) :?> GeographicMapCellPosition)
        let mutable point : GPoint = geographicMapCellPosition.getPoint()
        let mutable randomCell : int = this.myRandomFactory.getAbsoluteNextInt(this.totalCells)
        let mutable row : int = this.rowArray.[randomCell]
        let mutable column : int = this.columnArray.[randomCell]
        let mutable x : int = point.getX() + (row * this.cellWidth)
        let mutable y : int = point.getY() + (column * this.cellHeight)
        let mutable pickedUpLayerInterfaceFactory : PickedUpLayerInterfaceFactoryInterface = DropLayerFactory.getInstance().getRandomInstance()
        let mutable tiledLayer : AllBinaryTiledLayer = this.raceTrackGeographicMap.getAllBinaryTiledLayer()
        let mutable pickupLayer : RaceTrackPickupLayer = (box (PickupLayerCircularStaticPool.getInstance().getInstanceXYZ(pickedUpLayerInterfaceFactory, x, y, (tiledLayer.getZP() + 3))) :?> RaceTrackPickupLayer)
        pickupLayer.setTiledLayer(tiledLayer)
        allBinaryLayerManager.append(pickupLayer)
        ()


