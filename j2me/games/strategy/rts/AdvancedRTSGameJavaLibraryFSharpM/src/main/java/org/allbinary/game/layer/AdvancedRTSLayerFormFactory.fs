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
type AdvancedRTSLayerFormFactory =
    inherit RTSLayerFormFactory
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable scrollSelectionForm : ScrollSelectionForm
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AdvancedRTSLayerFormFactory.jclinitDone then
            AdvancedRTSLayerFormFactory.jclinitDone <- true
            AdvancedRTSLayerFormFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_AdvancedRTSLayerFormFactory() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new (label: string, itemArrayFactoryInterface: ItemArraySingletonFactoryInterface) as this =
        { inherit RTSLayerFormFactory() }
        then
            this.jfields_AdvancedRTSLayerFormFactory()
            this.jctor1(label, itemArrayFactoryInterface)
    member this.jctor1(label: string, itemArrayFactoryInterface: ItemArraySingletonFactoryInterface) : unit =
        let mutable scrollSelectionForm : ScrollSelectionForm = ScrollSelectionForm.getNullScrollSelectionForm()
        try
            let mutable items : ABCustomItem[] = itemArrayFactoryInterface.getItems()
            scrollSelectionForm <- RTSScrollSelectionFormFactory.getInstance(label, items)
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
                this.logUtil.put(commonStrings.EXCEPTION, this, commonStrings.CONSTRUCTOR, e)
            | _ -> reraise ()
        this.scrollSelectionForm <- scrollSelectionForm
        ()
    
    override this.getInstance(rtsLayer: RTSLayer) : ScrollSelectionForm =
        this.scrollSelectionForm


