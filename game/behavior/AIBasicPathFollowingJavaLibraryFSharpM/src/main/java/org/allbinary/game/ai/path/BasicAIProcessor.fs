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
type BasicAIProcessor =
    [<DefaultValue(false)>] val mutable name : string
    [<DefaultValue(false)>] val mutable geographicMapCellHistory : GeographicMapCellHistory
    [<DefaultValue(false)>] val mutable geographicMapCellPositionBasicArrayList : BasicArrayList
    [<DefaultValue(false)>] val mutable geographicMapCellPathHistoryInfo : GeographicMapCellPathHistoryInfo
    [<DefaultValue(false)>] val mutable basicAI : BasicDirectionAIHelper
    [<DefaultValue(false)>] val mutable geographicMapDirectionUtil : GeographicMapDirectionUtil
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicAIProcessor.jclinitDone then
            BasicAIProcessor.jclinitDone <- true
            BasicAIProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_BasicAIProcessor() : unit =
        this.geographicMapDirectionUtil <- GeographicMapDirectionUtil.getInstance()
        ()
    
    new (name: string, geographicMapCellHistory: GeographicMapCellHistory, geographicMapCellPathHistoryInfo: GeographicMapCellPathHistoryInfo, chosenPathList: BasicArrayList, angleInfo: AngleInfo, seed: int) as this =
        {  }
        then
            this.jfields_BasicAIProcessor()
            this.jctor1(name, geographicMapCellHistory, geographicMapCellPathHistoryInfo, chosenPathList, angleInfo, seed)
    member this.jctor1(name: string, geographicMapCellHistory: GeographicMapCellHistory, geographicMapCellPathHistoryInfo: GeographicMapCellPathHistoryInfo, chosenPathList: BasicArrayList, angleInfo: AngleInfo, seed: int) : unit =
        this.name <- name
        this.geographicMapCellHistory <- geographicMapCellHistory
        this.geographicMapCellPositionBasicArrayList <- chosenPathList
        this.geographicMapCellPathHistoryInfo <- geographicMapCellPathHistoryInfo
        this.setName(name)
        this.setNewPath(geographicMapCellHistory, chosenPathList)
        this.basicAI <- (new BasicDirectionAIHelper(this.getName(), angleInfo))
        ()
    
    member this.setNewPath(geographicMapCellHistory: GeographicMapCellHistory, chosenPathList: BasicArrayList) : unit =
        this.setGeographicMapCellHistory(geographicMapCellHistory)
        this.geographicMapCellPositionBasicArrayList <- chosenPathList
        this.init()
        ()
    
    abstract init : unit -> unit
    default this.init() : unit =
        this.geographicMapCellPathHistoryInfo <- (new GeographicMapCellPathHistoryInfo())
        this.geographicMapCellPathHistoryInfo.setPreviousOnPathGeographicMapCellPosition((box (this.geographicMapCellPositionBasicArrayList.get((this.geographicMapCellPositionBasicArrayList.size() - 1))) :?> GeographicMapCellPosition))
        this.geographicMapCellPathHistoryInfo.setNextOnPathGeographicMapCellPosition((box (this.geographicMapCellPositionBasicArrayList.get((this.geographicMapCellPositionBasicArrayList.size() - 1))) :?> GeographicMapCellPosition))
        this.update()
        ()
    
    member this.goTowardNextChosenOnPathPosition(currentGeographicMapCellPosition: GeographicMapCellPosition) : int =
        let mutable keyDirection : int = -1
        let mutable goToGeographicMapCellPosition : GeographicMapCellPosition = this.geographicMapCellPathHistoryInfo.getNextChosenOnPathGeographicMapCellPosition()
        let mutable geographicMapDirectionData : Direction = this.geographicMapDirectionUtil.getDirectionFromCellPositionToAdjacentCellPosition(currentGeographicMapCellPosition, goToGeographicMapCellPosition)
        if (JR.same(geographicMapDirectionData, DirectionFactory.getInstance().NOT_BORDERED_WITH)) then
            geographicMapDirectionData <- this.geographicMapDirectionUtil.getDirectionFromCellPositionToCellPosition(currentGeographicMapCellPosition, goToGeographicMapCellPosition)
        keyDirection <- this.basicAI.getAIKeyPressedFromDirection(geographicMapDirectionData)
        keyDirection
    
    member this.update() : unit =
        this.geographicMapCellPathHistoryInfo.setNextUnvisitedOnPathGeographicMapCellPosition(this.getGeographicMapCellHistory().getFirstUnvisited())
        this.geographicMapCellPathHistoryInfo.setNextChosenOnPathGeographicMapCellPosition(this.geographicMapCellPathHistoryInfo.getNextUnvisitedOnPathGeographicMapCellPosition())
        ()
    
    abstract processAI : myManager: AllBinaryLayerManager * currentGeographicMapCellPosition: GeographicMapCellPosition -> int
    default this.processAI(myManager: AllBinaryLayerManager, currentGeographicMapCellPosition: GeographicMapCellPosition) : int =
        let mutable keyDirection : int = -1
        if this.geographicMapCellPositionBasicArrayList.contains(currentGeographicMapCellPosition) then
            this.update()
            keyDirection <- this.goTowardNextChosenOnPathPosition(currentGeographicMapCellPosition)
            this.geographicMapCellPathHistoryInfo.setPreviousOnPathGeographicMapCellPosition(currentGeographicMapCellPosition)
        else
            keyDirection <- this.goTowardNextChosenOnPathPosition(currentGeographicMapCellPosition)
        keyDirection
    
    abstract getName : unit -> string
    default this.getName() : string =
        this.name
    
    abstract setName : name: string -> unit
    default this.setName(name: string) : unit =
        this.name <- name
    
    abstract getGeographicMapCellPathHistoryInfo : unit -> GeographicMapCellPathHistoryInfo
    default this.getGeographicMapCellPathHistoryInfo() : GeographicMapCellPathHistoryInfo =
        this.geographicMapCellPathHistoryInfo
    
    abstract setGeographicMapCellPathHistoryInfo : geographicMapCellPathHistoryInfo: GeographicMapCellPathHistoryInfo -> unit
    default this.setGeographicMapCellPathHistoryInfo(geographicMapCellPathHistoryInfo: GeographicMapCellPathHistoryInfo) : unit =
        this.geographicMapCellPathHistoryInfo <- geographicMapCellPathHistoryInfo
    
    abstract getGeographicMapCellHistory : unit -> GeographicMapCellHistory
    default this.getGeographicMapCellHistory() : GeographicMapCellHistory =
        this.geographicMapCellHistory
    
    abstract setGeographicMapCellHistory : geographicMapCellHistory: GeographicMapCellHistory -> unit
    default this.setGeographicMapCellHistory(geographicMapCellHistory: GeographicMapCellHistory) : unit =
        this.geographicMapCellHistory <- geographicMapCellHistory


