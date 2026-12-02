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
type TechRTSFormInput =
    inherit RTSFormInput
    [<DefaultValue(false)>] val mutable EVENT : AllBinaryEventObject
    [<DefaultValue(false)>] val mutable noMoneyGameNotificationEvent : GameNotificationEvent
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not TechRTSFormInput.jclinitDone then
            TechRTSFormInput.jclinitDone <- true
            TechRTSFormInput.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_TechRTSFormInput() : unit =
        this.EVENT <- (new AllBinaryEventObject(this))
        ()
    
    new (groupInterface: Group[]) as this =
        { inherit RTSFormInput(groupInterface) }
        then
            this.jfields_TechRTSFormInput()
            this.jctor1(groupInterface)
    member this.jctor1(groupInterface: Group[]) : unit =
        ()
        let mutable basicColorFactory : BasicColorFactory = BasicColorFactory.getInstance()
        this.noMoneyGameNotificationEvent <- (new GameNotificationEvent(this, RTSGameStrings.getInstance().NO_MONEY, SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory.WHITE, BooleanFactory.getInstance().FALSE))
        ()
    
    override this.setAllBinaryGameLayerManager(allBinaryGameLayerManager: AllBinaryGameLayerManager) : unit =
        base.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        let mutable geographicMapCompositeInterface : GeographicMapCompositeInterface = (box (allBinaryGameLayerManager) :?> GeographicMapCompositeInterface)
        let mutable geographicMapInterface : BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface().[0]
        this.noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        ()
    
    override this.processGameSpecific(associatedRtsLayer: CollidableDestroyableDamageableLayer, rtsPlayerLayerInterface: RTSPlayerLayerInterface, layerManager: AllBinaryLayerManager, item: ABCustomItem, itemIndex: int) : unit =
        base.process_(layerManager)
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        let mutable stringMaker : StringMaker = (new StringMaker())
        let mutable technologyRTSInterfaceImageItem : TechnologyRTSInterfaceImageItem = (box (item) :?> TechnologyRTSInterfaceImageItem)
        let mutable rtsInterface : RTSInterface = technologyRTSInterfaceImageItem.getRtsInterface()
        this.logUtil.putF(stringMaker.append("isUpgradeable: ").appendboolean(rtsInterface.isUpgradeable()).ToString(), this, commonStrings.PROCESS)
        if rtsInterface.isUpgradeable() then
            let mutable cost : int = rtsInterface.getUpgradeCost()
            let mutable capital : Capital = rtsPlayerLayerInterface.getCapital()
            ignore (stringMaker.delete(0, stringMaker.length()))
            this.logUtil.putF(stringMaker.appendint(cost).append("<=").appendint(capital.getTotalMoney()).ToString(), this, commonStrings.PROCESS)
            if cost <= capital.getTotalMoney() then
                ignore (rtsPlayerLayerInterface.add(BuildingSound.getInstance()))
                capital.removeMoney(cost)
                rtsInterface.upgrade()
                technologyRTSInterfaceImageItem.update()
                TechEventHandler.getInstance().fireEvent(this.EVENT)
            else
                ignore (rtsPlayerLayerInterface.add(ErrorSound.getInstance()))
                if not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) then
                    GameNotificationEventHandler.getInstance().fireEvent(this.noMoneyGameNotificationEvent)


