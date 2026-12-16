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
type GeographicMapCellPositionFactory =
    inherit GeographicMapCellPositionBaseFactory
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] static val mutable private jcell_hashtable : ABHashtable
    static member hashtable with get() : ABHashtable = (GeographicMapCellPositionFactory.jclinit(); GeographicMapCellPositionFactory.jcell_hashtable) and set (jvalue: ABHashtable) = (GeographicMapCellPositionFactory.jclinit(); GeographicMapCellPositionFactory.jcell_hashtable <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicMapCellPositionFactory.jclinitDone then
            GeographicMapCellPositionFactory.jclinitDone <- true
            GeographicMapCellPositionFactory.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicMapCellPositionFactory.jcell_hashtable <- StdUtil.getInstance().createHashtable()
        ()
    new () as this =
        { inherit GeographicMapCellPositionBaseFactory() }
        then
            this.jfields_GeographicMapCellPositionFactory()
    member this.jfields_GeographicMapCellPositionFactory() : unit =
        this.logUtil <- LogUtil.getInstance()
        ()
    
    override this.getInstance(geographicMapInterface: BasicGeographicMap) : BasicGeographicMapCellPositionFactory =
        let mutable jflow = 0
        let mutable jret : BasicGeographicMapCellPositionFactory = Unchecked.defaultof<BasicGeographicMapCellPositionFactory>
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        let mutable allBinaryTiledLayer : AllBinaryTiledLayer = geographicMapInterface.getAllBinaryTiledLayer()
        let mutable geographicMapCellPositionFactoryCanBeNull : obj = GeographicMapCellPositionFactory.hashtable.get(allBinaryTiledLayer.getDataId())
        if (JR.same(geographicMapCellPositionFactoryCanBeNull, null)) then
            this.logUtil.putF((new StringMaker()).append("Creating GeographicMapCellPositionFactory for TileLayer: ").appendint(allBinaryTiledLayer.getDataId().intValue()).ToString(), this, commonStrings.GET_INSTANCE)
            geographicMapCellPositionFactoryCanBeNull <- (new BasicGeographicMapCellPositionFactory(geographicMapInterface))
            ignore (GeographicMapCellPositionFactory.hashtable.put(allBinaryTiledLayer.getDataId(), geographicMapCellPositionFactoryCanBeNull))
            jret <- (box (geographicMapCellPositionFactoryCanBeNull) :?> BasicGeographicMapCellPositionFactory)
            jflow <- 1
        else
            this.logUtil.putF((new StringMaker()).append("Reusing GeographicMapCellPositionFactory for TileLayer: ").appendint(allBinaryTiledLayer.getDataId().intValue()).ToString(), this, commonStrings.GET_INSTANCE)
            jret <- (box (geographicMapCellPositionFactoryCanBeNull) :?> BasicGeographicMapCellPositionFactory)
            jflow <- 1
        jret
    
    static member getHashtable() : ABHashtable =
        GeographicMapCellPositionFactory.hashtable


