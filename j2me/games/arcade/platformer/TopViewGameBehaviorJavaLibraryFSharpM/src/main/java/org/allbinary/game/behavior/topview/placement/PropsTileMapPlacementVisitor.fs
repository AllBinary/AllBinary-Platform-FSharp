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
type PropsTileMapPlacementVisitor =
    inherit TileMapPlacementVisitor
    [<DefaultValue(false)>] val mutable logUtil : LogUtil
    [<DefaultValue(false)>] val mutable randomFactory : MyRandomFactory
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not PropsTileMapPlacementVisitor.jclinitDone then
            PropsTileMapPlacementVisitor.jclinitDone <- true
            PropsTileMapPlacementVisitor.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    new () as this =
        { inherit TileMapPlacementVisitor() }
        then
            this.jfields_PropsTileMapPlacementVisitor()
    member this.jfields_PropsTileMapPlacementVisitor() : unit =
        this.logUtil <- LogUtil.getInstance()
        this.randomFactory <- MyRandomFactory.getInstance()
        ()
    
    override this.visit(lastMap: TiledMap, mapData: int[][]) : unit =
        let mutable layerIndex : int = 0
        let mutable tileLayer : TileLayer = ((box (lastMap.getLayer(layerIndex)) :?> TileLayer))
        let mutable mapArray : int[][] = tileLayer.getMapArray()
        let mutable size : int = mapData.Length
        let mutable size2 : int = mapData.[0].Length
        let mutable index : int = 0
        while index < size do
            let mutable index2 : int = 0
            while index2 < size2 do
                if mapArray.[index].[index2] = 14 then
                    ()
                else
                    this.visit2(mapArray, mapData, index, index2)
                if (index % 7) = 0 then
                    if mapArray.[index].[index2] = 19 then
                        let mutable randomInt : int = this.randomFactory.getAbsoluteNextIntAllowZero(3)
                        if randomInt = 0 then
                            mapData.[index].[index2] <- 1
                        elif randomInt = 1 then
                            mapData.[index].[index2] <- 81
                        elif randomInt = 2 then
                            mapData.[index].[index2] <- 97
                    elif mapArray.[index].[index2] = 17 then
                        let mutable randomInt : int = this.randomFactory.getAbsoluteNextIntAllowZero(3)
                        if randomInt = 0 then
                            mapData.[index].[index2] <- 17
                        elif randomInt = 1 then
                            mapData.[index].[index2] <- 81
                        elif randomInt = 2 then
                            mapData.[index].[index2] <- 97
                if (index2 % 7) = 0 then
                    if mapArray.[index].[index2] = 34 then
                        let mutable randomInt : int = this.randomFactory.getAbsoluteNextIntAllowZero(4)
                        if randomInt = 0 then
                            mapData.[index].[index2] <- 33
                        elif randomInt = 1 then
                            mapData.[index].[index2] <- 65
                        elif randomInt = 2 then
                            mapData.[index].[index2] <- 81
                        elif randomInt = 3 then
                            mapData.[index].[index2] <- 97
                index2 <- index2 + 1
            index <- index + 1
    
    abstract visit2 : mapArray: int[][] * mapData: int[][] * index: int * index2: int -> unit
    default this.visit2(mapArray: int[][], mapData: int[][], index: int, index2: int) : unit =
        let mutable jflow = 0
        let mutable commonStrings : CommonStrings = CommonStrings.getInstance()
        let mutable countX : int = 0
        let mutable countY : int = 0
        let mutable index3 : int = index - 1
        let mutable index4 : int = index2 - 1
        while jflow = 0 && (index4 > 0) do
            index3 <- index3 - 1
            if (index3 < 0) || (index4 < 0) then
                jflow <- 1
            if jflow = 0 then
                if (mapArray.[index3].[index4] <> 14) || (mapData.[index3].[index4] <> 0) then
                    if (countX > 10) && (countY > 10) then
                        let mutable index5 : int = index3 + 1
                        while jflow = 0 && (index5 < (index - 1)) do
                            let mutable index6 : int = index4 + 1
                            while jflow = 0 && (index6 < (index2 - 1)) do
                                if (mapArray.[index5].[index6] <> 14) || (mapData.[index5].[index6] <> 0) then
                                    jflow <- 1
                                if jflow = 200005 then jflow <- 0
                                if jflow = 0 then index6 <- index6 + 1
                            if jflow = 100005 then jflow <- 0
                            if jflow = 200004 then jflow <- 0
                            if jflow = 0 then index5 <- index5 + 1
                        if jflow = 100004 then jflow <- 0
                        if jflow = 0 then
                            let mutable x : int = index - (countX / 2)
                            let mutable y : int = index2 - (countY / 2)
                            if (((x >= 0) && (y >= 0)) && (x < mapData.Length)) && (y < mapData.[0].Length) then
                                ()
                    if jflow = 0 then
                        jflow <- 1
                if jflow = 0 then
                    countY <- countY + 1
                    countX <- countX + 1
            if jflow = 200003 then jflow <- 0
            if jflow = 0 then index4 <- index4 - 1
        if jflow = 100003 then jflow <- 0


