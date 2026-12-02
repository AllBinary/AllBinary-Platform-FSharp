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
type LayerUtil =
    static member HASHTABLE : string = "Hashtable: "
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not LayerUtil.jclinitDone then
            LayerUtil.jclinitDone <- true
            LayerUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    static member toString(hashtable: ABHashtable, x: int, y: int, z: int) : string =
        let mutable commonSeps : CommonSeps = CommonSeps.getInstance()
        let mutable positionStrings : PositionStrings = PositionStrings.getInstance()
        let mutable stringBuffer : StringMaker = (new StringMaker())
        ignore (stringBuffer.append(LayerUtil.HASHTABLE))
        ignore (stringBuffer.append(StringUtil.getInstance().toString(hashtable)))
        ignore (stringBuffer.append(commonSeps.SPACE))
        ignore (stringBuffer.append(positionStrings.X_LABEL))
        ignore (stringBuffer.appendint(x))
        ignore (stringBuffer.append(commonSeps.SPACE))
        ignore (stringBuffer.append(positionStrings.Y_LABEL))
        ignore (stringBuffer.appendint(y))
        ignore (stringBuffer.append(commonSeps.SPACE))
        ignore (stringBuffer.append(positionStrings.Z_LABEL))
        ignore (stringBuffer.appendint(z))
        stringBuffer.ToString()


