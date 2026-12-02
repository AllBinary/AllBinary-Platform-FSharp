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
type StaticTileLayerIntoPositionViewPosition =
    inherit ViewPosition
    [<DefaultValue(false)>] static val mutable private jcell_tiledLayer : Layer
    static member tiledLayer with get() : Layer = (StaticTileLayerIntoPositionViewPosition.jclinit(); StaticTileLayerIntoPositionViewPosition.jcell_tiledLayer) and set (jvalue: Layer) = (StaticTileLayerIntoPositionViewPosition.jclinit(); StaticTileLayerIntoPositionViewPosition.jcell_tiledLayer <- jvalue)
    [<DefaultValue(false)>] static val mutable private jcell_layer : AllBinaryLayer
    static member layer with get() : AllBinaryLayer = (StaticTileLayerIntoPositionViewPosition.jclinit(); StaticTileLayerIntoPositionViewPosition.jcell_layer) and set (jvalue: AllBinaryLayer) = (StaticTileLayerIntoPositionViewPosition.jclinit(); StaticTileLayerIntoPositionViewPosition.jcell_layer <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not StaticTileLayerIntoPositionViewPosition.jclinitDone then
            StaticTileLayerIntoPositionViewPosition.jclinitDone <- true
            StaticTileLayerIntoPositionViewPosition.jclinitBody()
    static member private jclinitBody() : unit =
        StaticTileLayerIntoPositionViewPosition.jcell_tiledLayer <- NullLayer.getInstance()
        StaticTileLayerIntoPositionViewPosition.jcell_layer <- AllBinaryLayer.NULL_ALLBINARY_LAYER
        ()
    
    new () =
        { inherit ViewPosition(0, 0, 0) }
    
    override this.getX() : int =
        base.getX() - StaticTileLayerIntoPositionViewPosition.tiledLayer.getXP()
    
    override this.getY() : int =
        base.getY() - StaticTileLayerIntoPositionViewPosition.tiledLayer.getYP()
    
    override this.getZ() : int =
        base.getZ() - StaticTileLayerIntoPositionViewPosition.tiledLayer.getZP()
    
    static member setTiledLayer(tiledLayer: AllBinaryTiledLayer) : unit =
        StaticTileLayerIntoPositionViewPosition.tiledLayer <- tiledLayer


