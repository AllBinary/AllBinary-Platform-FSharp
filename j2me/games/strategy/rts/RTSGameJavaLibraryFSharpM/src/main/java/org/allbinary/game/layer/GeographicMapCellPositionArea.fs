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
type GeographicMapCellPositionArea =
    inherit GeographicMapCellPositionAreaBase
    [<DefaultValue(false)>] val mutable cellPositionsUtil : CellPositionsUtil
    [<DefaultValue(false)>] val mutable layerCoveringCellPositionsUtil : LayerCoveringCellPositionsUtil
    [<DefaultValue(false)>] val mutable reusableOccupyingGeographicMapCellPositionList : BasicArrayList
    [<DefaultValue(false)>] val mutable reusableSurroundingGeographicMapCellPositionList : BasicArrayList
    [<DefaultValue(false)>] val mutable surroundingCircularIndexUtil : CircularIndexUtil
    [<DefaultValue(false)>] val mutable layerInterface : AllBinaryLayer
    [<DefaultValue(false)>] val mutable LIST : BasicArrayList
    [<DefaultValue(false)>] val mutable occupyingGeographicMapCellPositionList : BasicArrayList
    [<DefaultValue(false)>] val mutable surroundingGeographicMapCellPositionList : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPositionArea.jclinitDone then
            GeographicMapCellPositionArea.jclinitDone <- true
            GeographicMapCellPositionArea.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_GeographicMapCellPositionArea() : unit =
        this.cellPositionsUtil <- CellPositionsUtil.getInstance()
        this.layerCoveringCellPositionsUtil <- LayerCoveringCellPositionsUtil.getInstance()
        this.reusableOccupyingGeographicMapCellPositionList <- (new BasicArrayListS(4))
        this.reusableSurroundingGeographicMapCellPositionList <- (new BasicArrayListS(12))
        this.surroundingCircularIndexUtil <- CircularIndexUtil.createInstance(0)
        this.LIST <- BasicArrayListUtil.getInstance().getImmutableInstance()
        this.occupyingGeographicMapCellPositionList <- this.LIST
        this.surroundingGeographicMapCellPositionList <- this.LIST
        ()
    
    new (layerInterface: AllBinaryLayer) as this =
        { inherit GeographicMapCellPositionAreaBase() }
        then
            this.jfields_GeographicMapCellPositionArea()
            this.jctor1(layerInterface)
    member this.jctor1(layerInterface: AllBinaryLayer) : unit =
        this.layerInterface <- layerInterface
        ()
    
    override this.update(geographicMapInterface: BasicGeographicMap) : unit =
        this.occupyingGeographicMapCellPositionList <- this.layerCoveringCellPositionsUtil.getAllXY(geographicMapInterface, this.layerInterface, this.layerInterface.getXP(), this.layerInterface.getYP(), this.reusableOccupyingGeographicMapCellPositionList)
        this.surroundingGeographicMapCellPositionList <- this.cellPositionsUtil.getAllSurrounding(geographicMapInterface, this.occupyingGeographicMapCellPositionList, this.reusableSurroundingGeographicMapCellPositionList)
        this.surroundingCircularIndexUtil.setSize(this.surroundingGeographicMapCellPositionList.size())
        ()
    
    override this.getOccupyingGeographicMapCellPositionList() : BasicArrayList =
        this.occupyingGeographicMapCellPositionList
    
    override this.getSurroundingGeographicMapCellPositionList() : BasicArrayList =
        this.surroundingGeographicMapCellPositionList
    
    override this.getNextSurroundingGeographicMapCellPosition() : GeographicMapCellPosition =
        let mutable geographicMapCellPosition : GeographicMapCellPosition = (box (this.surroundingGeographicMapCellPositionList.get(this.surroundingCircularIndexUtil.getIndex())) :?> GeographicMapCellPosition)
        ignore (this.surroundingCircularIndexUtil.next())
        geographicMapCellPosition


