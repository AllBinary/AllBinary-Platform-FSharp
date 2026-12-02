namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2003 AllBinary 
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
type RTSGameStrings =
    [<DefaultValue(false)>] val mutable DRAG_TO_SPOT : string
    [<DefaultValue(false)>] val mutable NOT_YOURS : string
    [<DefaultValue(false)>] val mutable NEW_UNIT : string
    [<DefaultValue(false)>] val mutable NEW_WAYPOINT : string
    [<DefaultValue(false)>] val mutable BUILDING : string
    [<DefaultValue(false)>] val mutable UPGRADE : string
    [<DefaultValue(false)>] val mutable DOWNGRADE : string
    [<DefaultValue(false)>] val mutable NO_MONEY : string
    [<DefaultValue(false)>] val mutable SPOT_TAKEN : string
    [<DefaultValue(false)>] val mutable BUILDING_COLLISION : string
    [<DefaultValue(false)>] val mutable STRUCTURE_TO_CLOSE : string
    [<DefaultValue(false)>] val mutable MAP_EDGE : string
    [<DefaultValue(false)>] val mutable ROAD_COLLISION : string
    [<DefaultValue(false)>] val mutable SELECT_BUILD_SPOT : string
    [<DefaultValue(false)>] val mutable BUILD_ON_PATH : string
    [<DefaultValue(false)>] val mutable DRAGGABLE : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : RTSGameStrings
    static member instance with get() : RTSGameStrings = (RTSGameStrings.jclinit(); RTSGameStrings.jcell_instance) and set (jvalue: RTSGameStrings) = (RTSGameStrings.jclinit(); RTSGameStrings.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RTSGameStrings.jclinitDone then
            RTSGameStrings.jclinitDone <- true
            RTSGameStrings.jclinitBody()
    static member private jclinitBody() : unit =
        RTSGameStrings.jcell_instance <- (new RTSGameStrings())
        ()
    new () as this =
        {  }
        then
            this.jfields_RTSGameStrings()
    member this.jfields_RTSGameStrings() : unit =
        this.DRAG_TO_SPOT <- "Please Drag"
        this.NOT_YOURS <- "Not Yours"
        this.NEW_UNIT <- "New Unit"
        this.NEW_WAYPOINT <- "New Waypoint"
        this.BUILDING <- "Building"
        this.UPGRADE <- "Upgrading"
        this.DOWNGRADE <- "Downgrading"
        this.NO_MONEY <- "Not Enough Money"
        this.SPOT_TAKEN <- "Spot Taken"
        this.BUILDING_COLLISION <- "Building Collision"
        this.STRUCTURE_TO_CLOSE <- "Building To Close"
        this.MAP_EDGE <- "Map Edge"
        this.ROAD_COLLISION <- "Road Collision"
        this.SELECT_BUILD_SPOT <- "Select Build Spot"
        this.BUILD_ON_PATH <- "Not On Path"
        this.DRAGGABLE <- "Draggable"
        ()
    
    static member getInstance() : RTSGameStrings =
        RTSGameStrings.instance


