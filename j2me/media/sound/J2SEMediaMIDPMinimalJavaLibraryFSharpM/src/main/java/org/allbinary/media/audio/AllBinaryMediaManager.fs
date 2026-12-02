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
type AllBinaryMediaManager =
    static member THIS : string = "AllBinaryMediaManagerPC"
    static member CREATE_PLAYER : string = "createPlayer"
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AllBinaryMediaManager.jclinitDone then
            AllBinaryMediaManager.jclinitDone <- true
            AllBinaryMediaManager.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new () =
        {  }
    
    static member isMuted() : bool =
        false
    
    static member setMuted(aMuted: bool) : unit =
        ()
    
    static member update() : bool =
        true
    
    static member init(soundsFactoryInterface: SoundsFactoryInterface) : unit =
        let mutable logUtil : LogUtil = LogUtil.getInstance()
        let mutable commonString : CommonStrings = CommonStrings.getInstance()
        logUtil.putF(commonString.START, AllBinaryMediaManager.THIS, commonString.INIT)
        ProgressCanvasFactory.getInstance().addNormalPortion(50, "Media Manager")
        (new Sounds(soundsFactoryInterface)).init()
        ()
    
    static member shutdown(soundsFactoryInterface: SoundsFactoryInterface) : unit =
        (new Sounds(soundsFactoryInterface)).stopAll()
        (new Sounds(soundsFactoryInterface)).closeAll()
        TsUtil.getInstance().gc()
        ()
    
    static member createPlayer(resource: string) : Player =
        let mutable jflow = 0
        let mutable jret : Player = Unchecked.defaultof<Player>
        if JString.startsWith(resource, Manager.TONE_DEVICE_LOCATOR) then
            jret <- AllBinaryMediaManager.createPlayerFromInputStream((new ByteArrayInputStream(NullUtil.getInstance().NULL_BYTE_ARRAY)), AudioContentTypeDataFactory.getInstance().MIME_AUDIO_TONE.getName())
            jflow <- 1
        elif Features.getInstance().isFeature(GameFeatureFactory.getInstance().SOUND) then
            try
                let mutable inputStream : InputStream = ResourceUtil.getInstance().getResourceAsStream(resource)
                let mutable bufferedInputStream : BufferedInputStream = (new BufferedInputStream(inputStream))
                jret <- (new PCClipWavPlayer(bufferedInputStream))
                jflow <- 1
            with jex ->
                match JR.throwable(jex) with
                | :? JException as e ->
                    let mutable logUtil : LogUtil = LogUtil.getInstance()
                    let mutable commonString : CommonStrings = CommonStrings.getInstance()
                    logUtil.put(commonString.EXCEPTION, AllBinaryMediaManager.THIS, AllBinaryMediaManager.CREATE_PLAYER, e)
                    jret <- NoPlayer.NO_PLAYER
                    jflow <- 1
                | _ -> reraise ()
        else
            jret <- NoPlayer.NO_PLAYER
            jflow <- 1
        jret
    
    static member createPlayerFromInputStream(stream: InputStream, type_: string) : Player =
        raise ((new MediaException("No Impl")))
    
    static member playTone(frequency: int, time: int, volume: int) : unit =
        raise ((new MediaException("No Impl")))
    
    static member isInitialized() : bool =
        true


