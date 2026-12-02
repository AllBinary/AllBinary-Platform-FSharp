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
type PathFindingNodeCostInfoData =
    [<DefaultValue(false)>] val mutable MAX_TOTAL_COST : int
    [<DefaultValue(false)>] val mutable MAX_NODE_COST : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : PathFindingNodeCostInfoData
    static member instance with get() : PathFindingNodeCostInfoData = (PathFindingNodeCostInfoData.jclinit(); PathFindingNodeCostInfoData.jcell_instance) and set (jvalue: PathFindingNodeCostInfoData) = (PathFindingNodeCostInfoData.jclinit(); PathFindingNodeCostInfoData.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingNodeCostInfoData.jclinitDone then
            PathFindingNodeCostInfoData.jclinitDone <- true
            PathFindingNodeCostInfoData.jclinitBody()
    static member private jclinitBody() : unit =
        PathFindingNodeCostInfoData.jcell_instance <- (new PathFindingNodeCostInfoData())
        ()
    member this.jfields_PathFindingNodeCostInfoData() : unit =
        this.MAX_TOTAL_COST <- Integer.MAX_VALUE
        this.MAX_NODE_COST <- Integer.MAX_VALUE / 10000
        ()
    
    static member getInstance() : PathFindingNodeCostInfoData =
        PathFindingNodeCostInfoData.instance
    
    new () as this =
        {  }
        then
            this.jfields_PathFindingNodeCostInfoData()


