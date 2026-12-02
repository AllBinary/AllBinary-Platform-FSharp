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
type FlagGameResources =
    inherit BasicGameResources
    [<DefaultValue(false)>] val mutable NAME : string
    [<DefaultValue(false)>] val mutable RESOURCE_ICON_ANIMATION : string
    [<DefaultValue(false)>] val mutable RESOURCE_ICON_BUILD : string
    [<DefaultValue(false)>] val mutable RESOURCE_ICON : string
    [<DefaultValue(false)>] val mutable ICON_SIZE : string
    static member ICON : string = "_icon"
    static member BUILD : string = "_build"
    static member DESTROY : string = "_destroy"
    [<DefaultValue(false)>] static val mutable private jcell_ICON_BUILD : string
    static member ICON_BUILD with get() : string = (FlagGameResources.jclinit(); FlagGameResources.jcell_ICON_BUILD) and set (jvalue: string) = (FlagGameResources.jclinit(); FlagGameResources.jcell_ICON_BUILD <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not FlagGameResources.jclinitDone then
            FlagGameResources.jclinitDone <- true
            FlagGameResources.jclinitBody()
    static member private jclinitBody() : unit =
        FlagGameResources.jcell_ICON_BUILD <- JR.nn("_icon") + JR.nn(FlagGameResources.BUILD)
        ()
    member this.jfields_FlagGameResources() : unit =
        this.NAME <- StringUtil.getInstance().EMPTY_STRING
        this.RESOURCE_ICON_ANIMATION <- StringUtil.getInstance().EMPTY_STRING
        this.RESOURCE_ICON_BUILD <- StringUtil.getInstance().EMPTY_STRING
        this.RESOURCE_ICON <- StringUtil.getInstance().EMPTY_STRING
        this.ICON_SIZE <- "_64_by_64.png"
        ()
    
    new () as this =
        { inherit BasicGameResources() }
        then
            this.jfields_FlagGameResources()
    
    override this.append(ROOT: string, sizeString: string) : unit =
        base.append(ROOT, sizeString)
        let mutable string_ : string = GameGraphicsResourceUtil.getInstance().getName()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        ignore (BasicGameResources.stringBuffer.append(FlagGameResources.DESTROY))
        ignore (BasicGameResources.stringBuffer.append(string_))
        ignore (BasicGameResources.stringBuffer.append(sizeString))
        this.RESOURCE_DESTROY <- BasicGameResources.stringBuffer.ToString()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(FlagGameResources.ICON))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        this.RESOURCE_ICON_ANIMATION <- BasicGameResources.stringBuffer.ToString()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        ignore (BasicGameResources.stringBuffer.append(FlagGameResources.ICON))
        ignore (BasicGameResources.stringBuffer.append(string_))
        ignore (BasicGameResources.stringBuffer.append(this.ICON_SIZE))
        this.RESOURCE_ICON <- BasicGameResources.stringBuffer.ToString()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        ignore (BasicGameResources.stringBuffer.append(FlagGameResources.ICON_BUILD))
        ignore (BasicGameResources.stringBuffer.append(string_))
        ignore (BasicGameResources.stringBuffer.append(this.ICON_SIZE))
        this.RESOURCE_ICON_BUILD <- BasicGameResources.stringBuffer.ToString()


