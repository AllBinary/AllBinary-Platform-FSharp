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
type PCClipWavPlayer =
    inherit BasicPlayer
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable audioInputStream : AudioInputStream
    [<DefaultValue(false)>] val mutable clip : Clip
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PCClipWavPlayer.jclinitDone then
            PCClipWavPlayer.jclinitDone <- true
            PCClipWavPlayer.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_PCClipWavPlayer() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    new (inputStream: InputStream) as this =
        { inherit BasicPlayer() }
        then
            this.jfields_PCClipWavPlayer()
            this.jctor1(inputStream)
    member this.jctor1(inputStream: InputStream) : unit =
        let mutable audioInputStream : AudioInputStream = (new AudioInputStream((new ByteArrayInputStream(NullUtil.getInstance().NULL_BYTE_ARRAY)), NullAudioFormat.NULL_AUDIO_FORMAT, 0))
        let mutable clip : Clip = (new NullClip())
        try
            audioInputStream <- AudioSystem.getAudioInputStream(inputStream)
            clip <- this.create(audioInputStream)
            if (JR.same(clip, null)) then
                this.logUtil.put("Clip was null", this, this.commonStrings.CONSTRUCTOR, (new JException()))
                raise ((new JRuntimeException()))
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(this.commonStrings.EXCEPTION, this, this.commonStrings.CONSTRUCTOR, e)
            | _ -> reraise ()
        this.audioInputStream <- audioInputStream
        this.clip <- clip
        ()
    
    override this.close() : unit =
        MusicThreadPool.getInstance().runTask((new PCClipWavPlayer_jAnon1(this)))
        ()
    
    member this.close2() : unit =
        this.clip.drain()
        this.clip.flush()
        this.clip.close()
        ()
    
    override this.getContentType() : string =
        StringUtil.getInstance().EMPTY_STRING
    
    override this.start() : unit =
        MusicThreadPool.getInstance().runTask((new PCClipWavPlayer_jAnon2(this)))
        ()
    
    member this.start2() : unit =
        this.clip.setFramePosition(0)
        this.clip.loop(this.getLoopCount())
        this.clip.start()
        base.start()
        ()
    
    member this.create(audioInputStream: AudioInputStream) : Clip =
        let mutable clip : Clip = AudioSystem.getClip()
        clip.addLineListener(this)
        clip.open_(audioInputStream)
        clip
    
    override this.stop() : unit =
        MusicThreadPool.getInstance().runTask((new PCClipWavPlayer_jAnon3(this)))
        ()
    
    member this.stop2() : unit =
        this.clip.stop()
        base.stop()
        ()
    
    override this.getControl(controlType: string) : Control =
        (new NullControl())
    
    override this.getControls() : Control[] =
        (Array.zeroCreate<Control> (0))
    
    override this.setVolume(leftVolume: int, rightVolume: int) : unit =
        this.setVolumeF(((float32 (leftVolume)) / 100.0f))
        ()
    
    member this.getVolume() : float32 =
        let mutable masterGainFloatControl : FloatControl = (box (this.clip.getControl(FloatControl.Type.MASTER_GAIN)) :?> FloatControl)
        float32 (JMath.pow(float (10.0f), float (float32 (masterGainFloatControl.getValue()) / 20.0f)))
    
    member this.setVolumeF(volume: float32) : unit =
        if (volume < 0.0f) || (volume > 1.0f) then
            raise ((new JIllegalArgumentException((JR.nn("Volume: ") + JR.str(volume)))))
        let mutable masterGainFloatControl : FloatControl = (box (this.clip.getControl(FloatControl.Type.MASTER_GAIN)) :?> FloatControl)
        ignore (masterGainFloatControl.setValue((20.0f * float32 (JMath.log10(float (volume))))))
        ()
    
    override this.getDuration() : int64 =
        this.clip.getMicrosecondLength() / int64 (1000L)
    
    abstract update : event_: LineEvent -> unit
    default this.update(event_: LineEvent) : unit =
        if JR.equals(event_.getType(), LineEvent.Type.STOP) then
            let mutable size : int = this.listenersList.size()
            let mutable index : int = 0
            while index < size do
                let mutable listener : PlayerListener = (box (this.listenersList.get(size)) :?> PlayerListener)
                listener.playerUpdate(this, PlayerListener.END_OF_MEDIA, null)
                index <- index + 1
    interface LineListener with
        member this.update(jp0: LineEvent) : unit = this.update(jp0)


[<AllowNullLiteral>]
type PCClipWavPlayer_jAnon1 =
    inherit ARunnable
    [<DefaultValue(false)>] val mutable jouter : PCClipWavPlayer
    new (jouter: PCClipWavPlayer) as this =
        { inherit ARunnable() }
        then
            this.jouter <- jouter
            ()
    override this.run() : unit =
        try
            this.jouter.close2()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                PreLogUtil.putOE(this.jouter.commonStrings.EXCEPTION, this, this.jouter.commonStrings.PROCESS, e)
            | _ -> reraise ()


[<AllowNullLiteral>]
type PCClipWavPlayer_jAnon2 =
    inherit ARunnable
    [<DefaultValue(false)>] val mutable jouter : PCClipWavPlayer
    new (jouter: PCClipWavPlayer) as this =
        { inherit ARunnable() }
        then
            this.jouter <- jouter
            ()
    override this.run() : unit =
        try
            this.jouter.start2()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                PreLogUtil.putOE(this.jouter.commonStrings.EXCEPTION, this, this.jouter.commonStrings.PROCESS, e)
            | _ -> reraise ()


[<AllowNullLiteral>]
type PCClipWavPlayer_jAnon3 =
    inherit ARunnable
    [<DefaultValue(false)>] val mutable jouter : PCClipWavPlayer
    new (jouter: PCClipWavPlayer) as this =
        { inherit ARunnable() }
        then
            this.jouter <- jouter
            ()
    override this.run() : unit =
        try
            this.jouter.stop2()
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                PreLogUtil.putOE(this.jouter.commonStrings.EXCEPTION, this, this.jouter.commonStrings.PROCESS, e)
            | _ -> reraise ()


