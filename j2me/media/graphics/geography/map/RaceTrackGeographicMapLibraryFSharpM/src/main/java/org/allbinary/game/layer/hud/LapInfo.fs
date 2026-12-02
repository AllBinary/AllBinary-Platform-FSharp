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
type LapInfo =
    [<DefaultValue(false)>] val mutable numberOfLaps : int
    [<DefaultValue(false)>] val mutable totalLaps : int
    [<DefaultValue(false)>] static val mutable private jcell_NULL_LAP_INFO : LapInfo
    static member NULL_LAP_INFO with get() : LapInfo = (LapInfo.jclinit(); LapInfo.jcell_NULL_LAP_INFO) and set (jvalue: LapInfo) = (LapInfo.jclinit(); LapInfo.jcell_NULL_LAP_INFO <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LapInfo.jclinitDone then
            LapInfo.jclinitDone <- true
            LapInfo.jclinitBody()
    static member private jclinitBody() : unit =
        LapInfo.jcell_NULL_LAP_INFO <- (new LapInfo(-1))
        ()
    
    new (totalLaps: int) as this =
        {  }
        then
            this.jctor1(totalLaps)
    member this.jctor1(totalLaps: int) : unit =
        this.totalLaps <- totalLaps
        this.numberOfLaps <- 1
        ()
    
    abstract add : unit -> unit
    default this.add() : unit =
        this.numberOfLaps <- this.numberOfLaps + 1
    
    abstract getCurrentLap : unit -> int
    default this.getCurrentLap() : int =
        this.numberOfLaps
    
    abstract getTotalLaps : unit -> int
    default this.getTotalLaps() : int =
        this.totalLaps
    
    abstract isDone : unit -> bool
    default this.isDone() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.numberOfLaps >= this.totalLaps then
            jret <- true
            jflow <- 1
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("isDone: "))
        ignore (stringBuffer.appendboolean(this.isDone()))
        ignore (stringBuffer.append(" CurrentLap: "))
        ignore (stringBuffer.appendint(this.getCurrentLap()))
        ignore (stringBuffer.append(" Total Laps: "))
        ignore (stringBuffer.appendint(this.getTotalLaps()))
        stringBuffer.ToString()


