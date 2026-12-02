namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type OpenGLResources =
    [<DefaultValue(false)>] static val mutable private jcell_instance : OpenGLResources
    static member instance with get() : OpenGLResources = (OpenGLResources.jclinit(); OpenGLResources.jcell_instance) and set (jvalue: OpenGLResources) = (OpenGLResources.jclinit(); OpenGLResources.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLResources.jclinitDone then
            OpenGLResources.jclinitDone <- true
            OpenGLResources.jclinitBody()
    static member private jclinitBody() : unit =
        OpenGLResources.jcell_instance <- (new OpenGLResources())
        ()
    new () =
        {  }
    
    static member getInstance() : OpenGLResources =
        OpenGLResources.instance
    
    abstract init : unit -> unit
    default this.init() : unit =
        ()
    
    abstract isExcluded : name: string -> bool
    default this.isExcluded(name: string) : bool =
        raise ((new JRuntimeException()))
    
    abstract getIdentifier : name: string * defType: string * defPackage: string -> int
    default this.getIdentifier(name: string, defType: string, defPackage: string) : int =
        raise ((new JRuntimeException()))
    
    abstract openRawResource : id_: int -> InputStream
    default this.openRawResource(id_: int) : InputStream =
        raise ((new JRuntimeException()))
    
    abstract openRawResourceFromName : resourceName: string -> InputStream
    default this.openRawResourceFromName(resourceName: string) : InputStream =
        raise ((new JRuntimeException()))
    
    abstract getResourceAsStream : resourceName: string -> InputStream
    default this.getResourceAsStream(resourceName: string) : InputStream =
        raise ((new JRuntimeException()))
    
    abstract getPackageName : unit -> string
    default this.getPackageName() : string =
        raise ((new JRuntimeException()))


