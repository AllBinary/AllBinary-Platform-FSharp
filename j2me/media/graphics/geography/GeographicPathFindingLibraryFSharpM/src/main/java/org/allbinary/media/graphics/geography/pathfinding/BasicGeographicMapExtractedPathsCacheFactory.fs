namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type BasicGeographicMapExtractedPathsCacheFactory =
    inherit BaseBasicArrayListCache
    [<DefaultValue(false)>] val mutable maxConcurrentPaths : int
    [<DefaultValue(false)>] val mutable maxPaths : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : BasicGeographicMapExtractedPathsCacheFactory
    static member instance with get() : BasicGeographicMapExtractedPathsCacheFactory = (BasicGeographicMapExtractedPathsCacheFactory.jclinit(); BasicGeographicMapExtractedPathsCacheFactory.jcell_instance) and set (jvalue: BasicGeographicMapExtractedPathsCacheFactory) = (BasicGeographicMapExtractedPathsCacheFactory.jclinit(); BasicGeographicMapExtractedPathsCacheFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicGeographicMapExtractedPathsCacheFactory.jclinitDone then
            BasicGeographicMapExtractedPathsCacheFactory.jclinitDone <- true
            BasicGeographicMapExtractedPathsCacheFactory.jclinitBody()
    static member private jclinitBody() : unit =
        BasicGeographicMapExtractedPathsCacheFactory.jcell_instance <- (new BasicGeographicMapExtractedPathsCacheFactory())
        ()
    
    static member getInstance() : BasicGeographicMapExtractedPathsCacheFactory =
        BasicGeographicMapExtractedPathsCacheFactory.instance
    
    new () =
        { inherit BaseBasicArrayListCache() }
    
    abstract init : maxConcurrentPaths: int * maxPaths: int -> unit
    default this.init(maxConcurrentPaths: int, maxPaths: int) : unit =
        if maxConcurrentPaths <> this.maxConcurrentPaths then
            let mutable index : int = maxConcurrentPaths
            while index >= this.maxConcurrentPaths do
                ignore (this.list.add((new BasicArrayListS(maxPaths))))
                index <- index - 1
            this.maxConcurrentPaths <- maxConcurrentPaths
        this.maxPaths <- maxPaths
    
    abstract getPaths : unit -> BasicArrayList
    default this.getPaths() : BasicArrayList =
        let mutable jflow = 0
        let mutable jret : BasicArrayList = Unchecked.defaultof<BasicArrayList>
        if this.list.size() > 0 then
            jret <- (box (this.list.removeAt(0)) :?> BasicArrayList)
            jflow <- 1
        else
            jret <- (new BasicArrayListS(this.maxPaths))
            jflow <- 1
        jret
    
    abstract release : list_: BasicArrayList -> unit
    default this.release(list_: BasicArrayList) : unit =
        let mutable index : int = list_.size() - 1
        while index >= 0 do
            BasicGeographicMapExtractedPathCacheFactory.getInstance().release((box (list_.get(index)) :?> BasicArrayList))
            index <- index - 1
        list_.clear()
        ignore (this.list.add(list_))
        ()


