# Sekai iOS 6.5.0 → 6.5.5

| Scope | Added | Removed |
|---|---:|---:|
| Namespaces | 0 | 0 |
| Types | 10 | 9 |
| Methods | 51 | 19 |

## Added namespaces

None.

## Removed namespaces

None.

## Added types

- [Sekai.ApiData.MasterEventBreakTime](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ApiData/MasterEventBreakTime.cs)
- [Sekai.ApiData.MasterEventBreakTimeMysekaiStamina](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ApiData/MasterEventBreakTimeMysekaiStamina.cs)
- [Sekai.Core.Live.EyeFlipbookBehaviour](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookBehaviour.cs)
- [Sekai.Core.Live.EyeFlipbookClip](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs)
- [Sekai.Core.Live.EyeFlipbookMixerBehaviour](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs)
- [Sekai.Core.Live.EyeFlipbookTrack](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookTrack.cs)
- [Sekai.MusicScoreMaker.OutGame.MusicScoreInvalidJsonSizeException](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/OutGame/MusicScoreInvalidJsonSizeException.cs)
- [Sekai.Mysekai.FixtureAreaOverlapCalculator](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureAreaOverlapCalculator.cs)
- [Sekai.ScenarioSnippetSpecialEffect.DollyZoomParams](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioSnippetSpecialEffect.DollyZoomParams.cs)
- [Sekai.ShaderPropertyID.EyeFlipbook](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ShaderPropertyID.EyeFlipbook.cs)

## Removed types

- `Sekai.Api.GetUserBillingExchangeItemStatusApi`
- `Sekai.Api.PatchUserCustomMusicScoreDraftEditApi`
- `Sekai.ApiData.UserBillingShopItemStatusResponse`
- `Sekai.ApiData.UserCustomMusicScoreDraftEditRequest`
- `Sekai.ApiData.UserCustomMusicScorePublishedListResponse`
- `Sekai.MasterEventBreakTime`
- `Sekai.MasterEventBreakTimeLiveBoost`
- `Sekai.MasterEventBreakTimeMysekaiStamina`
- `Sekai.Service.BillingExchangeItemStatusDataService`

## Method signature changes (5 candidates)

[Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/ScreenLayerMusicScoreMaker.cs)

[6.5.0](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/MusicScoreMaker/Ingame/Presenters/ScreenLayerMusicScoreMaker.cs#L30) <code><mark>public</mark> void Dispose()</code><br>
[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/ScreenLayerMusicScoreMaker.cs#L30) <code><mark>private</mark> void Dispose()</code>

[Sekai.Mysekai.FixtureController](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs)

[6.5.0](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Mysekai/FixtureController.cs#L357) <code>private bool CanMoveToLocatorByFixture(Transform locator, MysekaiUniqueID fixtureUId<mark>, float radius</mark>)</code><br>
[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L317) <code>private bool CanMoveToLocatorByFixture(Transform locator, MysekaiUniqueID fixtureUId)</code>

[Sekai.Mysekai.FixtureController](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs)

[6.5.0](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Mysekai/FixtureController.cs#L4548) <code>public void UpdateMotionAreaAndCutsceneArea(<mark>List</mark>&lt;FixtureController&gt; otherFixtureList)</code><br>
[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L4448) <code>public void UpdateMotionAreaAndCutsceneArea(<mark>IReadOnlyList</mark>&lt;FixtureController&gt; otherFixtureList)</code>

[Sekai.Mysekai.FixtureModel](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs)

[6.5.0](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Mysekai/FixtureModel.cs#L1109) <code>public void UpdateCutsceneAreaOverlap(FixtureController fixtureController, <mark>List</mark>&lt;FixtureController&gt; otherFixtureList)</code><br>
[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs#L1109) <code>public void UpdateCutsceneAreaOverlap(FixtureController fixtureController, <mark>IReadOnlyList</mark>&lt;FixtureController&gt; otherFixtureList)</code>

[Sekai.Mysekai.FixtureModel](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs)

[6.5.0](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Mysekai/FixtureModel.cs#L1132) <code>public void UpdateMotionAreaOverlap(FixtureController fixtureController, <mark>List</mark>&lt;FixtureController&gt; otherFixtureList)</code><br>
[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs#L1131) <code>public void UpdateMotionAreaOverlap(FixtureController fixtureController, <mark>IReadOnlyList</mark>&lt;FixtureController&gt; otherFixtureList)</code>



## Added methods

<details>
<summary>Sekai.ApiData.MasterEventBreakTime · 1</summary>

- [`public MasterEventBreakTime()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ApiData/MasterEventBreakTime.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterEventBreakTimeMysekaiStamina · 3</summary>

- [`public MasterEventBreakTimeMysekaiStamina()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ApiData/MasterEventBreakTimeMysekaiStamina.cs#L6)
- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ApiData/MasterEventBreakTimeMysekaiStamina.cs#L11)
- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ApiData/MasterEventBreakTimeMysekaiStamina.cs#L23)

</details>

<details>
<summary>Sekai.Core.Live.EyeFlipbookBehaviour · 1</summary>

- [`public EyeFlipbookBehaviour()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookBehaviour.cs#L6)

</details>

<details>
<summary>Sekai.Core.Live.EyeFlipbookClip · 8</summary>

- [`public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L11)
- [`public EyeFlipbookClip()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L6)
- [`public int get_Columns()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L27)
- [`public Texture2D get_EyeFlipbookTex()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L32)
- [`public float get_Fps()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L37)
- [`public float get_OffsetX()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L42)
- [`public float get_OffsetY()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L47)
- [`public int get_Rows()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookClip.cs#L52)

</details>

<details>
<summary>Sekai.Core.Live.EyeFlipbookMixerBehaviour · 7</summary>

- [`public override void DisableProcess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs#L15)
- [`public override void EnableProcess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs#L25)
- [`public EyeFlipbookMixerBehaviour()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs#L6)
- [`public void Initialize(CharacterTrackAsset<TClip>.State state, EyeFlipbookTrack track)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs#L99)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs#L139)
- [`private CharacterEyeMaterialController TryGetMaterialController()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs#L172)
- [`private ITimelineCharacterModel get_characterModel()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookMixerBehaviour.cs#L230)

</details>

<details>
<summary>Sekai.Core.Live.EyeFlipbookTrack · 4</summary>

- [`protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookTrack.cs#L15)
- [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookTrack.cs#L78)
- [`public EyeFlipbookTrack()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookTrack.cs#L6)
- [`public CharacterModel GetBindingCharacter()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/EyeFlipbookTrack.cs#L106)

</details>

<details>
<summary>Sekai.Core.Setup3DUtility.TimelineTrackNames · 2</summary>

- [`public static string GetCharaterOverrideTrackName(int characterIndex, bool isInsert)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Setup3DUtility/TimelineTrackNames.cs#L99)
- [`public static string GetEyeFlipbookTrackName(int characterIndex, bool isInsert)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Setup3DUtility/TimelineTrackNames.cs#L133)

</details>

<details>
<summary>Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel · 4</summary>

- [`public string GetAutoSavedDataHash()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Models/MusicScoreMakerModel.cs#L1218)
- [`public bool HasChangesFromLastAutoSave()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Models/MusicScoreMakerModel.cs#L1294)
- [`public void SetAutoSavedDataHash(string hash)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Models/MusicScoreMakerModel.cs#L1792)
- [`public void UpdateAutoSavedDataHash()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Models/MusicScoreMakerModel.cs#L1860)

</details>

<details>
<summary>Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter · 1</summary>

- [`public void ExecuteAutoSaveMusicScore()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/MusicScoreMakerPresenter.cs#L5608)

</details>

<details>
<summary>Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker.BootArg · 2</summary>

- [`public string get_LastAutoSavedDataHash()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/ScreenLayerMusicScoreMaker.BootArg.cs#L51)
- [`public void set_LastAutoSavedDataHash(string value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/ScreenLayerMusicScoreMaker.BootArg.cs#L126)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.MusicScoreInvalidJsonSizeException · 3</summary>

- [`public MusicScoreInvalidJsonSizeException()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/OutGame/MusicScoreInvalidJsonSizeException.cs#L6)
- [`public MusicScoreInvalidJsonSizeException(string message)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/OutGame/MusicScoreInvalidJsonSizeException.cs#L23)
- [`public MusicScoreInvalidJsonSizeException(string message, Exception innerException)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/OutGame/MusicScoreInvalidJsonSizeException.cs#L36)

</details>

<details>
<summary>Sekai.Mysekai.FixtureAreaOverlapCalculator · 4</summary>

- [`public static bool IsAreaOverlapping(IReadOnlyList<GridBound> areaBounds, IReadOnlyList<IFixtureFootprint> otherFixtures)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureAreaOverlapCalculator.cs#L6)
- [`public static bool IsBoundOverlappingAny(GridBound bound, IReadOnlyList<IFixtureFootprint> otherFixtures)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureAreaOverlapCalculator.cs#L128)
- [`private static bool IsInAddUsingGrid(IFixtureFootprint fixture, Vector2Int positionXZ)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureAreaOverlapCalculator.cs#L171)
- [`public static bool IsPositionOverlappingAny(Vector2Int positionXZ, IReadOnlyList<IFixtureFootprint> otherFixtures)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureAreaOverlapCalculator.cs#L317)

</details>

<details>
<summary>Sekai.Mysekai.FixtureController · 5</summary>

- [`private bool CanMoveToLocatorWithFallback(Transform locator, float radius, MysekaiUniqueID fixtureUId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L425)
- [`private bool CanReachLocatorByNavMeshPath(Transform locator)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L475)
- [`public bool IsCutsceneAreaOverlapWith(IReadOnlyList<FixtureController> otherFixtureList)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L1926)
- [`public bool IsMotionAreaOverlapWith(IReadOnlyList<FixtureController> otherFixtureList)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L1998)
- [`private IReadOnlyList<GridBound> Sekai.Mysekai.IFixtureFootprint.get_AddUsingGridBounds()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L2787)

</details>

<details>
<summary>Sekai.ScenarioPlayer · 1</summary>

- [`private Material GetOrCreateDollyZoomMaterial()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs#L1953)

</details>

<details>
<summary>Sekai.ScenarioSnippetSpecialEffect.DollyZoomParams · 2</summary>

- [`public float CalcDistortionStrength()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioSnippetSpecialEffect.DollyZoomParams.cs#L62)
- [`public DollyZoomParams(string stringVal)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioSnippetSpecialEffect.DollyZoomParams.cs#L6)

</details>

<details>
<summary>Sekai.Scripts.Live.Character.CharacterEyeMaterialController · 2</summary>

- [`public void ApplyEyeFlipbook(Texture2D eyeFlipbookTex, Vector3 sheetValue, int totalFrames, float fps, float clipLocalTime, float offsetX, float offsetY)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Scripts/Live/Character/CharacterEyeMaterialController.cs#L267)
- [`public void DisableEyeFlipbook()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Scripts/Live/Character/CharacterEyeMaterialController.cs#L731)

</details>

<details>
<summary>Sekai.ShaderPropertyID.EyeFlipbook · 1</summary>

- [`static EyeFlipbook()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ShaderPropertyID.EyeFlipbook.cs#L6)

</details>


## Removed methods

<details>
<summary>Sekai.Api.GetUserBillingExchangeItemStatusApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Api/GetUserBillingExchangeItemStatusApi.cs#L21)
- [`public GetUserBillingExchangeItemStatusApi(long userId)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Api/GetUserBillingExchangeItemStatusApi.cs#L6)
- [`private void OnCallBack(APICore<EmptyRequest, UserBillingShopItemStatusResponse> apiCore)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Api/GetUserBillingExchangeItemStatusApi.cs#L56)

</details>

<details>
<summary>Sekai.Api.PatchUserCustomMusicScoreDraftEditApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Api/PatchUserCustomMusicScoreDraftEditApi.cs#L21)
- [`private void OnCallBack(APICore<UserCustomMusicScoreDraftEditRequest, UserCustomMusicScoreDraftListResponse> apiCore)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Api/PatchUserCustomMusicScoreDraftEditApi.cs#L58)
- [`public PatchUserCustomMusicScoreDraftEditApi(long userId, int slotNo, UserCustomMusicScoreDraftEditRequest userCustomMusicScoreDraftEditRequest)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Api/PatchUserCustomMusicScoreDraftEditApi.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserBillingShopItemStatusResponse · 1</summary>

- [`public UserBillingShopItemStatusResponse()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/ApiData/UserBillingShopItemStatusResponse.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserCustomMusicScoreDraftEditRequest · 1</summary>

- [`public UserCustomMusicScoreDraftEditRequest()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/ApiData/UserCustomMusicScoreDraftEditRequest.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserCustomMusicScorePublishedListResponse · 1</summary>

- [`public UserCustomMusicScorePublishedListResponse()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/ApiData/UserCustomMusicScorePublishedListResponse.cs#L6)

</details>

<details>
<summary>Sekai.MasterDataManager · 1</summary>

- [`public List<MasterEventBreakTimeLiveBoost> GetMasterEventBreakTimeLiveBoosts(int eventBreakTimeId)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/MasterDataManager.cs#L14521)

</details>

<details>
<summary>Sekai.MasterEventBreakTime · 1</summary>

- [`public MasterEventBreakTime()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/MasterEventBreakTime.cs#L6)

</details>

<details>
<summary>Sekai.MasterEventBreakTimeLiveBoost · 1</summary>

- [`public MasterEventBreakTimeLiveBoost()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/MasterEventBreakTimeLiveBoost.cs#L6)

</details>

<details>
<summary>Sekai.MasterEventBreakTimeMysekaiStamina · 3</summary>

- [`public MasterEventBreakTimeMysekaiStamina()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/MasterEventBreakTimeMysekaiStamina.cs#L6)
- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/MasterEventBreakTimeMysekaiStamina.cs#L11)
- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/MasterEventBreakTimeMysekaiStamina.cs#L23)

</details>

<details>
<summary>Sekai.Mysekai.GridAreaData · 1</summary>

- [`public bool GetOverlapState(FixtureController fixtureController, List<FixtureController> otherFixtureList)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Mysekai/GridAreaData.cs#L261)

</details>

<details>
<summary>Sekai.Service.BillingExchangeItemStatusDataService · 3</summary>

- [`public BillingExchangeItemStatusDataService()`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Service/BillingExchangeItemStatusDataService.cs#L6)
- [`public UniTask<UserBillingShopItemStatusResponse> Load(long userId, Action<APICore<EmptyRequest, UserBillingShopItemStatusResponse>> onFinish)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Service/BillingExchangeItemStatusDataService.cs#L11)
- [`private void OnFinishApi(APICore<EmptyRequest, UserBillingShopItemStatusResponse> apiCore)`](https://github.com/middlered/sekay/blob/278eb9a057627251da63d2bbcd259f2536a05011/Sekai/Service/BillingExchangeItemStatusDataService.cs#L41)

</details>

## Methods with over 20% body-summary change (76)

| Type | Method | Unmatched / total lines | Change |
|---|---|---:|---:|
| [Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs) | [`public ArchivePremiumPassClothShopItemData()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.ColorfulPassItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ColorfulPassItemData.cs) | [`public ColorfulPassItemData()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ColorfulPassItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.CrystalShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/CrystalShopItemData.cs) | [`public CrystalShopItemData()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/CrystalShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.LiveMissionPathItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/LiveMissionPathItemData.cs) | [`public LiveMissionPathItemData()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/LiveMissionPathItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.MysekaiFixtureShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/MysekaiFixtureShopItemData.cs) | [`public MysekaiFixtureShopItemData()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/MysekaiFixtureShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.ValueShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ValueShopItemData.cs) | [`public ValueShopItemData()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ValueShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.Live.FrictionHideLongNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideLongNote.cs) | [`public FrictionHideLongNote()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideLongNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live.FrictionHideNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideNote.cs) | [`public FrictionHideNote()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live.FrictionLongNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionLongNote.cs) | [`public FrictionLongNote()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionLongNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live.GuideEndNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/GuideEndNote.cs) | [`public GuideEndNote()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/GuideEndNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Multiplay.VirtualLiveLobbyStamp](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/VirtualLiveLobbyStamp.cs) | [`public VirtualLiveLobbyStamp()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/VirtualLiveLobbyStamp.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MaterialExchangeDataService](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Service/MaterialExchangeDataService.cs) | [`public MaterialExchangeDataService()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Service/MaterialExchangeDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Streaming.CharacterStatus](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/CharacterStatus.cs) | [`public CharacterStatus()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/CharacterStatus.cs#L6) | 2/2 | 100.00% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`private void OnDisable()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L155) | 10/10 | 100.00% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs) | [`private void DestroyObjects()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs#L1481) | 45/51 | 88.24% |
| [Sekai.CrystalShop.Data.MysekaiColorfulPassItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs) | [`public MysekaiColorfulPassItemData(UserMysekaiColorfulPass response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs#L6) | 9/11 | 81.82% |
| [Sekai.Live.FrictionHideLongNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideLongNote.cs) | [`public FrictionHideLongNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = (NoteLineType)0)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideLongNote.cs#L11) | 9/11 | 81.82% |
| [Sekai.Live.FrictionHideNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideNote.cs) | [`public FrictionHideNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideNote.cs#L11) | 9/11 | 81.82% |
| [Sekai.Live.GuideEndNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/GuideEndNote.cs) | [`public GuideEndNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/GuideEndNote.cs#L11) | 9/11 | 81.82% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override float GetBlendShapeWeight(int index)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L92) | 15/19 | 78.95% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`public void DownloadImageAsTexture2D(ImageDownloadRequestParameter request)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs#L111) | 52/70 | 74.29% |
| [Sekai.Mysekai.FixtureController](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs) | [`private bool CanMoveToLocatorByFixture(Transform locator, MysekaiUniqueID fixtureUId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L317) | 189/269 | 70.26% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`private void OnError(ImageDownloadRequestParameter request, UnityWebRequestClient client)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs#L168) | 72/106 | 67.92% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override int GetBlendShapeCount()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L69) | 8/12 | 66.67% |
| [Sekai.Streaming.StatusData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/StatusData.cs) | [`private static void CopyCharacterStatusArray(List<CharacterStatus[]> targetList, int index, CharacterStatus[] srcStatus)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/StatusData.cs#L421) | 104/176 | 59.09% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override void SetBlendShapeWeight(int index, float weight)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L180) | 17/29 | 58.62% |
| [Sekai.Live.FrictionLongNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionLongNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionLongNote.cs#L26) | 150/266 | 56.39% |
| [Sekai.Live.FrictionHideNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionHideNote.cs#L17) | 53/97 | 54.64% |
| [Sekai.Mysekai.FixtureModel](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs) | [`public void UpdateCutsceneAreaOverlap(FixtureController fixtureController, IReadOnlyList<FixtureController> otherFixtureList)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs#L1109) | 7/13 | 53.85% |
| [Sekai.Mysekai.FixtureModel](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs) | [`public void UpdateMotionAreaOverlap(FixtureController fixtureController, IReadOnlyList<FixtureController> otherFixtureList)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureModel.cs#L1131) | 7/13 | 53.85% |
| [Sekai.Mysekai.FixtureController](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs) | [`private bool CanMoveToLocator(int index, float radius, MysekaiUniqueID fixtureUId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/FixtureController.cs#L221) | 96/180 | 53.33% |
| [Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/ScreenLayerMusicScoreMaker.cs) | [`protected override void OnExitScene()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/ScreenLayerMusicScoreMaker.cs#L110) | 11/21 | 52.38% |
| [Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs) | [`public void HidePlayerInfo()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs#L24) | 24/46 | 52.17% |
| [Sekai.Live.FrictionLongNote](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionLongNote.cs) | [`public override bool Judgment(ref LiveTouch touch, float lane)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Live/FrictionLongNote.cs#L226) | 53/103 | 51.46% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override void SetPose(PoseData sample, PoseData nextSample, float progress)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L208) | 204/406 | 50.25% |
| [Sekai.Streaming.StatusData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/StatusData.cs) | [`public void AddReservedCharacter(CharacterStatus[] src, long timeStamp)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/StatusData.cs#L141) | 60/124 | 48.39% |
| [Sekai.CrystalShop.Data.ShopBaseItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ShopBaseItemData.cs) | [`public virtual ShopBaseItemData.Setting ReReflectDataCreate()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ShopBaseItemData.cs#L639) | 9/19 | 47.37% |
| [Sekai.Streaming.StatusData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/StatusData.cs) | [`public void AddCharacterStatus(CharacterStatus[] src, long timeStamp)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/StatusData.cs#L64) | 54/116 | 46.55% |
| [Sekai.SuiteMaster](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/SuiteMaster.cs) | [`public void SetMasterDataResponseIfNeeded(SuiteMaster cacheMaster)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/SuiteMaster.cs#L11) | 2102/4660 | 45.11% |
| [Sekai.CrystalShop.LiveMissionPathView](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/LiveMissionPathView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/LiveMissionPathView.cs#L31) | 13/29 | 44.83% |
| [Sekai.CrystalShop.MysekaiMissionPassView](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/MysekaiMissionPassView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/MysekaiMissionPassView.cs#L33) | 13/29 | 44.83% |
| [Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs) | [`private ShopBaseItemData.Setting GenerateSetting(UserShopItemData item, DateTime serverDateTime)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs#L469) | 122/276 | 44.20% |
| [Sekai.CrystalShop.Data.MysekaiColorfulPassItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs#L20) | 110/254 | 43.31% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs) | [`private void LoadLayoutEffect(ScenarioCueData cueData)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs#L3472) | 201/467 | 43.04% |
| [Sekai.LivePerformance.SekaiManaTrack](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/SekaiManaTrack.cs) | [`public void RequestSeekReset()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/SekaiManaTrack.cs#L670) | 3/7 | 42.86% |
| [Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs) | [`public LobbyPlayerHUD SetupPlayerName(PlayerView player)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs#L164) | 48/112 | 42.86% |
| [Sekai.CrystalShop.ColorfulPassView](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/ColorfulPassView.cs) | [`private void CreateData(UserShopItemResponse response, UserColorfulPassReceiveResponse colorfulPassResponse, IReadOnlyList<UserOfflineEvent> userOfflineEvents)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/ColorfulPassView.cs#L30) | 14/34 | 41.18% |
| [Sekai.CrystalShop.ArchivePremiumPassClothShopView](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/ArchivePremiumPassClothShopView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/ArchivePremiumPassClothShopView.cs#L117) | 31/77 | 40.26% |
| [Sekai.CrystalShop.MysekaiFixtureShopView](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/MysekaiFixtureShopView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/MysekaiFixtureShopView.cs#L132) | 31/79 | 39.24% |
| [Sekai.CrystalShop.CrystalShopView](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/CrystalShopView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/CrystalShopView.cs#L25) | 25/65 | 38.46% |
| [Sekai.Multiplay.VirtualLiveLobbyStamp](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/VirtualLiveLobbyStamp.cs) | [`private void SetToFollowPosition()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Multiplay/VirtualLiveLobbyStamp.cs#L65) | 7/19 | 36.84% |
| [Sekai.Mysekai.Talk.MySekaiTalkEngine](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/Talk/MySekaiTalkEngine.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/Talk/MySekaiTalkEngine.cs#L415) | 30/84 | 35.71% |
| [Sekai.Result.RankLiveScoreResult](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/RankLiveScoreResult.cs) | [`public UniTask PlayEndAnimation()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/RankLiveScoreResult.cs#L71) | 10/28 | 35.71% |
| [Sekai.LivePerformance.CharacterMonitorTrack](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/CharacterMonitorTrack.cs) | [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/CharacterMonitorTrack.cs#L134) | 163/477 | 34.17% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`private IEnumerator DownloadCoroutine(ImageDownloadRequestParameter request)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs#L93) | 7/21 | 33.33% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`public ImageLoaderOnServer(string assetName, IRegisterHandler register)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ImageCache/ImageLoaderOnServer.cs#L16) | 2/6 | 33.33% |
| [Sekai.Result.State.SoloResultBaseState](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/State/SoloResultBaseState.cs) | [`protected virtual UniTaskVoid OnFinishStartAnimationAsync()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/State/SoloResultBaseState.cs#L184) | 10/30 | 33.33% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs) | [`private IEnumerator PlaySnippetUntil(int startSequenceId, Action onFinished)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs#L6053) | 7/21 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs) | [`private IEnumerator Download(string url)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs#L82) | 7/21 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs) | [`private IEnumerator StartDownload(Action<WebFileDownloader.ResultStatus> callback)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs#L224) | 7/21 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs) | [`public IEnumerator StartDownloadBinary(Action<WebFileDownloader.ResultStatus> callback)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs#L238) | 7/21 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs) | [`public IEnumerator StartDownloadText(Action<WebFileDownloader.ResultStatus> callback)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Streaming/WebFileDownloader.cs#L252) | 7/21 | 33.33% |
| [Sekai.CrystalShop.Data.CrystalShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/CrystalShopItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/CrystalShopItemData.cs#L19) | 241/727 | 33.15% |
| [Sekai.CrystalShop.Data.ValueShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ValueShopItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ValueShopItemData.cs#L11) | 318/982 | 32.38% |
| [Sekai.CachedMaserDataAll](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CachedMaserDataAll.cs) | [`public void Create(SuiteMaster masterDataAll)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CachedMaserDataAll.cs#L50) | 4726/15304 | 30.88% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs) | [`private IEnumerator PlayTalkEffect(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs#L6071) | 7/23 | 30.43% |
| [Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/MusicScoreMakerPresenter.cs) | [`private void AutoSaveMusicScore(AutoSaveMusicScoreEvent e)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MusicScoreMaker/Ingame/Presenters/MusicScoreMakerPresenter.cs#L1184) | 6/20 | 30.00% |
| [Sekai.ScenarioJumper](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioJumper.cs) | [`private void SnippetActionSpecialEffect(ScenarioSnippet snippet, int sequenceId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioJumper.cs#L676) | 81/285 | 28.42% |
| [Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs#L19) | 201/759 | 26.48% |
| [Sekai.LivePerformance.SekaiManaMixerBehaviour](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/SekaiManaMixerBehaviour.cs) | [`private IEnumerator seekPlaybackEnumerator()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/SekaiManaMixerBehaviour.cs#L1660) | 5/19 | 26.32% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private IEnumerator ShowResultLoadingMessage()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/ScreenLayerMultiLiveResult.cs#L2386) | 5/19 | 26.32% |
| [Sekai.Core.Setup3DUtility.SetupVirtualLiveUtility](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Setup3DUtility/SetupVirtualLiveUtility.cs) | [`public static void MuteMVPerformTracks(List<PlayableDirector> playableDirectors, MainCamera mainCamera, ReadOnlyCollection<string> postEffectTrackNames)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Setup3DUtility/SetupVirtualLiveUtility.cs#L6) | 124/476 | 26.05% |
| [Sekai.Result.RankLiveScoreResult](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/RankLiveScoreResult.cs) | [`public UniTask PlayStartAnimation(CancellationToken token)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/RankLiveScoreResult.cs#L90) | 7/27 | 25.93% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs) | [`private void Init()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/ScenarioPlayer.cs#L2328) | 106/410 | 25.85% |
| [Sekai.LivePerformance.SekaiManaResolver](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/SekaiManaResolver.cs) | [`public ManaMeshInfo CreateMeshInfo(string targetName, Transform stage)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/LivePerformance/SekaiManaResolver.cs#L168) | 18/80 | 22.50% |
| [Sekai.Result.CheerfulResultTop](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/CheerfulResultTop.cs) | [`public UniTask PlayResultAnimation(CancellationToken ctx)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Result/CheerfulResultTop.cs#L21) | 9/43 | 20.93% |
