# Sekai iOS 7.0.0 → 7.1.0

| Scope | Added | Removed |
|---|---:|---:|
| Namespaces | 1 | 0 |
| Types | 13 | 0 |
| Methods | 125 | 9 |

## Added namespaces

- Sekai.Replay

## Removed namespaces

None.

## Added types

- [Sekai.Core.Live.CharacterWindVolumeBehaviour](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeBehaviour.cs)
- [Sekai.Core.Live.CharacterWindVolumeClip](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeClip.cs)
- [Sekai.Core.Live.CharacterWindVolumeMixerBehaviour](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs)
- [Sekai.Core.Live.CharacterWindVolumeParams](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeParams.cs)
- [Sekai.Core.Live.CharacterWindVolumeProvider](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs)
- [Sekai.Core.Live.CharacterWindVolumeTrack](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeTrack.cs)
- [Sekai.Core.Live.MusicItemScaleOverrideClip](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideClip.cs)
- [Sekai.Core.Live.MusicItemScaleOverrideMixerBehaviour](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideMixerBehaviour.cs)
- [Sekai.Core.Live.MusicItemScaleOverrideTrack](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideTrack.cs)
- [Sekai.EventUtility.EventBonusTargets](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/EventUtility.EventBonusTargets.cs)
- [Sekai.Mysekai.DoorSeView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs)
- [Sekai.Replay.ReplayHooks](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs)
- [Sekai.UI.UIPartsCommonEventBonusTargetGroup](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs)

## Removed types

None.

## Method signature changes (16 candidates)

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L66) <code><mark>private</mark> void AddResourceCache(string name, Object cache)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L66) <code><mark>protected</mark> void AddResourceCache(string name, Object cache)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L88) <code>public bool ExistsAsset(string assetName)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L88) <code>public<mark> virtual</mark> bool ExistsAsset(string assetName)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L101) <code>public T FindAssetByPattern&lt;T&gt;(AssetBundleLoader loader, Regex pattern)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L101) <code>public<mark> virtual</mark> T FindAssetByPattern&lt;T&gt;(AssetBundleLoader loader, Regex pattern)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L390) <code>public string GetFullAssetName(string abbreviatedAssetName)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L450) <code>public<mark> virtual</mark> string GetFullAssetName(string abbreviatedAssetName)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L566) <code><mark>private</mark> Object GetResourceCache(string name)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L626) <code><mark>protected</mark> Object GetResourceCache(string name)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L648) <code>public void LoadAssetBundle(string bundleName)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L708) <code>public<mark> virtual</mark> void LoadAssetBundle(string bundleName)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L691) <code>public void LoadAssetBundleAsync(string bundleName, MonoBehaviour mb, Action&lt;AssetBundleLoader&gt; onFinish, uint readBufferSize = 65536)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L751) <code>public<mark> virtual</mark> void LoadAssetBundleAsync(string bundleName, MonoBehaviour mb, Action&lt;AssetBundleLoader&gt; onFinish, uint readBufferSize = 65536)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L941) <code>public IEnumerator LoadResourceAsyncCore&lt;T&gt;(AssetBundleLoader.LoadSnippet snippet, string name, Action&lt;T&gt; onFinish)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L1002) <code>public<mark> virtual</mark> IEnumerator LoadResourceAsyncCore&lt;T&gt;(AssetBundleLoader.LoadSnippet snippet, string name, Action&lt;T&gt; onFinish)</code>

[Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/AssetBundleLoader.cs#L1166) <code>public T[] LoadResources&lt;T&gt;()</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L1227) <code>public<mark> virtual</mark> T[] LoadResources&lt;T&gt;()</code>

[Sekai.Core.Streaming.MobAvatar](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatar.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/Core/Streaming/MobAvatar.cs#L355) <code>public void ChangeState(MobStateType nextStateType<mark>, bool forceChange = false</mark>)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatar.cs#L355) <code>public void ChangeState(MobStateType nextStateType)</code>

[Sekai.FriendInviteRewardDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteRewardDialog.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/FriendInviteRewardDialog.cs#L11) <code>private UIPartsThumbnailWithBalloon CreateThumbnail(UserResource resource)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteRewardDialog.cs#L11) <code>private UIPartsThumbnailWithBalloon CreateThumbnail(UserResource resource<mark>, bool canEnlarge</mark>)</code>

[Sekai.Multiplay.MultiLiveUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Multiplay/MultiLiveUtility.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/Multiplay/MultiLiveUtility.cs#L3602) <code>public static ScreenLayerMultiLiveCountDown StartCountDown(int sec, Action OnFinished)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Multiplay/MultiLiveUtility.cs#L3602) <code>public static ScreenLayerMultiLiveCountDown StartCountDown(int sec, Action OnFinished<mark>, bool enableFallback = false</mark>)</code>

[Sekai.Mysekai.RoomController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/RoomController.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/Mysekai/RoomController.cs#L312) <code>public UniTask OpenDoorAsync(CancellationToken ct)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/RoomController.cs#L335) <code>public UniTask OpenDoorAsync(CancellationToken ct<mark>, bool isPlaySe = true</mark>)</code>

[Sekai.ScreenLayerFriendInvite](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/ScreenLayerFriendInvite.cs#L244) <code>private <mark>UniTask</mark> SetupContent()</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L164) <code>private <mark>void</mark> SetupContent()</code>

[Sekai.ScreenLayerMultiLiveCountDown](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/ScreenLayerMultiLiveCountDown.cs#L11) <code>private IEnumerator ExecuteFallbackCountDown(<mark>float limitSec</mark>)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs#L11) <code>private IEnumerator ExecuteFallbackCountDown()</code>

[Sekai.ScreenLayerMultiLiveCountDown](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs)

[7.0.0](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/ScreenLayerMultiLiveCountDown.cs#L249) <code>public void StartCountdown(int initializeSec, Action onFinished)</code><br>
[7.1.0](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs#L275) <code>public void StartCountdown(int initializeSec, Action onFinished<mark>, bool enableFallback = false</mark>)</code>



## Added methods

<details>
<summary>Sekai.AssetBundleLoader · 2</summary>

- [`public virtual string[] GetAllAssetNames()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L166)
- [`public virtual bool get_HasAssetData()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L1458)

</details>

<details>
<summary>Sekai.AssetManager · 1</summary>

- [`private AssetBundleLoader CreateLoader(string bundleName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetManager.cs#L604)

</details>

<details>
<summary>Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult · 1</summary>

- [`private UniTask TransitionToHomeAfterUILayerIdle(CancellationToken cancellationToken)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L1283)

</details>

<details>
<summary>Sekai.ClientConfig.MultiLive · 2</summary>

- [`public static float get_CountDownFallbackTimerMarginSec()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ClientConfig.MultiLive.cs#L56)
- [`public static bool get_EnabledCountDownFallbackTimer()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ClientConfig.MultiLive.cs#L206)

</details>

<details>
<summary>Sekai.Core.Live.BaseLiveController · 2</summary>

- [`protected override void OnDisable()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/BaseLiveController.cs#L327)
- [`protected override void OnEnable()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/BaseLiveController.cs#L332)

</details>

<details>
<summary>Sekai.Core.Live.CharacterWindVolumeBehaviour · 1</summary>

- [`public CharacterWindVolumeBehaviour()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeBehaviour.cs#L6)

</details>

<details>
<summary>Sekai.Core.Live.CharacterWindVolumeClip · 3</summary>

- [`public CharacterWindVolumeClip()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeClip.cs#L6)
- [`public CharacterWindVolumeParams get_Params()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeClip.cs#L11)
- [`public ClipCaps get_clipCaps()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeClip.cs#L16)

</details>

<details>
<summary>Sekai.Core.Live.CharacterWindVolumeMixerBehaviour · 9</summary>

- [`private void ApplyBlendedParams(Playable playable, float totalWeight)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L15)
- [`public CharacterWindVolumeMixerBehaviour()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L6)
- [`private CharacterWindVolumeProvider CreateProvider(SpringManager springManager)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L97)
- [`private void DestroyProvider(ref CharacterWindVolumeProvider provider)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L124)
- [`public void Initialize(CharacterTrackAsset<TClip>.State state, CharacterModel characterModel, SpringManager hipSpringManager, SpringManager neckSpringManager, TimelineClip[] clips)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L154)
- [`public override void OnPlayableDestroy(Playable playable)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L184)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L191)
- [`private void RemoveProviders()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L269)
- [`private void SetActiveProviders(bool active)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeMixerBehaviour.cs#L275)

</details>

<details>
<summary>Sekai.Core.Live.CharacterWindVolumeParams · 1</summary>

- [`public static CharacterWindVolumeParams get_Default()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeParams.cs#L6)

</details>

<details>
<summary>Sekai.Core.Live.CharacterWindVolumeProvider · 13</summary>

- [`private float AddLooped(float currentValue, float deltaValue, float period)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L20)
- [`private void CacheIsRootBones()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L27)
- [`public CharacterWindVolumeProvider()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L15)
- [`static CharacterWindVolumeProvider()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L6)
- [`private Vector3 GetForceOnBone(SpringBone springBone, float timeStep)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L81)
- [`private float GetPositionalFactor(float x, float z, float positionalMultiplier)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L218)
- [`private bool IsBoneCacheConsistent()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L225)
- [`private void LateUpdate()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L236)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L306)
- [`public void SetParams(in CharacterWindVolumeParams newParams)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L335)
- [`public void SetSpringManager(SpringManager manager)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L340)
- [`public void SetWindActive(bool active)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L382)
- [`private void UpdatePhaseSpeedMultiplier(float timeStep)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeProvider.cs#L387)

</details>

<details>
<summary>Sekai.Core.Live.CharacterWindVolumeTrack · 3</summary>

- [`public CharacterWindVolumeTrack()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeTrack.cs#L6)
- [`protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeTrack.cs#L15)
- [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/CharacterWindVolumeTrack.cs#L78)

</details>

<details>
<summary>Sekai.Core.Live.MusicItemScaleOverrideClip · 5</summary>

- [`public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideClip.cs#L11)
- [`public MusicItemScaleOverrideClip()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideClip.cs#L6)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideClip.cs#L27)
- [`public float get_Scale()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideClip.cs#L32)
- [`public override ClipCaps get_clipCaps()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideClip.cs#L37)

</details>

<details>
<summary>Sekai.Core.Live.MusicItemScaleOverrideMixerBehaviour · 5</summary>

- [`public void Initialize(MusicItemModel musicItemModel, TimelineClip[] clips)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideMixerBehaviour.cs#L11)
- [`public MusicItemScaleOverrideMixerBehaviour()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideMixerBehaviour.cs#L6)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideMixerBehaviour.cs#L17)
- [`private void ProcessInsideClip(MusicItemScaleOverrideClip clip)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideMixerBehaviour.cs#L79)
- [`private void ProcessOutsideClip()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideMixerBehaviour.cs#L118)

</details>

<details>
<summary>Sekai.Core.Live.MusicItemScaleOverrideTrack · 2</summary>

- [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideTrack.cs#L23)
- [`public MusicItemScaleOverrideTrack()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Live/MusicItemScaleOverrideTrack.cs#L6)

</details>

<details>
<summary>Sekai.Core.MusicItemModel · 2</summary>

- [`public void ApplyScaleOverride(float scale)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/MusicItemModel.cs#L91)
- [`public void RestoreScaleOverride()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/MusicItemModel.cs#L164)

</details>

<details>
<summary>Sekai.Core.Setup3DUtility.TimelineTrackNames · 2</summary>

- [`public static string GetCharacterWindVolumeTrackName(int trackCharacterIndex, bool isInsert)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Setup3DUtility/TimelineTrackNames.cs#L99)
- [`public static string GetMusicItemScaleOverrideTrackName(int characterNumber, int musicItemIndex)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Setup3DUtility/TimelineTrackNames.cs#L235)

</details>

<details>
<summary>Sekai.Core.Streaming.MobWatchState · 3</summary>

- [`private static bool IsTweenInProgress(Tween tween)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs#L131)
- [`private void KillTweens()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs#L145)
- [`private void StartRotateToTarget(MobAvatar mobAvatar)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs#L183)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingManager · 1</summary>

- [`private void WarnAcceptorUnavailableOnce()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingManager.cs#L677)

</details>

<details>
<summary>Sekai.EventUtility.EventBonusTargets · 3</summary>

- [`public EventBonusTargets(ValueTuple<int, UnitType>[] characters, CardAttributeType[] attributeTypes)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/EventUtility.EventBonusTargets.cs#L6)
- [`public IReadOnlyList<CardAttributeType> get_AttributeTypes()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/EventUtility.EventBonusTargets.cs#L12)
- [`public IReadOnlyList<ValueTuple<int, UnitType>> get_Characters()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/EventUtility.EventBonusTargets.cs#L17)

</details>

<details>
<summary>Sekai.EventUtility · 1</summary>

- [`public static EventUtility.EventBonusTargets GetEventBonusTargets(MasterEvent masterEvent)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/EventUtility.cs#L1856)

</details>

<details>
<summary>Sekai.FriendInviteGuestMissionContent · 6</summary>

- [`private MasterFriendInvitationCampaignMission GetGuestMission()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs#L11)
- [`private bool IsSupportedGuestMission(MasterFriendInvitationCampaignMission mission)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs#L35)
- [`private void LogUnsupportedGuestMission(MasterFriendInvitationCampaignMission mission)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs#L82)
- [`private void OnClickTransitionButton()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs#L248)
- [`private void PushEventStoryScreen(int eventId)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs#L437)
- [`private void UpdateTransitionButton()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs#L677)

</details>

<details>
<summary>Sekai.FriendInviteHostMissionContent · 2</summary>

- [`private bool IsReceivedFirstMissionRewardInPreviousCampaign(MasterFriendInvitationCampaignMission firstMission, bool isAchievedFirstMission)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteHostMissionContent.cs#L11)
- [`private void SetClosedInviteCode()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteHostMissionContent.cs#L119)

</details>

<details>
<summary>Sekai.FriendInviteMissionNode · 3</summary>

- [`public void SetVisible(bool isVisible)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteMissionNode.cs#L11)
- [`public bool get_HasTargetRequirement()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteMissionNode.cs#L43)
- [`public int get_TargetRequirement()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteMissionNode.cs#L49)

</details>

<details>
<summary>Sekai.MasterDataManager · 1</summary>

- [`private List<MasterFriendInvitationCampaignMission> GetMasterFriendInvitationCampaignMissionList(MasterFriendInvitationCampaign friendInvitationCampaign, FriendInvitationType invitationType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterDataManager.cs#L18065)

</details>

<details>
<summary>Sekai.MasterFriendInvitationCampaign · 1</summary>

- [`public bool get_HasInformation()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterFriendInvitationCampaign.cs#L11)

</details>

<details>
<summary>Sekai.MasterFriendInvitationCampaignMission · 2</summary>

- [`public FriendInvitationGuestMissionType get_GuestMissionType()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterFriendInvitationCampaignMission.cs#L11)
- [`public int get_TargetId()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterFriendInvitationCampaignMission.cs#L36)

</details>

<details>
<summary>Sekai.Mysekai.DoorSeView · 14</summary>

- [`private bool CanPlayDoorSe()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L22)
- [`private bool ConsumeOpenSeDeclaration()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L78)
- [`public DoorSeView()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L6)
- [`private static bool IsSoundBundlePath(string seName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L83)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L102)
- [`public void PlayDoorCloseSe(string seName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L107)
- [`public void PlayDoorOpenSe(string seName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L116)
- [`private void PlayDoorSe(string seName, string fallbackCueName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L130)
- [`private void PreloadDoorSeBundleIfNeeded(AnimationEvent animationEvent)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L155)
- [`public void PreloadDoorSeBundles()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L189)
- [`private string ResolveDoorCueName(string seName, string fallbackCueName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L291)
- [`public void SetOpenSeEnabled(bool isEnabled)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L337)
- [`private bool TryLoadDoorSeBundle(string soundBundleName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L342)
- [`private void UnloadSe()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/DoorSeView.cs#L383)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiBlueprint3DPreview · 2</summary>

- [`private void SetCurrentColorOnWindowPreview(AssetBundleLoader loader, GameObject dummy)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs#L1118)
- [`private void SetupWindowPreview(string previewModelName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs#L1994)

</details>

<details>
<summary>Sekai.Mysekai.NPCAvatarAIModel · 1</summary>

- [`private void ForceInterruptNoneTalkFixtureAction(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/NPCAvatarAIModel.cs#L109)

</details>

<details>
<summary>Sekai.Mysekai.RoomController · 1</summary>

- [`private static DoorSeView GetDoorSeView(Animator doorAnimator)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/RoomController.cs#L228)

</details>

<details>
<summary>Sekai.Replay.ReplayHooks · 10</summary>

- [`public static void OnApiAborted(string url, object requestKey)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L6)
- [`public static void OnApiRequest(string url, byte[] requestBody, object requestKey)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L11)
- [`public static void OnApiResponse(string url, int statusCode, byte[] responseBody, object requestKey)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L16)
- [`public static void OnLiveSpriteClick(GameObject target)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L21)
- [`public static void OnPlayModeChanged(PlayMode previous, PlayMode current)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L26)
- [`public static void OnSceneRequested(SceneManager.Scene scene)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L31)
- [`public static void OnScreenChange(MenuScreenType screenType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L36)
- [`public static void OnScreenPop(MenuScreenType screenType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L41)
- [`public static void OnScreenPush(MenuScreenType screenType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L46)
- [`public static void SetInLive(bool inLive)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Replay/ReplayHooks.cs#L51)

</details>

<details>
<summary>Sekai.ScreenLayerEventStorySelect · 1</summary>

- [`private int GetDisplayableStoryTypeCount()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerEventStorySelect.cs#L163)

</details>

<details>
<summary>Sekai.ScreenLayerFriendInvite · 4</summary>

- [`private UniTaskVoid BootAsync()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L11)
- [`protected override void OnBoot(ScreenLayer.BootArgBase bootData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L37)
- [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L93)
- [`private void ReleaseContent()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L124)

</details>

<details>
<summary>Sekai.StoryViewUtility · 1</summary>

- [`public static bool HasSideStory(int eventId)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StoryViewUtility.cs#L2010)

</details>

<details>
<summary>Sekai.UI.CustomTextMesh · 3</summary>

- [`private void ApplyAssetBundleFontSettings()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/CustomTextMesh.cs#L20)
- [`private void ApplyFontAsset()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/CustomTextMesh.cs#L26)
- [`private void ApplyMaterialPreset()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/CustomTextMesh.cs#L91)

</details>

<details>
<summary>Sekai.UI.UIPartsCommonEventBonusTargetGroup · 8</summary>

- [`private void HideIconsFrom(int index)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L48)
- [`public void SetActive(bool active)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L74)
- [`public void SetOnClickInfoButton(Action action)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L84)
- [`public void Setup(IReadOnlyList<ValueTuple<int, UnitType>> bonusCharacters, IReadOnlyList<CardAttributeType> bonusAttributeTypes, UnitType bonusUnitType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L89)
- [`private void SetupAttributeIcons(IReadOnlyList<CardAttributeType> bonusAttributeTypes)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L117)
- [`private void SetupCharacterIcons(IReadOnlyList<ValueTuple<int, UnitType>> bonusCharacters)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L196)
- [`public UIPartsCommonEventBonusTargetGroup()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L30)
- [`static UIPartsCommonEventBonusTargetGroup()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/UIPartsCommonEventBonusTargetGroup.cs#L6)

</details>

<details>
<summary>Sekai.UIPartsDeckEventBonus · 1</summary>

- [`private static UnitType GetLogoUnitType(MasterEvent masterEvent)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UIPartsDeckEventBonus.cs#L140)

</details>

<details>
<summary>Sekai.UIPartsLogoThumbnail · 1</summary>

- [`public void SetActive(bool active)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UIPartsLogoThumbnail.cs#L19)

</details>

<details>
<summary>Sekai.UserDataManager · 1</summary>

- [`public int GetUserFriendInvitationCampaignMissionRewardCount(int campaignGroupId, int countGroupId)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UserDataManager.cs#L4303)

</details>


## Removed methods

<details>
<summary>Sekai.FriendInviteGuestMissionContent · 1</summary>

- [`private void OnClickGotoStoryButton()`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/FriendInviteGuestMissionContent.cs#L11)

</details>

<details>
<summary>Sekai.FriendInviteHostMissionContent · 1</summary>

- [`public bool IsReceivedGachaTicket(List<UserFriendInvitationCampaign> userFriendInvitationCampaigns)`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/FriendInviteHostMissionContent.cs#L11)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiBlueprint3DPreview · 2</summary>

- [`private void SetCurrentColorOnSpaceWindowPreview(AssetBundleLoader loader, GameObject dummy)`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs#L1098)
- [`private void SetupSpaceWindowPreview(string previewModelName)`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs#L1929)

</details>

<details>
<summary>Sekai.Mysekai.PlayerAvatarExitMoveMyRoomState · 1</summary>

- [`private void PlayDoorSe(float delay)`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/Mysekai/PlayerAvatarExitMoveMyRoomState.cs#L81)

</details>

<details>
<summary>Sekai.ScreenLayerFriendInvite · 3</summary>

- [`private void Initialize()`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/ScreenLayerFriendInvite.cs#L11)
- [`private void OnDownloadError(AssetBundleManager.DownloadInfo info)`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/ScreenLayerFriendInvite.cs#L137)
- [`private void OnDownloadFinished(AssetBundleManager.DownloadInfo info)`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/ScreenLayerFriendInvite.cs#L155)

</details>

<details>
<summary>Sekai.UIPartsDeckEventBonus · 1</summary>

- [`private Color GetUnitColor(UnitType unitType)`](https://github.com/middlered/sekay/blob/3974724a3e063613dcfa35b856e12785bc9611b1/Sekai/UIPartsDeckEventBonus.cs#L140)

</details>

## Methods with over 20% body-summary change (125)

| Type | Method | Unmatched / total lines | Change |
|---|---|---:|---:|
| [Sekai.Core.Streaming.MobAvatar](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatar.cs) | [`public void ChangeDirection(Vector3 target)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatar.cs#L122) | 2/2 | 100.00% |
| [Sekai.Core.Streaming.MobWatchState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs) | [`public void Uninit(MobAvatar mobAvatar)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs#L230) | 9/9 | 100.00% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`public void OnDissolution()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs#L34) | 11/11 | 100.00% |
| [Sekai.ScreenLayerFriendInvite](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs) | [`protected override void OnExitScene()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L88) | 10/10 | 100.00% |
| [Sekai.UI.Dialog.StoryIntroductionCommentListDialogCell](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/Dialog/StoryIntroductionCommentListDialogCell.cs) | [`public StoryIntroductionCommentListDialogCell()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/Dialog/StoryIntroductionCommentListDialogCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.Core.Streaming.StreamingManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingManager.cs) | [`public void SetMuteAcceptors(bool isMute)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingManager.cs#L197) | 71/77 | 92.21% |
| [Sekai.UI.Dialog.StoryIntroductionCommentListDialogCell](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/Dialog/StoryIntroductionCommentListDialogCell.cs) | [`protected override void SetCommentToggle(bool isOpen)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/Dialog/StoryIntroductionCommentListDialogCell.cs#L101) | 23/25 | 92.00% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`public bool get_ExistsViewData()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L578) | 22/24 | 91.67% |
| [Sekai.ScreenLayerMultiLiveCountDown](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs) | [`public void OnUpdateCountDownTimer(int sec)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs#L128) | 21/23 | 91.30% |
| [Sekai.ScreenLayerFriendInvite](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs) | [`private void SetupContent()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L164) | 103/113 | 91.15% |
| [Sekai.FriendInviteRewardDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteRewardDialog.cs) | [`private void UpdateRewardItemContent()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteRewardDialog.cs#L160) | 124/140 | 88.57% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private UnitType Sekai.CharacterArchive.Voice.IVoicePageController.get_CurrentFilterUnitType()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L489) | 15/17 | 88.24% |
| [Sekai.RecommendedDeckOrganizationDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RecommendedDeckOrganizationDialog.cs) | [`private void Initialize()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RecommendedDeckOrganizationDialog.cs#L126) | 43/49 | 87.76% |
| [Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs) | [`public MusicScoreMakerSearchConfig.CategoryInfo[] GetCategoryInfoArray()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs#L27) | 10/12 | 83.33% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenManager.cs) | [`public bool get_IsPlayFading()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenManager.cs#L6608) | 19/23 | 82.61% |
| [Sekai.MusicScoreMaker.OutGame.Created.Content.AutoSaveMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Created/Content/AutoSaveMusicScoreListSelectContent.cs) | [`private void OnSelectedSlotCell(int slotNumber)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Created/Content/AutoSaveMusicScoreListSelectContent.cs#L185) | 22/28 | 78.57% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetail](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs#L126) | 21/27 | 77.78% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs) | [`private void OnFxStartFadeOut()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs#L104) | 17/23 | 73.91% |
| [Sekai.UIPartsDeckEventBonus](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UIPartsDeckEventBonus.cs) | [`private void SetupCommonEvent(MasterEvent masterEvent, DeckView.DeckData deckData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UIPartsDeckEventBonus.cs#L256) | 144/196 | 73.47% |
| [Sekai.StreamingLive.Utility.StreamingLiveUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs) | [`public static bool IsActiveLobbyEntranceView()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs#L1671) | 66/90 | 73.33% |
| [Sekai.Core.Streaming.MobAvatarManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs) | [`private void ClearMobAvatar()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs#L159) | 169/231 | 73.16% |
| [Sekai.StreamingLive.LobbyMultiplayController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyMultiplayController.cs) | [`protected override void AfterRejoin()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyMultiplayController.cs#L11) | 16/22 | 72.73% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs) | [`public void RefreshReviewCount()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs#L287) | 19/27 | 70.37% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs#L48) | 9/13 | 69.23% |
| [Sekai.StreamingLive.Utility.StreamingLiveUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs) | [`public static NoticeGroup.StageState GetStageState()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs#L1298) | 44/64 | 68.75% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs#L83) | 30/44 | 68.18% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetail/MusicFilterView.cs) | [`private void ApplyFilterState()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetail/MusicFilterView.cs#L11) | 17/25 | 68.00% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs#L131) | 8/12 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs#L247) | 8/12 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/RankingMusicScoreListSelectContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/RankingMusicScoreListSelectContent.cs#L143) | 8/12 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/RankingMusicScoreListSelectContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/RankingMusicScoreListSelectContent.cs#L246) | 8/12 | 66.67% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyController.cs) | [`protected override void PreExit()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyController.cs#L831) | 102/158 | 64.56% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs) | [`protected override void OnResume()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs#L379) | 29/45 | 64.44% |
| [Sekai.FriendInviteGuestMissionContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs) | [`private void UpdateMissionView(UserFriendInvitationCampaign userData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteGuestMissionContent.cs#L568) | 129/201 | 64.18% |
| [Sekai.MasterDataManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterDataManager.cs) | [`public List<MasterFriendInvitationCampaignMission> GetMasterFriendInvitationCampaignMissionListInSession(FriendInvitationType invitationType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterDataManager.cs#L18111) | 63/99 | 63.64% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L29) | 7/11 | 63.64% |
| [Sekai.Core.Streaming.MobWatchState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs) | [`private void RotateMobAvatar(MobAvatar mobAvatar, float angleThreshold = 20)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs#L159) | 24/38 | 63.16% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageModel.cs) | [`private SortFilterDisplayStatus CreateSortFilterDisplayStatus(List<string> candidates)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageModel.cs#L352) | 40/64 | 62.50% |
| [Sekai.RankLive.Matching.NotFixOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/NotFixOpponentState.cs) | [`private void SafeDisconnect()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/NotFixOpponentState.cs#L191) | 40/64 | 62.50% |
| [Sekai.Core.Streaming.StreamingLiveController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingLiveController.cs) | [`protected override void PreExit()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingLiveController.cs#L2423) | 181/291 | 62.20% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs) | [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L329) | 13/21 | 61.90% |
| [Sekai.FriendInviteHostMissionContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteHostMissionContent.cs) | [`private void UpdateMissionView()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteHostMissionContent.cs#L199) | 181/295 | 61.36% |
| [Sekai.AssetBundleUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleUtility.cs) | [`public static T[] LoadAssets<T>(string bundleName, bool disposeAssetBundle = false)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleUtility.cs#L616) | 31/51 | 60.78% |
| [Sekai.Core.MusicItemModel](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/MusicItemModel.cs) | [`public void SetScaleAdjust(float height)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/MusicItemModel.cs#L269) | 45/75 | 60.00% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs) | [`private void HideMyView()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs#L12) | 9/15 | 60.00% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs#L44) | 48/80 | 60.00% |
| [Sekai.FriendInviteHostMissionContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteHostMissionContent.cs) | [`public void Setup(MasterFriendInvitationCampaign master)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteHostMissionContent.cs#L134) | 37/63 | 58.73% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private void Sekai.CharacterArchive.Voice.IVoicePageController.UpdatePageIndex(int pageIndex)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L480) | 5/9 | 55.56% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs) | [`public RectTransform get_EventsViewRectTransform()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs#L895) | 5/9 | 55.56% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs) | [`public RectTransform get_NotesViewRectTransform()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs#L929) | 5/9 | 55.56% |
| [Sekai.ScreenLayerFriendInvite](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs) | [`private void OnClickInformationButton()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerFriendInvite.cs#L50) | 27/49 | 55.10% |
| [Sekai.MasterSystemLive2DModel](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterSystemLive2DModel.cs) | [`public MasterSystemLive2DModel(MasterSystemLive2D master)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterSystemLive2DModel.cs#L6) | 39/71 | 54.93% |
| [Sekai.Core.Streaming.StreamingLiveController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingLiveController.cs) | [`public override void OnUpdateSettings()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingLiveController.cs#L2344) | 29/53 | 54.72% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs) | [`public static MusicScoreData ConvertToMusicScoreData(UserCustomMusicScorePublishedResponse response, HashSet<string> bookmarkedIdSet)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs#L6) | 69/127 | 54.33% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs) | [`public Dictionary<int, NotePreview> get_NoteDict()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs#L915) | 7/13 | 53.85% |
| [Sekai.MasterDataManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterDataManager.cs) | [`public MasterFriendInvitationCampaign GetMasterFriendInvitationCampaignInSession()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterDataManager.cs#L17911) | 131/251 | 52.19% |
| [Sekai.Mysekai.HomeToMyRoomActionState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/HomeToMyRoomActionState.cs) | [`private void ChangeEnvironment(ChangeSiteEventData eventData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/HomeToMyRoomActionState.cs#L11) | 80/160 | 50.00% |
| [Sekai.Mysekai.MyRoomToHomeActionState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/MyRoomToHomeActionState.cs) | [`private void ChangeEnvironment(ChangeSiteEventData eventData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/MyRoomToHomeActionState.cs#L51) | 80/160 | 50.00% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs) | [`public void OnUpdate()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/FixOpponentState.cs#L118) | 6/12 | 50.00% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyController.cs) | [`private void GoToLive(StreamingLiveUtility.EnteringState enteringState)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyController.cs#L493) | 92/186 | 49.46% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs#L50) | 74/150 | 49.33% |
| [Sekai.Mysekai.MoveSiteUseCannonActionState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/MoveSiteUseCannonActionState.cs) | [`private void ChangeEnvironment(ChangeSiteEventData eventData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/MoveSiteUseCannonActionState.cs#L11) | 84/172 | 48.84% |
| [Sekai.Live.CharacterNode](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Live/CharacterNode.cs) | [`private void SetupAndBindMusicItem(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Live/CharacterNode.cs#L560) | 159/329 | 48.33% |
| [Sekai.ScreenLayerMultiLiveCountDown](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs) | [`public void StartCountdown(int initializeSec, Action onFinished, bool enableFallback = false)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerMultiLiveCountDown.cs#L275) | 13/27 | 48.15% |
| [Sekai.Core.Streaming.StreamingLiveController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingLiveController.cs) | [`private void UpdateQuality(VLQuality quality)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingLiveController.cs#L3874) | 11/23 | 47.83% |
| [Sekai.UI.Dialog.CollectionUseResourceConfirmDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/Dialog/CollectionUseResourceConfirmDialog.cs) | [`public void Setup(CollectionUseResourceConfirmDialog.ViewData viewData, Action<CollectionUseResourceConfirmDialog> externalSettingAction)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/UI/Dialog/CollectionUseResourceConfirmDialog.cs#L186) | 86/182 | 47.25% |
| [Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs) | [`public ScreenLayerMusicScoreMakerSearchModel()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs#L6) | 16/34 | 47.06% |
| [Sekai.Live2D.Live2DModel](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Live2D/Live2DModel.cs) | [`public void RegisterMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader, Live2DModel.MotionLayer layer, string motionName)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Live2D/Live2DModel.cs#L796) | 91/195 | 46.67% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`public void OnUpdate()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs#L179) | 7/15 | 46.67% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`public void ForceUpdateNoneTalkFixtureActionObjective(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/NPCAvatarAIModel.cs#L644) | 15/33 | 45.45% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public void SetupCategoryTab()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L709) | 13/29 | 44.83% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`private void JoinRoom()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/SearchOpponentState.cs#L12) | 13/29 | 44.83% |
| [Sekai.Core.Streaming.MobWatchState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs) | [`public void Init(MobAvatar mobAvatar)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobWatchState.cs#L80) | 37/85 | 43.53% |
| [Sekai.Core.Rendering.SekaiRenderLoop](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Rendering/SekaiRenderLoop.cs) | [`private void BlitCompositeToCameraTarget(ScriptableRenderContext context)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Rendering/SekaiRenderLoop.cs#L50) | 24/56 | 42.86% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs) | [`public void Refresh()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs#L132) | 105/249 | 42.17% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerNoteAndComboCountDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerNoteAndComboCountDialog.cs) | [`public void SetupChangeRate(Nullable<float> changeRate, float threshold)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerNoteAndComboCountDialog.cs#L278) | 83/199 | 41.71% |
| [Sekai.Mysekai.ContentList.ContentListSelector](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/ContentList/ContentListSelector.cs) | [`protected T GetContentList<T>(ContentListType type)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Mysekai/ContentList/ContentListSelector.cs#L134) | 24/58 | 41.38% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L392) | 26/64 | 40.62% |
| [Sekai.CardListFilterDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CardListFilterDialog.cs) | [`private void SelectEventBonus()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CardListFilterDialog.cs#L1023) | 90/226 | 39.82% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetManager.cs) | [`public AssetBundleLoader LoadAssetBundle(string bundleName, bool loadDependencies = true)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetManager.cs#L1771) | 79/199 | 39.70% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs) | [`private static MusicScoreData CreateMusicScoreDataFromResponse(UserCustomMusicScorePublishedResponse response, HashSet<string> bookmarkedIdSet)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs#L231) | 25/63 | 39.68% |
| [Sekai.CharacterArchive.CostumeColorPage](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumeColorPage.cs) | [`public CostumeColorPage()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumeColorPage.cs#L6) | 9/23 | 39.13% |
| [Sekai.CharacterArchive.CostumePage](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumePage.cs) | [`public CostumePage()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumePage.cs#L6) | 9/23 | 39.13% |
| [Sekai.Core.Streaming.MobAvatarManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs) | [`public void StartTimelineControl(float time, float fade, MobAvatarMotionBehaviour.EventData eventData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs#L1735) | 53/137 | 38.69% |
| [Sekai.StreamingLive.LobbyLiveStatusView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyLiveStatusView.cs) | [`private void Update()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyLiveStatusView.cs#L81) | 20/52 | 38.46% |
| [Sekai.MasterDataManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterDataManager.cs) | [`public IEnumerable<MasterEventCard> GetEventCardListByEventId(int eventId)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MasterDataManager.cs#L4097) | 36/94 | 38.30% |
| [Sekai.Core.Streaming.MobAvatar](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatar.cs) | [`public void ChangeState(MobStateType nextStateType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatar.cs#L355) | 48/126 | 38.10% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetManager.cs) | [`public AssetBundleLoader LoadAssetBundleAsync(string bundleName, Action<AssetBundleLoader> onFinish, uint readBufferSize = 65536)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetManager.cs#L2127) | 81/215 | 37.67% |
| [Sekai.FriendInviteRewardDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteRewardDialog.cs) | [`private UIPartsThumbnailWithBalloon CreateThumbnail(UserResource resource, bool canEnlarge)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/FriendInviteRewardDialog.cs#L11) | 31/85 | 36.47% |
| [Sekai.ScreenLayerEventStorySelect](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerEventStorySelect.cs) | [`protected override void CreateStoryList()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerEventStorySelect.cs#L72) | 33/97 | 34.02% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs) | [`private void OnCatchErrorDisconnected()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L158) | 19/57 | 33.33% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs) | [`public void SetSelectAreaRect(PointerEventData pointerEventData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs#L481) | 3/9 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void Setup(MusicScoreDetailViewData viewData, Action onFinishRefreshAnimation)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L69) | 7/21 | 33.33% |
| [Sekai.RecommendedDeckOrganizationDialog](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RecommendedDeckOrganizationDialog.cs) | [`protected override void Awake()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RecommendedDeckOrganizationDialog.cs#L11) | 12/38 | 31.58% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectView.cs) | [`public override UniTask RefreshAsync()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectView.cs#L104) | 9/29 | 31.03% |
| [Sekai.CharacterArchive.CostumePage](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumePage.cs) | [`public IEnumerator Refresh(List<CharacterArchiveCostumeCell.ViewData> viewData, int index, Action<int, int> pageAction)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumePage.cs#L57) | 7/23 | 30.43% |
| [Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs) | [`private static void AddLongStartNoteVariations(List<NoteVariation> variations)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs#L193) | 48/158 | 30.38% |
| [Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs) | [`private static void AddLongEndNoteVariations(List<NoteVariation> variations)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs#L132) | 32/110 | 29.09% |
| [Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs) | [`private static void AddSingleNoteVariations(List<NoteVariation> variations)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs#L278) | 32/110 | 29.09% |
| [Sekai.StreamingLive.LobbyCutscenePlayer](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyCutscenePlayer.cs) | [`public void Setup(Transform root, GameObject lobby, AudienceAvatar audienceAvatar, GameObject camera)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyCutscenePlayer.cs#L256) | 64/220 | 29.09% |
| [Sekai.Core.Streaming.MobAvatarManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs) | [`public MobAvatar GetReplaceMobAvatar(NetworkObject networkObject)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs#L402) | 13/45 | 28.89% |
| [Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs) | [`private static void AddConnectionNoteVariations(List<NoteVariation> variations)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs#L6) | 28/98 | 28.57% |
| [Sekai.StoryViewUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StoryViewUtility.cs) | [`public static List<SideStoryCell.ViewData> GetSideStoryList(int eventId)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StoryViewUtility.cs#L1291) | 56/198 | 28.28% |
| [Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs) | [`private UniTask ApplyFilterAsync(int index, CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs#L15) | 10/36 | 27.78% |
| [Sekai.RankLive.Matching.NotFixOpponentState](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/NotFixOpponentState.cs) | [`private UniTask RecoverToTopState()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/RankLive/Matching/NotFixOpponentState.cs#L170) | 9/33 | 27.27% |
| [Sekai.Core.Setup3DUtility.SetupVirtualLiveUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Setup3DUtility/SetupVirtualLiveUtility.cs) | [`public static void MuteMVPerformTracks(List<PlayableDirector> playableDirectors, MainCamera mainCamera, ReadOnlyCollection<string> postEffectTrackNames)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Setup3DUtility/SetupVirtualLiveUtility.cs#L6) | 140/518 | 27.03% |
| [Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs) | [`private static void AddCriticalLongEndNoteVariations(List<NoteVariation> variations)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs#L61) | 18/68 | 26.47% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private IEnumerator Sekai.CharacterArchive.Voice.IVoicePageController.UpdateCells(CharacterArchivePageBase page, int pageIndex)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L463) | 5/19 | 26.32% |
| [Sekai.Core.Streaming.StreamingManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingManager.cs) | [`private IEnumerator MonitorSubscribeManagerInitialized()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/StreamingManager.cs#L126) | 5/19 | 26.32% |
| [Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs) | [`protected override UniTask OnPostBootAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs#L165) | 14/54 | 25.93% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.RankingMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/RankingMusicScoreListSelectContent.cs) | [`private void OnFiltered(MusicScoreFilterData filterData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/RankingMusicScoreListSelectContent.cs#L209) | 7/27 | 25.93% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs) | [`public UniTask ChangeInDetailModeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs#L42) | 9/35 | 25.71% |
| [Sekai.AssetBundleLoader](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs) | [`public AssetBundleElement get_AssetBundleElement()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/AssetBundleLoader.cs#L1429) | 2/8 | 25.00% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs) | [`protected override UniTask OnPreBootAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs#L343) | 6/24 | 25.00% |
| [Sekai.Core.Streaming.MobAvatarManager](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs) | [`public void OnUpdate(float zoomRate)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.cs#L617) | 90/368 | 24.46% |
| [Sekai.MusicScoreMaker.Ingame.Utilities.NoteGroupUtility](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs) | [`private static void AddGuideNoteVariations(List<NoteVariation> variations)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/Ingame/Utilities/NoteGroupUtility.cs#L101) | 12/50 | 24.00% |
| [Sekai.CharacterArchive.CostumePage](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumePage.cs) | [`private IEnumerator CellLoadIEnumerator(List<CharacterArchiveCostumeCell.ViewData> viewData)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/CharacterArchive/CostumePage.cs#L43) | 5/21 | 23.81% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public UniTask ResumeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L637) | 7/31 | 22.58% |
| [Sekai.StreamingLive.LobbyCutscenePlayer](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyCutscenePlayer.cs) | [`public UniTask PlayAsync(LobbyCutscenePlayer.CutsceneType cutsceneType)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/StreamingLive/LobbyCutscenePlayer.cs#L164) | 7/31 | 22.58% |
| [Sekai.ScreenLayerEventStorySelect](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerEventStorySelect.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/ScreenLayerEventStorySelect.cs#L813) | 151/691 | 21.85% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public UniTask PlayInAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L42) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public UniTask PlayInAnimationAsync(bool isFromTop, CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L620) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public UniTask ShowHeaderAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L727) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopContent](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs) | [`private UniTask HideAsync(float duration = 0.2, CancellationToken ct)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopContent.cs#L63) | 6/28 | 21.43% |
| [Sekai.Core.Streaming.MobAvatarManager.MobAvatarStateChange](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.MobAvatarStateChange.cs) | [`public void Process(MobAvatar avatar)`](https://github.com/middlered/sekay/blob/98100f304a38e01437e5a18d3e141fe3179e1f95/Sekai/Core/Streaming/MobAvatarManager.MobAvatarStateChange.cs#L66) | 17/81 | 20.99% |
