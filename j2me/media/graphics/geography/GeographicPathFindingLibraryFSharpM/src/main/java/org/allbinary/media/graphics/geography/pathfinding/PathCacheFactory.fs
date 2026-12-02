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
type PathCacheFactory =
    [<DefaultValue(false)>] val mutable basicArrayListUtil : BasicArrayListUtil
    [<DefaultValue(false)>] val mutable hashtable : ABHashtable
    [<DefaultValue(false)>] static val mutable private jcell_pathFactory : PathCacheFactory
    static member pathFactory with get() : PathCacheFactory = (PathCacheFactory.jclinit(); PathCacheFactory.jcell_pathFactory) and set (jvalue: PathCacheFactory) = (PathCacheFactory.jclinit(); PathCacheFactory.jcell_pathFactory <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PathCacheFactory.jclinitDone then
            PathCacheFactory.jclinitDone <- true
            PathCacheFactory.jclinitBody()
    static member private jclinitBody() : unit =
        PathCacheFactory.jcell_pathFactory <- (new PathCacheFactory())
        ()
    member this.jfields_PathCacheFactory() : unit =
        this.basicArrayListUtil <- BasicArrayListUtil.getInstance()
        this.hashtable <- StdUtil.getInstance().createHashtable()
        ()
    
    new () as this =
        {  }
        then
            this.jfields_PathCacheFactory()
    
    static member getInstance() : PathCacheFactory =
        PathCacheFactory.pathFactory
    
    abstract getSize : unit -> int
    default this.getSize() : int =
        this.hashtable.size()
    
    abstract add : pathId: Integer * list_: BasicArrayList -> unit
    default this.add(pathId: Integer, list_: BasicArrayList) : unit =
        ignore (this.hashtable.put(pathId, list_))
        ()
    
    abstract remove : pathId: Integer -> unit
    default this.remove(pathId: Integer) : unit =
        ignore (this.hashtable.remove(pathId))
        ()
    
    abstract removeAll : unit -> unit
    default this.removeAll() : unit =
        this.hashtable.clear()
        if this.hashtable.size() > 0 then
            raise ((new JException("Did not clear")))
    
    abstract getOrCreate : pathIdInteger: Integer -> BasicArrayList
    default this.getOrCreate(pathIdInteger: Integer) : BasicArrayList =
        let mutable listCanBeNull : obj = this.hashtable.get(pathIdInteger)
        if (JR.same(listCanBeNull, null)) then
            listCanBeNull <- this.basicArrayListUtil.getImmutableInstance()
        (box (listCanBeNull) :?> BasicArrayList)


