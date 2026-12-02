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
type StaticTileLayerViewPositionFactory =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not StaticTileLayerViewPositionFactory.jclinitDone then
            StaticTileLayerViewPositionFactory.jclinitDone <- true
            StaticTileLayerViewPositionFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getInstance : unit -> ViewPositionBase
    default this.getInstance() : ViewPositionBase =
        (new StaticTileLayerIntoPositionViewPosition())
    interface ViewPositionFactoryInterface with
        member this.getInstance() : ViewPositionBase = this.getInstance()


