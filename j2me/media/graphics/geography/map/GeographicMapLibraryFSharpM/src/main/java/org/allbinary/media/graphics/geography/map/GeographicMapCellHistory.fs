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
type GeographicMapCellHistory =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable booleanFactory : BooleanFactory
    [<DefaultValue(false)>] val mutable list : BasicArrayList
    [<DefaultValue(false)>] val mutable visitedList : BasicArrayList
    [<DefaultValue(false)>] val mutable MISSED_INFO : string
    [<DefaultValue(false)>] val mutable animation : Animation
    [<DefaultValue(false)>] val mutable myFontProcessor : MyFontProcessor
    [<DefaultValue(false)>] val mutable totalVisited : int
    [<DefaultValue(false)>] val mutable halfWidth : int
    [<DefaultValue(false)>] val mutable fontHeight : int
    [<DefaultValue(false)>] val mutable RED : int
    [<DefaultValue(false)>] static val mutable private jcell_NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY : GeographicMapCellHistory[]
    static member NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY with get() : GeographicMapCellHistory[] = (GeographicMapCellHistory.jclinit(); GeographicMapCellHistory.jcell_NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY) and set (jvalue: GeographicMapCellHistory[]) = (GeographicMapCellHistory.jclinit(); GeographicMapCellHistory.jcell_NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellHistory.jclinitDone then
            GeographicMapCellHistory.jclinitDone <- true
            GeographicMapCellHistory.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapCellHistory.jcell_NULL_GEOGRPAHIC_MAP_HISTORY_ARRAY <- (Array.zeroCreate<GeographicMapCellHistory> (0))
        ()
    member this.jfields_GeographicMapCellHistory() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.booleanFactory <- BooleanFactory.getInstance()
        this.MISSED_INFO <- "Missed"
        this.animation <- (new TextAnimation(this.MISSED_INFO, AnimationBehavior.getInstance()))
        this.myFontProcessor <- (new UpdateMyFontProcessor(this))
        this.halfWidth <- 0
        this.fontHeight <- 0
        this.RED <- BasicColorFactory.getInstance().RED.intValue()
        ()
    
    new () as this =
        {  }
        then
            this.jfields_GeographicMapCellHistory()
            this.jctor1()
    member this.jctor1() : unit =
        this.list <- (new BasicArrayListD())
        this.visitedList <- (new BasicArrayListD())
        this.init()
        ()
    
    abstract updateMeasurement : graphics: Graphics -> unit
    default this.updateMeasurement(graphics: Graphics) : unit =
        let mutable font : Font = graphics.getFont()
        this.fontHeight <- font.getHeight()
        this.myFontProcessor <- MyFontProcessor.getInstance()
    
    abstract getTotalVisited : unit -> int
    default this.getTotalVisited() : int =
        this.totalVisited
    
    abstract getTotalNotVisited : unit -> int
    default this.getTotalNotVisited() : int =
        this.getSize() - this.totalVisited
    
    abstract getSize : unit -> int
    default this.getSize() : int =
        this.list.size()
    
    abstract trackAll : list_: BasicArrayList -> unit
    default this.trackAll(list_: BasicArrayList) : unit =
        let mutable size : int = list_.size()
        this.list.ensureCapacity(size)
        this.visitedList.ensureCapacity(size)
        let mutable geographicMapCellPosition : GeographicMapCellPosition = null
        let mutable index : int = 0
        while index < size do
            geographicMapCellPosition <- (box (list_.get(index)) :?> GeographicMapCellPosition)
            this.track(geographicMapCellPosition)
            index <- index + 1
    
    abstract track : geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.track(geographicMapCellPosition: GeographicMapCellPosition) : unit =
        if not (this.list.contains(geographicMapCellPosition)) then
            ignore (this.list.add(geographicMapCellPosition))
            ignore (this.visitedList.add(this.booleanFactory.FALSE))
    
    abstract getTracked : unit -> BasicArrayList
    default this.getTracked() : BasicArrayList =
        this.list
    
    abstract getVisited : unit -> BasicArrayList
    default this.getVisited() : BasicArrayList =
        this.visitedList
    
    abstract getAfterIfNotLast : geographicMapCellPosition: GeographicMapCellPosition -> GeographicMapCellPosition
    default this.getAfterIfNotLast(geographicMapCellPosition: GeographicMapCellPosition) : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let mutable localList : BasicArrayList = this.list
        let mutable index : int = localList.indexOf(geographicMapCellPosition)
        if localList.size() > (index + 1) then
            jret <- (box (localList.get((index + 1))) :?> GeographicMapCellPosition)
            jflow <- 1
        if jflow = 0 then
            jret <- geographicMapCellPosition
            jflow <- 1
        jret
    
    abstract getFirstUnvisited : unit -> GeographicMapCellPosition
    default this.getFirstUnvisited() : GeographicMapCellPosition =
        let mutable jflow = 0
        let mutable jret : GeographicMapCellPosition = Unchecked.defaultof<GeographicMapCellPosition>
        let mutable localList : BasicArrayList = this.list
        let mutable localVisitedList : BasicArrayList = this.visitedList
        let mutable size : int = localVisitedList.size()
        let mutable value : Boolean = null
        let mutable index : int = 0
        while jflow = 0 && (index < size) do
            value <- (box (this.visitedList.get(index)) :?> Boolean)
            if (JR.same(value, this.booleanFactory.FALSE)) then
                jret <- (box (localList.get(index)) :?> GeographicMapCellPosition)
                jflow <- 1
            if jflow = 200002 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100002 then jflow <- 0
        if jflow = 0 then
            jret <- (box (localList.get(0)) :?> GeographicMapCellPosition)
            jflow <- 1
        jret
    
    abstract getFirstUnvisitedIndex : unit -> int
    default this.getFirstUnvisitedIndex() : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable localVisitedList : BasicArrayList = this.visitedList
        let mutable size : int = localVisitedList.size()
        let mutable value : Boolean = null
        let mutable index : int = 0
        while jflow = 0 && (index < size) do
            value <- (box (this.visitedList.get(index)) :?> Boolean)
            if (JR.same(value, this.booleanFactory.FALSE)) then
                jret <- index
                jflow <- 1
            if jflow = 200003 then jflow <- 0
            if jflow = 0 then index <- index + 1
        if jflow = 100003 then jflow <- 0
        if jflow = 0 then
            jret <- 0
            jflow <- 1
        jret
    
    abstract getInPathButNotTracked : pathList: BasicArrayList -> BasicArrayList
    default this.getInPathButNotTracked(pathList: BasicArrayList) : BasicArrayList =
        let mutable inPathButNotTrackedList : BasicArrayList = (new BasicArrayListD())
        let mutable localList : BasicArrayList = this.list
        let mutable size : int = pathList.size()
        let mutable geographicMapCellPosition : GeographicMapCellPosition = null
        let mutable index : int = 0
        while index < size do
            geographicMapCellPosition <- (box (pathList.get(index)) :?> GeographicMapCellPosition)
            if not (localList.contains(geographicMapCellPosition)) then
                ignore (inPathButNotTrackedList.add(geographicMapCellPosition))
            index <- index + 1
        inPathButNotTrackedList
    
    abstract isVisited : geographicMapCellPosition: GeographicMapCellPosition -> bool
    default this.isVisited(geographicMapCellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable index : int = this.list.indexOf(geographicMapCellPosition)
        if index <> (-1) then
            let mutable value : Boolean = (box (this.visitedList.get(index)) :?> Boolean)
            if (JR.same(value, this.booleanFactory.TRUE)) then
                jret <- true
                jflow <- 1
        else
            ()
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract visit : geographicMapCellPosition: GeographicMapCellPosition -> bool
    default this.visit(geographicMapCellPosition: GeographicMapCellPosition) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable index : int = this.list.indexOf(geographicMapCellPosition)
        let mutable value : Boolean = null
        if index <> (-1) then
            value <- (box (this.visitedList.get(index)) :?> Boolean)
            let mutable TRUE : Boolean = this.booleanFactory.TRUE
            if not (JR.same(value, TRUE)) then
                ignore (this.visitedList.set(index, TRUE))
                this.totalVisited <- this.totalVisited + 1
                jret <- true
                jflow <- 1
        else
            ()
        if jflow = 0 then
            jret <- false
            jflow <- 1
        jret
    
    abstract isAllVisited : unit -> bool
    default this.isAllVisited() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.totalVisited = (this.getSize() - 1) then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract isAllVisited2 : unit -> bool
    default this.isAllVisited2() : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        if this.totalVisited = this.getSize() then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract isPortionVisited : basicDecimal: BasicDecimal -> bool
    default this.isPortionVisited(basicDecimal: BasicDecimal) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable size : int = this.getSize()
        let mutable numberRequired : int = (size <<< basicDecimal.getScaledFactor()) / int (basicDecimal.getUnscaled())
        let mutable numberNotVisited : int = (this.getSize() - 1) - this.totalVisited
        if (size - numberNotVisited) > numberRequired then
            jret <- true
            jflow <- 1
        else
            jret <- false
            jflow <- 1
        jret
    
    abstract reset : unit -> unit
    default this.reset() : unit =
        let mutable localVisitedList : BasicArrayList = this.visitedList
        let mutable localFalseBoolean : Boolean = this.booleanFactory.FALSE
        let mutable size : int = localVisitedList.size()
        let mutable index : int = size - 1
        while index >= 0 do
            ignore (localVisitedList.set(index, localFalseBoolean))
            index <- index - 1
        this.totalVisited <- 0
    
    member this.paintNotVisitedRelativeToPoint(graphics: Graphics, tiledLayer: AllBinaryTiledLayer, point: GPoint) : unit =
        let mutable x : int = point.getX() - tiledLayer.getXP()
        let mutable y : int = point.getY() - tiledLayer.getYP()
        if this.halfWidth = 0 then
            this.halfWidth <- (graphics.getFont().stringWidth(this.MISSED_INFO) >>> 1)
        let mutable height : int = 2 * this.fontHeight
        this.animation.paintXY(graphics, (x + this.halfWidth), (y + (height)))
        ()
    
    abstract paintNotVisited : graphics: Graphics * geographicMapInterface: BasicGeographicMap -> unit
    default this.paintNotVisited(graphics: Graphics, geographicMapInterface: BasicGeographicMap) : unit =
        try
            this.myFontProcessor.process_(graphics)
            graphics.setColor(this.RED)
            let mutable localVisitedList : BasicArrayList = this.visitedList
            let mutable size : int = localVisitedList.size()
            let mutable geographicMapCellPosition : GeographicMapCellPosition = null
            let mutable isCellVisitedBoolean : Boolean = null
            let mutable index : int = size
            while ((index <- index - 1; index)) >= 0 do
                geographicMapCellPosition <- (box (this.list.get(index)) :?> GeographicMapCellPosition)
                isCellVisitedBoolean <- (box (localVisitedList.get(index)) :?> Boolean)
                if not (isCellVisitedBoolean.booleanValue()) then
                    this.paintNotVisitedRelativeToPoint(graphics, geographicMapInterface.getAllBinaryTiledLayer(), geographicMapCellPosition.getPoint())
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, "paintNotVisited", e)
            | _ -> reraise ()
    
    abstract init : unit -> unit
    default this.init() : unit =
        this.list.clear()
        this.visitedList.clear()
        this.totalVisited <- 0
    interface UpdateMyFontInterface with
        member this.updateMeasurement(jp0: Graphics) : unit = this.updateMeasurement(jp0)


