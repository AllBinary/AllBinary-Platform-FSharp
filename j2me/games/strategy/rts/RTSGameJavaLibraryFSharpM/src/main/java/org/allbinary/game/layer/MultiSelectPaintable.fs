namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type MultiSelectPaintable =
    inherit SelectionHudPaintable
    [<DefaultValue(false)>] val mutable rootNameList : BasicArrayList
    [<DefaultValue(false)>] val mutable totalCharArray : char[]
    [<DefaultValue(false)>] val mutable rootNamesString : string
    [<DefaultValue(false)>] val mutable TOTAL : string
    [<DefaultValue(false)>] val mutable backgroundColor : int
    [<DefaultValue(false)>] val mutable totalWidth : int
    [<DefaultValue(false)>] val mutable textLine2Y : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not MultiSelectPaintable.jclinitDone then
            MultiSelectPaintable.jclinitDone <- true
            MultiSelectPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_MultiSelectPaintable() : unit =
        this.rootNameList <- (new BasicArrayListD())
        this.totalCharArray <- NullUtil.getInstance().NULL_CHAR_ARRAY
        this.rootNamesString <- StringUtil.getInstance().EMPTY_STRING
        this.TOTAL <- "Total Selected: "
        this.backgroundColor <- BasicColorFactory.getInstance().GREY.intValue()
        ()
    
    new () as this =
        { inherit SelectionHudPaintable() }
        then
            this.jfields_MultiSelectPaintable()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        base.updateMeasurement(graphics)
        let mutable font : Font = graphics.getFont()
        this.totalWidth <- font.stringWidth(this.TOTAL)
        this.textLine2Y <- (this.y + font.getHeight())
    
    abstract update : list_: BasicArrayList -> unit
    default this.update(list_: BasicArrayList) : unit =
        this.clear()
        let mutable size : int = list_.size()
        this.totalCharArray <- this.getPrimitiveLongUtil().getCharArray(size)
        let mutable index : int = list_.size() - 1
        while index >= 0 do
            let mutable rtsLayer : RTSLayer = (box (list_.get(index)) :?> RTSLayer)
            if not (this.rootNameList.contains(rtsLayer.getRootName())) then
                ignore (this.rootNameList.add(rtsLayer.getRootName()))
            index <- index - 1
        let mutable COMMA_SEP : string = CommonSeps.getInstance().COMMA_SEP
        let mutable stringBuffer : StringMaker = (new StringMaker())
        let mutable index : int = this.rootNameList.size() - 1
        while index >= 0 do
            let mutable rootName : string = (box (this.rootNameList.get(index)) :?> string)
            ignore (stringBuffer.append(rootName))
            if index <> 0 then
                ignore (stringBuffer.append(COMMA_SEP))
            index <- index - 1
        this.rootNamesString <- stringBuffer.ToString()
    
    member this.clear() : unit =
        this.rootNameList.clear()
        ()
    
    override this.paint(graphics: Graphics) : unit =
        graphics.setColor(this.backgroundColor)
        graphics.drawRect(this.getX(), this.y, this.getWidth(), this.getHeight())
        graphics.setColor(this.getColor())
        graphics.drawString(this.TOTAL, this.textX, this.y, 0)
        graphics.drawChars(this.totalCharArray, 0, this.getPrimitiveLongUtil().getCurrentTotalDigits(), (this.textX + this.totalWidth), this.y, 0)
        graphics.drawString(this.rootNamesString, this.textX, this.textLine2Y, 0)
        ()


