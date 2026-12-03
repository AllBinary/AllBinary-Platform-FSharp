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
type RTSFormInput =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable groupCommonFactory : GroupCommonFactory
    [<DefaultValue(false)>] val mutable hashtable : ABHashtable
    [<DefaultValue(false)>] val mutable newUnconstructedRTSLayerInterfaceArray : CollidableDestroyableDamageableLayer[]
    [<DefaultValue(false)>] val mutable groupInterfaceArray : Group[]
    [<DefaultValue(false)>] val mutable selectedGeographicCellPosition : GeographicMapCellPosition
    [<DefaultValue(false)>] val mutable stickyItemSelected : bool
    [<DefaultValue(false)>] val mutable selectedStickyItemIndex : int
    [<DefaultValue(false)>] val mutable selectedStickyItem : ABCustomItem
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSFormInput.jclinitDone then
            RTSFormInput.jclinitDone <- true
            RTSFormInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_RTSFormInput() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.groupCommonFactory <- GroupCommonFactory.getInstance()
        this.hashtable <- StdUtil.getInstance().createHashtable()
        this.newUnconstructedRTSLayerInterfaceArray <- (Array.zeroCreate<CollidableDestroyableDamageableLayer> (7))
        this.selectedGeographicCellPosition <- SimpleGeographicMapCellPositionFactory.NULL_GEOGRAPHIC_MAP_CELL_POSITION
        this.selectedStickyItem <- ABCustomItem.getNullInstance()
        ()
    
    new (groupInterfaceArray: Group[]) as this =
        {  }
        then
            this.jfields_RTSFormInput()
            this.jctor1(groupInterfaceArray)
    member this.jctor1(groupInterfaceArray: Group[]) : unit =
        let mutable size : int = this.newUnconstructedRTSLayerInterfaceArray.Length
        let mutable index : int = 0
        while index < size do
            this.newUnconstructedRTSLayerInterfaceArray.[index] <- CollidableDestroyableDamageableLayer.getNullInstance()
            index <- index + 1
        this.groupInterfaceArray <- groupInterfaceArray
        ignore (this.hashtable.put(DirectionFactory.getInstance().NAME, DirectionFactory.getInstance().DOWN))
        if not (JR.same(groupInterfaceArray, null)) then
            ignore (this.hashtable.put(this.groupCommonFactory.ID, groupInterfaceArray))
        ()
    
    abstract setAllBinaryGameLayerManager : allBinaryGameLayerManager: AllBinaryGameLayerManager -> unit
    default this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        ()
    
    abstract processAtPoint : associatedRtsLayer: CollidableDestroyableDamageableLayer * rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * point: GPoint -> unit
    default this.processAtPoint(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, point: GPoint) : unit =
        let mutable jflow = 0
        let mutable index : int = this.getIndexAt(rtsPlayerLayerInterface, point)
        if index < 0 then
            jflow <- 1
        if jflow = 0 then
            let mutable scrollSelectionForm : ScrollSelectionForm = rtsPlayerLayerInterface.getCurrentScrollSelectionForm()
            let mutable item : ABCustomItem = (box (scrollSelectionForm.get(index)) :?> ABCustomItem)
            if (JR.same(item, null)) then
                jflow <- 1
            if jflow = 0 then
                this.processGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
        ()
    
    abstract process_ : layerManager: AllBinaryLayerManager -> unit
    default this.process_(layerManager: AllBinaryLayerManager) : unit =
        this.setAllBinaryGameLayerManager((box (layerManager) :?> AllBinaryGameLayerManager))
        ()
    
    abstract processGameSpecific : associatedRtsLayer: CollidableDestroyableDamageableLayer * rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * item: ABCustomItem * index: int -> unit
    default this.processGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, index: int) : unit =
        ()
    
    abstract processSticky : associatedRtsLayer: CollidableDestroyableDamageableLayer * rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * point: GPoint -> bool
    default this.processSticky(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, point: GPoint) : bool =
        let mutable jflow = 0
        let mutable jret : bool = Unchecked.defaultof<bool>
        let mutable index : int = this.getIndexAt(rtsPlayerLayerInterface, point)
        if index < 0 then
            jret <- false
            jflow <- 1
        if jflow = 0 then
            let mutable scrollSelectionForm : ScrollSelectionForm = rtsPlayerLayerInterface.getCurrentScrollSelectionForm()
            let mutable item : ABCustomItem = (box (scrollSelectionForm.get(index)) :?> ABCustomItem)
            if (JR.same(item, null)) then
                jret <- false
                jflow <- 1
            if jflow = 0 then
                this.processStickyGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
                jret <- true
                jflow <- 1
        jret
    
    abstract processStickyGameSpecific : associatedRtsLayer: CollidableDestroyableDamageableLayer * rtsPlayerLayerInterface: RTSPlayerLayerInterface * layerManager: AllBinaryLayerManager * item: ABCustomItem * index: int -> unit
    default this.processStickyGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, index: int) : unit =
        ()
    
    abstract getItemAt : rtsPlayerLayerInterface: RTSPlayerLayerInterface * point: GPoint -> ABCustomItem
    default this.getItemAt(rtsPlayerLayerInterface: RTSPlayerLayerInterface, point: GPoint) : ABCustomItem =
        this.logUtil.putF((new StringMaker()).append("Point: ").append(StringUtil.getInstance().toString(point)).ToString(), this, "getItemAt")
        let mutable scrollSelectionForm : ScrollSelectionForm = rtsPlayerLayerInterface.getCurrentScrollSelectionForm()
        scrollSelectionForm.getSelectedItem(point)
    
    abstract getIndexAt : rtsPlayerLayerInterface: RTSPlayerLayerInterface * point: GPoint -> int
    default this.getIndexAt(rtsPlayerLayerInterface: RTSPlayerLayerInterface, point: GPoint) : int =
        this.logUtil.putF((new StringMaker()).append("Point: ").append(StringUtil.getInstance().toString(point)).ToString(), this, "getItemAt")
        let mutable scrollSelectionForm : ScrollSelectionForm = rtsPlayerLayerInterface.getCurrentScrollSelectionForm()
        scrollSelectionForm.getSelectedIndexForPoint(point)
    
    abstract getInstance : layerManager: AllBinaryLayerManager * aItem: ABCustomItem * geographicMapCellPosition: GeographicMapCellPosition -> CollidableDestroyableDamageableLayer
    default this.getInstance(layerManager: AllBinaryLayerManager, aItem: ABCustomItem, geographicMapCellPosition: GeographicMapCellPosition) : CollidableDestroyableDamageableLayer =
        let mutable jflow = 0
        let mutable jret : CollidableDestroyableDamageableLayer = Unchecked.defaultof<CollidableDestroyableDamageableLayer>
        let mutable item : LayerInterfaceFactoryImageItem = (box (aItem) :?> LayerInterfaceFactoryImageItem)
        let mutable layerInterfaceFactoryInterface : LayerInterfaceFactoryInterface = item.getLayerInterfaceFactoryInterface()
        let mutable cellPoint : GPoint = geographicMapCellPosition.getPoint()
        if not (JR.same(layerInterfaceFactoryInterface, null)) then
            ignore (this.hashtable.put(AllBinaryGameLayerManager.ID, layerManager))
            jret <- (box ((box (layerInterfaceFactoryInterface.getNextInstance(this.getHashtable(), cellPoint.getX(), cellPoint.getY(), cellPoint.getZ())) :?> RTSLayer)) :?> CollidableDestroyableDamageableLayer)
            jflow <- 1
        if jflow = 0 then
            jret <- CollidableDestroyableDamageableLayer.getNullInstance()
            jflow <- 1
        jret
    
    abstract getSelectedGeographicCellPosition : unit -> GeographicMapCellPosition
    default this.getSelectedGeographicCellPosition() : GeographicMapCellPosition =
        this.selectedGeographicCellPosition
    
    abstract setSelectedGeographicCellPosition : selectedGeographicCellPosition: GeographicMapCellPosition -> unit
    default this.setSelectedGeographicCellPosition(selectedGeographicCellPosition: GeographicMapCellPosition) : unit =
        this.logUtil.putF((new StringMaker()).append("Selected GeographicMapCellPosition: ").append(selectedGeographicCellPosition.ToString()).ToString(), this, "setSelectedGeographicCellPosition")
        this.selectedGeographicCellPosition <- selectedGeographicCellPosition
    
    abstract isStickyItemSelected : unit -> bool
    default this.isStickyItemSelected() : bool =
        this.stickyItemSelected
    
    abstract setStickyItemSelected : stickyItemSelected: bool -> unit
    default this.setStickyItemSelected(stickyItemSelected: bool) : unit =
        this.stickyItemSelected <- stickyItemSelected
    
    abstract getSelectedStickyItem : unit -> ABCustomItem
    default this.getSelectedStickyItem() : ABCustomItem =
        this.selectedStickyItem
    
    abstract setSelectedStickyItem : selectedStickyItem: ABCustomItem -> unit
    default this.setSelectedStickyItem(selectedStickyItem: ABCustomItem) : unit =
        this.selectedStickyItem <- selectedStickyItem
    
    abstract getSelectedStickyItemIndex : unit -> int
    default this.getSelectedStickyItemIndex() : int =
        this.selectedStickyItemIndex
    
    abstract setSelectedStickyItemIndex : selectedStickyItemIndex: int -> unit
    default this.setSelectedStickyItemIndex(selectedStickyItemIndex: int) : unit =
        this.selectedStickyItemIndex <- selectedStickyItemIndex
    
    abstract getHashtable : unit -> ABHashtable
    default this.getHashtable() : ABHashtable =
        this.hashtable


