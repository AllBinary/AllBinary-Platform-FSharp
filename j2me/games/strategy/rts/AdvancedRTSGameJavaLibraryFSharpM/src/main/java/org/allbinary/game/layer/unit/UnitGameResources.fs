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
type UnitGameResources =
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
    static member ICON_BUILD with get() : string = (UnitGameResources.jclinit(); UnitGameResources.jcell_ICON_BUILD) and set (jvalue: string) = (UnitGameResources.jclinit(); UnitGameResources.jcell_ICON_BUILD <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitGameResources.jclinitDone then
            UnitGameResources.jclinitDone <- true
            UnitGameResources.jclinitBody()
    static member private jclinitBody() : unit =
        UnitGameResources.jcell_ICON_BUILD <- JR.nn("_icon") + JR.nn(UnitGameResources.BUILD)
        ()
    member this.jfields_UnitGameResources() : unit =
        this.NAME <- StringUtil.getInstance().EMPTY_STRING
        this.RESOURCE_ICON_ANIMATION <- StringUtil.getInstance().EMPTY_STRING
        this.RESOURCE_ICON_BUILD <- StringUtil.getInstance().EMPTY_STRING
        this.RESOURCE_ICON <- StringUtil.getInstance().EMPTY_STRING
        this.ICON_SIZE <- "_64_by_64.png"
        ()
    
    new () as this =
        { inherit BasicGameResources() }
        then
            this.jfields_UnitGameResources()
    
    override this.append(ROOT: string, sizeString: string) : unit =
        base.append(ROOT, sizeString)
        let mutable string_ : string = GameGraphicsResourceUtil.getInstance().getName()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        ignore (BasicGameResources.stringBuffer.append(UnitGameResources.DESTROY))
        ignore (BasicGameResources.stringBuffer.append(string_))
        ignore (BasicGameResources.stringBuffer.append(sizeString))
        this.RESOURCE_DESTROY <- BasicGameResources.stringBuffer.ToString()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(UnitGameResources.ICON))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        this.RESOURCE_ICON_ANIMATION <- BasicGameResources.stringBuffer.ToString()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        ignore (BasicGameResources.stringBuffer.append(UnitGameResources.ICON))
        ignore (BasicGameResources.stringBuffer.append(string_))
        ignore (BasicGameResources.stringBuffer.append(this.ICON_SIZE))
        this.RESOURCE_ICON <- BasicGameResources.stringBuffer.ToString()
        ignore (BasicGameResources.stringBuffer.delete(0, BasicGameResources.stringBuffer.length()))
        ignore (BasicGameResources.stringBuffer.append(ROOT))
        ignore (BasicGameResources.stringBuffer.append(UnitGameResources.ICON_BUILD))
        ignore (BasicGameResources.stringBuffer.append(string_))
        ignore (BasicGameResources.stringBuffer.append(this.ICON_SIZE))
        this.RESOURCE_ICON_BUILD <- BasicGameResources.stringBuffer.ToString()
    
    override this.getString() : string =
        let mutable jflow = 0
        let mutable jret : string = Unchecked.defaultof<string>
        if AndroidUtil.isAndroid() then
            jret <- GameGraphicsResourceUtil.getInstance().getStringForFeature(GraphicsFeatureFactory.getInstance().SPRITE_QUARTER_ROTATION_GRAPHICS)
            jflow <- 1
        else
            jret <- base.getString()
            jflow <- 1
        jret


