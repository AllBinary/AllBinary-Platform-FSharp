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
type PathFindingNode =
    [<DefaultValue(false)>] val mutable parent : obj
    [<DefaultValue(false)>] val mutable geographicMapCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingNode.jclinitDone then
            PathFindingNode.jclinitDone <- true
            PathFindingNode.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_PathFindingNode() : unit =
        this.parent <- NullUtil.getInstance().NULL_OBJECT
        this.geographicMapCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        ()
    
    new (parent: obj, geographicMapCellPosition: GeographicMapCellPosition) as this =
        {  }
        then
            this.jfields_PathFindingNode()
            this.jctor1(parent, geographicMapCellPosition)
    member this.jctor1(parent: obj, geographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.parent <- parent
        this.setGeographicMapCellPositionP(geographicMapCellPosition)
        if (JR.same(this.geographicMapCellPosition, SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION)) then
            raise ((new JException("No GeographicMapCellPosition")))
        ()
    
    abstract getParentP : unit -> PathFindingNode
    default this.getParentP() : PathFindingNode =
        (box (this.parent) :?> PathFindingNode)
    
    abstract setGeographicMapCellPositionP : geographicMapCellPosition: GeographicMapCellPosition -> unit
    default this.setGeographicMapCellPositionP(geographicMapCellPosition: GeographicMapCellPosition) : unit =
        this.geographicMapCellPosition <- geographicMapCellPosition
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(JR.getClass(this)))
        ignore (stringBuffer.append(CommonLabels.getInstance().COLON_SEP))
        ignore (stringBuffer.append(" Path: "))
        ignore (stringBuffer.append(this.geographicMapCellPosition.ToString()))
        let mutable pathFindingNode : PathFindingNode = this.getParentP()
        while not (JR.same(pathFindingNode, null)) do
            ignore (stringBuffer.append(pathFindingNode.geographicMapCellPosition.ToString()))
            ignore (stringBuffer.append(CommonSeps.getInstance().SPACE))
            pathFindingNode <- pathFindingNode.getParentP()
        stringBuffer.ToString()


