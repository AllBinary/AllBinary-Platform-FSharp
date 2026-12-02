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
type UnitGameInputProcessor =
    inherit GameInputProcessor
    [<DefaultValue(false)>] val mutable unitLayer : UnitLayer
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitGameInputProcessor.jclinitDone then
            UnitGameInputProcessor.jclinitDone <- true
            UnitGameInputProcessor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (unitLayer: UnitLayer) as this =
        { inherit GameInputProcessor() }
        then
            this.jctor1(unitLayer)
    member this.jctor1(unitLayer: UnitLayer) : unit =
        this.unitLayer <- unitLayer
        ()


