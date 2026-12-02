namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type SwtOpenGLESImageBridge =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SwtOpenGLESImageBridge.jclinitDone then
            SwtOpenGLESImageBridge.jclinitDone <- true
            SwtOpenGLESImageBridge.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new () =
        {  }
    
    static member addImage(util: OpenGLUtil, image: Image) : Image =
        util.addImage(image)
    
    static member isCustomScaling(util: OpenGLESImageExclusionUtil, image: Image) : bool =
        util.isCustomScaling(image)
    
    static member getOpenGLESImage(image: Image) : OpenGLESImage =
        (box (image) :?> OpenGLESImage)
    
    static member getBitmapImage(image: OpenGLESImage) : Image =
        image.openGLBitmap.getImage()
    
    static member asImage(image: OpenGLESImage) : Image =
        image


