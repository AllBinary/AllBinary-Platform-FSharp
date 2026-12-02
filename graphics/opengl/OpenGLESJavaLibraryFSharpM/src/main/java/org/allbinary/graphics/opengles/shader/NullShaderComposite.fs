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
type NullShaderComposite =
    inherit ShaderComposite
    [<DefaultValue(false)>] static val mutable private jcell_instance : NullShaderComposite
    static member instance with get() : NullShaderComposite = (NullShaderComposite.jclinit(); NullShaderComposite.jcell_instance) and set (jvalue: NullShaderComposite) = (NullShaderComposite.jclinit(); NullShaderComposite.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullShaderComposite.jclinitDone then
            NullShaderComposite.jclinitDone <- true
            NullShaderComposite.jclinitBody()
    static member private jclinitBody() : unit =
        NullShaderComposite.jcell_instance <- (new NullShaderComposite_jAnon1(OpenGLCapabilities.getInstance().VERSION_2_0, ([| (new Shader()); (new Shader()) |] : Shader[]), CompositeShaderUpdater.getInstance(), ShaderInitializer.getInstance(), ModelViewProjection.getInstance(), NullOpenGLProcessorFactory.getInstance(), NullOpenGLProcessorFactory.getInstance(), NullOpenGLProcessorFactory.getInstance()))
        ()
    
    static member getInstance() : ShaderComposite =
        NullShaderComposite.instance
    
    new (requiresOpenGLVersion: string, shaderArray: Shader[], compositeShaderUpdater: CompositeShaderUpdater, shaderInitializer: ShaderInitializer, modelViewProjection: ModelViewProjection, colorOpenGLProcessor: OpenGLProcessor, vertexOpenGLProcessor: OpenGLProcessor, disableProgramShaderOpenGLProcessor: OpenGLProcessor) as this =
        { inherit ShaderComposite(requiresOpenGLVersion, shaderArray, compositeShaderUpdater, shaderInitializer, modelViewProjection, colorOpenGLProcessor, vertexOpenGLProcessor, disableProgramShaderOpenGLProcessor) }
        then
            this.jctor1(requiresOpenGLVersion, shaderArray, compositeShaderUpdater, shaderInitializer, modelViewProjection, colorOpenGLProcessor, vertexOpenGLProcessor, disableProgramShaderOpenGLProcessor)
    member this.jctor1(requiresOpenGLVersion: string, shaderArray: Shader[], compositeShaderUpdater: CompositeShaderUpdater, shaderInitializer: ShaderInitializer, modelViewProjection: ModelViewProjection, colorOpenGLProcessor: OpenGLProcessor, vertexOpenGLProcessor: OpenGLProcessor, disableProgramShaderOpenGLProcessor: OpenGLProcessor) : unit =
        ()
        this.useProgramShaderOpenGLProcessor <- NullOpenGLProcessorFactory.getInstance()
        ()


[<AllowNullLiteral>]
type NullShaderComposite_jAnon1 =
    inherit NullShaderComposite
    new (ja1: string, ja2: Shader[], ja3: CompositeShaderUpdater, ja4: ShaderInitializer, ja5: ModelViewProjection, ja6: OpenGLProcessor, ja7: OpenGLProcessor, ja8: OpenGLProcessor) as this =
        { inherit NullShaderComposite(ja1, ja2, ja3, ja4, ja5, ja6, ja7, ja8) }
        then
            ()
    override this.init(gl: GL10) : unit =
        ()


