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
type NullClip =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_CONTROL : NullJ2SEControl
    static member NULL_CONTROL with get() : NullJ2SEControl = (NullClip.jclinit(); NullClip.jcell_NULL_CONTROL) and set (jvalue: NullJ2SEControl) = (NullClip.jclinit(); NullClip.jcell_NULL_CONTROL <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullClip.jclinitDone then
            NullClip.jclinitDone <- true
            NullClip.jclinitBody()
    static member private jclinitBody() : unit =
        NullClip.jcell_NULL_CONTROL <- (new NullJ2SEControl(BooleanControl.Type.MUTE))
        ()
    new () =
        {  }
    
    abstract open_ : format: AudioFormat * data: sbyte[] * offset: int * bufferSize: int -> unit
    default this.open_(format: AudioFormat, data: sbyte[], offset: int, bufferSize: int) : unit =
        ()
    
    abstract open_ : stream: AudioInputStream -> unit
    default this.open_(stream: AudioInputStream) : unit =
        ()
    
    abstract getFrameLength : unit -> int
    default this.getFrameLength() : int =
        0
    
    abstract getMicrosecondLength : unit -> int64
    default this.getMicrosecondLength() : int64 =
        0L
    
    abstract setFramePosition : frames: int -> unit
    default this.setFramePosition(frames: int) : unit =
        ()
    
    abstract setMicrosecondPosition : microseconds: int64 -> unit
    default this.setMicrosecondPosition(microseconds: int64) : unit =
        ()
    
    abstract setLoopPoints : start: int * end_: int -> unit
    default this.setLoopPoints(start: int, end_: int) : unit =
        ()
    
    abstract loop : count: int -> unit
    default this.loop(count: int) : unit =
        ()
    
    abstract drain : unit -> unit
    default this.drain() : unit =
        ()
    
    abstract flush : unit -> unit
    default this.flush() : unit =
        ()
    
    abstract start : unit -> unit
    default this.start() : unit =
        ()
    
    abstract stop : unit -> unit
    default this.stop() : unit =
        ()
    
    abstract isRunning : unit -> bool
    default this.isRunning() : bool =
        false
    
    abstract isActive : unit -> bool
    default this.isActive() : bool =
        false
    
    abstract getFormat : unit -> AudioFormat
    default this.getFormat() : AudioFormat =
        NullAudioFormat.NULL_AUDIO_FORMAT
    
    abstract getBufferSize : unit -> int
    default this.getBufferSize() : int =
        0
    
    abstract available : unit -> int
    default this.available() : int =
        0
    
    abstract getFramePosition : unit -> int
    default this.getFramePosition() : int =
        0
    
    abstract getLongFramePosition : unit -> int64
    default this.getLongFramePosition() : int64 =
        0L
    
    abstract getMicrosecondPosition : unit -> int64
    default this.getMicrosecondPosition() : int64 =
        0L
    
    abstract getLevel : unit -> float32
    default this.getLevel() : float32 =
        0.0f
    
    abstract getLineInfo : unit -> Info
    default this.getLineInfo() : Info =
        (new Info(JR.getClass(this), NullAudioFormat.NULL_AUDIO_FORMAT))
    
    abstract open_ : unit -> unit
    default this.open_() : unit =
        ()
    
    abstract close : unit -> unit
    default this.close() : unit =
        ()
    
    abstract isOpen : unit -> bool
    default this.isOpen() : bool =
        false
    
    abstract getControls : unit -> SampledControl[]
    default this.getControls() : SampledControl[] =
        (Array.zeroCreate<SampledControl> (0))
    
    abstract isControlSupported : control: Type -> bool
    default this.isControlSupported(control: Type) : bool =
        false
    
    abstract getControl : control: Type -> SampledControl
    default this.getControl(control: Type) : SampledControl =
        NullClip.NULL_CONTROL
    
    abstract addLineListener : listener: LineListener -> unit
    default this.addLineListener(listener: LineListener) : unit =
        ()
    
    abstract removeLineListener : listener: LineListener -> unit
    default this.removeLineListener(listener: LineListener) : unit =
        ()
    interface Clip with
        member this.open_(jp0: AudioInputStream) : unit = this.open_(jp0)
        member this.close() : unit = this.close()
        member this.start() : unit = this.start()
        member this.stop() : unit = this.stop()
        member this.loop(jp0: int) : unit = this.loop(jp0)
        member this.drain() : unit = this.drain()
        member this.flush() : unit = this.flush()
        member this.setFramePosition(jp0: int) : unit = this.setFramePosition(jp0)
        member this.getMicrosecondLength() : int64 = this.getMicrosecondLength()
        member this.isOpen() : bool = this.isOpen()
        member this.isRunning() : bool = this.isRunning()
        member this.getControl(jp0: Type) : SampledControl = this.getControl(jp0)
        member this.addLineListener(jp0: LineListener) : unit = this.addLineListener(jp0)
        member this.removeLineListener(jp0: LineListener) : unit = this.removeLineListener(jp0)


