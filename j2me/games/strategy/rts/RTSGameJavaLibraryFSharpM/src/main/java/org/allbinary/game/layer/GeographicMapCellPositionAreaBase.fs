namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type GeographicMapCellPositionAreaBase =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_GEOGRPAHIC_MAP_POSITION_AREA_BASE : GeographicMapCellPositionAreaBase
    static member NULL_GEOGRPAHIC_MAP_POSITION_AREA_BASE with get() : GeographicMapCellPositionAreaBase = (GeographicMapCellPositionAreaBase.jclinit(); GeographicMapCellPositionAreaBase.jcell_NULL_GEOGRPAHIC_MAP_POSITION_AREA_BASE) and set (jvalue: GeographicMapCellPositionAreaBase) = (GeographicMapCellPositionAreaBase.jclinit(); GeographicMapCellPositionAreaBase.jcell_NULL_GEOGRPAHIC_MAP_POSITION_AREA_BASE <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPositionAreaBase.jclinitDone then
            GeographicMapCellPositionAreaBase.jclinitDone <- true
            GeographicMapCellPositionAreaBase.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapCellPositionAreaBase.jcell_NULL_GEOGRPAHIC_MAP_POSITION_AREA_BASE <- (new GeographicMapCellPositionAreaBase())
        ()
    new () =
        {  }
    
    abstract getNextSurroundingGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getNextSurroundingGeographicMapCellPosition() : GeographicMapCellPosition =
        raise ((new JRuntimeException()))
    
    abstract getOccupyingGeographicMapCellPositionList : unit -> BasicArrayList
    default this.getOccupyingGeographicMapCellPositionList() : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract getSurroundingGeographicMapCellPositionList : unit -> BasicArrayList
    default this.getSurroundingGeographicMapCellPositionList() : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract update : geographicMapInterface: BasicGeographicMap -> unit
    default this.update(geographicMapInterface: BasicGeographicMap) : unit =
        raise ((new JRuntimeException()))
    interface GeographicMapCellPositionAreaInterface with
        member this.getNextSurroundingGeographicMapCellPosition() : GeographicMapCellPosition = this.getNextSurroundingGeographicMapCellPosition()
        member this.getOccupyingGeographicMapCellPositionList() : BasicArrayList = this.getOccupyingGeographicMapCellPositionList()
        member this.getSurroundingGeographicMapCellPositionList() : BasicArrayList = this.getSurroundingGeographicMapCellPositionList()
        member this.update(jp0: BasicGeographicMap) : unit = this.update(jp0)


