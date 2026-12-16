# Card Strategy — C# client foundation

## Technology
- Runtime: .NET 10 Blazor WebAssembly
- UI: Razor components, HTML and CSS
- Game rules: C#
- Content definitions: versioned XML
- Save data: versioned JSON (browser persistence adapter pending)
- VFX: presentation-only layer; visual playback never determines battle outcomes

## Build
```sh
dotnet restore client/CardStrategy.Client.csproj
dotnet build client/CardStrategy.Client.csproj -c Release
dotnet publish client/CardStrategy.Client.csproj -c Release -o artifacts/client
```

GitHub Actions builds and publishes the Blazor static assets as an artifact. The existing root GitHub Pages prototype remains the live entry point until the new client passes build and browser verification.

## Current vertical slice
- Blazor client shell and isolated VFX preview
- XML card loader with DTD/external entity processing disabled
- C# card/die models
- Dice roll and exact range win-rate calculation
- Battle state, clash resolution, and separate hit resolution
- Effect registry that only executes explicitly registered C# handlers
- Versioned JSON save envelope

## Not yet complete
This is not a completed LoR recreation. Full page targeting, deck flow, light/emotion, passives, status effects, enemy parts, ACT progression, shops/events, permanent tree, record/replay, mod API and browser persistence are still future implementation stages.
