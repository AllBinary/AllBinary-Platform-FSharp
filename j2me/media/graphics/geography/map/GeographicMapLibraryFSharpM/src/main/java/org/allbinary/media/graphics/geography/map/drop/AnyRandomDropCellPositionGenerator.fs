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
type AnyRandomDropCellPositionGenerator =
    inherit BaseDropCellPositionGenerator
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable geographicMapInterface : obj
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AnyRandomDropCellPositionGenerator.jclinitDone then
            AnyRandomDropCellPositionGenerator.jclinitDone <- true
            AnyRandomDropCellPositionGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit BaseDropCellPositionGenerator() }
        then
            this.jfields_AnyRandomDropCellPositionGenerator()
    member this.jfields_AnyRandomDropCellPositionGenerator() : unit =
        this.list <- (new BasicArrayListD())
        this.geographicMapInterface <- NullUtil.getInstance().NULL_OBJECT
        ()
    
    override this.update(allBinaryGameLayerManager: AllBinaryGameLayerManager, geographicMapInterface: BasicGeographicMap) : unit =
        this.geographicMapInterface <- geographicMapInterface
        let mutable basicGeographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
        let mutable randomFactory : MyRandomFactory = MyRandomFactory.getInstance()
        let mutable tiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable total : int = tiledLayer.getColumns() * tiledLayer.getRows()
        let mutable randomColumn : int = 0
        let mutable randomRow : int = 0
        let mutable geographicMapCellPosition : GeographicMapCellPosition = null
        let mutable index : int = total
        while ((index <- index - 1; index)) >= 0 do
            randomColumn <- randomFactory.getAbsoluteNextInt(tiledLayer.getColumns())
            randomRow <- randomFactory.getAbsoluteNextInt(tiledLayer.getRows())
            geographicMapCellPosition <- basicGeographicMapCellPositionFactory.getAt(randomColumn, randomRow)
            if this.isDropAllowedAt(geographicMapCellPosition) then
                ignore (this.list.add(geographicMapCellPosition))
    
    override this.processTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        ()


