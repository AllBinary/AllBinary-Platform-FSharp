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
type PathFinderGraphVisitorFactoryBase =
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFinderGraphVisitorFactoryBase.jclinitDone then
            PathFinderGraphVisitorFactoryBase.jclinitDone <- true
            PathFinderGraphVisitorFactoryBase.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        {  }
    
    abstract getInstance : geographicMapInterface: BasicGeographicMap -> PathFinderGraphVisitorBase
    default this.getInstance(geographicMapInterface: BasicGeographicMap) : PathFinderGraphVisitorBase =
        raise ((new JRuntimeException()))


