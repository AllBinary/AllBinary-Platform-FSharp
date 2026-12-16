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
type PathFindingInfoFactory =
    inherit BasePathFindingInfoFactory
    [<DefaultValue(false)>] static val mutable private jcell_instance : PathFindingInfoFactory
    static member instance with get() : PathFindingInfoFactory = (PathFindingInfoFactory.jclinit(); PathFindingInfoFactory.jcell_instance) and set (jvalue: PathFindingInfoFactory) = (PathFindingInfoFactory.jclinit(); PathFindingInfoFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathFindingInfoFactory.jclinitDone then
            PathFindingInfoFactory.jclinitDone <- true
            PathFindingInfoFactory.jclinitBody()
    static member private jclinitBody() : unit =
        PathFindingInfoFactory.jcell_instance <- (new PathFindingInfoFactory())
        ()
    
    static member getInstance() : PathFindingInfoFactory =
        PathFindingInfoFactory.instance
    
    new () =
        { inherit BasePathFindingInfoFactory() }
    
    override this.getInstancePathFindingInfo(geographicMapInterface: BasicGeographicMap, graphArray: int[][]) : PathFindingInfo =
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        PreLogUtil.put(commonStrings.START, this, commonStrings.GET_INSTANCE)
        let mutable pathFindingInfo : PathFindingInfo = (new PathFindingInfo((new PathFindingNodeCostInfoFactoryBase()), (new BasicArrayListS(1)), (new BasicArrayListS(1))))
        RaceTrackRoadsGeographicMapCellHistoryFactory.getInstance().init()
        this.init(geographicMapInterface, pathFindingInfo, graphArray)
        pathFindingInfo


