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
type GeographicMapDirectionUtil =
    [<DefaultValue(false)>] val mutable MESSAGE : string
    [<DefaultValue(false)>] val mutable ERROR : string
    [<DefaultValue(false)>] val mutable EQUAL : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : GeographicMapDirectionUtil
    static member instance with get() : GeographicMapDirectionUtil = (GeographicMapDirectionUtil.jclinit(); GeographicMapDirectionUtil.jcell_instance) and set (jvalue: GeographicMapDirectionUtil) = (GeographicMapDirectionUtil.jclinit(); GeographicMapDirectionUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapDirectionUtil.jclinitDone then
            GeographicMapDirectionUtil.jclinitDone <- true
            GeographicMapDirectionUtil.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapDirectionUtil.jcell_instance <- (new GeographicMapDirectionUtil())
        ()
    member this.jfields_GeographicMapDirectionUtil() : unit =
        this.MESSAGE <- "Cell Position should have been cached!!!"
        this.ERROR <- "Error: "
        this.EQUAL <- " == "
        ()
    
    static member getInstance() : GeographicMapDirectionUtil =
        GeographicMapDirectionUtil.instance
    
    new () as this =
        {  }
        then
            this.jfields_GeographicMapDirectionUtil()
    
    abstract getDirectionFromCellPositionToAdjacentCellPosition : fromGeographicMapCellPosition: GeographicMapCellPosition * toGeographicMapCellPosition: GeographicMapCellPosition -> Direction
    default this.getDirectionFromCellPositionToAdjacentCellPosition(fromGeographicMapCellPosition: GeographicMapCellPosition, toGeographicMapCellPosition: GeographicMapCellPosition) : Direction =
        let mutable jflow = 0
        let mutable jret : Direction = Unchecked.defaultof<Direction>
        let mutable fromColumn : int = fromGeographicMapCellPosition.getColumn()
        let mutable fromRow : int = fromGeographicMapCellPosition.getRow()
        let mutable goColumn : int = toGeographicMapCellPosition.getColumn()
        let mutable goRow : int = toGeographicMapCellPosition.getRow()
        let mutable directionFactory : DirectionFactory = DirectionFactory.getInstance()
        if (fromColumn - 1) = goColumn then
            jret <- directionFactory.LEFT
            jflow <- 1
        elif (fromColumn + 1) = goColumn then
            jret <- directionFactory.RIGHT
            jflow <- 1
        elif (fromRow - 1) = goRow then
            jret <- directionFactory.UP
            jflow <- 1
        elif (fromRow + 1) = goRow then
            jret <- directionFactory.DOWN
            jflow <- 1
        elif (JR.same(fromGeographicMapCellPosition, toGeographicMapCellPosition)) then
            jret <- directionFactory.NO_DIRECTION
            jflow <- 1
        elif (fromRow = goRow) && (fromColumn = goColumn) then
            raise ((new JException(this.MESSAGE)))
        if jflow = 0 then
            jret <- directionFactory.NOT_BORDERED_WITH
            jflow <- 1
        jret
    
    abstract getEightDirectionFromCellPositionToAdjacentCellPosition : fromGeographicMapCellPosition: GeographicMapCellPosition * toGeographicMapCellPosition: GeographicMapCellPosition -> Direction
    default this.getEightDirectionFromCellPositionToAdjacentCellPosition(fromGeographicMapCellPosition: GeographicMapCellPosition, toGeographicMapCellPosition: GeographicMapCellPosition) : Direction =
        let mutable jflow = 0
        let mutable jret : Direction = Unchecked.defaultof<Direction>
        let mutable fromColumn : int = fromGeographicMapCellPosition.getColumn()
        let mutable fromRow : int = fromGeographicMapCellPosition.getRow()
        let mutable goColumn : int = toGeographicMapCellPosition.getColumn()
        let mutable goRow : int = toGeographicMapCellPosition.getRow()
        let mutable directionFactory : DirectionFactory = DirectionFactory.getInstance()
        if fromRow = goRow then
            if (fromColumn - 1) = goColumn then
                jret <- directionFactory.LEFT
                jflow <- 1
            elif (fromColumn + 1) = goColumn then
                jret <- directionFactory.RIGHT
                jflow <- 1
        elif (fromRow - 1) = goRow then
            if fromColumn = goColumn then
                jret <- directionFactory.UP
                jflow <- 1
            if jflow = 0 then
                if (fromColumn - 1) = goColumn then
                    jret <- directionFactory.UP_LEFT
                    jflow <- 1
                elif (fromColumn + 1) = goColumn then
                    jret <- directionFactory.UP_RIGHT
                    jflow <- 1
        elif (fromRow + 1) = goRow then
            if fromColumn = goColumn then
                jret <- directionFactory.DOWN
                jflow <- 1
            if jflow = 0 then
                if (fromColumn - 1) = goColumn then
                    jret <- directionFactory.DOWN_LEFT
                    jflow <- 1
                elif (fromColumn + 1) = goColumn then
                    jret <- directionFactory.DOWN_RIGHT
                    jflow <- 1
        elif (JR.same(fromGeographicMapCellPosition, toGeographicMapCellPosition)) then
            jret <- directionFactory.NO_DIRECTION
            jflow <- 1
        elif (fromRow = goRow) && (fromColumn = goColumn) then
            raise ((new JException(this.MESSAGE)))
        if jflow = 0 then
            jret <- directionFactory.NOT_BORDERED_WITH
            jflow <- 1
        jret
    
    abstract getDirectionFromCellPositionToCellPosition : fromGeographicMapCellPosition: GeographicMapCellPosition * toGeographicMapCellPosition: GeographicMapCellPosition -> Direction
    default this.getDirectionFromCellPositionToCellPosition(fromGeographicMapCellPosition: GeographicMapCellPosition, toGeographicMapCellPosition: GeographicMapCellPosition) : Direction =
        let mutable jflow = 0
        let mutable jret : Direction = Unchecked.defaultof<Direction>
        let mutable fromColumn : int = fromGeographicMapCellPosition.getColumn()
        let mutable fromRow : int = fromGeographicMapCellPosition.getRow()
        let mutable goColumn : int = toGeographicMapCellPosition.getColumn()
        let mutable goRow : int = toGeographicMapCellPosition.getRow()
        let mutable directionFactory : DirectionFactory = DirectionFactory.getInstance()
        if fromColumn > goColumn then
            jret <- directionFactory.LEFT
            jflow <- 1
        elif fromColumn < goColumn then
            jret <- directionFactory.RIGHT
            jflow <- 1
        elif fromRow > goRow then
            jret <- directionFactory.UP
            jflow <- 1
        elif fromRow < goRow then
            jret <- directionFactory.DOWN
            jflow <- 1
        if jflow = 0 then
            let mutable stringMaker : StringMaker = (new StringMaker())
            let mutable string_ : string = stringMaker.append(CellPosition.toStringCellPosition(fromGeographicMapCellPosition)).append(" == ").append(CellPosition.toStringCellPosition(toGeographicMapCellPosition)).ToString()
            ignore (stringMaker.delete(0, stringMaker.length()))
            raise ((new JException(stringMaker.append("Error: ").append(string_).ToString())))
        jret
    
    abstract getEightDirectionFromCellPositionToCellPosition : fromGeographicMapCellPosition: GeographicMapCellPosition * toGeographicMapCellPosition: GeographicMapCellPosition -> Direction
    default this.getEightDirectionFromCellPositionToCellPosition(fromGeographicMapCellPosition: GeographicMapCellPosition, toGeographicMapCellPosition: GeographicMapCellPosition) : Direction =
        let mutable jflow = 0
        let mutable jret : Direction = Unchecked.defaultof<Direction>
        let mutable fromColumn : int = fromGeographicMapCellPosition.getColumn()
        let mutable fromRow : int = fromGeographicMapCellPosition.getRow()
        let mutable goColumn : int = toGeographicMapCellPosition.getColumn()
        let mutable goRow : int = toGeographicMapCellPosition.getRow()
        let mutable directionFactory : DirectionFactory = DirectionFactory.getInstance()
        if (JR.same(fromGeographicMapCellPosition, toGeographicMapCellPosition)) then
            jret <- directionFactory.NO_DIRECTION
            jflow <- 1
        elif fromRow = goRow then
            if fromColumn > goColumn then
                jret <- directionFactory.LEFT
                jflow <- 1
            elif fromColumn < goColumn then
                jret <- directionFactory.RIGHT
                jflow <- 1
        elif fromRow > goRow then
            if fromColumn > goColumn then
                jret <- directionFactory.UP_LEFT
                jflow <- 1
            elif fromColumn < goColumn then
                jret <- directionFactory.UP_RIGHT
                jflow <- 1
            elif fromColumn = goColumn then
                jret <- directionFactory.UP
                jflow <- 1
        elif fromRow < goRow then
            if fromColumn > goColumn then
                jret <- directionFactory.DOWN_LEFT
                jflow <- 1
            elif fromColumn < goColumn then
                jret <- directionFactory.DOWN_RIGHT
                jflow <- 1
            elif fromColumn = goColumn then
                jret <- directionFactory.DOWN
                jflow <- 1
        if jflow = 0 then
            let mutable stringBuffer : StringMaker = (new StringMaker())
            ignore (stringBuffer.append(this.ERROR))
            ignore (stringBuffer.append(CellPosition.toStringCellPosition(fromGeographicMapCellPosition)))
            ignore (stringBuffer.append(this.EQUAL))
            ignore (stringBuffer.append(CellPosition.toStringCellPosition(toGeographicMapCellPosition)))
            raise ((new JException(stringBuffer.ToString())))
        jret


