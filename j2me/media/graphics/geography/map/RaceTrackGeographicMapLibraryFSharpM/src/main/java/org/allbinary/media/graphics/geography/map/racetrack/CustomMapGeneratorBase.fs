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
type CustomMapGeneratorBase =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CustomMapGeneratorBase.jclinitDone then
            CustomMapGeneratorBase.jclinitDone <- true
            CustomMapGeneratorBase.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract copyMapIntoCustomMap : unit -> unit
    default this.copyMapIntoCustomMap() : unit =
        ()
    
    abstract getCustomMapArray : unit -> int[][]
    default this.getCustomMapArray() : int[][] =
        NullUtil.getInstance().NULL_INT_ARRAY_ARRAY
    
    abstract getCustomType : column: int * row: int * currentType: int -> int
    default this.getCustomType(column: int, row: int, currentType: int) : int =
        -1


