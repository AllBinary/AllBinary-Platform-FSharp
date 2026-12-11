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

[<JavaTypeName("org.allbinary.game.midlet.SpecialDemoGameMidlet")>]
[<AllowNullLiteral>]
type SpecialDemoGameMidlet =
    inherit DemoGameMidlet
    [<DefaultValue(false)>] static val mutable private jclinitDone : bool
    static member jclinit() : unit =
        if not SpecialDemoGameMidlet.jclinitDone then
            SpecialDemoGameMidlet.jclinitDone <- true
            SpecialDemoGameMidlet.jclinitBody()
    static member private jclinitBody() : unit =
        ()
    
    new (clientInformationFactory: ClientInformationFactory, licenseLoadingType: LicenseLoadingType, demoSetupFactory: LicensedDemoSetupFactory, licenseCheckRunnableFactory: LicenseCheckRunnableFactory) as this =
        { inherit DemoGameMidlet(clientInformationFactory) }
        then JR.javaConstructor(this, typeof<SpecialDemoGameMidlet>, fun () ->
            ())
    
    abstract initView : unit -> unit
    default this.initView() : unit =
        ()
    
    override this.preInit() : unit =
        (new LicenseServerInitFileUtil()).init()
        ()


