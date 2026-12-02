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
type SelectAdvancedRTSLayerVisitor =
    inherit Visitor
    [<DefaultValue(false)>] val mutable selectedRTSLayersPlayerGameInput : SelectedRTSLayersPlayerGameInput
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SelectAdvancedRTSLayerVisitor.jclinitDone then
            SelectAdvancedRTSLayerVisitor.jclinitDone <- true
            SelectAdvancedRTSLayerVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput) as this =
        { inherit Visitor() }
        then
            this.jctor1(selectedRTSLayersPlayerGameInput)
    member this.jctor1(selectedRTSLayersPlayerGameInput: SelectedRTSLayersPlayerGameInput) : unit =
        this.selectedRTSLayersPlayerGameInput <- selectedRTSLayersPlayerGameInput
        ()
    
    override this.visit(anyType: obj) : obj =
        let mutable selectedLayer : CollidableDestroyableDamageableLayer = (box (anyType) :?> CollidableDestroyableDamageableLayer)
        if (not (JR.same(selectedLayer, CollidableDestroyableDamageableLayer.getNullInstance()))) && (selectedLayer.getType() = BuildingLayer.getStaticType()) then
            let mutable rtsGameLayer : AdvancedRTSGameLayer = (box (selectedLayer) :?> AdvancedRTSGameLayer)
            let mutable assignWaypointsUtil : AssignWaypointsUtil = AssignWaypointsUtil.getInstance()
            let mutable list_ : BasicArrayList = this.selectedRTSLayersPlayerGameInput.getSelectedBasicArrayList()
            let mutable currentRTSLayer : RTSLayer = null
            let mutable unitLayer : UnitLayer = null
            let mutable index : int = list_.size() - 1
            while index >= 0 do
                currentRTSLayer <- (box (list_.get(index)) :?> RTSLayer)
                if currentRTSLayer.getType() = UnitLayer.getStaticType() then
                    unitLayer <- (box (currentRTSLayer) :?> UnitLayer)
                    unitLayer.setParentLayer(rtsGameLayer)
                    ignore (assignWaypointsUtil.set(unitLayer, rtsGameLayer))
                index <- index - 1
        box (NullUtil.getInstance().NULL_OBJECT)


