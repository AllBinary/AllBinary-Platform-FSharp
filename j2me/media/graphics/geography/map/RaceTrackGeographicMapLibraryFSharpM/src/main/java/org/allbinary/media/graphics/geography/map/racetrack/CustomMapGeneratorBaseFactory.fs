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
type CustomMapGeneratorBaseFactory =
    [<DefaultValue(false)>] static val mutable private jcell_instance : CustomMapGeneratorBaseFactory
    static member instance with get() : CustomMapGeneratorBaseFactory = (CustomMapGeneratorBaseFactory.jclinit(); CustomMapGeneratorBaseFactory.jcell_instance) and set (jvalue: CustomMapGeneratorBaseFactory) = (CustomMapGeneratorBaseFactory.jclinit(); CustomMapGeneratorBaseFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not CustomMapGeneratorBaseFactory.jclinitDone then
            CustomMapGeneratorBaseFactory.jclinitDone <- true
            CustomMapGeneratorBaseFactory.jclinitBody()
    static member private jclinitBody() : unit =
        CustomMapGeneratorBaseFactory.jcell_instance <- (new CustomMapGeneratorBaseFactory())
        ()
    
    static member getInstance() : CustomMapGeneratorBaseFactory =
        CustomMapGeneratorBaseFactory.instance
    
    new () =
        {  }
    
    abstract create : raceTrackGeographicMap: RaceTrackGeographicMap -> CustomMapGeneratorBase
    default this.create(raceTrackGeographicMap: RaceTrackGeographicMap) : CustomMapGeneratorBase =
        (new CustomMapGeneratorBase())


