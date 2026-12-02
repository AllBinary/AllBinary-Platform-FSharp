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
type UnitItemArrayFactory =
    [<DefaultValue(false)>] val mutable commonSeps : CommonSeps
    [<DefaultValue(false)>] val mutable basicColor : BasicColor
    [<DefaultValue(false)>] val mutable resources : BasicGameResources[]
    [<DefaultValue(false)>] static val mutable private jcell_ITEMS : ABCustomItem[]
    static member ITEMS with get() : ABCustomItem[] = (UnitItemArrayFactory.jclinit(); UnitItemArrayFactory.jcell_ITEMS) and set (jvalue: ABCustomItem[]) = (UnitItemArrayFactory.jclinit(); UnitItemArrayFactory.jcell_ITEMS <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitItemArrayFactory.jclinitDone then
            UnitItemArrayFactory.jclinitDone <- true
            UnitItemArrayFactory.jclinitBody()
    static member private jclinitBody() : unit =
        UnitItemArrayFactory.jcell_ITEMS <- CustomItemUtil.getInstance().CUSTOM_ITEM_ARRAY
        ()
    member this.jfields_UnitItemArrayFactory() : unit =
        this.commonSeps <- CommonSeps.getInstance()
        this.basicColor <- BasicColorFactory.getInstance().WHITE
        ()
    
    new (resources: BasicGameResources[]) as this =
        {  }
        then
            this.jfields_UnitItemArrayFactory()
            this.jctor1(resources)
    member this.jctor1(resources: BasicGameResources[]) : unit =
        this.resources <- resources
        ()
    
    abstract createFlagItem : flagResources: FlagGameResources * layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface -> ABCustomItem
    default this.createFlagItem(flagResources: FlagGameResources, layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface) : ABCustomItem =
        let mutable name : string = flagResources.NAME
        let mutable index : int = JString.indexOf(name, this.commonSeps.SPACE)
        if index >= 0 then
            name <- JString.substring(name, index)
        this.createNamedFlagItem(flagResources, name, layerInterfaceFactoryInterface)
    
    abstract createNamedFlagItem : flagResources: FlagGameResources * name: string * layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface -> ABCustomItem
    default this.createNamedFlagItem(flagResources: FlagGameResources, name: string, layerInterfaceFactoryInterface: LayerInterfaceFactoryInterface) : ABCustomItem =
        let mutable IMAGE_CACHE : ImageCache = GameFeatureImageCacheFactory.getInstance()
        let mutable image : Image = IMAGE_CACHE.getWithKey(flagResources.RESOURCE_ICON)
        let mutable item : ABCustomItem = (new LayerInterfaceFactoryImageItem(name, image, LcduiImageItem.LAYOUT_DEFAULT, flagResources.NAME, this.basicColor, ([| (new RTSLayerTextAnimation(RTSGameStrings.getInstance().DRAGGABLE, image)) |] : Animation[]), layerInterfaceFactoryInterface))
        item
    
    abstract getItems : unit -> ABCustomItem[]
    default this.getItems() : ABCustomItem[] =
        UnitItemArrayFactory.ITEMS
    
    abstract getResources : unit -> BasicGameResources[]
    default this.getResources() : BasicGameResources[] =
        this.resources
    
    abstract indexOf : basicGameResources: BasicGameResources -> int
    default this.indexOf(basicGameResources: BasicGameResources) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        let mutable index : int = this.resources.Length - 1
        while jflow = 0 && (index >= 0) do
            if (JR.same(this.resources.[index], basicGameResources)) then
                jret <- index
                jflow <- 1
            if jflow = 200001 then jflow <- 0
            if jflow = 0 then index <- index - 1
        if jflow = 100001 then jflow <- 0
        if jflow = 0 then
            jret <- -1
            jflow <- 1
        jret
    interface ItemArraySingletonFactoryInterface with
        member this.getItems() : ABCustomItem[] = this.getItems()


