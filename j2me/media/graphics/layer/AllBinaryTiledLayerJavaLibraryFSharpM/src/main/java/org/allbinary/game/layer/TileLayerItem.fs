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
type TileLayerItem =
    inherit ABCustomItem
    [<DefaultValue(false)>] val mutable tiledLayer : AllBinaryTiledLayer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TileLayerItem.jclinitDone then
            TileLayerItem.jclinitDone <- true
            TileLayerItem.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (label: string, tiledLayer: AllBinaryTiledLayer, layout: int, altText: string, backgroundBasicColor: BasicColor, foregroundBasicColor: BasicColor) as this =
        { inherit ABCustomItem(label, backgroundBasicColor, foregroundBasicColor) }
        then
            this.jctor1(label, tiledLayer, layout, altText, backgroundBasicColor, foregroundBasicColor)
    member this.jctor1(label: string, tiledLayer: AllBinaryTiledLayer, layout: int, altText: string, backgroundBasicColor: BasicColor, foregroundBasicColor: BasicColor) : unit =
        ()
        this.tiledLayer <- tiledLayer
        ()
    
    override this.setOwner(owner: Screen) : unit =
        ()
    
    override this.getMinimumWidth() : int =
        this.tiledLayer.getWidth()
    
    override this.getMinimumHeight() : int =
        this.tiledLayer.getHeight()
    
    abstract getMinContentHeight : unit -> int
    default this.getMinContentHeight() : int =
        this.tiledLayer.getHeight()
    
    abstract getMinContentWidth : unit -> int
    default this.getMinContentWidth() : int =
        this.tiledLayer.getWidth()
    
    abstract getPrefContentHeight : width: int -> int
    default this.getPrefContentHeight(width: int) : int =
        this.tiledLayer.getHeight()
    
    abstract getPrefContentWidth : height: int -> int
    default this.getPrefContentWidth(height: int) : int =
        this.tiledLayer.getWidth()
    
    override this.paintXY(graphics: Graphics, x: int, y: int) : unit =
        this.tiledLayer.setPosition(x, y, this.tiledLayer.getZP())
        this.tiledLayer.paint(graphics)
        ()
    
    override this.paintUnselected(graphics: Graphics, x: int, y: int) : unit =
        ()
    
    override this.getLabel() : string =
        base.getLabel()
    interface ABCustomItemInterface with
        member this.getMinimumWidth() : int = this.getMinimumWidth()
        member this.getMinimumHeight() : int = this.getMinimumHeight()
        member this.getLabel() : string = this.getLabel()
        member this.paintXY(jp0: Graphics, jp1: int, jp2: int) : unit = this.paintXY(jp0, jp1, jp2)
        member this.paintUnselected(jp0: Graphics, jp1: int, jp2: int) : unit = this.paintUnselected(jp0, jp1, jp2)


