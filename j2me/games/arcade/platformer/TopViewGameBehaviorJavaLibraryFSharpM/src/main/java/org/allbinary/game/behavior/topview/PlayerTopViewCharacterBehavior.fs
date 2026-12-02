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
type PlayerTopViewCharacterBehavior =
    inherit TopViewCharacterBehavior
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PlayerTopViewCharacterBehavior.jclinitDone then
            PlayerTopViewCharacterBehavior.jclinitDone <- true
            PlayerTopViewCharacterBehavior.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit TopViewCharacterBehavior() }
        then
            this.jfields_PlayerTopViewCharacterBehavior()
    member this.jfields_PlayerTopViewCharacterBehavior() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    override this.terrainEvent(layer: AllBinaryLayer, direction: Direction, x: int, y: int, geographicMapInterfaceArray: BasicGeographicMap[], geographicMapCellPosition: GeographicMapCellPosition) : unit =
        TrackingEventHandler.getInstance().fireEvent(TrackingEventCircularStaticPool.getInstance().getNextInstance(layer))
        ()
    
    override this.terrainMove(layer: AllBinaryLayer, geographicMapInterfaceArray: BasicGeographicMap[], x: int, y: int) : unit =
        let mutable basicGeographicMapUtil : BasicGeographicMapUtil = BasicGeographicMapUtil.getInstance()
        basicGeographicMapUtil.setPosition(geographicMapInterfaceArray, x, y)
        ()
    
    member this.moveIfOnScreen(layer: AllBinaryLayer, ax: int, ay: int) : unit =
        ()
    
    member this.isTiledLayerMoveable(terrainTiledLayer: AllBinaryTiledLayer, x: int, y: int) : bool =
        (((terrainTiledLayer.getXP() + DisplayInfoSingleton.getInstance().getLastWidth()) < terrainTiledLayer.getWidth()) || (x < 0)) && ((terrainTiledLayer.getXP() > 0) || (x > 0))


