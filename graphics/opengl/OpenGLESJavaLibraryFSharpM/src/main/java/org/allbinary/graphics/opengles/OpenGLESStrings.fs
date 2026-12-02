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
type OpenGLESStrings =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not OpenGLESStrings.jclinitDone then
            OpenGLESStrings.jclinitDone <- true
            OpenGLESStrings.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract set : gl: GL10 -> unit
    default this.set(gl: GL10) : unit =
        raise ((new JRuntimeException()))
    
    abstract initFont : gl: GL10 * width: int * height: int -> unit
    default this.initFont(gl: GL10, width: int, height: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract update : gl: GL10 * width: int * height: int -> unit
    default this.update(gl: GL10, width: int, height: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract drawChar : gl: GL10 * graphics: Graphics * character: char * x: int * y: int * anchor: int -> unit
    default this.drawChar(gl: GL10, graphics: Graphics, character: char, x: int, y: int, anchor: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract drawChars : gl: GL10 * graphics: Graphics * data: char[] * offset: int * length: int * x: int * y: int * anchor: int -> unit
    default this.drawChars(gl: GL10, graphics: Graphics, data: char[], offset: int, length: int, x: int, y: int, anchor: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract drawString : gl: GL10 * graphics: Graphics * string_: string * x: int * y: int * anchor: int -> unit
    default this.drawString(gl: GL10, graphics: Graphics, string_: string, x: int, y: int, anchor: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract drawSubstring : gl: GL10 * graphics: Graphics * string_: string * offset: int * len: int * x: int * y: int * anchor: int -> unit
    default this.drawSubstring(gl: GL10, graphics: Graphics, string_: string, offset: int, len: int, x: int, y: int, anchor: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract charWidth : ch: char -> int
    default this.charWidth(ch: char) : int =
        raise ((new JRuntimeException()))
    
    abstract charsWidth : ch: char[] * offset: int * length: int -> int
    default this.charsWidth(ch: char[], offset: int, length: int) : int =
        raise ((new JRuntimeException()))
    
    abstract stringWidth : string_: string -> int
    default this.stringWidth(string_: string) : int =
        raise ((new JRuntimeException()))
    
    abstract stringWidth : string_: string * offset: int * len: int -> int
    default this.stringWidth(string_: string, offset: int, len: int) : int =
        raise ((new JRuntimeException()))


