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
type UnitWaypointStrings =
    [<DefaultValue(false)>] val mutable PATHING : string
    [<DefaultValue(false)>] val mutable WANDERING : string
    [<DefaultValue(false)>] val mutable THINKING : string
    [<DefaultValue(false)>] val mutable THINKING_ABOUT_TARGET : string
    [<DefaultValue(false)>] val mutable TARGET : string
    [<DefaultValue(false)>] val mutable KILL : string
    [<DefaultValue(false)>] val mutable STOP : string
    [<DefaultValue(false)>] val mutable WAYPOINT_DESTROYED_SHORT : string
    [<DefaultValue(false)>] val mutable WAYPOINT_DESTROYED : string
    [<DefaultValue(false)>] val mutable ALL_VISITED_SHORT : string
    [<DefaultValue(false)>] val mutable ALL_VISITED : string
    [<DefaultValue(false)>] val mutable ALREADY_THERE_SHORT : string
    [<DefaultValue(false)>] val mutable ALREADY_THERE : string
    [<DefaultValue(false)>] val mutable NEXT_PATH_NODE : string
    [<DefaultValue(false)>] val mutable _ALL_VISITED_SHORT : string
    [<DefaultValue(false)>] val mutable _ALREADY_THERE_SHORT : string
    [<DefaultValue(false)>] val mutable VISITED_MOST_OF_THE_PATH : string
    [<DefaultValue(false)>] val mutable RETURNING_AS_WAYPOINT_PATH_LIST : string
    [<DefaultValue(false)>] static val mutable private jcell_instance : UnitWaypointStrings
    static member instance with get() : UnitWaypointStrings = (UnitWaypointStrings.jclinit(); UnitWaypointStrings.jcell_instance) and set (jvalue: UnitWaypointStrings) = (UnitWaypointStrings.jclinit(); UnitWaypointStrings.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not UnitWaypointStrings.jclinitDone then
            UnitWaypointStrings.jclinitDone <- true
            UnitWaypointStrings.jclinitBody()
    static member private jclinitBody() : unit =
        UnitWaypointStrings.jcell_instance <- (new UnitWaypointStrings())
        ()
    new () as this =
        {  }
        then
            this.jfields_UnitWaypointStrings()
    member this.jfields_UnitWaypointStrings() : unit =
        this.PATHING <- "Pathing"
        this.WANDERING <- "Order?"
        this.THINKING <- "Thinking"
        this.THINKING_ABOUT_TARGET <- "Hmmm"
        this.TARGET <- "Target"
        this.KILL <- "Kill!"
        this.STOP <- "Stop"
        this.WAYPOINT_DESTROYED_SHORT <- "Uh Oh"
        this.WAYPOINT_DESTROYED <- "Waypoint Destroyed"
        this.ALL_VISITED_SHORT <- "Arrived"
        this.ALL_VISITED <- "All Visited"
        this.ALREADY_THERE_SHORT <- "Again?"
        this.ALREADY_THERE <- "Already There"
        this.NEXT_PATH_NODE <- JR.nn(CommonLabels.getInstance().NEXT) + JR.nn(" Path Node")
        this._ALL_VISITED_SHORT <- " Arrived"
        this._ALREADY_THERE_SHORT <- " Again?"
        this.VISITED_MOST_OF_THE_PATH <- " visited most of the path"
        this.RETURNING_AS_WAYPOINT_PATH_LIST <- " returning as waypointPathsList was runningWaypointPathList"
        ()
    
    static member getInstance() : UnitWaypointStrings =
        UnitWaypointStrings.instance


