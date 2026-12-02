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
type SVGAsJSONSimpleLoader =
    [<DefaultValue(false)>] val mutable graphicsStrings : GraphicsStrings
    [<DefaultValue(false)>] val mutable shapeTypeFactory : ShapeTypeFactory
    [<DefaultValue(false)>] val mutable KEY_SVG : string
    [<DefaultValue(false)>] val mutable KEY_X1 : string
    [<DefaultValue(false)>] val mutable KEY_Y1 : string
    [<DefaultValue(false)>] val mutable KEY_X2 : string
    [<DefaultValue(false)>] val mutable KEY_Y2 : string
    [<DefaultValue(false)>] val mutable KEY_CX : string
    [<DefaultValue(false)>] val mutable KEY_CY : string
    [<DefaultValue(false)>] val mutable KEY_R : string
    [<DefaultValue(false)>] val mutable KEY_X : string
    [<DefaultValue(false)>] val mutable KEY_Y : string
    [<DefaultValue(false)>] val mutable ERROR_PARSE_SVG_JSON : string
    [<DefaultValue(false)>] val mutable ERROR_MISSING_KEY_PREFIX : string
    [<DefaultValue(false)>] val mutable ERROR_INVALID_NUMBER_PREFIX : string
    [<DefaultValue(false)>] val mutable ERROR_EXPECTED_OBJECT_PREFIX : string
    [<DefaultValue(false)>] val mutable EMPTY_POINTS : int[][]
    [<DefaultValue(false)>] val mutable SHAPE_SEPARATOR : int[]
    [<DefaultValue(false)>] val mutable CIRCLE_SEGMENTS : int
    [<DefaultValue(false)>] static val mutable private jcell_instance : SVGAsJSONSimpleLoader
    static member instance with get() : SVGAsJSONSimpleLoader = (SVGAsJSONSimpleLoader.jclinit(); SVGAsJSONSimpleLoader.jcell_instance) and set (jvalue: SVGAsJSONSimpleLoader) = (SVGAsJSONSimpleLoader.jclinit(); SVGAsJSONSimpleLoader.jcell_instance <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SVGAsJSONSimpleLoader.jclinitDone then
            SVGAsJSONSimpleLoader.jclinitDone <- true
            SVGAsJSONSimpleLoader.jclinitBody()
    static member private jclinitBody() : unit =
        SVGAsJSONSimpleLoader.jcell_instance <- (new SVGAsJSONSimpleLoader())
        ()
    new () as this =
        {  }
        then
            this.jfields_SVGAsJSONSimpleLoader()
    member this.jfields_SVGAsJSONSimpleLoader() : unit =
        this.graphicsStrings <- GraphicsStrings.getInstance()
        this.shapeTypeFactory <- ShapeTypeFactory.getInstance()
        this.KEY_SVG <- "svg"
        this.KEY_X1 <- "x1"
        this.KEY_Y1 <- "y1"
        this.KEY_X2 <- "x2"
        this.KEY_Y2 <- "y2"
        this.KEY_CX <- "cx"
        this.KEY_CY <- "cy"
        this.KEY_R <- "r"
        this.KEY_X <- PositionStrings.getInstance().X
        this.KEY_Y <- PositionStrings.getInstance().Y
        this.ERROR_PARSE_SVG_JSON <- "Unable to parse SVG JSON"
        this.ERROR_MISSING_KEY_PREFIX <- "Missing key: "
        this.ERROR_INVALID_NUMBER_PREFIX <- "Invalid number for key: "
        this.ERROR_EXPECTED_OBJECT_PREFIX <- "Expected object for: "
        this.EMPTY_POINTS <- PrimitiveIntUtil.getTwoDimensionalArrayInstance()
        this.SHAPE_SEPARATOR <- ([| 1000; 1000 |] : int[])
        this.CIRCLE_SEGMENTS <- 16
        ()
    
    static member getInstance() : SVGAsJSONSimpleLoader =
        SVGAsJSONSimpleLoader.instance
    
    abstract load : svgAsJson: string -> int[][]
    default this.load(svgAsJson: string) : int[][] =
        let mutable jflow = 0
        let mutable jret : int[][] = Unchecked.defaultof<int[][]>
        if (JR.same(svgAsJson, null)) then
            jret <- this.EMPTY_POINTS
            jflow <- 1
        if jflow = 0 then
            try
                let mutable root : JSONObject = (new JSONObject(svgAsJson))
                let mutable svgValue : obj = root.opt(this.KEY_SVG)
                let mutable svg : JSONObject = (if (JR.same(svgValue, null)) then root else this.asObject(svgValue, this.KEY_SVG))
                let mutable pointVector : BasicArrayList = (new BasicArrayListD())
                let mutable objectArray : obj[] = svg.keysAsArray()
                let mutable size : int = objectArray.Length
                let mutable index : int = 0
                while index < size do
                    let mutable key : string = (box (objectArray.[index]) :?> string)
                    let mutable value : obj = svg.opt(key)
                    if JString.equals(this.shapeTypeFactory.KEY_LINE, key) then
                        this.addShapes(pointVector, value, this.shapeTypeFactory.LINE)
                    elif JR.equals(this.shapeTypeFactory, key) then
                        this.addShapes(pointVector, value, this.shapeTypeFactory.CIRCLE)
                    elif JString.equals(this.shapeTypeFactory.KEY_RECT, key) || JString.equals(this.shapeTypeFactory.KEY_RECTANGLE, key) then
                        this.addShapes(pointVector, value, this.shapeTypeFactory.RECTANGLE)
                    index <- index + 1
                jret <- this.toPoints(pointVector)
                jflow <- 1
            with jex ->
                match JR.throwable(jex) with
                | :? JSONException as e ->
                    raise ((new JIllegalArgumentException(this.ERROR_PARSE_SVG_JSON, e)))
                | _ -> reraise ()
        jret
    
    member this.addShapes(pointVector: BasicArrayList, value: obj, shapeType: ShapeType) : unit =
        if (box (value) :? JSONArray) then
            let mutable array_ : JSONArray = (box (value) :?> JSONArray)
            let mutable size : int = array_.length()
            let mutable index : int = 0
            while index < size do
                this.addShape(pointVector, array_.opt(index), shapeType)
                index <- index + 1
        else
            this.addShape(pointVector, value, shapeType)
    
    member this.addShape(pointVector: BasicArrayList, value: obj, shapeType: ShapeType) : unit =
        let mutable shape : JSONObject = this.asObject(value, shapeType.getName())
        if (JR.same(shapeType, this.shapeTypeFactory.LINE)) then
            this.addLine(pointVector, shape)
        elif (JR.same(shapeType, this.shapeTypeFactory.CIRCLE)) then
            this.addCircle(pointVector, shape)
        else
            this.addRectangle(pointVector, shape)
    
    member this.addLine(pointVector: BasicArrayList, line: JSONObject) : unit =
        this.addPoint(pointVector, this.readInt(line, this.KEY_X1), this.readInt(line, this.KEY_Y1))
        this.addPoint(pointVector, this.readInt(line, this.KEY_X2), this.readInt(line, this.KEY_Y2))
        this.addSeparator(pointVector)
        ()
    
    member this.addCircle(pointVector: BasicArrayList, circle: JSONObject) : unit =
        let mutable cx : int = this.readInt(circle, this.KEY_CX)
        let mutable cy : int = this.readInt(circle, this.KEY_CY)
        let mutable radius : int = this.readInt(circle, this.KEY_R)
        let mutable index : int = 0
        while index <= this.CIRCLE_SEGMENTS do
            let mutable angle : float = ((JMath.PI * 2.0) * float (float (index))) / float (float (this.CIRCLE_SEGMENTS))
            let mutable x : int = int (JMath.round((float (float (cx)) + (JMath.cos(angle) * float (float (radius))))))
            let mutable y : int = int (JMath.round((float (float (cy)) + (JMath.sin(angle) * float (float (radius))))))
            this.addPoint(pointVector, x, y)
            index <- index + 1
        this.addSeparator(pointVector)
        ()
    
    member this.addRectangle(pointVector: BasicArrayList, rectangle: JSONObject) : unit =
        let mutable x : int = this.readInt(rectangle, this.KEY_X, 0)
        let mutable y : int = this.readInt(rectangle, this.KEY_Y, 0)
        let mutable width : int = this.readInt(rectangle, this.graphicsStrings.WIDTH)
        let mutable height : int = this.readInt(rectangle, this.graphicsStrings.HEIGHT)
        this.addPoint(pointVector, x, y)
        this.addPoint(pointVector, (x + width), y)
        this.addPoint(pointVector, (x + width), (y + height))
        this.addPoint(pointVector, x, (y + height))
        this.addPoint(pointVector, x, y)
        this.addSeparator(pointVector)
        ()
    
    member this.addPoint(pointVector: BasicArrayList, x: int, y: int) : unit =
        ignore (pointVector.add(([| x; y |] : int[])))
        ()
    
    member this.addSeparator(pointVector: BasicArrayList) : unit =
        ignore (pointVector.add(([| this.SHAPE_SEPARATOR.[0]; this.SHAPE_SEPARATOR.[1] |] : int[])))
        ()
    
    member this.readInt(anyType: JSONObject, key: string) : int =
        let mutable value : obj = anyType.get(key)
        if (JR.same(value, null)) then
            raise ((new JIllegalArgumentException((JR.nn(this.ERROR_MISSING_KEY_PREFIX) + JR.nn(key)))))
        this.toInt(value, key)
    
    member this.readInt(anyType: JSONObject, key: string, defaultValue: int) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        try
            if anyType.has(key) then
                let mutable value : obj = anyType.get(key)
                jret <- this.toInt(value, key)
                jflow <- 1
        with jex ->
            match JR.throwable(jex) with
            | :? JException as e ->
                ignore (e.printStackTrace())
            | _ -> reraise ()
        if jflow = 0 then
            jret <- defaultValue
            jflow <- 1
        jret
    
    member this.toInt(value: obj, key: string) : int =
        let mutable jflow = 0
        let mutable jret : int = Unchecked.defaultof<int>
        if (box (value) :? Number) then
            jret <- int (JMath.round(((box (value) :?> Number)).doubleValue()))
            jflow <- 1
        if jflow = 0 then
            if (box (value) :? string) then
                jret <- int (JMath.round(Double.parseDouble((box (value) :?> string))))
                jflow <- 1
            if jflow = 0 then
                raise ((new JIllegalArgumentException((JR.nn(this.ERROR_INVALID_NUMBER_PREFIX) + JR.nn(key)))))
        jret
    
    member this.asObject(value: obj, name: string) : JSONObject =
        let mutable jflow = 0
        let mutable jret : JSONObject = Unchecked.defaultof<JSONObject>
        if (box (value) :? JSONObject) then
            jret <- (box (value) :?> JSONObject)
            jflow <- 1
        if jflow = 0 then
            raise ((new JIllegalArgumentException((JR.nn(this.ERROR_EXPECTED_OBJECT_PREFIX) + JR.nn(name)))))
        jret
    
    member this.toPoints(pointVector: BasicArrayList) : int[][] =
        let mutable jflow = 0
        let mutable jret : int[][] = Unchecked.defaultof<int[][]>
        if pointVector.size() = 0 then
            jret <- this.EMPTY_POINTS
            jflow <- 1
        if jflow = 0 then
            let mutable points : int[][] = (JR.newArray2<int>(pointVector.size(), 2))
            let mutable index : int = 0
            while index < pointVector.size() do
                let mutable point : int[] = (box (pointVector.get(index)) :?> int[])
                points.[index] <- point
                index <- index + 1
            jret <- points
            jflow <- 1
        jret
    
    static member main(args: string[]) : unit =
        let mutable svgAsJson : string = JR.nn(JR.nn(JR.nn(JR.nn(JR.nn(JR.nn(JR.nn(JR.nn(JR.nn("{\"svg\": {\n") + JR.nn("    \"rect\": {\n")) + JR.nn("        \"width\": 20,\n")) + JR.nn("        \"fill\": \"#008c00\",\n")) + JR.nn("        \"height\": 20\n")) + JR.nn("    },\n")) + JR.nn("    \"xmlns\": \"http://www.w3.org/2000/svg\",\n")) + JR.nn("    \"width\": 20,\n")) + JR.nn("    \"height\": 20\n")) + JR.nn("}}\n")
        let mutable points : int[][] = SVGAsJSONSimpleLoader.getInstance().load(svgAsJson)
        let mutable stringBuilder : StringMaker = (new StringMaker())
        let mutable size : int = points.Length
        let mutable index : int = 0
        while index < size do
            let mutable size2 : int = points.[index].Length
            let mutable index2 : int = 0
            while index2 < size2 do
                ignore (stringBuilder.appendint(int (points.[index].[index2])))
                ignore (stringBuilder.append(CommonSeps.getInstance().COMMA))
                index2 <- index2 + 1
            index <- index + 1
        JSystem.out.println(stringBuilder.ToString())
        ()


