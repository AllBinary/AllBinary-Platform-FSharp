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
type StaticPathGenerator =
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable basicArrayListUtil : BasicArrayListUtil
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not StaticPathGenerator.jclinitDone then
            StaticPathGenerator.jclinitDone <- true
            StaticPathGenerator.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    member this.jfields_StaticPathGenerator() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.basicArrayListUtil <- BasicArrayListUtil.getInstance()
        ()
    
    new () as this =
        {  }
        then
            this.jfields_StaticPathGenerator()
            this.jctor1()
    member this.jctor1() : unit =
        PreLogUtil.put("Using Static Path Finding", this, CommonStrings.getInstance().CONSTRUCTOR)
        ()
    
    abstract init : geographicMapInterface: obj * totalPaths: int -> unit
    default this.init(geographicMapInterface: obj, totalPaths: int) : unit =
        ()
    
    member this.getGeographicMapCellPositionListFromBasicGeographicMapCellPositionList(geographicMapCellPositionFactory: BasicGeographicMapCellPositionFactory, pathList: BasicArrayList) : BasicArrayList =
        let mutable list_ : BasicArrayList = (new BasicArrayListD())
        let mutable size : int = pathList.size()
        let mutable basicGeographicMapCellPosition : CellPosition = null
        let mutable geographicMapCellPosition : GeographicMapCellPosition = null
        let mutable index : int = 0
        while index < size do
            basicGeographicMapCellPosition <- (box (pathList.get(index)) :?> CellPosition)
            geographicMapCellPosition <- geographicMapCellPositionFactory.getAt(basicGeographicMapCellPosition.getColumn(), basicGeographicMapCellPosition.getRow())
            ignore (list_.add(geographicMapCellPosition))
            index <- index + 1
        list_
    
    abstract createList : geographicMapInterface: BasicGeographicMap * geographicMapCellHistory: GeographicMapCellHistory * pathFindingInfo: PathFindingInfo * totalPaths: int -> BasicArrayList
    default this.createList(geographicMapInterface: BasicGeographicMap, geographicMapCellHistory: GeographicMapCellHistory, pathFindingInfo: PathFindingInfo, totalPaths: int) : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        try
            let mutable pathCacheFactory : PathCacheFactory = PathCacheFactory.getInstance()
            let mutable mapIdInteger : Integer = geographicMapInterface.getAllBinaryTiledLayer().getDataId()
            let mutable list_ : BasicArrayList = pathCacheFactory.getOrCreate(mapIdInteger)
            if (JR.same(list_, this.basicArrayListUtil.getImmutableInstance())) then
                list_ <- (new BasicArrayListD())
                let mutable smallIntegerSingletonFactory : SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
                let mutable geographicMapCellPositionFactory : BasicGeographicMapCellPositionFactory = geographicMapInterface.getGeographicMapCellPositionFactory()
                let mutable id_ : int = PathData.getInstance().OFFSET + mapIdInteger.intValue()
                let mutable basicList : BasicArrayList = pathCacheFactory.getOrCreate(smallIntegerSingletonFactory.getAt(id_))
                let mutable size : int = basicList.size()
                let mutable pathList : BasicArrayList = null
                let mutable index : int = 0
                while index < size do
                    pathList <- this.getGeographicMapCellPositionListFromBasicGeographicMapCellPositionList(geographicMapCellPositionFactory, (box (basicList.get(index)) :?> BasicArrayList))
                    ignore (list_.add(pathList))
                    index <- index + 1
                pathCacheFactory.add(mapIdInteger, list_)
                ignore (pathCacheFactory.remove(smallIntegerSingletonFactory.getAt(id_)))
            this.logUtil.putF((new StringMaker()).append("Using Cached Path(s): ").append(StringUtil.getInstance().toString(list_)).ToString(), this, commonStrings.GET_INSTANCE)
            jret <- list_
            jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                this.logUtil.put(commonStrings.EXCEPTION, this, commonStrings.GET_INSTANCE, e)
                jret <- (new BasicArrayListD())
                jflow <- 1
            | _ -> reraise ()
        jret
    interface PathGeneratorInterface with
        member this.createList(jp0: BasicGeographicMap, jp1: GeographicMapCellHistory, jp2: PathFindingInfo, jp3: int) : BasicArrayList = this.createList(jp0, jp1, jp2, jp3)


