namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2022 AllBinary 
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
type ImageJ2MEScaleUtil =
    [<DefaultValue(false)>] static val mutable private jcell_instance : ImageJ2MEScaleUtil
    static member instance with get() : ImageJ2MEScaleUtil = (ImageJ2MEScaleUtil.jclinit(); ImageJ2MEScaleUtil.jcell_instance) and set (jvalue: ImageJ2MEScaleUtil) = (ImageJ2MEScaleUtil.jclinit(); ImageJ2MEScaleUtil.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not ImageJ2MEScaleUtil.jclinitDone then
            ImageJ2MEScaleUtil.jclinitDone <- true
            ImageJ2MEScaleUtil.jclinitBody()
    static member private jclinitBody() : unit =
        ImageJ2MEScaleUtil.jcell_instance <- (new ImageJ2MEScaleUtil())
        ()
    
    static member getInstance() : ImageJ2MEScaleUtil =
        ImageJ2MEScaleUtil.instance
    
    new () =
        {  }
    
    abstract scaleArray : images: Image[] * width: int * height: int -> Image[]
    default this.scaleArray(images: Image[], width: int, height: int) : Image[] =
        let mutable scaledImages : Image[] = (Array.zeroCreate<Image> (images.Length))
        let mutable index : int = images.Length
        while ((index <- index - 1; index)) >= 0 do
            scaledImages.[index] <- this.scale(images.[index], width, height)
        scaledImages
    
    abstract scale : image: Image * width: int * height: int -> Image
    default this.scale(image: Image, width: int, height: int) : Image =
        let mutable scaledImage : Image = ImageCopyUtil.getInstance().createImageWH(image, width, height, true)
        scaledImage


