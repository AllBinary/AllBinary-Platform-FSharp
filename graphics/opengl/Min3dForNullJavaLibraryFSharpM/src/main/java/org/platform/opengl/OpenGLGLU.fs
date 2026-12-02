namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLGLU =
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLGLU
    static member instance with get() : OpenGLGLU = (OpenGLGLU.jclinit(); OpenGLGLU.jcell_instance) and set (jvalue: OpenGLGLU) = (OpenGLGLU.jclinit(); OpenGLGLU.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLGLU.jclinitDone then
            OpenGLGLU.jclinitDone <- true
            OpenGLGLU.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLGLU.jcell_instance <- (new OpenGLGLU())
        ()
    new () =
        {  }
    
    static member getInstance() : OpenGLGLU =
        OpenGLGLU.instance
    
    abstract gluLookAt : gl: GL10 * eyeX: float32 * eyeY: float32 * eyeZ: float32 * centerX: float32 * centerY: float32 * centerZ: float32 * upX: float32 * upY: float32 * upZ: float32 -> unit
    default this.gluLookAt(gl: GL10, eyeX: float32, eyeY: float32, eyeZ: float32, centerX: float32, centerY: float32, centerZ: float32, upX: float32, upY: float32, upZ: float32) : unit =
        raise ((new JRuntimeException()))
    
    abstract gluProject : gl: GL10 * objX: float32 * objY: float32 * objZ: float32 * model: float32[] * modelOffset: int * project: float32[] * projectOffset: int * view: int[] * viewOffset: int * win: float32[] * winOffset: int -> int
    default this.gluProject(gl: GL10, objX: float32, objY: float32, objZ: float32, model: float32[], modelOffset: int, project: float32[], projectOffset: int, view: int[], viewOffset: int, win: float32[], winOffset: int) : int =
        raise ((new JRuntimeException()))
    
    abstract gluUnProject : gl: GL10 * winX: float32 * winY: float32 * winZ: float32 * model: float32[] * modelOffset: int * project: float32[] * projectOffset: int * view: int[] * viewOffset: int * obj_: float32[] * objOffset: int -> int
    default this.gluUnProject(gl: GL10, winX: float32, winY: float32, winZ: float32, model: float32[], modelOffset: int, project: float32[], projectOffset: int, view: int[], viewOffset: int, obj_: float32[], objOffset: int) : int =
        raise ((new JRuntimeException()))
    
    abstract glFrustumf : gl: GL10 * lt: float32 * rt: float32 * btm: float32 * top: float32 * zNear: float32 * zFar: float32 -> unit
    default this.glFrustumf(gl: GL10, lt: float32, rt: float32, btm: float32, top: float32, zNear: float32, zFar: float32) : unit =
        raise ((new JRuntimeException()))


