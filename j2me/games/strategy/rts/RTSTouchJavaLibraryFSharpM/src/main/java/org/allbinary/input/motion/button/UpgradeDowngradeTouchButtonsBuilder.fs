namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2007 AllBinary 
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
type UpgradeDowngradeTouchButtonsBuilder =
    inherit BaseTouchInput
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UpgradeDowngradeTouchButtonsBuilder.jclinitDone then
            UpgradeDowngradeTouchButtonsBuilder.jclinitDone <- true
            UpgradeDowngradeTouchButtonsBuilder.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit BaseTouchInput() }
        then
            this.jfields_UpgradeDowngradeTouchButtonsBuilder()
    member this.jfields_UpgradeDowngradeTouchButtonsBuilder() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    override this.getList() : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        try
            this.logUtil.putF(this.commonStrings.START, this, this.commonStrings.CONSTRUCTOR)
            let mutable list_ : BasicArrayList = (new BasicArrayListD())
            let mutable touchButtonLocationHelper : TouchButtonLocationHelper = (new TouchButtonLocationHelper())
            let mutable cellPositionFactory : CellPositionFactory = CellPositionFactory.getInstance()
            let mutable basicTouchButtonCellPositionFactory : BasicTouchButtonCellPositionFactory = (new BasicTouchButtonCellPositionFactory())
            if (not (JR.same(basicTouchButtonCellPositionFactory.SECOND_FROM_TOP_LEFT, cellPositionFactory.NONE))) && (not (JR.same(basicTouchButtonCellPositionFactory.SECOND_FROM_TOP_RIGHT, cellPositionFactory.NONE))) then
                let mutable commonButtons : CommonButtons = CommonButtons.getInstance()
                let mutable UP : TouchButton = TouchButton.createButton(BasicTouchInputFactory.getInstance().SPECIAL_BUTTON_TWO, TouchButtonUpgradeResource.getInstance(), commonButtons.NORMAL_BUTTON, basicTouchButtonCellPositionFactory.SECOND_FROM_TOP_LEFT, touchButtonLocationHelper.getColumnsRemainderHalf(), touchButtonLocationHelper.getRowsRemainderHalf())
                let mutable DOWN : TouchButton = TouchButton.createButton(BasicTouchInputFactory.getInstance().SPECIAL_BUTTON_ONE, TouchButtonDowngradeResource.getInstance(), commonButtons.NORMAL_BUTTON, basicTouchButtonCellPositionFactory.SECOND_FROM_TOP_RIGHT, touchButtonLocationHelper.getColumnsRemainderHalf(), touchButtonLocationHelper.getRowsRemainderHalf())
                ignore (list_.add(UP))
                ignore (list_.add(DOWN))
            jret <- list_
            jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.commonStrings.CONSTRUCTOR, e)
                jret <- BasicArrayListUtil.getInstance().getImmutableInstance()
                jflow <- 1
            | _ -> reraise ()
        jret


