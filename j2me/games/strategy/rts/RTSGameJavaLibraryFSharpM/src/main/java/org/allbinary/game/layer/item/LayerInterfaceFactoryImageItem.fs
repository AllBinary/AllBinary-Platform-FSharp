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
type LayerInterfaceFactoryImageItem =
    inherit ABCustomImageItem
    [<DefaultValue(false)>] val mutable animationArray : Animation[]
    [<DefaultValue(false)>] val mutable layerInterfaceFactoryInterface : LayerInterfaceFactoryInterface
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LayerInterfaceFactoryImageItem.jclinitDone then
            LayerInterfaceFactoryImageItem.jclinitDone <- true
            LayerInterfaceFactoryImageItem.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (label: string, img: Image, layout: int, altText: string, basicColor: BasicColor, animationArray: Animation[], layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface) as this =
        { inherit ABCustomImageItem(label, img, layout, altText, basicColor, 0) }
        then
            this.jctor1(label, img, layout, altText, basicColor, animationArray, layerInterfaceFactoryInterface)
    member this.jctor1(label: string, img: Image, layout: int, altText: string, basicColor: BasicColor, animationArray: Animation[], layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface) : unit =
        ()
        this.animationArray <- animationArray
        this.layerInterfaceFactoryInterface <- layerInterfaceFactoryInterface
        ()
    
    abstract getLayerInterfaceFactoryInterface : unit -> LayerInterfaceFactoryInterface
    default this.getLayerInterfaceFactoryInterface() : LayerInterfaceFactoryInterface =
        this.layerInterfaceFactoryInterface
    
    override this.paintXY(graphics: Graphics, x: int, y: int) : unit =
        base.paintXY(graphics, x, y)
        let mutable index : int = this.animationArray.Length
        while ((index <- index - 1; index)) >= 0 do
            this.animationArray.[index].paintXY(graphics, x, y)


