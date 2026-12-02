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
type GeographicPathFinderBase =
    [<DefaultValue(false)>] val mutable commonStrings : CommonStrings
    [<DefaultValue(false)>] static val mutable private jcell_NULL_GEOGRAPHIC_PATH_FINDER_BASE : GeographicPathFinderBase
    static member NULL_GEOGRAPHIC_PATH_FINDER_BASE with get() : GeographicPathFinderBase = (GeographicPathFinderBase.jclinit(); GeographicPathFinderBase.jcell_NULL_GEOGRAPHIC_PATH_FINDER_BASE) and set (jvalue: GeographicPathFinderBase) = (GeographicPathFinderBase.jclinit(); GeographicPathFinderBase.jcell_NULL_GEOGRAPHIC_PATH_FINDER_BASE <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not GeographicPathFinderBase.jclinitDone then
            GeographicPathFinderBase.jclinitDone <- true
            GeographicPathFinderBase.jclinitBody()
    static member private jclinitBody() : unit =
        GeographicPathFinderBase.jcell_NULL_GEOGRAPHIC_PATH_FINDER_BASE <- (new GeographicPathFinderBase())
        ()
    new () as this =
        {  }
        then
            this.jfields_GeographicPathFinderBase()
    member this.jfields_GeographicPathFinderBase() : unit =
        this.commonStrings <- CommonStrings.getInstance()
        ()
    
    abstract searchTotalPath : startPathFindingNodeList: BasicArrayList * endPathFindingNodeList: BasicArrayList * totalPaths: int -> BasicArrayList
    default this.searchTotalPath(startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList, totalPaths: int) : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract searchTotalPathN : startPathFindingNodeList: BasicArrayList * endPathFindingNodeList: BasicArrayList * totalPaths: int * multipassState: MultipassState -> BasicArrayList
    default this.searchTotalPathN(startPathFindingNodeList: BasicArrayList, endPathFindingNodeList: BasicArrayList, totalPaths: int, multipassState: MultipassState) : BasicArrayList =
        raise ((new JRuntimeException()))


