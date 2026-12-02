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
type RaceGameStateFactory =
    [<DefaultValue(false)>] val mutable START_GAME_STATE : GameState
    [<DefaultValue(false)>] val mutable YELLOW_LIGHT_GAME_STATE : GameState
    [<DefaultValue(false)>] val mutable RED_LIGHT_GAME_STATE : GameState
    [<DefaultValue(false)>] static val mutable private jcell_instance : obj
    static member instance with get() : obj = (RaceGameStateFactory.jclinit(); RaceGameStateFactory.jcell_instance) and set (jvalue: obj) = (RaceGameStateFactory.jclinit(); RaceGameStateFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not RaceGameStateFactory.jclinitDone then
            RaceGameStateFactory.jclinitDone <- true
            RaceGameStateFactory.jclinitBody()
    static member private jclinitBody() : unit =
        RaceGameStateFactory.jcell_instance <- NullUtil.getInstance().NULL_OBJECT
        ()
    new () as this =
        {  }
        then
            this.jfields_RaceGameStateFactory()
    member this.jfields_RaceGameStateFactory() : unit =
        this.START_GAME_STATE <- GameStateFactory.getInstance().createGameState("START_GAME_STATE")
        this.YELLOW_LIGHT_GAME_STATE <- GameStateFactory.getInstance().createGameState("YELLOW_LIGHT_GAME_STATE")
        this.RED_LIGHT_GAME_STATE <- GameStateFactory.getInstance().createGameState("RED_LIGHT_GAME_STATE")
        ()
    
    static member getInstance() : RaceGameStateFactory =
        if (JR.same(RaceGameStateFactory.instance, NullUtil.getInstance().NULL_OBJECT)) then
            RaceGameStateFactory.instance <- (new RaceGameStateFactory())
        (box (RaceGameStateFactory.instance) :?> RaceGameStateFactory)


