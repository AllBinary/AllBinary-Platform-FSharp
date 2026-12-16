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
type BasicDirectionAIHelper =
    [<DefaultValue(false)>] val mutable name : string
    [<DefaultValue(false)>] val mutable angleInfo : AngleInfo
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicDirectionAIHelper.jclinitDone then
            BasicDirectionAIHelper.jclinitDone <- true
            BasicDirectionAIHelper.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (name: string, angleInfo: AngleInfo) as this =
        {  }
        then
            this.jctor1(name, angleInfo)
    member this.jctor1(name: string, angleInfo: AngleInfo) : unit =
        this.name <- name
        this.angleInfo <- angleInfo
        ()
    
    member this.turnAI(frame: int) : int =
        let mutable keyDirection : int = -1
        let mutable directionAngle : int = this.angleInfo.getAngleIncrementInfo().getFrameAngle(frame)
        let mutable angle : int16 = this.angleInfo.getAngle()
        let mutable degrees : int = JMath.abs((directionAngle - int (int (angle))))
        if degrees < 180 then
            if int (int (angle)) > directionAngle then
                keyDirection <- Canvas.LEFT
            elif int (int (angle)) < directionAngle then
                keyDirection <- Canvas.RIGHT
        else
            if int (int (angle)) > directionAngle then
                keyDirection <- Canvas.RIGHT
            elif int (int (angle)) < directionAngle then
                keyDirection <- Canvas.LEFT
        keyDirection
    
    member this.getAIKeyPressed(frame: Integer) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable angle : int16 = int16 (this.angleInfo.getAngleIncrementInfo().getFrameAngle(frame.intValue()))
        if this.angleInfo.getAngle() <> angle then
            jret <- this.turnAI(frame.intValue())
            jflow <- 1
        else
            jret <- Canvas.UP
            jflow <- 1
        jret
    
    abstract getAIKeyPressedFromDirection : geographicMapDirectionData: Direction -> int
    default this.getAIKeyPressedFromDirection(geographicMapDirectionData: Direction) : int =
        let mutable keyDirection : int = -1
        let mutable angleIncrementInfo : AngleIncrementInfo = this.angleInfo.getAngleIncrementInfo()
        let mutable directionFactory : DirectionFactory = DirectionFactory.getInstance()
        if (JR.same(geographicMapDirectionData, directionFactory.DOWN)) then
            keyDirection <- this.getAIKeyPressed(angleIncrementInfo.DOWN_FRAME)
        elif (JR.same(geographicMapDirectionData, directionFactory.UP)) then
            keyDirection <- this.getAIKeyPressed(angleIncrementInfo.UP_FRAME)
        elif (JR.same(geographicMapDirectionData, directionFactory.LEFT)) then
            keyDirection <- this.getAIKeyPressed(angleIncrementInfo.LEFT_FRAME)
        elif (JR.same(geographicMapDirectionData, directionFactory.RIGHT)) then
            keyDirection <- this.getAIKeyPressed(angleIncrementInfo.RIGHT_FRAME)
        keyDirection
    
    abstract getAngleInfoP : unit -> AngleInfo
    default this.getAngleInfoP() : AngleInfo =
        this.angleInfo
    
    abstract getName : unit -> string
    default this.getName() : string =
        this.name


