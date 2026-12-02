namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type NoGeographicMapCellPositionFactoryInitVisitor =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NoGeographicMapCellPositionFactoryInitVisitor.jclinitDone then
            NoGeographicMapCellPositionFactoryInitVisitor.jclinitDone <- true
            NoGeographicMapCellPositionFactoryInitVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract visit : tiledLayer: AllBinaryTiledLayer * cellPosition: GeographicMapCellPosition -> unit
    default this.visit(tiledLayer: AllBinaryTiledLayer, cellPosition: GeographicMapCellPosition) : unit =
        ()
    interface GeographicMapCellPositionFactoryInitVisitorInterface with
        member this.visit(jp0: AllBinaryTiledLayer, jp1: GeographicMapCellPosition) : unit = this.visit(jp0, jp1)


