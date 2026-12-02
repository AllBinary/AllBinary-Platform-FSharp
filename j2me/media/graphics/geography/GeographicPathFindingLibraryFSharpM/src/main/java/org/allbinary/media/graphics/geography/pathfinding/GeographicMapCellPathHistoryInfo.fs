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
type GeographicMapCellPathHistoryInfo =
    [<DefaultValue(false)>] val mutable previousGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable previousOnPathGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable nextUnvisitedOnPathGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable nextOnPathGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable nextChosenOnPathGeographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPathHistoryInfo.jclinitDone then
            GeographicMapCellPathHistoryInfo.jclinitDone <- true
            GeographicMapCellPathHistoryInfo.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        {  }
        then
            this.jfields_GeographicMapCellPathHistoryInfo()
    member this.jfields_GeographicMapCellPathHistoryInfo() : unit =
        this.previousGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.previousOnPathGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.nextUnvisitedOnPathGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.nextOnPathGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.nextChosenOnPathGeographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        ()
    
    abstract getPreviousGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getPreviousGeographicMapCellPosition() : GeographicMapCellPosition =
        this.previousGeographicMapCellPosition
    
    abstract setPreviousGeographicMapCellPosition : previousGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setPreviousGeographicMapCellPosition(previousGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.previousGeographicMapCellPosition <- previousGeographicMapCellPosition
    
    abstract getPreviousOnPathGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getPreviousOnPathGeographicMapCellPosition() : GeographicMapCellPosition =
        this.previousOnPathGeographicMapCellPosition
    
    abstract setPreviousOnPathGeographicMapCellPosition : previousOnPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setPreviousOnPathGeographicMapCellPosition(previousOnPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.previousOnPathGeographicMapCellPosition <- previousOnPathGeographicMapCellPosition
    
    abstract getNextUnvisitedOnPathGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getNextUnvisitedOnPathGeographicMapCellPosition() : GeographicMapCellPosition =
        this.nextUnvisitedOnPathGeographicMapCellPosition
    
    abstract setNextUnvisitedOnPathGeographicMapCellPosition : nextUnvisitedOnPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setNextUnvisitedOnPathGeographicMapCellPosition(nextUnvisitedOnPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.nextUnvisitedOnPathGeographicMapCellPosition <- nextUnvisitedOnPathGeographicMapCellPosition
    
    abstract getNextOnPathGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getNextOnPathGeographicMapCellPosition() : GeographicMapCellPosition =
        this.nextOnPathGeographicMapCellPosition
    
    abstract setNextOnPathGeographicMapCellPosition : nextOnPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setNextOnPathGeographicMapCellPosition(nextOnPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.nextOnPathGeographicMapCellPosition <- nextOnPathGeographicMapCellPosition
    
    abstract getNextChosenOnPathGeographicMapCellPosition : unit -> GeographicMapCellPosition
    default this.getNextChosenOnPathGeographicMapCellPosition() : GeographicMapCellPosition =
        this.nextChosenOnPathGeographicMapCellPosition
    
    abstract setNextChosenOnPathGeographicMapCellPosition : nextChosenOnPathGeographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setNextChosenOnPathGeographicMapCellPosition(nextChosenOnPathGeographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.nextChosenOnPathGeographicMapCellPosition <- nextChosenOnPathGeographicMapCellPosition


