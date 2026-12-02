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
type GeologicalResourceInfoHudPaintable =
    inherit WaypointInfoHudPaintable
    [<DefaultValue(false)>] val mutable keyvalueDrawString : KeyValueDrawCharArray
    [<DefaultValue(false)>] val mutable fontHeight : int
    static member RESOURCES : string = "Resources: "
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeologicalResourceInfoHudPaintable.jclinitDone then
            GeologicalResourceInfoHudPaintable.jclinitDone <- true
            GeologicalResourceInfoHudPaintable.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_GeologicalResourceInfoHudPaintable() : unit =
        this.fontHeight <- 0
        ()
    
    new () as this =
        { inherit WaypointInfoHudPaintable() }
        then
            this.jfields_GeologicalResourceInfoHudPaintable()
            this.jctor1()
    member this.jctor1() : unit =
        this.keyvalueDrawString <- (new KeyValueDrawCharArray(GeologicalResourceInfoHudPaintable.RESOURCES, this.textX))
        ()
    
    override this.updateMeasurement(graphics: Graphics) : unit =
        base.updateMeasurement(graphics)
        let mutable font : Font = graphics.getFont()
        this.fontHeight <- (2 * font.getHeight())
    
    override this.updateSelectionInfo() : unit =
        base.updateSelectionInfo()
        let mutable rtsLayer : RTSLayer = (box (this.rtsLayerP) :?> RTSLayer)
        let mutable list_ : BasicArrayList = rtsLayer.geographicMapCellPositionAreaBase.getOccupyingGeographicMapCellPositionList()
        let mutable total : int = 0
        let mutable index : int = list_.size()
        while ((index <- index - 1; index)) >= 0 do
            let mutable geographicMapCellPosition : GeologicalGeographicMapCellPosition = (box (list_.get(index)) :?> GeologicalGeographicMapCellPosition)
            total <- total + geographicMapCellPosition.getGeologicalResource().getTotal()
        this.keyvalueDrawString.update(this.getPrimitiveLongUtil().getCharArray(total), this.getPrimitiveLongUtil().getCurrentTotalDigits())
        ()
    
    override this.paint(graphics: Graphics) : unit =
        base.paint(graphics)
        this.keyvalueDrawString.paint(graphics, (this.y + this.fontHeight))
        ()


