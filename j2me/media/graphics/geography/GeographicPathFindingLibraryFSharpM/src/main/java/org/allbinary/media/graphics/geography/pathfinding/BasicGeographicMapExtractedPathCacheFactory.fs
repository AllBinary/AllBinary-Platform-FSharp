namespace rec AllBinary

// Generated Code Do Not Modify

[<AllowNullLiteral>]
type BasicGeographicMapExtractedPathCacheFactory =
    inherit BaseBasicArrayListCache
    [<DefaultValue(false)>] val mutable maxConcurrentPaths : int
    [<DefaultValue(false)>] val mutable maxPaths : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : BasicGeographicMapExtractedPathCacheFactory
    static member instance with get() : BasicGeographicMapExtractedPathCacheFactory = (BasicGeographicMapExtractedPathCacheFactory.jclinit(); BasicGeographicMapExtractedPathCacheFactory.jcell_instance) and set (jvalue: BasicGeographicMapExtractedPathCacheFactory) = (BasicGeographicMapExtractedPathCacheFactory.jclinit(); BasicGeographicMapExtractedPathCacheFactory.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not BasicGeographicMapExtractedPathCacheFactory.jclinitDone then
            BasicGeographicMapExtractedPathCacheFactory.jclinitDone <- true
            BasicGeographicMapExtractedPathCacheFactory.jclinitBody()
    static member private jclinitBody() : unit =
        BasicGeographicMapExtractedPathCacheFactory.jcell_instance <- (new BasicGeographicMapExtractedPathCacheFactory())
        ()
    
    static member getInstance() : BasicGeographicMapExtractedPathCacheFactory =
        BasicGeographicMapExtractedPathCacheFactory.instance
    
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
    
    abstract getPath : unit -> BasicArrayList
    default this.getPath() : BasicArrayList =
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
        list_.clear()
        ignore (this.list.add(list_))
        ()


