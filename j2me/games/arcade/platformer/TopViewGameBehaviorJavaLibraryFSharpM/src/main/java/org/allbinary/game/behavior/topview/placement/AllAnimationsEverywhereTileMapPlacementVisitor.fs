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
type AllAnimationsEverywhereTileMapPlacementVisitor =
    inherit TileMapPlacementVisitor
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not AllAnimationsEverywhereTileMapPlacementVisitor.jclinitDone then
            AllAnimationsEverywhereTileMapPlacementVisitor.jclinitDone <- true
            AllAnimationsEverywhereTileMapPlacementVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () =
        { inherit TileMapPlacementVisitor() }
    
    override this.visit(lastMap: TiledMap, mapData: int[][]) : unit =
        let mutable size : int = mapData.Length
        let mutable size2 : int = mapData.[0].Length - 7
        let mutable index : int = 0
        while index < size do
            let mutable index2 : int = 0
            while index2 < size2 do
                mapData.[index].[index2] <- 1
                mapData.[index].[index2 + 1] <- 17
                mapData.[index].[index2 + 2] <- 33
                mapData.[index].[index2 + 3] <- 49
                mapData.[index].[index2 + 4] <- 65
                mapData.[index].[index2 + 5] <- 81
                mapData.[index].[index2 + 6] <- 97
                index2 <- index2 + 7
            index <- index + 1


