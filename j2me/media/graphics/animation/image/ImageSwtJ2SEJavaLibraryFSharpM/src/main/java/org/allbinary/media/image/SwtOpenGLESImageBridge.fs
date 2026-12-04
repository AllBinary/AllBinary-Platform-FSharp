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
    
    static member addImage(util: OpenGLUtil, image: MidpImage) : MidpImage =
        util.addImage(image)
    
    static member isCustomScaling(util: OpenGLESImageExclusionUtil, image: MidpImage) : bool =
        util.isCustomScaling(image)
    
    static member getOpenGLESImage(image: MidpImage) : OpenGLESImage =
        (box (image) :?> OpenGLESImage)
    
    static member getBitmapImage(image: OpenGLESImage) : MidpImage =
        image.openGLBitmap.getImage()
    
    static member asImage(image: OpenGLESImage) : MidpImage =
        image


