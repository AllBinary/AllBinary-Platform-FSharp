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
type NullAudioFormat =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_AUDIO_FORMAT : AudioFormat
    static member NULL_AUDIO_FORMAT with get() : AudioFormat = (NullAudioFormat.jclinit(); NullAudioFormat.jcell_NULL_AUDIO_FORMAT) and set (jvalue: AudioFormat) = (NullAudioFormat.jclinit(); NullAudioFormat.jcell_NULL_AUDIO_FORMAT <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullAudioFormat.jclinitDone then
            NullAudioFormat.jclinitDone <- true
            NullAudioFormat.jclinitBody()
    static member private jclinitBody() : unit =
        NullAudioFormat.jcell_NULL_AUDIO_FORMAT <- (new AudioFormat(AudioFormat.Encoding.PCM_UNSIGNED, 0.0f, 0, 0, 0, 0.0f, false))
        ()
    new () =
        {  }


