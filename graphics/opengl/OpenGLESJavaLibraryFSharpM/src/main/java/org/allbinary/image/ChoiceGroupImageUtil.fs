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
type ChoiceGroupImageUtil =
    [<DefaultValue(false)>] static val mutable private jcell_instance : ChoiceGroupImageUtil
    static member instance with get() : ChoiceGroupImageUtil = (ChoiceGroupImageUtil.jclinit(); ChoiceGroupImageUtil.jcell_instance) and set (jvalue: ChoiceGroupImageUtil) = (ChoiceGroupImageUtil.jclinit(); ChoiceGroupImageUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ChoiceGroupImageUtil.jclinitDone then
            ChoiceGroupImageUtil.jclinitDone <- true
            ChoiceGroupImageUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ChoiceGroupImageUtil.jcell_instance <- (new ChoiceGroupImageUtil())
        ()
    new () =
        {  }
    
    static member getInstance() : ChoiceGroupImageUtil =
        ChoiceGroupImageUtil.instance
    
    abstract init : unit -> unit
    default this.init() : unit =
        let mutable features : Features = Features.getInstance()
        let mutable choiceGroupFactory : ChoiceGroupImageFactory = ChoiceGroupImageFactory.getInstance()
        let mutable imageArray : Image[] = choiceGroupFactory.getImageArray()
        if features.isDefault(OpenGLFeatureFactory.getInstance().OPENGL) then
            let mutable preResourceImageUtil : PreResourceImageUtil = PreResourceImageUtil.getInstance()
            let mutable size : int = imageArray.Length
            let mutable index : int = 0
            while index < size do
                imageArray.[index] <- preResourceImageUtil.encapsulate(imageArray.[index])
                index <- index + 1
            choiceGroupFactory.init(imageArray)
    
    abstract update : gl: GL -> unit
    default this.update(gl: GL) : unit =
        let mutable features : Features = Features.getInstance()
        let mutable choiceGroupFactory : ChoiceGroupImageFactory = ChoiceGroupImageFactory.getInstance()
        let mutable imageArray : Image[] = choiceGroupFactory.getImageArray()
        if features.isDefault(OpenGLFeatureFactory.getInstance().OPENGL) then
            let mutable preResourceImageUtil : PreResourceImageUtil = PreResourceImageUtil.getInstance()
            let mutable size : int = imageArray.Length
            let mutable index : int = 0
            while index < size do
                preResourceImageUtil.updateGL(gl, imageArray.[index])
                index <- index + 1
        choiceGroupFactory.init(imageArray)
        ()
    
    abstract update : graphics: Graphics -> unit
    default this.update(graphics: Graphics) : unit =
        let mutable features : Features = Features.getInstance()
        let mutable choiceGroupFactory : ChoiceGroupImageFactory = ChoiceGroupImageFactory.getInstance()
        let mutable imageArray : Image[] = choiceGroupFactory.getImageArray()
        if features.isDefault(OpenGLFeatureFactory.getInstance().OPENGL) then
            let mutable preResourceImageUtil : PreResourceImageUtil = PreResourceImageUtil.getInstance()
            let mutable size : int = imageArray.Length
            let mutable index : int = 0
            while index < size do
                preResourceImageUtil.update(graphics, imageArray.[index])
                index <- index + 1
        choiceGroupFactory.init(imageArray)
        ()


