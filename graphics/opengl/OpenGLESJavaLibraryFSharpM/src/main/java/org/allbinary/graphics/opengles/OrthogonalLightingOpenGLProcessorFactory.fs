namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type OrthogonalLightingOpenGLProcessorFactory =
    [<DefaultValue(false)>] val mutable sceneLightingOrthogonalModeOpenGLProcessor : OpenGLProcessor
    [<DefaultValue(false)>] val mutable sceneLightsOrthogonalModeOpenGLProcessor : OpenGLProcessor
    [<DefaultValue(false)>] static val mutable private jcell_instance : OrthogonalLightingOpenGLProcessorFactory
    static member instance with get() : OrthogonalLightingOpenGLProcessorFactory = (OrthogonalLightingOpenGLProcessorFactory.jclinit(); OrthogonalLightingOpenGLProcessorFactory.jcell_instance) and set (jvalue: OrthogonalLightingOpenGLProcessorFactory) = (OrthogonalLightingOpenGLProcessorFactory.jclinit(); OrthogonalLightingOpenGLProcessorFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OrthogonalLightingOpenGLProcessorFactory.jclinitDone then
            OrthogonalLightingOpenGLProcessorFactory.jclinitDone <- true
            OrthogonalLightingOpenGLProcessorFactory.jclinitBody()
    static member private jclinitBody() : unit =
        OrthogonalLightingOpenGLProcessorFactory.jcell_instance <- (new OrthogonalLightingOpenGLProcessorFactory())
        ()
    new () as this =
        {  }
        then
            this.jfields_OrthogonalLightingOpenGLProcessorFactory()
    member this.jfields_OrthogonalLightingOpenGLProcessorFactory() : unit =
        this.sceneLightingOrthogonalModeOpenGLProcessor <- NullOpenGLProcessorFactory.getInstance()
        this.sceneLightsOrthogonalModeOpenGLProcessor <- NullOpenGLProcessorFactory.getInstance()
        ()
    
    static member getInstance() : OrthogonalLightingOpenGLProcessorFactory =
        OrthogonalLightingOpenGLProcessorFactory.instance


