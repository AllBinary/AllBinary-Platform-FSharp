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
type BasicTopViewGeographicMapStrings =
    [<DefaultValue(false)>] val mutable DEFAULT : string
    [<DefaultValue(false)>] val mutable OTHER : string
    [<DefaultValue(false)>] val mutable WALL : string
    [<DefaultValue(false)>] val mutable OFF_MAP : string
    [<DefaultValue(false)>] val mutable FLOOR : string
    [<DefaultValue(false)>] val mutable DOOR : string
    [<DefaultValue(false)>] val mutable STAIRS_UP : string
    [<DefaultValue(false)>] val mutable STAIRS_DOWN : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : BasicTopViewGeographicMapStrings
    static member instance with get() : BasicTopViewGeographicMapStrings = (BasicTopViewGeographicMapStrings.jclinit(); BasicTopViewGeographicMapStrings.jcell_instance) and set (jvalue: BasicTopViewGeographicMapStrings) = (BasicTopViewGeographicMapStrings.jclinit(); BasicTopViewGeographicMapStrings.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicTopViewGeographicMapStrings.jclinitDone then
            BasicTopViewGeographicMapStrings.jclinitDone <- true
            BasicTopViewGeographicMapStrings.jclinitBody()
    static member private jclinitBody() : unit =
        BasicTopViewGeographicMapStrings.jcell_instance <- (new BasicTopViewGeographicMapStrings())
        ()
    new () as this =
        {  }
        then
            this.jfields_BasicTopViewGeographicMapStrings()
    member this.jfields_BasicTopViewGeographicMapStrings() : unit =
        this.DEFAULT <- "Default"
        this.OTHER <- "Other"
        this.WALL <- "Wall"
        this.OFF_MAP <- "OffMap"
        this.FLOOR <- "Floor"
        this.DOOR <- "Door"
        this.STAIRS_UP <- "StairsUp"
        this.STAIRS_DOWN <- "StairsDown"
        ()
    
    static member getInstance() : BasicTopViewGeographicMapStrings =
        BasicTopViewGeographicMapStrings.instance


