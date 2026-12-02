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
type TiledLayerUtil =
    [<DefaultValue(false)>] static val mutable private jcell_instance : TiledLayerUtil
    static member instance with get() : TiledLayerUtil = (TiledLayerUtil.jclinit(); TiledLayerUtil.jcell_instance) and set (jvalue: TiledLayerUtil) = (TiledLayerUtil.jclinit(); TiledLayerUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TiledLayerUtil.jclinitDone then
            TiledLayerUtil.jclinitDone <- true
            TiledLayerUtil.jclinitBody()
    static member private jclinitBody() : unit =
        TiledLayerUtil.jcell_instance <- (new TiledLayerUtil())
        ()
    new () =
        {  }
    
    static member getInstance() : TiledLayerUtil =
        TiledLayerUtil.instance
    
    abstract keepOnBorderdMapX : terrainTiledLayer: AllBinaryTiledLayer * x: int * width: int * mapBorderBufferWidth: int -> int
    default this.keepOnBorderdMapX(terrainTiledLayer: AllBinaryTiledLayer, x: int, width: int, mapBorderBufferWidth: int) : int =
        let mutable newX : int = x
        let mutable maxRight : int = (terrainTiledLayer.getWidth() - width) - mapBorderBufferWidth
        if (x + width) > maxRight then
            newX <- maxRight
        if x < mapBorderBufferWidth then
            newX <- mapBorderBufferWidth
        newX
    
    abstract keepOnBorderdMapY : terrainTiledLayer: AllBinaryTiledLayer * y: int * height: int * mapBorderBufferHeight: int -> int
    default this.keepOnBorderdMapY(terrainTiledLayer: AllBinaryTiledLayer, y: int, height: int, mapBorderBufferHeight: int) : int =
        let mutable newY : int = y
        let mutable maxBottom : int = (terrainTiledLayer.getHeight() - height) - mapBorderBufferHeight
        if (y + height) > maxBottom then
            newY <- maxBottom
        if y < mapBorderBufferHeight then
            newY <- mapBorderBufferHeight
        newY
    
    abstract keepOnMapX : terrainTiledLayer: AllBinaryTiledLayer * x: int * width: int -> int
    default this.keepOnMapX(terrainTiledLayer: AllBinaryTiledLayer, x: int, width: int) : int =
        let mutable newX : int = x
        let mutable maxRight : int = terrainTiledLayer.getWidth() - width
        if x >= maxRight then
            newX <- maxRight
        if x < 0 then
            newX <- 0
        newX
    
    abstract keepOnMapY : terrainTiledLayer: AllBinaryTiledLayer * y: int * height: int -> int
    default this.keepOnMapY(terrainTiledLayer: AllBinaryTiledLayer, y: int, height: int) : int =
        let mutable newY : int = y
        let mutable maxBottom : int = terrainTiledLayer.getHeight() - height
        if y >= maxBottom then
            newY <- maxBottom
        if y < 0 then
            newY <- 0
        newY


