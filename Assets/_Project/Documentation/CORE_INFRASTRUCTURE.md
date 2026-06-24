# Core Infrastructure

Bu altyapi Unity 6.5 projelerinde farkli casual oyun turlerinin uzerine kurulabilecegi temiz bir core katmani saglar. Amac tek bir production oyunu dikte etmek degil; boot, save, config, UI, audio, economy, analytics, ads, platform ve debug gibi tekrar eden ihtiyaclari ayrik servisler olarak hazir etmektir.

## Hangi oyun turleri icin uygun?

- Level-based hyper casual
- Endless runner
- Idle/clicker
- Merge
- Arcade
- Tycoon
- WebGL mini game

Core katman oyun turune ozel sistemleri icermez. `LevelService`, `RunService`, `IdleProductionService`, merge board, tycoon building graph veya runner obstacle spawn gibi yapilar `Assets/_Project/Game/Modules` altinda game-specific module olarak eklenmelidir.

## Klasor yapisi

```text
Assets/_Project/
  Core/
    Boot/              Bootstrapper ve default service installer
    Services/          Service registry ve servis base classlari
    Events/            Event bus ve genel signal tipleri
    State/             App/game flow state servisi
    Config/            Infrastructure config ve remote config
    Save/              Save schema, config ve local save servisi
    Platform/          Platform abstraction ve mock adapter
    Diagnostics/       Genisletme alani
  UI/
    Screens/           Oyun screen prefab/assetleri icin alan
    Popups/            Popup prefab/assetleri icin alan
    Components/        LocalizedText, SafeAreaFitter, ToastView
    Navigation/        ScreenManager, PopupManager, ScreenView, PopupView
  Game/
    Modules/           Game-specific feature module alani
    Economy/           Currency, reward, shop servisleri
    Inventory/         Item catalog ve unlock sistemi
    Sample/            Core sample controllerlari ve sample scene
  Audio/               Audio config ve audio service
  Monetization/        Ads abstraction ve mock ads
  Localization/        String table config ve localization service
  Analytics/           Analytics abstraction ve mock analytics
  Tools/
    Editor/            Installer tool
    RuntimeDebug/      Runtime debug panel
  Documentation/
```

## Editor setup tool

Menu:

```text
Tools/Game Infrastructure/Install Core Infrastructure
```

Tool idempotent calisir:

- Eksik klasorleri olusturur.
- Eksik config assetlerini olusturur.
- Mevcut config assetlerine sadece eksik demo data ekler.
- Bootstrapper prefabini olusturur veya referanslarini dogrular.
- Sample scene'i olusturur veya mevcut sahnedeki isimli objeleri gunceller.
- Sample scene'i Build Settings'e ekler.
- Kurulum sonunda sample scene'i acar.
- Console'a olusturulan/guncellenen asset raporunu basar.

Tool'un olusturdugu ana assetler:

- `Assets/_Project/Core/Config/DefaultGameInfrastructureConfig.asset`
- `Assets/_Project/Core/Config/DefaultServiceInstaller.asset`
- `Assets/_Project/Core/Save/DefaultSaveConfig.asset`
- `Assets/_Project/Core/Config/DefaultRemoteConfig.asset`
- `Assets/_Project/Localization/DefaultLocalizationConfig.asset`
- `Assets/_Project/Audio/DefaultAudioConfig.asset`
- `Assets/_Project/Analytics/DefaultAnalyticsConfig.asset`
- `Assets/_Project/Monetization/DefaultMonetizationConfig.asset`
- `Assets/_Project/Core/Platform/DefaultPlatformConfig.asset`
- `Assets/_Project/Game/Economy/DefaultEconomyConfig.asset`
- `Assets/_Project/Game/Inventory/DefaultItemCatalog.asset`
- `Assets/_Project/Core/Boot/GameInfrastructureBootstrapper.prefab`
- `Assets/_Project/Game/Sample/Scenes/CoreInfrastructureSample.unity`

Audio mixer: Runtime servis mixer olmadan da Music/SFX/UI/Ambience kanallarini `AudioSource` ile calistirir. Projede mevcut bir `AudioMixer` asset'i varsa installer `AudioConfig` icine baglar. Gercek mixer routing istenirse mixer asset'i eklenip `DefaultAudioConfig` uzerinden assign edilmelidir.

Assembly Definition: Bu ilk kurulumda asmdef eklenmedi. Sebep, installer'in runtime/editor asset uretimini Unity'nin varsayilan Assembly-CSharp akisi ile daha az kirilgan tutmak. Moduller kalici sinirlara oturdugunda `Core.Runtime`, `Core.Editor`, `Game.Runtime` gibi asmdef'ler eklenebilir.

## Boot sirasi

1. `GameInfrastructureBootstrapper.Awake`
2. `ServiceRegistry` olusturulur ve global locator'a atanir.
3. `DefaultServiceInstaller` interface bazli servisleri register eder.
4. Servisler `Priority` sirasina gore initialize olur.
5. Save load edilir veya ilk save schema olusturulur.
6. Platform, remote config, localization, analytics, ads, audio, economy, inventory, reward ve shop servisleri hazirlanir.
7. `ScreenManager`, `PopupManager`, `ToastView` registry'ye eklenir.
8. `Start` coroutine loading screen'i gosterir.
9. Simulated boot delay sonrasi main menu screen acilir.

## Servisler

- `ServiceRegistry`: Interface bazli sade service locator/DI cekirdegi.
- `IEventBus`: Signal publish/subscribe sistemi.
- `IFlowStateService`: Loading, main menu, gameplay gibi genel app state gecisleri.
- `ISaveService`: Local save/load/reset, save versioning ve basic obfuscation.
- `IRemoteConfigService`: Local default config ve mock remote override/refresh.
- `ILocalizationService`: Key uzerinden string okuma ve runtime dil degistirme.
- `IAudioService`: Music/SFX/UI/Ambience volume, mute ve tek yerden audio event caldirma.
- `IAdsService`: Rewarded, interstitial ve banner abstraction. Mock adapter SDK gerektirmez.
- `IAnalyticsService`: Mock event logging ve recent event buffer.
- `IPlatformService`: Android/iOS/WebGL/Desktop ayrimi, store name ve privacy consent mock.
- `ICurrencyService`: Currency source/sink transaction.
- `IRewardService`: Reward claim akisi.
- `IInventoryService`: Item unlock durumu.
- `IShopService`: Item purchase/unlock akisi.

## Sample scene

Sample scene:

```text
Assets/_Project/Game/Sample/Scenes/CoreInfrastructureSample.unity
```

Gosterilen akislari:

- Boot flow ve loading screen
- Main menu screen
- Gameplay/sample loop screen
- Settings popup
- Debug panel
- Save/load ve save reset
- Currency kazanma/harcama
- Reward claim
- Shop/unlock
- Audio volume/mute ayarlari
- Localization key uzerinden text degistirme
- Mock analytics eventleri
- Mock rewarded/interstitial ads
- Rewarded ad izlenince odul verme
- Mock remote config refresh ve coin multiplier override
- Mock platform adapter
- Safe area component
- Game scenario tester
- Debug panelden currency ekleme/silme

## Yeni servis nasil eklenir?

1. Bir interface tanimla: `IMyService`.
2. Implementasyonu `GameServiceBase`'ten turet.
3. Gerekli config gerekiyorsa `BaseConfigSO` turevi ekle.
4. `DefaultServiceInstaller.Install` icinde `registry.Register<IMyService>(new MyService(config))` ekle.
5. Baska sistemler servisi `ServiceRegistryLocator.Current.TryGet<IMyService>(out var service)` ile alir.
6. Servisler arasi haberlesmede dogrudan referans yerine mumkunse `IEventBus` signal kullan.

## Yeni UI screen/popup nasil eklenir?

Screen:

1. Canvas altindaki `Screens` objesine child ekle.
2. `ScreenView` ekleyip unique `screenId` ver.
3. `ScreenManager.Show("screen-id")` ile ac.

Popup:

1. `PopupRoot` altina child ekle.
2. `PopupView` ekleyip unique `popupId` ver.
3. `PopupManager.Show("popup-id")` ve `PopupManager.Hide("popup-id")` kullan.

Textler hardcoded kalmamali. UI label'lara `LocalizedText` ekleyip localization key ver.

## Yeni config nasil eklenir?

1. `BaseConfigSO` turevi bir ScriptableObject sinifi olustur.
2. Runtime degerleri config icine koyma; config sadece default/static veri tutsun.
3. Installer'da `EnsureAsset<T>` ile asset'i olustur.
4. Ana `GameInfrastructureConfig` icine referans ekle veya game-specific module config olarak ayri tut.

## Save data nasil genisletilir?

- `GameSaveData` icine serializable alan ekle.
- `SaveConfig.currentVersion` artir.
- `LocalSaveService.MigrateIfNeeded` icine eski versiyonlardan yeni schema'ya gecis adimini ekle.
- Dictionary yerine Unity serialization uyumlu list entry tipleri kullan.
- Runtime-only cache veya config degerlerini save'e yazma.

## Analytics event nasil eklenir?

- Event ismini `AnalyticsConfig` default listesine ekle.
- Runtime'da `IAnalyticsService.TrackEvent("event_name", parameters)` kullan.
- Gercek SDK baglanirken `IAnalyticsService` interface'i korunur, `MockAnalyticsService` yerine SDK adapter register edilir.

## Platform adapter nasil eklenir?

- `IPlatformService`, `IAdsService`, `IAnalyticsService`, `IRemoteConfigService` veya yeni bir SDK interface'i arkasinda adapter yaz.
- Default installer'da platforma gore mock veya gercek adapter sec.
- Gercek Unity Ads, Unity Analytics, UGS Remote Config, Cloud Save, IAP, CrazyGames SDK veya Poki SDK entegrasyonlari icin adapter noktasi hazir; SDK paketleri projeye eklenmeden core compile olur.

## Game-specific module nasil eklenir?

`Assets/_Project/Game/Modules/<FeatureName>` altinda ekle. Modul kendi config assetini ve servislerini icerebilir. Core servisleri kullanabilir, ama core katman module'a referans vermemelidir.

Ornekler:

- Level-based oyun: `LevelConfig`, `LevelProgressSaveEntry`, `ILevelService`, `LevelSelectionScreen`.
- Endless runner: `RunConfig`, `IRunSessionService`, obstacle/spawn module, run result analytics.
- Idle/clicker: `IdleProductionConfig`, `IIdleProductionService`, offline earnings save migration, upgrade module.

## Core icine konulmamasi gerekenler

- Belirli level kurallari
- Runner obstacle veya lane mantigi
- Idle production formulleri
- Merge board state machine
- Tycoon building graph
- Spesifik skin statlari veya karakter yetenekleri
- Gercek SDK'ya direkt bagimli kod
- Tek oyuna ozel monolithic manager siniflari

## Developer ve agent notlari

- Mevcut assetleri silmek yerine eksik alanlari tamamla.
- Installer tarafinda isimli objeleri tekrar kullan; duplicate uretme.
- Core servis interface'lerini bozmak yerine genisletilebilir overload/event ekle.
- Runtime degerlerini config assetlerine yazma.
- Save schema degisikliginde version/migration ekle.
- UI textlerini localization key ile bagla.
- Mock adapterlari silme; gercek SDK adapterlari onlarin yanina ekle.
- Game-specific ihtiyac core'a tasiyorsa once module sinirini yeniden dusun.
