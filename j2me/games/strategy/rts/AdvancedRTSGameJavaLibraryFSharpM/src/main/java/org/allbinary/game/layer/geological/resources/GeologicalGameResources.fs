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
type GeologicalGameResources =
    inherit BasicGameResources
    [<DefaultValue(false)>] static val mutable private jcell_instance : obj
    static member instance with get() : obj = (GeologicalGameResources.jclinit(); GeologicalGameResources.jcell_instance) and set (jvalue: obj) = (GeologicalGameResources.jclinit(); GeologicalGameResources.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeologicalGameResources.jclinitDone then
            GeologicalGameResources.jclinitDone <- true
            GeologicalGameResources.jclinitBody()
    static member private jclinitBody() : unit =
        GeologicalGameResources.jcell_instance <- NullUtil.getInstance().NULL_OBJECT
        ()
    
    static member getInstance() : BasicGameResources =
        if (JR.same(GeologicalGameResources.instance, NullUtil.getInstance().NULL_OBJECT)) then
            GeologicalGameResources.instance <- (new GeologicalGameResources())
        (box ((box (GeologicalGameResources.instance) :?> GeologicalGameResources)) :?> BasicGameResources)
    
    new () as this =
        { inherit BasicGameResources() }
        then
            this.jctor1()
    member this.jctor1() : unit =
        let mutable ROOT : string = "/resource"
        let mutable SMALL : string = "_20_by_20.png"
        let mutable MEDIUM : string = SMALL
        let mutable SIZE_FOUR : string = SMALL
        let mutable SIZE_FIVE : string = SMALL
        let mutable SIZE_SIX : string = SMALL
        let mutable SIZE : string[] = ([| SMALL; MEDIUM; SIZE_FOUR; SIZE_FIVE; SIZE_SIX |] : string[])
        base.init(ROOT, SIZE)
        ()
    
    override this.append(ROOT: string, sizeString: string) : unit =
        base.append(ROOT, sizeString)
        ()
    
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


