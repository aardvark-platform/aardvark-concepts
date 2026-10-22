open FunctionalFrontend

open Aardium
open Aardvark.UI
open Aardvark.UI.Giraffe
open Aardvark.Application.Slim
open Aardvark.Base

[<EntryPoint>]
let main _args =
    Aardvark.Init()
    Aardium.Init()

    //use app = new HeadlessVulkanApplication(true)
    use app = new OpenGlApplication(true)
    use mapp = App.start App.app

    Server.startLocalhost 4321 mapp.CancellationToken [
        WebPart.ofType<Primitives.EmbeddedResources>
        MutableApp.toWebPart app.Runtime mapp
    ] |> ignore

    Aardium.run {
        title "Aardvark rocks \\o/"
        width 1024
        height 768
        url "http://localhost:4321/"
#if DEBUG
        debug true
        log (fun msg -> Report.Line(2, $"[Aardium] {msg}"))
#else
        debug false
#endif
    }

    0
