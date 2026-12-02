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
type GeographicMapCellHistoryProgress =
    inherit GeographicMapCellHistoryProgressBase
    [<DefaultValue(false)>] val mutable totalVisitedArray : int[]
    [<DefaultValue(false)>] val mutable geographicMapCellHistoryArray : GeographicMapCellHistory[]
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellHistoryProgress.jclinitDone then
            GeographicMapCellHistoryProgress.jclinitDone <- true
            GeographicMapCellHistoryProgress.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_GeographicMapCellHistoryProgress() : unit =
        this.totalVisitedArray <- NullUtil.getInstance().NULL_INT_ARRAY
        this.geographicMapCellHistoryArray <- GeographicMapCellHistory.NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY
        ()
    
    new (geographicMapCellHistoryArray: GeographicMapCellHistory[]) as this =
        { inherit GeographicMapCellHistoryProgressBase() }
        then
            this.jfields_GeographicMapCellHistoryProgress()
            this.jctor1(geographicMapCellHistoryArray)
    member this.jctor1(geographicMapCellHistoryArray: GeographicMapCellHistory[]) : unit =
        this.geographicMapCellHistoryArray <- geographicMapCellHistoryArray
        this.init()
        ()
    
    override this.init() : unit =
        this.totalVisitedArray <- (Array.zeroCreate<int> (this.geographicMapCellHistoryArray.Length))
    
    override this.isAnyProgress() : bool =
        let mutable isProgressing : bool = false
        let mutable size : int = this.geographicMapCellHistoryArray.Length
        let mutable currentTotalVisited : int = 0
        let mutable totalVisited : int = 0
        let mutable index : int = 0
        while index < size do
            totalVisited <- this.geographicMapCellHistoryArray.[index].getTotalVisited()
            currentTotalVisited <- this.totalVisitedArray.[index]
            if currentTotalVisited < totalVisited then
                isProgressing <- true
                this.totalVisitedArray.[index] <- totalVisited
            index <- index + 1
        isProgressing


