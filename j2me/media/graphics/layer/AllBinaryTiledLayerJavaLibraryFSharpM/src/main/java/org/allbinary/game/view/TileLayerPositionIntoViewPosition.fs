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
type TileLayerPositionIntoViewPosition =
    inherit ViewPosition
    [<DefaultValue(false)>] val mutable tiledLayer : Layer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TileLayerPositionIntoViewPosition.jclinitDone then
            TileLayerPositionIntoViewPosition.jclinitDone <- true
            TileLayerPositionIntoViewPosition.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_TileLayerPositionIntoViewPosition() : unit =
        this.tiledLayer <- NullLayer.getInstance()
        ()
    
    new () as this =
        { inherit ViewPosition(0, 0, 0) }
        then
            this.jfields_TileLayerPositionIntoViewPosition()
    
    override this.getX() : int =
        base.getX() - this.tiledLayer.getXP()
    
    override this.getY() : int =
        base.getY() - this.tiledLayer.getYP()
    
    override this.getZ() : int =
        base.getZ() - this.tiledLayer.getZP()
    
    abstract setTiledLayer : tiledLayer: AllBinaryTiledLayer -> unit
    default this.setTiledLayer(tiledLayer: AllBinaryTiledLayer) : unit =
        this.tiledLayer <- tiledLayer


