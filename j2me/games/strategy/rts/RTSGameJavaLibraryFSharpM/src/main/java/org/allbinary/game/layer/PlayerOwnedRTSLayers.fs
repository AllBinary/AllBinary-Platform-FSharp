namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type PlayerOwnedRTSLayers =
    [<DefaultValue(false)>] val mutable rtsLayerList : BasicArrayList
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PlayerOwnedRTSLayers.jclinitDone then
            PlayerOwnedRTSLayers.jclinitDone <- true
            PlayerOwnedRTSLayers.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        {  }
        then
            this.jfields_PlayerOwnedRTSLayers()
    member this.jfields_PlayerOwnedRTSLayers() : unit =
        this.rtsLayerList <- (new BasicArrayListD())
        ()
    
    override this.ToString() : string =
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append("All: "))
        ignore (stringBuffer.appendint(this.rtsLayerList.size()))
        stringBuffer.ToString()


