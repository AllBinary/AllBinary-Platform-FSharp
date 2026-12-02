namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2002 AllBinary 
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
type HudCapital =
    inherit Capital
    [<DefaultValue(false)>] val mutable capitalGraphic : NumberStringHud
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not HudCapital.jclinitDone then
            HudCapital.jclinitDone <- true
            HudCapital.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (moneyGraphic: NumberStringHud) as this =
        { inherit Capital() }
        then
            this.jctor1(moneyGraphic)
    member this.jctor1(moneyGraphic: NumberStringHud) : unit =
        this.capitalGraphic <- moneyGraphic
        ()
    
    override this.removeMoney(points: int) : unit =
        base.removeMoney(points)
        this.capitalGraphic.reduce(points)
        ()
    
    override this.getTotalMoney() : int =
        this.capitalGraphic.get()
    
    override this.addMoney(points: int) : unit =
        base.addMoney(points)
        this.capitalGraphic.add(points)
        ()


