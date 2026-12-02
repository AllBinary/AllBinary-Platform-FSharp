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
type CompositeRTSFormInput =
    inherit RTSFormInput
    [<DefaultValue(false)>] val mutable rtsFormInputArray : RTSFormInput[]
    [<DefaultValue(false)>] val mutable itemIndex : int[]
    [<DefaultValue(false)>] val mutable isPrimaryWaypointCreator : bool
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CompositeRTSFormInput.jclinitDone then
            CompositeRTSFormInput.jclinitDone <- true
            CompositeRTSFormInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (groupInterface: Group[], isPrimaryWaypointCreator: bool, itemIndex: int[]) as this =
        { inherit RTSFormInput(groupInterface) }
        then
            this.jctor1(groupInterface, isPrimaryWaypointCreator, itemIndex)
    member this.jctor1(groupInterface: Group[], isPrimaryWaypointCreator: bool, itemIndex: int[]) : unit =
        ()
        this.itemIndex <- itemIndex
        this.isPrimaryWaypointCreator <- isPrimaryWaypointCreator
        this.rtsFormInputArray <- (Array.zeroCreate<RTSFormInput> (2))
        this.rtsFormInputArray.[0] <- (new WaypointRTSFormInput(this.groupInterfaceArray, isPrimaryWaypointCreator))
        this.rtsFormInputArray.[1] <- (new UnitRTSFormInput(this.groupInterfaceArray))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        let mutable size : int = this.rtsFormInputArray.Length
        let mutable index : int = 0
        while index < size do
            this.rtsFormInputArray.[index].setAllBinaryGameLayerManager(allBinaryGameLayerManager)
            index <- index + 1
    
    override this.processAtPoint(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, point: GPoint) : unit =
        let mutable scrollSelectionForm : ScrollSelectionForm = rtsPlayerLayerInterface.getCurrentScrollSelectionForm()
        let mutable index : int = scrollSelectionForm.getSelectedIndexForPoint(point)
        if this.isStickyItemSelected() && ((JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance()))) then
            if this.getSelectedStickyItemIndex() <= this.itemIndex.[0] then
                this.rtsFormInputArray.[0].processAtPoint(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, point)
        elif index > this.itemIndex.[0] then
            this.rtsFormInputArray.[1].processAtPoint(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, point)
    
    override this.processGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, index: int) : unit =
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        this.logUtil.putF((JR.nn(JR.nn(JR.nn(CommonLabels.getInstance().INDEX_LABEL) + JR.str(index)) + JR.nn(" > ")) + JR.str(this.itemIndex.[0])), this, commonStrings.PROCESS)
        if this.isStickyItemSelected() && ((JR.same(associatedRtsLayer, CollidableDestroyableDamageableLayer.getNullInstance()))) then
            if this.getSelectedStickyItemIndex() <= this.itemIndex.[0] then
                this.rtsFormInputArray.[0].processGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
        elif index > this.itemIndex.[0] then
            this.rtsFormInputArray.[1].processGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
    
    override this.processSticky(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, point: GPoint) : bool =
        this.rtsFormInputArray.[0].processSticky(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, point)
    
    override this.processStickyGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, index: int) : unit =
        this.rtsFormInputArray.[0].processStickyGameSpecific(associatedRtsLayer, rtsPlayerLayerInterface, layerManager, item, index)
        ()
    
    override this.getSelectedStickyItemIndex() : int =
        this.rtsFormInputArray.[0].getSelectedStickyItemIndex()
    
    override this.isStickyItemSelected() : bool =
        this.rtsFormInputArray.[0].isStickyItemSelected()
    
    override this.setStickyItemSelected(stickyItemSelected: bool) : unit =
        this.rtsFormInputArray.[0].setStickyItemSelected(stickyItemSelected)
        ()
    
    override this.getSelectedStickyItem() : ABCustomItem =
        this.rtsFormInputArray.[0].getSelectedStickyItem()
    
    override this.setSelectedStickyItem(selectedStickyItem: ABCustomItem) : unit =
        this.rtsFormInputArray.[0].setSelectedStickyItem(selectedStickyItem)
        ()


