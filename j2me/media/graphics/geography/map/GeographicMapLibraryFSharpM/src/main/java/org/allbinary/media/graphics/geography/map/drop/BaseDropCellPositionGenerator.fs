namespace rec AllBinary

// Generated Code Do Not Modify
(*
 *
 * AllBinary Open License Version 1
 * Copyright (c) 2011 AllBinary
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
type BaseDropCellPositionGenerator =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BaseDropCellPositionGenerator.jclinitDone then
            BaseDropCellPositionGenerator.jclinitDone <- true
            BaseDropCellPositionGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getName : unit -> string
    default this.getName() : string =
        JR.getClass(this)
    
    abstract update : allBinaryGameLayerManager: AllBinaryGameLayerManager * geographicMapInterface: BasicGeographicMap -> unit
    default this.update(allBinaryGameLayerManager: AllBinaryGameLayerManager, geographicMapInterface: BasicGeographicMap) : unit =
        ()
    
    abstract isDropAllowedAt : geographicMapCellPosition: GeographicMapCellPosition -> bool
    default this.isDropAllowedAt(geographicMapCellPosition: GeographicMapCellPosition) : bool =
        true
    
    abstract processTick : allBinaryLayerManager: AllBinaryLayerManager -> unit
    default this.processTick(allBinaryLayerManager: AllBinaryLayerManager) : unit =
        ()
    interface DropCellPositionGeneratorInterface with
        member this.getName() : string = this.getName()
        member this.update(jp0: AllBinaryGameLayerManager, jp1: BasicGeographicMap) : unit = this.update(jp0, jp1)
        member this.processTick(jp0: AllBinaryLayerManager) : unit = this.processTick(jp0)
        member this.isDropAllowedAt(jp0: GeographicMapCellPosition) : bool = this.isDropAllowedAt(jp0)


