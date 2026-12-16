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

[<JavaTypeName("org.allbinary.game.layer.geographic.map.ImageMiniMapLayer")>]
[<AllowNullLiteral>]
type ImageMiniMapLayer =
    inherit MiniMapLayer
    [<DefaultValue(false)>] val mutable image : Image
    [<DefaultValue(false)>] val mutable anchor : int
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageMiniMapLayer.jclinitDone then
            ImageMiniMapLayer.jclinitDone <- true
            ImageMiniMapLayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_ImageMiniMapLayer() : unit =
        this.image <- NullImage.NULL_IMAGE
        this.anchor <- Anchor.TOP_LEFT
        ()
    
    new (geographicMapInterface: BasicGeographicMap, viewPosition: ViewPositionBase) as this =
        { inherit MiniMapLayer(geographicMapInterface, viewPosition) }
        then JR.javaConstructor(this, typeof<ImageMiniMapLayer>, fun () ->
            this.jfields_ImageMiniMapLayer()
            ())
    
    override this.init() : unit =
        let mutable aWidth : int = this.allBinaryTiledLayer.getWidth()
        let mutable aHeight : int = this.allBinaryTiledLayer.getHeight()
        this.image <- PaintableToImageUtil.getImage(this.allBinaryTiledLayer, aWidth, aHeight)
    
    override this.paint(graphics: Graphics) : unit =
        graphics.drawImage(this.image, this.x, this.y, this.anchor)
        this.paintDots(graphics)
        ()


