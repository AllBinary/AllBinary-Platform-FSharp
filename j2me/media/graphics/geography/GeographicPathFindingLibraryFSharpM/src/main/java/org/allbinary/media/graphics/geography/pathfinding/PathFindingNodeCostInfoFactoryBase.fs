namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type PathFindingNodeCostInfoFactoryBase =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE : PathFindingNodeCostInfoFactoryBase
    static member NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE with get() : PathFindingNodeCostInfoFactoryBase = (PathFindingNodeCostInfoFactoryBase.jclinit(); PathFindingNodeCostInfoFactoryBase.jcell_NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE) and set (jvalue: PathFindingNodeCostInfoFactoryBase) = (PathFindingNodeCostInfoFactoryBase.jclinit(); PathFindingNodeCostInfoFactoryBase.jcell_NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingNodeCostInfoFactoryBase.jclinitDone then
            PathFindingNodeCostInfoFactoryBase.jclinitDone <- true
            PathFindingNodeCostInfoFactoryBase.jclinitBody()
    static member private jclinitBody() : unit =
        PathFindingNodeCostInfoFactoryBase.jcell_NULL_PATH_FINDING_NODE_COST_INFO_FACTORY_BASE <- (new PathFindingNodeCostInfoFactoryBase())
        ()
    new () =
        {  }
    
    abstract create : geographicMapInterface: BasicGeographicMap * comingFromGeographicMapCellPosition: GeographicMapCellPosition * geographicMapCellPosition: GeographicMapCellPosition * costFromStart: int64 * costToEnd: int64 -> unit
    default this.create(geographicMapInterface: BasicGeographicMap, comingFromGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition, costFromStart: int64, costToEnd: int64) : unit =
        raise ((new JRuntimeException()))
    
    abstract getTotalCost : geographicMapInterface: BasicGeographicMap * comingFromGeographicMapCellPosition: GeographicMapCellPosition * geographicMapCellPosition: GeographicMapCellPosition -> int64
    default this.getTotalCost(geographicMapInterface: BasicGeographicMap, comingFromGeographicMapCellPosition: GeographicMapCellPosition, geographicMapCellPosition: GeographicMapCellPosition) : int64 =
        raise ((new JRuntimeException()))
    interface PathFindingNodeCostInfoFactoryBaseInterface with
        member this.create(jp0: BasicGeographicMap, jp1: GeographicMapCellPosition, jp2: GeographicMapCellPosition, jp3: int64, jp4: int64) : unit = this.create(jp0, jp1, jp2, jp3, jp4)
        member this.getTotalCost(jp0: BasicGeographicMap, jp1: GeographicMapCellPosition, jp2: GeographicMapCellPosition) : int64 = this.getTotalCost(jp0, jp1, jp2)


