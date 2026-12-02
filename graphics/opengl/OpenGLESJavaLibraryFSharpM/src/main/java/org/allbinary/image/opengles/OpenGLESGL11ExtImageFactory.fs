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
type OpenGLESGL11ExtImageFactory =
    inherit OpenGLImageFactory
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLESGL11ExtImageFactory.jclinitDone then
            OpenGLESGL11ExtImageFactory.jclinitDone <- true
            OpenGLESGL11ExtImageFactory.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        { inherit OpenGLImageFactory() }
    
    override this.getInstance(image: Image, bitmapFactory: PlatformBitmapBaseFactory, textureFactory: PlatformTextureBaseFactory) : Image =
        (new OpenGLESGL11ExtImage(image, bitmapFactory, textureFactory))


