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
type EmulatorCustomRenderer =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] val mutable renderStrings : RendererStrings
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not EmulatorCustomRenderer.jclinitDone then
            EmulatorCustomRenderer.jclinitDone <- true
            EmulatorCustomRenderer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        {  }
        then
            this.jfields_EmulatorCustomRenderer()
    member this.jfields_EmulatorCustomRenderer() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.commonStrings <- CommonStrings.getInstance()
        this.renderStrings <- RendererStrings.getInstance()
        ()
    
    abstract onSurfaceCreated : gl: GL10 * eglConfig: EGLConfig -> unit
    default this.onSurfaceCreated(gl: GL10, eglConfig: EGLConfig) : unit =
        this.logUtil.putF(this.commonStrings.START, this, this.renderStrings.ON_SURFACE_CREATED)
        let mutable initEmulatorFactory : InitEmulatorFactory = InitEmulatorFactory.getInstance()
        if not (initEmulatorFactory.isInitEmulator()) then
            try
                let mutable WAIT_FOR_EMULATOR : string = "Waiting on Emulator Initialization"
                while not (initEmulatorFactory.isInitEmulator()) do
                    PreLogUtil.put(WAIT_FOR_EMULATOR, this, this.renderStrings.ON_SURFACE_CREATED)
                    ignore (Thread.sleep(180))
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    this.logUtil.put(this.commonStrings.EXCEPTION, this, this.renderStrings.ON_SURFACE_CREATED, e)
                | _ -> reraise ()


