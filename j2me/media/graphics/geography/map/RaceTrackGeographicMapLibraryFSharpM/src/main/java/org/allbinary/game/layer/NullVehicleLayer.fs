namespace rec AllBinary

// Generated Code Do Not Modify
(*
 * 
 * AllBinary Open License Version 1 
 * Copyright (c) 2025 AllBinary 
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
type NullVehicleLayer =
    [<DefaultValue(false)>] static val mutable private jcell_NULL_VEHICLE_LAYER : NullVehicleLayer
    static member NULL_VEHICLE_LAYER with get() : NullVehicleLayer = (NullVehicleLayer.jclinit(); NullVehicleLayer.jcell_NULL_VEHICLE_LAYER) and set (jvalue: NullVehicleLayer) = (NullVehicleLayer.jclinit(); NullVehicleLayer.jcell_NULL_VEHICLE_LAYER <- jvalue)
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not NullVehicleLayer.jclinitDone then
            NullVehicleLayer.jclinitDone <- true
            NullVehicleLayer.jclinitBody()
    static member private jclinitBody() : unit =
        NullVehicleLayer.jcell_NULL_VEHICLE_LAYER <- (new NullVehicleLayer())
        ()
    new () =
        {  }
    
    abstract getName : unit -> string
    default this.getName() : string =
        raise ((new JRuntimeException()))
    
    abstract getGroupInterface : unit -> Group[]
    default this.getGroupInterface() : Group[] =
        raise ((new JRuntimeException()))
    
    abstract setPosition : x: int * y: int * z: int -> unit
    default this.setPosition(x: int, y: int, z: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract getHeight : unit -> int
    default this.getHeight() : int =
        raise ((new JRuntimeException()))
    
    abstract getWidth : unit -> int
    default this.getWidth() : int =
        raise ((new JRuntimeException()))
    
    abstract getHalfHeight : unit -> int
    default this.getHalfHeight() : int =
        raise ((new JRuntimeException()))
    
    abstract getHalfWidth : unit -> int
    default this.getHalfWidth() : int =
        raise ((new JRuntimeException()))
    
    abstract getXP : unit -> int
    default this.getXP() : int =
        raise ((new JRuntimeException()))
    
    abstract getYP : unit -> int
    default this.getYP() : int =
        raise ((new JRuntimeException()))
    
    abstract getZP : unit -> int
    default this.getZP() : int =
        raise ((new JRuntimeException()))
    
    abstract getX2 : unit -> int
    default this.getX2() : int =
        raise ((new JRuntimeException()))
    
    abstract getY2 : unit -> int
    default this.getY2() : int =
        raise ((new JRuntimeException()))
    
    abstract getZ2 : unit -> int
    default this.getZ2() : int =
        raise ((new JRuntimeException()))
    
    abstract isVisible : unit -> bool
    default this.isVisible() : bool =
        raise ((new JRuntimeException()))
    
    abstract moveDXYZ : dx: int * dy: int * dz: int -> unit
    default this.moveDXYZ(dx: int, dy: int, dz: int) : unit =
        raise ((new JRuntimeException()))
    
    abstract setVisible : visible: bool -> unit
    default this.setVisible(visible: bool) : unit =
        raise ((new JRuntimeException()))
    
    abstract implmentsTickableInterface : unit -> bool
    default this.implmentsTickableInterface() : bool =
        raise ((new JRuntimeException()))
    
    abstract implmentsCollidableInterface : unit -> bool
    default this.implmentsCollidableInterface() : bool =
        raise ((new JRuntimeException()))
    
    abstract implmentsGameInputInterface : unit -> bool
    default this.implmentsGameInputInterface() : bool =
        raise ((new JRuntimeException()))
    
    abstract implmentsArtificialIntelligenceCompositeInterface : unit -> bool
    default this.implmentsArtificialIntelligenceCompositeInterface() : bool =
        raise ((new JRuntimeException()))
    
    abstract getType : unit -> int
    default this.getType() : int =
        raise ((new JRuntimeException()))
    
    abstract getVehicleProperties : unit -> VehicleProperties
    default this.getVehicleProperties() : VehicleProperties =
        raise ((new JRuntimeException()))
    
    abstract getGameKeyEventList : unit -> BasicArrayList
    default this.getGameKeyEventList() : BasicArrayList =
        raise ((new JRuntimeException()))
    
    abstract getSpeedBasicDecimal : unit -> BasicDecimal
    default this.getSpeedBasicDecimal() : BasicDecimal =
        raise ((new JRuntimeException()))
    
    abstract isReadyForExplosion : unit -> bool
    default this.isReadyForExplosion() : bool =
        raise ((new JRuntimeException()))
    
    abstract getRotationAnimationInterface : unit -> RotationAnimation
    default this.getRotationAnimationInterface() : RotationAnimation =
        raise ((new JRuntimeException()))
    
    abstract setRotationAnimationInterface : animationInterface: RotationAnimation -> unit
    default this.setRotationAnimationInterface(animationInterface: RotationAnimation) : unit =
        raise ((new JRuntimeException()))
    
    abstract isDestroyed : unit -> bool
    default this.isDestroyed() : bool =
        raise ((new JRuntimeException()))
    
    abstract isFinish : unit -> bool
    default this.isFinish() : bool =
        raise ((new JRuntimeException()))
    
    abstract getFinalPosition : unit -> int
    default this.getFinalPosition() : int =
        raise ((new JRuntimeException()))
    
    abstract handleFinish : unit -> unit
    default this.handleFinish() : unit =
        raise ((new JRuntimeException()))
    
    abstract getGeographicMapCellPositionTracking : unit -> GeographicMapCellPositionTracking
    default this.getGeographicMapCellPositionTracking() : GeographicMapCellPositionTracking =
        raise ((new JRuntimeException()))
    
    abstract getGeographicMapCellHistoryArray : unit -> GeographicMapCellHistory[]
    default this.getGeographicMapCellHistoryArray() : GeographicMapCellHistory[] =
        raise ((new JRuntimeException()))
    
    abstract setGeographicMapCellHistoryArray : geographicMapCellHistory: GeographicMapCellHistory[] -> unit
    default this.setGeographicMapCellHistoryArray(geographicMapCellHistory: GeographicMapCellHistory[]) : unit =
        raise ((new JRuntimeException()))
    
    abstract paint : graphics: Graphics -> unit
    default this.paint(graphics: Graphics) : unit =
        ()
    
    abstract paintThreed : graphics: Graphics -> unit
    default this.paintThreed(graphics: Graphics) : unit =
        ()
    interface VehicleLayerInterface with
        member this.getGameKeyEventList() : BasicArrayList = this.getGameKeyEventList()
        member this.getSpeedBasicDecimal() : BasicDecimal = this.getSpeedBasicDecimal()
        member this.isReadyForExplosion() : bool = this.isReadyForExplosion()
        member this.getRotationAnimationInterface() : RotationAnimation = this.getRotationAnimationInterface()
        member this.setRotationAnimationInterface(jp0: RotationAnimation) : unit = this.setRotationAnimationInterface(jp0)
        member this.isDestroyed() : bool = this.isDestroyed()
        member this.isFinish() : bool = this.isFinish()
        member this.getFinalPosition() : int = this.getFinalPosition()
        member this.handleFinish() : unit = this.handleFinish()
        member this.getGeographicMapCellPositionTracking() : GeographicMapCellPositionTracking = this.getGeographicMapCellPositionTracking()
        member this.getGeographicMapCellHistoryArray() : GeographicMapCellHistory[] = this.getGeographicMapCellHistoryArray()
        member this.setGeographicMapCellHistoryArray(jp0: GeographicMapCellHistory[]) : unit = this.setGeographicMapCellHistoryArray(jp0)
    interface LayerInterface with
        member this.getHeight() : int = this.getHeight()
        member this.getWidth() : int = this.getWidth()
        member this.getHalfHeight() : int = this.getHalfHeight()
        member this.getHalfWidth() : int = this.getHalfWidth()
        member this.getXP() : int = this.getXP()
        member this.getYP() : int = this.getYP()
        member this.getZP() : int = this.getZP()
        member this.getX2() : int = this.getX2()
        member this.getY2() : int = this.getY2()
        member this.getZ2() : int = this.getZ2()
        member this.isVisible() : bool = this.isVisible()
        member this.moveDXYZ(jp0: int, jp1: int, jp2: int) : unit = this.moveDXYZ(jp0, jp1, jp2)
        member this.setVisible(jp0: bool) : unit = this.setVisible(jp0)
        member this.implmentsTickableInterface() : bool = this.implmentsTickableInterface()
        member this.implmentsCollidableInterface() : bool = this.implmentsCollidableInterface()
        member this.implmentsGameInputInterface() : bool = this.implmentsGameInputInterface()
        member this.implmentsArtificialIntelligenceCompositeInterface() : bool = this.implmentsArtificialIntelligenceCompositeInterface()
        member this.getType() : int = this.getType()
    interface VehiclePropertiesCompositeInterface with
        member this.getVehicleProperties() : VehicleProperties = this.getVehicleProperties()
    interface NamedInterface with
        member this.getName() : string = this.getName()
    interface PaintableInterface with
        member this.paint(jp0: Graphics) : unit = this.paint(jp0)
        member this.paintThreed(jp0: Graphics) : unit = this.paintThreed(jp0)
    interface GroupInterfaceCompositeInterface with
        member this.getGroupInterface() : Group[] = this.getGroupInterface()
    interface PositionInterface with
        member this.setPosition(jp0: int, jp1: int, jp2: int) : unit = this.setPosition(jp0, jp1, jp2)


