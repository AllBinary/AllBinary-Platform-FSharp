namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2006 AllBinary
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
type PathFindingNodeCostInfo =
    [<DefaultValue(false)>] val mutable pathFindingNodeCostInfoData : PathFindingNodeCostInfoData
    [<DefaultValue(false)>] val mutable costFromStartP : int64
    [<DefaultValue(false)>] val mutable costToEndP : int64
    [<DefaultValue(false)>] val mutable totalCostP : int64
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingNodeCostInfo.jclinitDone then
            PathFindingNodeCostInfo.jclinitDone <- true
            PathFindingNodeCostInfo.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_PathFindingNodeCostInfo() : unit =
        this.pathFindingNodeCostInfoData <- PathFindingNodeCostInfoData.getInstance()
        ()
    
    new (costFromStart: int64, costToGoal: int64) as this =
        {  }
        then
            this.jfields_PathFindingNodeCostInfo()
            this.jctor1(costFromStart, costToGoal)
    member this.jctor1(costFromStart: int64, costToGoal: int64) : unit =
        this.costFromStartP <- costFromStart
        this.costToEndP <- costToGoal
        this.setCalculatedTotalCost()
        ()
    
    abstract setCostToEnd : costToEnd: int64 -> unit
    default this.setCostToEnd(costToEnd: int64) : unit =
        this.costToEndP <- costToEnd
    
    abstract setTotalCost : totalCost: int64 -> unit
    default this.setTotalCost(totalCost: int64) : unit =
        this.totalCostP <- totalCost
    
    abstract setCalculatedTotalCost : unit -> unit
    default this.setCalculatedTotalCost() : unit =
        this.totalCostP <- this.costFromStartP + this.costToEndP
        if this.totalCostP > int64 (int64 (this.pathFindingNodeCostInfoData.MAX_NODE_COST)) then
            raise ((new JException("Max Cost Exceeded")))
    
    abstract setCostFromStart : cost: int64 -> unit
    default this.setCostFromStart(cost: int64) : unit =
        this.costFromStartP <- cost
    
    abstract addCostFromStart : cost: int64 -> unit
    default this.addCostFromStart(cost: int64) : unit =
        this.costFromStartP <- this.costFromStartP + cost
    
    abstract compareTo : pathFindingNodeCostInfo: PathFindingNodeCostInfo -> int
    default this.compareTo(pathFindingNodeCostInfo: PathFindingNodeCostInfo) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        if this.totalCostP < int64 (pathFindingNodeCostInfo.totalCostP) then
            jret <- -1
            jflow <- 1
        elif this.totalCostP > int64 (pathFindingNodeCostInfo.totalCostP) then
            jret <- 1
            jflow <- 1
        if jflow = 0 then
            jret <- 0
            jflow <- 1
        jret
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(JR.getClass(this)))
        ignore (stringBuffer.append(CommonLabels.getInstance().COLON_SEP))
        ignore (stringBuffer.append("CostFromStart: "))
        ignore (stringBuffer.appendlong(this.costFromStartP))
        ignore (stringBuffer.append(" CostToEnd: "))
        ignore (stringBuffer.appendlong(this.costToEndP))
        ignore (stringBuffer.append(" TotalCost: "))
        ignore (stringBuffer.appendlong(this.totalCostP))
        stringBuffer.ToString()
    interface Comparable with
        member this.compareTo(jp0: obj) : int = this.compareTo(jp0 :?> PathFindingNodeCostInfo)


