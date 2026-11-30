# Sekai iOS 6.3.0 → 6.3.5

| Scope | Added | Removed |
|---|---:|---:|
| Namespaces | 0 | 0 |
| Types | 30 | 0 |
| Methods | 239 | 5 |

## Added namespaces

None.

## Removed namespaces

None.

## Added types

- [Sekai.Api.PostDebugUserEventBreakTimeApi](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Api/PostDebugUserEventBreakTimeApi.cs)
- [Sekai.ApiData.DebugUserEventBreakTimeUpdateRequest](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ApiData/DebugUserEventBreakTimeUpdateRequest.cs)
- [Sekai.EventBreakInfoDialog](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakInfoDialog.cs)
- [Sekai.EventBreakTimeController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs)
- [Sekai.EventBreakTimeGaugeSetupConfig](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs)
- [Sekai.EventBreakTimeModel](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs)
- [Sekai.EventBreakTimeUtility.EventBreakTimeData](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.EventBreakTimeData.cs)
- [Sekai.EventBreakTimeUtility](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs)
- [Sekai.EventBreakTimeUtilityTest](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs)
- [Sekai.EventBreakTimeViewData](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs)
- [Sekai.GetSuiteUserEventBreakTimeAPI](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/GetSuiteUserEventBreakTimeAPI.cs)
- [Sekai.LivePerformance.FarAvatarPenlightBehaviour.EventData](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightBehaviour.EventData.cs)
- [Sekai.LivePerformance.FarAvatarPenlightBehaviour](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightBehaviour.cs)
- [Sekai.LivePerformance.FarAvatarPenlightClip](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightClip.cs)
- [Sekai.LivePerformance.FarAvatarPenlightMixerBehaviour](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightMixerBehaviour.cs)
- [Sekai.LivePerformance.FarAvatarPenlightTrack](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightTrack.cs)
- [Sekai.LivePerformance.GlobalSpotLightBehaviour.EventData](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightBehaviour.EventData.cs)
- [Sekai.LivePerformance.GlobalSpotLightBehaviour](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightBehaviour.cs)
- [Sekai.LivePerformance.GlobalSpotLightClip](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightClip.cs)
- [Sekai.LivePerformance.GlobalSpotLightMixerBehaviour](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightMixerBehaviour.cs)
- [Sekai.LivePerformance.GlobalSpotLightTrack](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightTrack.cs)
- [Sekai.MasterEventBreakTime](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTime.cs)
- [Sekai.MasterEventBreakTimeLiveBoost](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTimeLiveBoost.cs)
- [Sekai.MasterEventBreakTimeMysekaiStamina](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTimeMysekaiStamina.cs)
- [Sekai.Mysekai.BreakTimeLocalIncreaseStack](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs)
- [Sekai.Mysekai.EventBreakTimeNotificationManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs)
- [Sekai.Service.EventBreakTimeDataService](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Service/EventBreakTimeDataService.cs)
- [Sekai.UI.BreakRecommendedLiveBoostRecoverConfirmDialog](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/BreakRecommendedLiveBoostRecoverConfirmDialog.cs)
- [Sekai.UI.UIPartsEventBreakTimeGauge](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs)
- [Sekai.UserEventBreakTime](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserEventBreakTime.cs)

## Removed types

None.

## Method signature changes (8 candidates)

[Sekai.ChainDialogPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ChainDialogPlayer.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/ChainDialogPlayer.cs#L98) <code>public T ChainSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>240</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ChainDialogPlayer.cs#L98) <code>public T ChainSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>242</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code>

[Sekai.Mysekai.HarvestService](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Mysekai/HarvestService.cs#L141) <code>private void UpdateHarvestUser(SuiteUser updatedResources, List&lt;UserResource&gt; playerRankRewards)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs#L194) <code>private void UpdateHarvestUser(SuiteUser updatedResources, List&lt;UserResource&gt; playerRankRewards<mark>, Nullable&lt;long&gt; apiStartTimestamp</mark>)</code>

[Sekai.Mysekai.MysekaiTutorialProcessor](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiTutorialProcessor.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Mysekai/MysekaiTutorialProcessor.cs#L3702) <code>private UniTask ShowUITapNavigate(GameObject targetObj, Vector2 positionOffset, CustomButton targetButton, UIPartsTutorialCursor.CursorType cursorType = (UIPartsTutorialCursor.CursorType)2, CancellationToken ct)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiTutorialProcessor.cs#L3704) <code>private UniTask ShowUITapNavigate(GameObject targetObj, Vector2 positionOffset, CustomButton targetButton, UIPartsTutorialCursor.CursorType cursorType = (UIPartsTutorialCursor.CursorType)2, CancellationToken ct<mark>, Action onFinish</mark>)</code>

[Sekai.Result.CommonEventResultRewardPanelView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/CommonEventResultRewardPanelView.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Result/CommonEventResultRewardPanelView.cs#L11) <code>public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, MasterEvent masterEvent)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/CommonEventResultRewardPanelView.cs#L11) <code>public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, <mark>bool isInBreakTime, </mark>MasterEvent masterEvent)</code>

[Sekai.Result.EventResult.Data](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/EventResult.Data.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Result/EventResult.Data.cs#L6) <code>public Data(MasterEvent master, int eventPointRate, int beforePoint, int afterPoint, int beforeBadge, int afterBadge, Nullable&lt;int&gt; worldBloomChapterNo, UserDeck userDeck)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/EventResult.Data.cs#L6) <code>public Data(MasterEvent master, int eventPointRate, int beforePoint, int afterPoint, int beforeBadge, int afterBadge, <mark>bool isInBreakTime, </mark>Nullable&lt;int&gt; worldBloomChapterNo, UserDeck userDeck)</code>

[Sekai.Result.EventResultRewardPanelViewBase](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/EventResultRewardPanelViewBase.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Result/EventResultRewardPanelViewBase.cs#L249) <code>protected void SetupInternal(int getPoint, int totalPoint, int getBadge, int totalBadge, MasterEvent masterEvent, Nullable&lt;int&gt; gameCharacterId)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/EventResultRewardPanelViewBase.cs#L249) <code>protected void SetupInternal(int getPoint, int totalPoint, int getBadge, int totalBadge, <mark>bool isInBreakTime, </mark>MasterEvent masterEvent, Nullable&lt;int&gt; gameCharacterId)</code>

[Sekai.Result.WorldBloomEventResultRewardPanelView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/WorldBloomEventResultRewardPanelView.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Result/WorldBloomEventResultRewardPanelView.cs#L48) <code>public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, MasterEvent masterEvent, MasterWorldBloom masterWorldBloom)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/WorldBloomEventResultRewardPanelView.cs#L48) <code>public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, <mark>bool isInBreakTime, </mark>MasterEvent masterEvent, MasterWorldBloom masterWorldBloom)</code>

[Sekai.ScreenManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenManager.cs)

[6.3.0](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/ScreenManager.cs#L6030) <code>public T ShowSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>240</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code><br>
[6.3.5](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenManager.cs#L6030) <code>public T ShowSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>242</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code>



## Added methods

<details>
<summary>Sekai.Api.PostDebugUserEventBreakTimeApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Api/PostDebugUserEventBreakTimeApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserEventBreakTimeUpdateRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Api/PostDebugUserEventBreakTimeApi.cs#L56)
- [`public PostDebugUserEventBreakTimeApi(long userId, DebugUserEventBreakTimeUpdateRequest debugUserEventBreakTimeUpdateRequest)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Api/PostDebugUserEventBreakTimeApi.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.DebugUserEventBreakTimeUpdateRequest · 1</summary>

- [`public DebugUserEventBreakTimeUpdateRequest()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ApiData/DebugUserEventBreakTimeUpdateRequest.cs#L6)

</details>

<details>
<summary>Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult · 3</summary>

- [`public void SetupEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L881)
- [`public void ShowDialogIfEventBreakPointMaxed()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L1056)
- [`public void ShowEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L1065)

</details>

<details>
<summary>Sekai.Core.VirtualLive.FarAvatarGroup · 2</summary>

- [`public void ResetPenlightVisibleOverride()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/FarAvatarGroup.cs#L740)
- [`public void SetPenlightVisible(bool visible)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/FarAvatarGroup.cs#L865)

</details>

<details>
<summary>Sekai.CrystalShop.CrystalShopContent · 7</summary>

- [`private CrystalShopContent.TabCellData CreateTabCellData(MasterBillingShopTabParentsModel parentTab, List<CrystalShopContent.TabCellData> subTabDataList)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L178)
- [`private List<CrystalShopContent.TabCellData> CreateTabCellDataFromParents(List<MasterBillingShopTabParentsModel> parentTabs, List<MasterBillingShopTabChildrenModel> childTabs)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L209)
- [`private List<MasterBillingShopTabChildrenModel> GetFilteredChildTabs()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L508)
- [`private List<MasterBillingShopTabParentsModel> GetFilteredParentTabs(HashSet<int> validParentIds)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L594)
- [`private List<CrystalShopContent.TabCellData> GetSubTabDataForParent(MasterBillingShopTabParentsModel parentTab, List<MasterBillingShopTabChildrenModel> childTabs)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L694)
- [`private HashSet<int> GetValidParentIds(List<MasterBillingShopTabChildrenModel> childTabs)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L828)
- [`private bool IsCostumeTab(BillingShopItemType itemType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L1457)

</details>

<details>
<summary>Sekai.EventBreakInfoDialog · 2</summary>

- [`public EventBreakInfoDialog()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakInfoDialog.cs#L6)
- [`public void Setup()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakInfoDialog.cs#L11)

</details>

<details>
<summary>Sekai.EventBreakTimeController · 20</summary>

- [`private bool DetermineInitialVisibility()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L11)
- [`public EventBreakTimeController()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L6)
- [`private UniTask FetchLatestBreakTimeDataFromServer()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L58)
- [`private EventBreakTimeViewData GetLatestViewData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L77)
- [`private void HandleAutoDisplayToggle()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L92)
- [`public void HideGauge(bool useAnimation = false)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L173)
- [`public void Initialize(bool useInfoButton = false, bool useAnimation = true, EventBreakTimeDisplayMode displayMode = (EventBreakTimeDisplayMode)0)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L202)
- [`private bool InitializeModel()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L239)
- [`private bool IsMysekaiTutorial()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L298)
- [`private void SetupDisplaySettings(EventBreakTimeDisplayMode displayMode)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L322)
- [`private void SetupGaugeView(bool useInfoButton, bool useAnimation)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L327)
- [`private bool ShouldShowGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L375)
- [`private void ShowGauge(bool useAnimation = true)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L413)
- [`public void ShowGaugeWithRefresh(bool useAnimation, bool useEffect)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L442)
- [`private void ShowNotification()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L484)
- [`public void StopUpdate()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L527)
- [`private void Update()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L532)
- [`private void UpdateBalloonIfNeeded()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L571)
- [`private void UpdateBreakTimeData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L608)
- [`private void UpdateView()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeController.cs#L657)

</details>

<details>
<summary>Sekai.EventBreakTimeGaugeSetupConfig · 11</summary>

- [`public EventBreakTimeGaugeSetupConfig()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L6)
- [`public Func<EventBreakTimeViewData> get_OnGaugeClickedCallback()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L11)
- [`public bool get_ShouldShow()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L16)
- [`public bool get_UseAnimation()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L21)
- [`public bool get_UseInfoButton()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L26)
- [`public EventBreakTimeViewData get_ViewData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L31)
- [`public void set_OnGaugeClickedCallback(Func<EventBreakTimeViewData> value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L36)
- [`public void set_ShouldShow(bool value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L41)
- [`public void set_UseAnimation(bool value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L46)
- [`public void set_UseInfoButton(bool value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L51)
- [`public void set_ViewData(EventBreakTimeViewData value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeGaugeSetupConfig.cs#L56)

</details>

<details>
<summary>Sekai.EventBreakTimeModel · 24</summary>

- [`private float CalculateBreakPointPercentage()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L11)
- [`private float CalculateBreakPointRatio()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L38)
- [`private int CalculateDecreaseCount()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L64)
- [`private int CalculateDisplayCurrentPoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L103)
- [`private long CalculateRestTimeMillis(long currentTimeMillis)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L133)
- [`private float CalculateTimeUntilFullRecovery()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L138)
- [`private float CalculateTimeUntilNextRecovery()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L199)
- [`public EventBreakTimeViewData CreateViewData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L218)
- [`public bool DetectPointChange()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L262)
- [`public EventBreakTimeModel()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L6)
- [`public MasterEventBreakTime GetMasterBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L311)
- [`public int GetServerCurrentPoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L316)
- [`private int GetTotalCurrentPoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L325)
- [`public UserEventBreakTime GetUserBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L345)
- [`public bool HasReachedGaugeDisplayBorder()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L350)
- [`public bool HasReachedNotificationBorder()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L365)
- [`public bool Initialize()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L380)
- [`public bool IsCurrentlyOverGaugeDisplayBorder()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L424)
- [`private bool IsNewerData(UserEventBreakTime newData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L429)
- [`private bool IsOverMaxValue()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L497)
- [`public bool ProcessDecrease()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L508)
- [`public void Refresh()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L520)
- [`private void UpdateBreakTimeData(int decreaseCount)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L551)
- [`public bool UpdateGaugeDisplayBorderState()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeModel.cs#L582)

</details>

<details>
<summary>Sekai.EventBreakTimeUtility.EventBreakTimeData · 5</summary>

- [`public EventBreakTimeData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.EventBreakTimeData.cs#L6)
- [`public MasterEventBreakTime get_MasterBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.EventBreakTimeData.cs#L11)
- [`public UserEventBreakTime get_UserBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.EventBreakTimeData.cs#L16)
- [`public void set_MasterBreakTime(MasterEventBreakTime value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.EventBreakTimeData.cs#L21)
- [`public void set_UserBreakTime(UserEventBreakTime value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.EventBreakTimeData.cs#L26)

</details>

<details>
<summary>Sekai.EventBreakTimeUtility · 12</summary>

- [`public static float CalcTimeUntilNextDecrease(UserEventBreakTime user, MasterEventBreakTime master, long currentTimeMillis)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L6)
- [`public static int CalculateDisplayPointFromValues(UserEventBreakTime userBreakTime, MasterEventBreakTime masterBreakTime, long currentTimeMillis)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L18)
- [`public static long CalculateRestTimeMillis(UserEventBreakTime userBreakTime, MasterEventBreakTime masterBreakTime, long currentTimeMillis)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L46)
- [`public static int CalculateUpdatedLocalIncrease(int increaseAmount, int currentLocalBreakTimePointIncrease)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L77)
- [`public static bool CheckCrossedBorder(int pointBefore, int pointAfter)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L92)
- [`public static EventBreakTimeUtility.EventBreakTimeData GetEventBreakTimeData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L107)
- [`public static Nullable<long> GetLatestUpdateTime(UserEventBreakTime userBreakTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L151)
- [`public static long GetReferenceTimeMillis(UserEventBreakTime userBreakTime, MasterEventBreakTime masterBreakTime, long currentTimeMillis)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L204)
- [`public static bool IsBreakTimeOverMaxWithLocal()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L232)
- [`public static bool IsEventBreakPointOverMaxValue()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L254)
- [`public static bool IsEventBreakPointOverMaxValueWithTimeDecrease()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L269)
- [`public static bool IsSetEventBreakTimeMaster()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtility.cs#L315)

</details>

<details>
<summary>Sekai.EventBreakTimeUtilityTest · 10</summary>

- [`private float CalculateRatioManual(int currentPoint, int minPoint, int maxPoint)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L11)
- [`private float CalculateTimeUntilFullRecoveryManual(int currentPoint, int decreasePoint, int decreaseMinutes, long lastDecreaseAt, long playTimeUsedMillis, long currentTimeMillis)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L21)
- [`private float CalculateTimeUntilNextRecoveryManual(long lastDecreaseAt, long playTimeUsedMillis, long currentTimeMillis, int decreaseMinutes)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L47)
- [`public EventBreakTimeUtilityTest()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L6)
- [`private void RunSimulation()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L53)
- [`private void SimulateScenario1()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L74)
- [`private void SimulateScenario2()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L100)
- [`private void SimulateScenario3()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L216)
- [`private void Start()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L342)
- [`private void TestWithActualUtility()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeUtilityTest.cs#L351)

</details>

<details>
<summary>Sekai.EventBreakTimeViewData · 11</summary>

- [`public EventBreakTimeViewData(float breakPointRatio, float breakPointPercentage, float timeUntilFullRecoveryMinutes, int displayCurrentPoint, bool isOverMaxValue)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L6)
- [`public float get_BreakPointPercentage()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L12)
- [`public float get_BreakPointRatio()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L17)
- [`public int get_DisplayCurrentPoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L22)
- [`public bool get_IsOverMaxValue()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L27)
- [`public float get_TimeUntilFullRecoveryMinutes()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L32)
- [`public void set_BreakPointPercentage(float value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L37)
- [`public void set_BreakPointRatio(float value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L42)
- [`public void set_DisplayCurrentPoint(int value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L47)
- [`public void set_IsOverMaxValue(bool value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L52)
- [`public void set_TimeUntilFullRecoveryMinutes(float value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventBreakTimeViewData.cs#L57)

</details>

<details>
<summary>Sekai.GetSuiteUserEventBreakTimeAPI · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/GetSuiteUserEventBreakTimeAPI.cs#L24)
- [`public GetSuiteUserEventBreakTimeAPI()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/GetSuiteUserEventBreakTimeAPI.cs#L6)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/GetSuiteUserEventBreakTimeAPI.cs#L71)

</details>

<details>
<summary>Sekai.LivePerformance.FarAvatarPenlightBehaviour.EventData · 1</summary>

- [`public EventData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightBehaviour.EventData.cs#L6)

</details>

<details>
<summary>Sekai.LivePerformance.FarAvatarPenlightBehaviour · 1</summary>

- [`public FarAvatarPenlightBehaviour()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightBehaviour.cs#L6)

</details>

<details>
<summary>Sekai.LivePerformance.FarAvatarPenlightClip · 5</summary>

- [`public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightClip.cs#L18)
- [`public FarAvatarPenlightClip()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightClip.cs#L6)
- [`public FarAvatarPenlightBehaviour get_Behaviour()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightClip.cs#L38)
- [`public ClipCaps get_clipCaps()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightClip.cs#L43)
- [`private void set_Behaviour(FarAvatarPenlightBehaviour value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightClip.cs#L48)

</details>

<details>
<summary>Sekai.LivePerformance.FarAvatarPenlightMixerBehaviour · 6</summary>

- [`public FarAvatarPenlightMixerBehaviour()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightMixerBehaviour.cs#L6)
- [`private TimelineClip GetClip(double time)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightMixerBehaviour.cs#L11)
- [`public void Initialize(List<TimelineClip> clips, FarAvatarPenlightTrack track)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightMixerBehaviour.cs#L80)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightMixerBehaviour.cs#L86)
- [`public List<TimelineClip> get_Clips()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightMixerBehaviour.cs#L165)
- [`private void set_Clips(List<TimelineClip> value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightMixerBehaviour.cs#L170)

</details>

<details>
<summary>Sekai.LivePerformance.FarAvatarPenlightTrack · 4</summary>

- [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightTrack.cs#L23)
- [`public FarAvatarPenlightTrack()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightTrack.cs#L6)
- [`public FarAvatarGroup get_FarAvatarGroup()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightTrack.cs#L47)
- [`public void set_FarAvatarGroup(FarAvatarGroup value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/FarAvatarPenlightTrack.cs#L52)

</details>

<details>
<summary>Sekai.LivePerformance.GlobalSpotLightBehaviour.EventData · 1</summary>

- [`public EventData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightBehaviour.EventData.cs#L6)

</details>

<details>
<summary>Sekai.LivePerformance.GlobalSpotLightBehaviour · 1</summary>

- [`public GlobalSpotLightBehaviour()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightBehaviour.cs#L6)

</details>

<details>
<summary>Sekai.LivePerformance.GlobalSpotLightClip · 5</summary>

- [`public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightClip.cs#L18)
- [`public GlobalSpotLightClip()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightClip.cs#L6)
- [`public GlobalSpotLightBehaviour get_Behaviour()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightClip.cs#L38)
- [`public ClipCaps get_clipCaps()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightClip.cs#L43)
- [`private void set_Behaviour(GlobalSpotLightBehaviour value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightClip.cs#L48)

</details>

<details>
<summary>Sekai.LivePerformance.GlobalSpotLightMixerBehaviour · 6</summary>

- [`private TimelineClip GetClip(double time)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightMixerBehaviour.cs#L11)
- [`public GlobalSpotLightMixerBehaviour()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightMixerBehaviour.cs#L6)
- [`public void Initialize(IEnumerable<TimelineClip> clips, SekaiGlobalSpotLight globalSpotLight)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightMixerBehaviour.cs#L146)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightMixerBehaviour.cs#L152)
- [`public IEnumerable<TimelineClip> get_Clips()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightMixerBehaviour.cs#L208)
- [`private void set_Clips(IEnumerable<TimelineClip> value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightMixerBehaviour.cs#L213)

</details>

<details>
<summary>Sekai.LivePerformance.GlobalSpotLightTrack · 2</summary>

- [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightTrack.cs#L23)
- [`public GlobalSpotLightTrack()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LivePerformance/GlobalSpotLightTrack.cs#L6)

</details>

<details>
<summary>Sekai.MasterDataManager · 4</summary>

- [`public void DeleteCostumeMastersForMysekai()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterDataManager.cs#L161)
- [`public MasterEventBreakTime GetMasterEventBreakTime(int id)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterDataManager.cs#L12964)
- [`public List<MasterEventBreakTimeLiveBoost> GetMasterEventBreakTimeLiveBoosts(int eventBreakTimeId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterDataManager.cs#L13057)
- [`public List<MasterEventBreakTimeMysekaiStamina> GetMasterEventBreakTimeMysekaiStaminas(int eventBreakTimeId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterDataManager.cs#L13121)

</details>

<details>
<summary>Sekai.MasterEventBreakTime · 1</summary>

- [`public MasterEventBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTime.cs#L6)

</details>

<details>
<summary>Sekai.MasterEventBreakTimeLiveBoost · 1</summary>

- [`public MasterEventBreakTimeLiveBoost()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTimeLiveBoost.cs#L6)

</details>

<details>
<summary>Sekai.MasterEventBreakTimeMysekaiStamina · 3</summary>

- [`public MasterEventBreakTimeMysekaiStamina()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTimeMysekaiStamina.cs#L6)
- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTimeMysekaiStamina.cs#L11)
- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterEventBreakTimeMysekaiStamina.cs#L23)

</details>

<details>
<summary>Sekai.Mysekai.BreakTimeLocalIncreaseStack · 7</summary>

- [`public BreakTimeLocalIncreaseStack()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs#L6)
- [`public int get_BaseServerPoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs#L11)
- [`public int get_IncreaseAmount()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs#L16)
- [`public long get_Timestamp()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs#L21)
- [`public void set_BaseServerPoint(int value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs#L26)
- [`public void set_IncreaseAmount(int value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs#L31)
- [`public void set_Timestamp(long value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/BreakTimeLocalIncreaseStack.cs#L36)

</details>

<details>
<summary>Sekai.Mysekai.EventBreakTimeNotificationManager · 7</summary>

- [`public static void Dispose()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs#L11)
- [`public EventBreakTimeNotificationManager()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs#L6)
- [`public static void Initialize()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs#L20)
- [`public void ShowBorderNotification()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs#L35)
- [`public void ShowBreakTimeNotification()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs#L82)
- [`public void ShowNoPointNotificationIfNeeded()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs#L113)
- [`public static EventBreakTimeNotificationManager get_Instance()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/EventBreakTimeNotificationManager.cs#L144)

</details>

<details>
<summary>Sekai.Mysekai.FixtureManager · 1</summary>

- [`public MysekaiUniqueID CreateUniqueId()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/FixtureManager.cs#L279)

</details>

<details>
<summary>Sekai.Mysekai.HarvestPresenter · 2</summary>

- [`private int CalculateBreakTimePointIncrease(StaminaData staminaCost, MysekaiSiteHarvestFixtureType fixtureType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestPresenter.cs#L23)
- [`private bool NeedsShowEventBreakTimeNotification(bool wasUnderMaxBeforeHarvest)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestPresenter.cs#L1257)

</details>

<details>
<summary>Sekai.Mysekai.HarvestService · 5</summary>

- [`public UniTask Execute(PostUserMysekaiHarvestApi postUserMysekaiHarvestApi, CancellationToken cancellationToken, Action onSuccess, Nullable<long> apiStartTimestamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs#L11)
- [`public UniTask Execute(PostUserMysekaiTutorialHarvestApi postUserMysekaiHarvestApi, CancellationToken cancellationToken, Action onSuccess, Nullable<long> apiStartTimestamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs#L34)
- [`private void OnFinishPostMysekaiHarvestAPI(APICore<UserMysekaiHarvestRequest, UserMysekaiHarvestHarvestResponse> apiCore, Action onSuccess, Nullable<long> apiStartTimestamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs#L57)
- [`private void OnFinishPostMysekaiHarvestAPI(APICore<UserMysekaiHarvestRequest, UserMysekaiTutorialHarvestResponse> apiCore, Action onSuccess, Nullable<long> apiStartTimestamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs#L101)
- [`private void UpdateBreakTimeStacksAfterHarvest(int oldCurrentPoint, Nullable<long> apiStartTimestamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs#L145)

</details>

<details>
<summary>Sekai.Mysekai.HarvestUserDataManager · 14</summary>

- [`public void AddBreakTimeLocalIncreaseStack(int increaseAmount, int baseServerPoint)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L55)
- [`public static HarvestUserDataManager GetIfCreated()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L350)
- [`public static int GetLocalBreakPointSafe()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L359)
- [`public int GetLocalBreakTimePointIncrease()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L372)
- [`public int GetServerBreakTimePoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L465)
- [`public int GetUnreflectedBreakTimeIncrease(long serverLastIncreaseAt)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L670)
- [`public void RemoveReflectedBreakTimeStacks(int currentServerPoint, long apiStartTimestamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1193)
- [`public void ResetHarvestInBreakTimeFlag()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1215)
- [`public void ResetLocalBreakTimePointIncrease()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1220)
- [`public void SetHarvestInBreakTime(bool isInBreakTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1263)
- [`public bool WasHarvestInBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1353)
- [`public bool get_HasVisitedHarvestSiteInCurrentSession()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1373)
- [`public static bool get_IsCreated()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1396)
- [`public void set_HasVisitedHarvestSiteInCurrentSession(bool value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUserDataManager.cs#L1426)

</details>

<details>
<summary>Sekai.Mysekai.HarvestUtility · 1</summary>

- [`private static void IfNeedShowBreakTimeNotification(bool wasInBreakTime, int eventPoint)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUtility.cs#L1882)

</details>

<details>
<summary>Sekai.Mysekai.MySekaiCommonNoticeCell · 1</summary>

- [`private void LoadFromAtlas(MySekaiCommonNoticeViewData viewData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MySekaiCommonNoticeCell.cs#L16)

</details>

<details>
<summary>Sekai.Mysekai.MySekaiCommonNoticeViewData · 2</summary>

- [`public string get_AtlasName()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MySekaiCommonNoticeViewData.cs#L11)
- [`public void set_AtlasName(string value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MySekaiCommonNoticeViewData.cs#L51)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiUniqueID · 1</summary>

- [`public Guid get_Guid()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiUniqueID.cs#L107)

</details>

<details>
<summary>Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState · 1</summary>

- [`private void UnloadExistingAssetBundle()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/PlayerAvatarUseTimelineFixtureState.cs#L1072)

</details>

<details>
<summary>Sekai.Mysekai.ScreenLayerMysekaiHarvest · 1</summary>

- [`private void CheckAndNotifyMaxBreakPoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiHarvest.cs#L11)

</details>

<details>
<summary>Sekai.Mysekai.ScreenLayerMysekaiNotice · 2</summary>

- [`public void NoticeEventBreakTimeMaxPoint()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiNotice.cs#L322)
- [`public void NoticeEventBreakTimeReachBorder()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiNotice.cs#L344)

</details>

<details>
<summary>Sekai.Mysekai.Timeline.NPCFixtureTimelineController · 1</summary>

- [`private void UnloadExistingAssetBundle()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L2603)

</details>

<details>
<summary>Sekai.RankLive.Result.ScreenLayerRankLiveResult · 3</summary>

- [`public void SetupEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs#L1118)
- [`public void ShowDialogIfEventBreakPointMaxed()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs#L1307)
- [`public void ShowEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs#L1316)

</details>

<details>
<summary>Sekai.Result.EventResult · 1</summary>

- [`public bool get_IsMaxPointBeforeLive()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/EventResult.cs#L328)

</details>

<details>
<summary>Sekai.Result.ScreenLayerFreeLiveResult · 3</summary>

- [`public void SetupEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerFreeLiveResult.cs#L1191)
- [`public void ShowDialogIfEventBreakPointMaxed()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerFreeLiveResult.cs#L1351)
- [`public void ShowEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerFreeLiveResult.cs#L1371)

</details>

<details>
<summary>Sekai.Result.ScreenLayerMultiLiveResult · 3</summary>

- [`public void SetupEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerMultiLiveResult.cs#L1703)
- [`public void ShowDialogIfEventBreakPointMaxed()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerMultiLiveResult.cs#L1883)
- [`public void ShowEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerMultiLiveResult.cs#L1892)

</details>

<details>
<summary>Sekai.ScreenLayerLiveResultBase · 1</summary>

- [`public void ShowDialogIfEventBreakPointMaxed(bool isMaxPointBeforeLive)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerLiveResultBase.cs#L1235)

</details>

<details>
<summary>Sekai.Service.EventBreakTimeDataService · 3</summary>

- [`public EventBreakTimeDataService()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Service/EventBreakTimeDataService.cs#L6)
- [`public UniTask LoadEventBreakTimeData(CancellationToken ct)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Service/EventBreakTimeDataService.cs#L11)
- [`private void OnFinishedAPI(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Service/EventBreakTimeDataService.cs#L35)

</details>

<details>
<summary>Sekai.UI.BreakRecommendedLiveBoostRecoverConfirmDialog · 2</summary>

- [`public BreakRecommendedLiveBoostRecoverConfirmDialog()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/BreakRecommendedLiveBoostRecoverConfirmDialog.cs#L6)
- [`public void Initialize(int recoverValue)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/BreakRecommendedLiveBoostRecoverConfirmDialog.cs#L11)

</details>

<details>
<summary>Sekai.UI.UIPartsEventBreakTimeGauge · 17</summary>

- [`private void CacheInitialPosition()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L11)
- [`private void ChangeGaugeColor(bool isInBreak)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L47)
- [`private string FormatPercentageText(double value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L81)
- [`public void Hide(bool useAnimation = true)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L98)
- [`private void OnClickGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L115)
- [`private void OnClickInfoButton()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L126)
- [`private void OnDisable()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L155)
- [`private void SetActive(bool isActive, bool useAnimation = true)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L172)
- [`private void SetPositionWithAnimation(RectTransform rectTransform, bool isActive)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L216)
- [`private void SetPositionWithoutAnimation(RectTransform rectTransform, bool isActive)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L243)
- [`public void SetupView(EventBreakTimeGaugeSetupConfig config)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L253)
- [`public void Show(bool useAnimation = true)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L311)
- [`public void ShowBlinkEffect()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L316)
- [`public UIPartsEventBreakTimeGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L6)
- [`public void UpdateBalloonMassage(EventBreakTimeViewData viewData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L331)
- [`private void UpdateBreakRatioText(EventBreakTimeViewData viewData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L383)
- [`public void UpdateView(EventBreakTimeViewData viewData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L423)

</details>

<details>
<summary>Sekai.UserDataManager · 2</summary>

- [`public UserEventBreakTime GetUserEventBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserDataManager.cs#L3923)
- [`public void UpdateUserEventBreakTime(UserEventBreakTime updateData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserDataManager.cs#L10698)

</details>

<details>
<summary>Sekai.UserEventBreakTime · 3</summary>

- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserEventBreakTime.cs#L11)
- [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserEventBreakTime.cs#L64)
- [`public UserEventBreakTime()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserEventBreakTime.cs#L6)

</details>


## Removed methods

<details>
<summary>Sekai.Mysekai.HarvestService · 4</summary>

- [`public UniTask Execute(PostUserMysekaiHarvestApi postUserMysekaiHarvestApi, CancellationToken cancellationToken, Action onSuccess)`](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Mysekai/HarvestService.cs#L11)
- [`public UniTask Execute(PostUserMysekaiTutorialHarvestApi postUserMysekaiHarvestApi, CancellationToken cancellationToken, Action onSuccess)`](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Mysekai/HarvestService.cs#L33)
- [`private void OnFinishPostMysekaiHarvestAPI(APICore<UserMysekaiHarvestRequest, UserMysekaiHarvestHarvestResponse> apiCore)`](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Mysekai/HarvestService.cs#L55)
- [`private void OnFinishPostMysekaiHarvestAPI(APICore<UserMysekaiHarvestRequest, UserMysekaiTutorialHarvestResponse> apiCore)`](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Mysekai/HarvestService.cs#L89)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiUniqueID · 1</summary>

- [`public int get_HashCode()`](https://github.com/middlered/sekay/blob/0be6d195a1d93ecc395a180aef20fab2aa0da206/Sekai/Mysekai/MysekaiUniqueID.cs#L113)

</details>

## Methods with over 20% body-summary change (208)

| Type | Method | Unmatched / total lines | Change |
|---|---|---:|---:|
| [Sekai.AreaExpUnitExpElement](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitExpElement.cs) | [`public AreaExpUnitExpElement()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitExpElement.cs#L6) | 2/2 | 100.00% |
| [Sekai.AreaJewelElement](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaJewelElement.cs) | [`public AreaJewelElement()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaJewelElement.cs#L6) | 2/2 | 100.00% |
| [Sekai.EventMissionCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventMissionCell.cs) | [`public EventMissionCell()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventMissionCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.EventMissionCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventMissionCell.cs) | [`public void SetAllProgress(int currentProgress, int maxProgress)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventMissionCell.cs#L11) | 5/5 | 100.00% |
| [Sekai.HonorMissionCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/HonorMissionCell.cs) | [`public HonorMissionCell()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/HonorMissionCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live2D.Live2DMotionLoader](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DMotionLoader.cs) | [`public Live2DMotionLoader(string keyCode)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DMotionLoader.cs#L6) | 3/3 | 100.00% |
| [Sekai.MultiLiveFinalConfirmationPlayerCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveFinalConfirmationPlayerCell.cs) | [`public MultiLiveFinalConfirmationPlayerCell()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.MusicVideoContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicVideoContent.cs) | [`public MusicVideoContent()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicVideoContent.cs#L6) | 2/2 | 100.00% |
| [Sekai.Mysekai.HarvestCollectItemNoticeViewData](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestCollectItemNoticeViewData.cs) | [`public HarvestCollectItemNoticeViewData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestCollectItemNoticeViewData.cs#L6) | 2/2 | 100.00% |
| [Sekai.Mysekai.MysekaiConvertFurnitureItemSelectState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs#L32) | 7/7 | 100.00% |
| [Sekai.Result.CommonEventResultRewardPanelView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/CommonEventResultRewardPanelView.cs) | [`public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, bool isInBreakTime, MasterEvent masterEvent)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/CommonEventResultRewardPanelView.cs#L11) | 3/3 | 100.00% |
| [Sekai.Result.State.SoloEventResultState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs) | [`public SoloEventResultState(ScreenLayerFreeLiveResult result)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs#L6) | 3/3 | 100.00% |
| [Sekai.Result.State.SoloEventResultState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs#L47) | 3/3 | 100.00% |
| [Sekai.Result.State.SoloExpRewardState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloExpRewardState.cs) | [`public SoloExpRewardState(ScreenLayerFreeLiveResult result)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloExpRewardState.cs#L6) | 3/3 | 100.00% |
| [Sekai.Result.State.SoloItemRewardState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloItemRewardState.cs) | [`public SoloItemRewardState(ScreenLayerFreeLiveResult result)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloItemRewardState.cs#L6) | 3/3 | 100.00% |
| [Sekai.ScreenLayerBondsCharacterSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs#L335) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBondsCharacterSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs#L387) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBondsCharacterSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs) | [`public ScreenLayerBondsCharacterSelect()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCardDetail.cs) | [`public ScreenLayerCardDetail()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCardDetail.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L193) | 2/2 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`protected override void OnExitScene()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L450) | 2/2 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L455) | 2/2 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L460) | 5/5 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L470) | 2/2 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L480) | 2/2 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`public ScreenLayerPracticeItemSelect()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeItemSelect.cs#L485) | 2/2 | 100.00% |
| [Sekai.Streaming.StageStatus](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Streaming/StageStatus.cs) | [`public StageStatus()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Streaming/StageStatus.cs#L6) | 2/2 | 100.00% |
| [Sekai.VirtualLivePenlightColorDialCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightColorDialCell.cs) | [`public VirtualLivePenlightColorDialCell()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightColorDialCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.VirtualLivePenlightSelector](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightSelector.cs) | [`public VirtualLivePenlightSelector()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightSelector.cs#L6) | 2/2 | 100.00% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerMultiLiveResult.cs#L592) | 357/367 | 97.28% |
| [Sekai.Result.ScreenLayerFreeLiveResult](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerFreeLiveResult.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerFreeLiveResult.cs#L63) | 191/201 | 95.02% |
| [Sekai.CrystalShop.CrystalShopContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs) | [`private List<CrystalShopContent.TabCellData> CreateTabCellDataList()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L340) | 288/310 | 92.90% |
| [Sekai.Live2D.Live2DModel](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DModel.cs) | [`public virtual void SetupAdditionalMotion(Live2DMotionLoader motionLoader)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DModel.cs#L903) | 354/388 | 91.24% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalTop](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalTop.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalTop.cs#L135) | 17/19 | 89.47% |
| [Sekai.Mysekai.HUD.MysekaiGridController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs) | [`public void ChangeLayoutType(MysekaiLayoutType layoutType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs#L11) | 15/17 | 88.24% |
| [Sekai.Mysekai.HUD.MysekaiGridController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs) | [`public void SetShow(MysekaiLayoutType layoutType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs#L285) | 15/17 | 88.24% |
| [Sekai.MasterCardEpisodeModel](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterCardEpisodeModel.cs) | [`public CardEpisodePartType get_CardEpisodePartType()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterCardEpisodeModel.cs#L63) | 10/12 | 83.33% |
| [Sekai.Live2D.Live2DModel](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DModel.cs) | [`public virtual void SetupMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DModel.cs#L1243) | 162/204 | 79.41% |
| [Sekai.LiveMissionCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LiveMissionCell.cs) | [`public void Setup(LiveMissionViewDataMap viewDataMap, Action<LiveMissionViewData> OnClickCell, bool hasReleasedMysekaiMission)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/LiveMissionCell.cs#L11) | 83/105 | 79.05% |
| [Sekai.ScreenLayerFreeLiveMusicSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerFreeLiveMusicSelect.cs) | [`private void SwitchViewMode(ScreenLayerFreeLiveMusicSelect.Mode mode, MusicDifficulty musicDifficulty = (MusicDifficulty)5)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerFreeLiveMusicSelect.cs#L881) | 52/66 | 78.79% |
| [Sekai.MusicVideoConfirmContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicVideoConfirmContent.cs) | [`private void OnChangeVocal()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicVideoConfirmContent.cs#L315) | 19/25 | 76.00% |
| [Sekai.Core.Setup3DUtility.SetupLightUtility](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/Setup3DUtility/SetupLightUtility.cs) | [`public static void SetupAndBindLights(SetupType.Setup3DType setupType, MusicVideoData mvData, RuntimeMusicVideoData runtimeMusicVideoData, Dictionary<string, Object> timelineBindingObj, SetupLightUtility.LightCategory[] lightCategories, Transform root, int characterLength = 0, int maxPointLight = 0, int baseStageId = 1)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/Setup3DUtility/SetupLightUtility.cs#L327) | 446/612 | 72.88% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`public void DownloadImageAsTexture2D(ImageDownloadRequestParameter request)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ImageCache/ImageLoaderOnServer.cs#L107) | 49/69 | 71.01% |
| [Sekai.ScreenLayerBondsCharacterSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs#L392) | 29/41 | 70.73% |
| [Sekai.Core.VirtualLive.LiveState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/LiveState.cs) | [`private void BindingAction(List<PlayableDirector> playableDirectors)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/LiveState.cs#L42) | 2741/3881 | 70.63% |
| [Sekai.ScreenLayerMysekaiHarvestSummary](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMysekaiHarvestSummary.cs) | [`private void SetupEventPoint(int point)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMysekaiHarvestSummary.cs#L194) | 27/39 | 69.23% |
| [Sekai.Core.VirtualLive.StageManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/StageManager.cs) | [`private void SetupMCStage(LivePerformanceManager livePerformanceManager, int musicId, StageObject stageObject)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/StageManager.cs#L1034) | 973/1413 | 68.86% |
| [Sekai.Mysekai.HUD.GridPoleController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/GridPoleController.cs) | [`public void Refresh(Grid2DModel model, GridBound fixtureBound, GridBound roomBound)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/GridPoleController.cs#L11) | 30/44 | 68.18% |
| [Sekai.ScreenLayerMultiRoomSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs#L338) | 39/59 | 66.10% |
| [Sekai.ScreenLayerCollectionGachaResaleShopTopPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs) | [`private void OnFilterOK(CollectionGachaResaleShopSortFilterConfig newFilter)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs#L239) | 30/46 | 65.22% |
| [Sekai.Mysekai.FixtureManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/FixtureManager.cs) | [`public void AddFixture(FixtureController obj)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/FixtureManager.cs#L25) | 33/51 | 64.71% |
| [Sekai.Mysekai.HUD.MysekaiGridController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs) | [`private void SetShowLightPole(MysekaiLayoutType layoutType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs#L326) | 22/34 | 64.71% |
| [Sekai.Live.FlickNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FlickNote.cs) | [`protected override void set_State(NoteState value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FlickNote.cs#L454) | 18/28 | 64.29% |
| [Sekai.Live.FrictionFlickNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionFlickNote.cs) | [`protected override void set_State(NoteState value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionFlickNote.cs#L396) | 18/28 | 64.29% |
| [Sekai.Live.FrictionNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionNote.cs) | [`protected override void set_State(NoteState value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionNote.cs#L162) | 18/28 | 64.29% |
| [Sekai.MusicMyListLayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs) | [`private void OnCallBackPatchMusicMyList(APICore<EmptyRequest, PatchUserMusicMyListResponse> apiCore)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs#L333) | 28/44 | 63.64% |
| [Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs) | [`private void HideAll()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs#L132) | 14/22 | 63.64% |
| [Sekai.ScreenLayerMultiRoomSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs) | [`protected override void OnJoinRoom()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs#L401) | 52/82 | 63.41% |
| [Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectDetailView.cs) | [`private void SetupObtainedResource()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectDetailView.cs#L368) | 106/168 | 63.10% |
| [Sekai.ScreenLayerBondsCharacterSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs) | [`private void UpdateMessageText()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBondsCharacterSelect.cs#L673) | 72/118 | 61.02% |
| [Sekai.Live.GuideNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/GuideNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/GuideNote.cs#L26) | 126/208 | 60.58% |
| [Sekai.Result.State.SoloScoreSummaryState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloScoreSummaryState.cs) | [`public SoloScoreSummaryState(ScreenLayerFreeLiveResult result)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloScoreSummaryState.cs#L6) | 3/5 | 60.00% |
| [Sekai.Streaming.StatusData](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Streaming/StatusData.cs) | [`public void AddStageStatus(StageStatus src, long timeStamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Streaming/StatusData.cs#L223) | 39/65 | 60.00% |
| [Sekai.Mysekai.Timeline.PlayerFixtureTimelineView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/PlayerFixtureTimelineView.cs) | [`public bool IsLoopStarted()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/PlayerFixtureTimelineView.cs#L1526) | 105/177 | 59.32% |
| [Sekai.Live.FrictionHideLongNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionHideLongNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionHideLongNote.cs#L21) | 152/260 | 58.46% |
| [Sekai.Result.State.SoloEventResultState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs) | [`public override void OnEnter()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs#L11) | 25/43 | 58.14% |
| [Sekai.Mysekai.MysekaiConvertFixtureSlotView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFixtureSlotView.cs) | [`public void Setup(int slotId, IMysekaiConvertItemModel convertItemModel)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFixtureSlotView.cs#L66) | 11/19 | 57.89% |
| [Sekai.Mysekai.UIPartsMysekaiConvertItem](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/UIPartsMysekaiConvertItem.cs) | [`private void SetupThumbnail(IMysekaiConvertItemModel convertItemModel)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/UIPartsMysekaiConvertItem.cs#L85) | 49/85 | 57.65% |
| [Sekai.Mysekai.Timeline.PlayerFixtureTimelineView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/PlayerFixtureTimelineView.cs) | [`public void ChangeLoopFlag(bool state)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/PlayerFixtureTimelineView.cs#L973) | 129/225 | 57.33% |
| [Sekai.Live.FrictionLongNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionLongNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionLongNote.cs#L21) | 152/268 | 56.72% |
| [Sekai.ScreenLayerMysekaiHarvestSummary](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMysekaiHarvestSummary.cs) | [`private void SetupEventBadge(int eventId, int badge)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMysekaiHarvestSummary.cs#L138) | 39/69 | 56.52% |
| [Sekai.PlayerFrameCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/PlayerFrameCell.cs) | [`public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type = (PlayerFrameModel.PlayerFrameCellType)1)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/PlayerFrameCell.cs#L182) | 106/188 | 56.38% |
| [Sekai.Live.LongNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/LongNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/LongNote.cs#L205) | 140/250 | 56.00% |
| [Sekai.MusicMyListLayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs) | [`private void InitializeFilterConfig()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs#L118) | 58/104 | 55.77% |
| [Sekai.CrystalShop.CrystalShopContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs) | [`private void InitializeReadHistory()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/CrystalShopContent.cs#L1042) | 20/36 | 55.56% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs) | [`public void SetSortFilterType(MusicSelectSortFilterData sortFilterData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs#L126) | 10/18 | 55.56% |
| [Sekai.MusicMyListLayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs) | [`private void SaveSortFilterConfig()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs#L855) | 15/27 | 55.56% |
| [Sekai.Mysekai.FixtureManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/FixtureManager.cs) | [`public void RemoveFixture(FixtureController obj)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/FixtureManager.cs#L1640) | 35/63 | 55.56% |
| [Sekai.ScreenLayerBonds](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBonds.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBonds.cs#L11) | 30/54 | 55.56% |
| [Sekai.Result.EventResultRewardPanelViewBase](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/EventResultRewardPanelViewBase.cs) | [`protected void SetupInternal(int getPoint, int totalPoint, int getBadge, int totalBadge, bool isInBreakTime, MasterEvent masterEvent, Nullable<int> gameCharacterId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/EventResultRewardPanelViewBase.cs#L249) | 56/102 | 54.90% |
| [Sekai.ScreenLayerGachaResult](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerGachaResult.cs) | [`private void SetupExchangeHeader(MasterGacha masterGacha, MasterGachaBehavior viewBehavior)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerGachaResult.cs#L1585) | 108/198 | 54.55% |
| [Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/PlayerAvatarUseTimelineFixtureState.cs) | [`private void PlayFixtureTimelineFinally()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/PlayerAvatarUseTimelineFixtureState.cs#L494) | 112/206 | 54.37% |
| [Sekai.Mysekai.MysekaiConvertFurnitureItemSelectState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs#L43) | 7/13 | 53.85% |
| [Sekai.Mysekai.MysekaiConvertFurnitureSlotStatusState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs#L143) | 7/13 | 53.85% |
| [Sekai.Live.ConnectionNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/ConnectionNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/ConnectionNote.cs#L34) | 72/134 | 53.73% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs) | [`private void RegisterArraivalEvent(int arrivaiHour, int arrivaiMinute)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs#L2171) | 30/56 | 53.57% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs) | [`private void ArrivalActionSetPlanTime(int mapClockHour, int mapClockMinute)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs#L175) | 29/55 | 52.73% |
| [Sekai.Mysekai.HarvestUtility](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUtility.cs) | [`public static void ShowHarvestPointSummary()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestUtility.cs#L2121) | 90/172 | 52.33% |
| [Sekai.ScreenLayerCollectionGachaResaleShopTopView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCollectionGachaResaleShopTopView.cs) | [`public void Setup(ScreenLayerCollectionGachaResaleShopTopModel model, Action<UIPartsLeftTabListCellBase.ViewData> onSelectTab, Action<ListViewItem, int> onCreateCell, Action<SortOrderBy> onChangeSortOrderBy, Action onClickFilter)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCollectionGachaResaleShopTopView.cs#L11) | 64/124 | 51.61% |
| [Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs#L80) | 25/49 | 51.02% |
| [Sekai.ScreenLayerMultiRoomSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs) | [`private void EnterPrivateRoom()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs#L192) | 70/138 | 50.72% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs) | [`protected override void UpdateSelectedDataDisplay(MusicItemData data)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs#L254) | 6/12 | 50.00% |
| [Sekai.Mysekai.HUD.MysekaiGridController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs) | [`public void UpdateLightPole(LayoutEditEventData data)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs#L442) | 12/24 | 50.00% |
| [Sekai.PlayerFrameListCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/PlayerFrameListCell.cs) | [`public void Setup(PlayerFrameModel model, PlayerFrameListCell.PlayerFrameListCellType type)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/PlayerFrameListCell.cs#L53) | 115/235 | 48.94% |
| [Sekai.ScreenLayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayer.cs) | [`private IScreenInOutAnim CreateAlphaAnimation(float start, float target, bool includeChild)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayer.cs#L44) | 15/31 | 48.39% |
| [Sekai.Mysekai.MysekaiSiteView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiSiteView.cs) | [`public void SetupRoom()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiSiteView.cs#L1012) | 13/27 | 48.15% |
| [Sekai.MasterDataManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterDataManager.cs) | [`public MasterCostume3D GetMasterCostume3D(int costume3dId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterDataManager.cs#L11602) | 45/95 | 47.37% |
| [Sekai.SuiteMaster](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/SuiteMaster.cs) | [`public void SetMasterDataResponseIfNeeded(SuiteMaster cacheMaster)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/SuiteMaster.cs#L11) | 2126/4576 | 46.46% |
| [Sekai.Mysekai.MysekaiConvertFurnitureItemSelectState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs#L13) | 5/11 | 45.45% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs) | [`private void OnFinishLoadBackground(AssetBundleLoader loader, float duration)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs#L4775) | 166/366 | 45.36% |
| [Sekai.Mysekai.TileDataDictionary](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/TileDataDictionary.cs) | [`public void RemoveTileData(MysekaiUniqueID uniqueID, GridBound bound)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/TileDataDictionary.cs#L813) | 80/178 | 44.94% |
| [Sekai.Live.FrictionHideNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionHideNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionHideNote.cs#L12) | 43/97 | 44.33% |
| [Sekai.Live.FrictionNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionNote.cs#L12) | 43/97 | 44.33% |
| [Sekai.ScreenLayerCharacterSelectBase](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCharacterSelectBase.cs) | [`protected void CreateTab()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCharacterSelectBase.cs#L360) | 60/136 | 44.12% |
| [Sekai.Mysekai.Timeline.NPCFixtureTimelineController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L453) | 44/100 | 44.00% |
| [Sekai.MusicMyListLayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs) | [`private void OnFilterOK()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListLayer.cs#L691) | 36/82 | 43.90% |
| [Sekai.ScreenLayerCollectionGachaResaleShopTopPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs) | [`private void OnSelectTab(UIPartsLeftTabListCellBase.ViewData viewData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs#L273) | 28/64 | 43.75% |
| [Sekai.EffectPool](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EffectPool.cs) | [`public void Setup(GameObject prefab, int poolCount)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EffectPool.cs#L11) | 43/99 | 43.43% |
| [Sekai.Mysekai.HarvestService](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs) | [`private void UpdateHarvestUser(SuiteUser updatedResources, List<UserResource> playerRankRewards, Nullable<long> apiStartTimestamp)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestService.cs#L194) | 23/53 | 43.40% |
| [Sekai.MasterCard](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterCard.cs) | [`private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterCard.cs#L11) | 168/388 | 43.30% |
| [Sekai.Live.FlickNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FlickNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FlickNote.cs#L85) | 12/28 | 42.86% |
| [Sekai.Core.VirtualLive.MCTimelineStateBase](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/MCTimelineStateBase.cs) | [`public virtual void Uninit(bool exit = false)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/MCTimelineStateBase.cs#L369) | 48/116 | 41.38% |
| [Sekai.Mysekai.MysekaiConvertFixtureSlotView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFixtureSlotView.cs) | [`public void SetupEmpty(int slotId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFixtureSlotView.cs#L77) | 7/17 | 41.18% |
| [Sekai.Mysekai.MysekaiConvertFurnitureItemSelectState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs) | [`private void SetupItemSelectView()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureItemSelectState.cs#L73) | 7/17 | 41.18% |
| [Sekai.Core.VirtualLive.MCState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/MCState.cs) | [`public void Uninit(bool exit = false)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/MCState.cs#L1486) | 44/110 | 40.00% |
| [Sekai.Mysekai.HarvestPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestPresenter.cs) | [`private void OnAnimationEvent(MysekaiEventDataBase mysekaiEventDataBase)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestPresenter.cs#L1339) | 95/239 | 39.75% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs) | [`protected override void CreateItemDataList(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs#L45) | 26/66 | 39.39% |
| [Sekai.Live.FrictionFlickNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionFlickNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/FrictionFlickNote.cs#L85) | 14/36 | 38.89% |
| [Sekai.Mysekai.MysekaiConvertFixtureSlotView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFixtureSlotView.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFixtureSlotView.cs#L11) | 5/13 | 38.46% |
| [Sekai.Mysekai.MysekaiConvertFurnitureSlotStatusState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs#L23) | 21/55 | 38.18% |
| [Sekai.ScreenLayerPracticeCardSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeCardSelect.cs) | [`private void SetTabList()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerPracticeCardSelect.cs#L911) | 58/154 | 37.66% |
| [Sekai.Mysekai.HUD.MysekaiGridController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs) | [`public void FillHidedFixtureGrid(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs#L72) | 6/16 | 37.50% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs) | [`protected override void UpdateHighlightedCellData(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MusicMyListContent.cs#L156) | 61/163 | 37.42% |
| [Sekai.Mysekai.HarvestSiteResourceManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestSiteResourceManager.cs) | [`public UniTask Preload(CancellationToken ct)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestSiteResourceManager.cs#L60) | 13/35 | 37.14% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`private void OnError(ImageDownloadRequestParameter request, UnityWebRequestClient client)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ImageCache/ImageLoaderOnServer.cs#L143) | 41/111 | 36.94% |
| [Sekai.MasterMusicVocalModel](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterMusicVocalModel.cs) | [`private string GetVocalInfoStr()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MasterMusicVocalModel.cs#L175) | 175/475 | 36.84% |
| [Sekai.ScreenLayerMultiLiveMusicShuffle](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiLiveMusicShuffle.cs) | [`private IEnumerator Shuffle()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiLiveMusicShuffle.cs#L1332) | 7/19 | 36.84% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`protected IEnumerator Rejoin()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L547) | 7/19 | 36.84% |
| [Sekai.TalkWindow](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TalkWindow.cs) | [`private IEnumerator ShowWords(bool startFirst = true)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TalkWindow.cs#L785) | 7/19 | 36.84% |
| [Sekai.Mysekai.MysekaiMenuUIContent](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiMenuUIContent.cs) | [`public void Setup(MysekaiMenuUIContent.ContentData contentData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiMenuUIContent.cs#L795) | 65/179 | 36.31% |
| [Sekai.CrystalShop.Data.MysekaiFixtureShopItemData](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/Data/MysekaiFixtureShopItemData.cs) | [`private static List<UserShopItemData> FilterFixtureItems(IEnumerable<UserShopItemData> allItems)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CrystalShop/Data/MysekaiFixtureShopItemData.cs#L537) | 106/298 | 35.57% |
| [Sekai.Core.VirtualLive.FarAvatarGroup](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/FarAvatarGroup.cs) | [`public Transform Relayout(Vector3 position, Vector3 centerPosition, int index)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/FarAvatarGroup.cs#L583) | 86/244 | 35.25% |
| [Sekai.Live.HiddenConnectionNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/HiddenConnectionNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/HiddenConnectionNote.cs#L34) | 18/52 | 34.62% |
| [Sekai.ScreenLayerMultiRoomSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs) | [`protected override void OnMatchingFailed(ErrorReason errorReason)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiRoomSelect.cs#L443) | 32/94 | 34.04% |
| [Sekai.AreaExpUnitCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitCell.cs) | [`private IEnumerator AbsoluteExpCore(Action onFinished)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitCell.cs#L11) | 7/21 | 33.33% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`public ImageLoaderOnServer(string assetName, IRegisterHandler register)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ImageCache/ImageLoaderOnServer.cs#L16) | 2/6 | 33.33% |
| [Sekai.RecollectionGachaWishListCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs) | [`public void SetObtainedLabel(bool active)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs#L29) | 3/9 | 33.33% |
| [Sekai.RecollectionGachaWishListCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs) | [`public void SetSelectedLabel(bool active)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs#L39) | 3/9 | 33.33% |
| [Sekai.RecollectionGachaWishListCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs) | [`public void SetSelecting(bool active)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs#L49) | 3/9 | 33.33% |
| [Sekai.RecollectionGachaWishListCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs) | [`public void SetThumbnailCover(bool active)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/RecollectionGachaWishListCell.cs#L59) | 3/9 | 33.33% |
| [Sekai.ResourceBoxDetail](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ResourceBoxDetail.cs) | [`public void CostumeSetup()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ResourceBoxDetail.cs#L11) | 15/45 | 33.33% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs) | [`private IEnumerator CharacterMoveToCoroutine(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, Action onFinished)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs#L885) | 7/21 | 33.33% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs) | [`private IEnumerator CreateFirstLayoutCoroutine(Action onFinished)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs#L1423) | 7/21 | 33.33% |
| [Sekai.ScreenLayerMultiLiveMusicShuffle](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiLiveMusicShuffle.cs) | [`private IEnumerator PlayerSelectMusic(string userId, int musicId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMultiLiveMusicShuffle.cs#L1030) | 7/21 | 33.33% |
| [Sekai.EventMissionCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventMissionCell.cs) | [`public void Setup(EventMissionCellViewData viewData)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/EventMissionCell.cs#L16) | 24/74 | 32.43% |
| [Sekai.CachedMaserDataAll](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CachedMaserDataAll.cs) | [`public void Create(SuiteMaster masterDataAll)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/CachedMaserDataAll.cs#L50) | 4801/15039 | 31.92% |
| [Sekai.Mysekai.HarvestSiteResourceManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestSiteResourceManager.cs) | [`public UniTask TryLoad(int siteId, CancellationToken ct)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HarvestSiteResourceManager.cs#L83) | 9/29 | 31.03% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs) | [`public IEnumerator LoadActionSetAndCharacters(Action onError, Dictionary<string, CharacterCacheData> characterCacheMap, HashSet<string> destroyMobNames)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs#L854) | 7/23 | 30.43% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs) | [`public IEnumerator LoadActionSetAndCharactersAsync(Action onError, Dictionary<string, CharacterCacheData> characterCacheMap, HashSet<string> destroyMobNames)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs#L869) | 7/23 | 30.43% |
| [Sekai.Core.VirtualLive.MusicVideoManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/MusicVideoManager.cs) | [`public void Load()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Core/VirtualLive/MusicVideoManager.cs#L1626) | 163/537 | 30.35% |
| [Sekai.Mysekai.MysekaiSiteView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiSiteView.cs) | [`public IEnumerable<FixtureController> GetFixturesWithoutByType(MysekaiFixtureHandleType type)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiSiteView.cs#L467) | 6/20 | 30.00% |
| [Sekai.ScreenLayerMission](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMission.cs) | [`private void CheckData()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerMission.cs#L87) | 215/717 | 29.99% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs) | [`private void AppearCharacter(int characterId, ScenarioCharacterLayout.Side appearSide, float offsetX, Action onFinished)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs#L189) | 23/77 | 29.87% |
| [Sekai.Live.LongNote](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/LongNote.cs) | [`protected override void set_State(NoteState value)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live/LongNote.cs#L1039) | 16/54 | 29.63% |
| [Sekai.Mysekai.HUD.MysekaiGridController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs) | [`public void SetFocus(SiteLayoutEditor siteLayoutEditor, MysekaiLayoutType layoutType, bool canPlaceFixture)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs#L197) | 5/17 | 29.41% |
| [Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs) | [`public UniTask HidePhotoSaveAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs#L143) | 8/28 | 28.57% |
| [Sekai.VirtualLivePenlightSelector](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightSelector.cs) | [`public void OpenUnitSelector(bool isClickedUnitButton = false)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightSelector.cs#L1283) | 94/332 | 28.31% |
| [Sekai.MultiLiveFinalConfirmationPlayerCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveFinalConfirmationPlayerCell.cs) | [`public override void SetupReady(bool isReady)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L187) | 6/22 | 27.27% |
| [Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs) | [`private void OnPhotoShot(Texture2D texture)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs#L259) | 3/11 | 27.27% |
| [Sekai.UI.BoostRecoveryDialog](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/BoostRecoveryDialog.cs) | [`private void OnClickOk()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UI/BoostRecoveryDialog.cs#L442) | 54/200 | 27.00% |
| [Sekai.MultiLiveFinalConfirmationPlayerCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveFinalConfirmationPlayerCell.cs) | [`public override void ShowReady()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L227) | 8/30 | 26.67% |
| [Sekai.Mysekai.HomeSiteController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HomeSiteController.cs) | [`public UniTask ExecuteNPCRandomFixtureAction()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HomeSiteController.cs#L204) | 8/30 | 26.67% |
| [Sekai.Mysekai.MysekaiBGMRecordPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs) | [`public UniTask SlideInAsync()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs#L175) | 8/30 | 26.67% |
| [Sekai.AreaExpUnitCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitCell.cs) | [`private IEnumerator AnimateGauge()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitCell.cs#L42) | 5/19 | 26.32% |
| [Sekai.ModelRenderStudioBase](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ModelRenderStudioBase.cs) | [`protected virtual IEnumerator UnloadModel()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ModelRenderStudioBase.cs#L259) | 5/19 | 26.32% |
| [Sekai.ModelRenderStudioBase](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ModelRenderStudioBase.cs) | [`public virtual IEnumerator Destroy()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ModelRenderStudioBase.cs#L68) | 5/19 | 26.32% |
| [Sekai.Mysekai.HUD.MysekaiGridController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs) | [`public void SetHide()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridController.cs#L269) | 5/19 | 26.32% |
| [Sekai.Mysekai.MysekaiUniqueID](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiUniqueID.cs) | [`static MysekaiUniqueID()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiUniqueID.cs#L6) | 5/19 | 26.32% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private IEnumerator ShowResultLoadingMessage()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/ScreenLayerMultiLiveResult.cs#L1903) | 5/19 | 26.32% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs) | [`public void CharacterMoveTo(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, Action onFinished)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs#L868) | 5/19 | 26.32% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs) | [`public void CreateFirstLayout(Action onFinished)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs#L1406) | 5/19 | 26.32% |
| [Sekai.ScreenLayerBonds](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBonds.cs) | [`private IEnumerator SetupLive2DAsync(int mainId, int partnerId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerBonds.cs#L431) | 5/19 | 26.32% |
| [Sekai.Mysekai.JoinMysekaiActionState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/JoinMysekaiActionState.cs) | [`public UniTask OnJoinMysekaiActionCore(CancellationToken token)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/JoinMysekaiActionState.cs#L186) | 6/24 | 25.00% |
| [Sekai.TapEffectView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TapEffectView.cs) | [`private void Connection()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TapEffectView.cs#L66) | 11/45 | 24.44% |
| [Sekai.TapEffectView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TapEffectView.cs) | [`private void Friction()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TapEffectView.cs#L479) | 11/45 | 24.44% |
| [Sekai.ScreenLayerFreeLiveMusicSelect](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerFreeLiveMusicSelect.cs) | [`private void SetupCellPhone()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerFreeLiveMusicSelect.cs#L778) | 25/103 | 24.27% |
| [Sekai.MultiLiveResultMemberScoreDetailPlayerCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs) | [`private void FriendButtonProcessAsync(long targetUserId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs#L22) | 7/29 | 24.14% |
| [Sekai.Mysekai.MysekaiConvertFurniturePresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurniturePresenter.cs) | [`private void OnSelectedSlot(MysekaiConvertFurnitureSlotModel slotModel)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurniturePresenter.cs#L367) | 17/71 | 23.94% |
| [Sekai.AreaExpUnitCell](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitCell.cs) | [`private IEnumerator PlayCore(Action onFinished)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/AreaExpUnitCell.cs#L206) | 5/21 | 23.81% |
| [Sekai.Live2D.Live2DMotionLoader](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DMotionLoader.cs) | [`public IEnumerator LoadAssetBundleSimpleAsync(string assetBundleName)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DMotionLoader.cs#L307) | 5/21 | 23.81% |
| [Sekai.Live2D.Live2DMotionLoader](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DMotionLoader.cs) | [`public IEnumerator LoadResourceAsync(string resourcePath)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Live2D/Live2DMotionLoader.cs#L402) | 5/21 | 23.81% |
| [Sekai.Mysekai.HUD.MysekaiGridManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridManager.cs) | [`public void OnReceivedLayoutEdit(MysekaiEventDataBase obj)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/HUD/MysekaiGridManager.cs#L350) | 10/42 | 23.81% |
| [Sekai.Mysekai.MysekaiConvertFurnitureSlotStatusState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs) | [`public UniTask PlayConvertStartAsync(int slotId)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs#L175) | 5/21 | 23.81% |
| [Sekai.Mysekai.MysekaiConvertFurnitureSlotStatusState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs) | [`public UniTask PlayShortenAsync(int slotId, float currentProgress)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs#L191) | 5/21 | 23.81% |
| [Sekai.Mysekai.MysekaiConvertFurnitureSlotStatusState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs) | [`public UniTask PlaySlotReceiveAsync(int slotId, float fromProgress, float toProgress)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurnitureSlotStatusState.cs#L207) | 5/21 | 23.81% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerHome.cs) | [`private IEnumerator ChangeScreen(MenuScreenType targetScreenType, object commonValue)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScreenLayerHome.cs#L307) | 5/21 | 23.81% |
| [Sekai.TalkWindow](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TalkWindow.cs) | [`private void PlayWords(bool startFirst = true)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TalkWindow.cs#L435) | 5/21 | 23.81% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs) | [`public void PlayPlan(int areaId, int mapStartHour, int mapStartMinute, ActionSetController.ActionSetPlanPlayMode planPlayMode)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ActionSetController.cs#L1009) | 452/1914 | 23.62% |
| [Sekai.Mysekai.MysekaiBGMRecordPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs) | [`public UniTask PlayRecordAsync(CancellationToken token)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs#L79) | 8/34 | 23.53% |
| [Sekai.Mysekai.MysekaiBGMRecordPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs) | [`public UniTask SlideOutAsync(CancellationToken token)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs#L196) | 8/34 | 23.53% |
| [Sekai.Mysekai.MysekaiBGMRecordPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs) | [`public UniTask StopRecordAsync(CancellationToken token)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiBGMRecordPlayer.cs#L219) | 8/34 | 23.53% |
| [Sekai.Mysekai.SceneMysekai](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/SceneMysekai.cs) | [`private void Dispose()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/SceneMysekai.cs#L105) | 42/180 | 23.33% |
| [Sekai.Result.State.SoloEventResultState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs) | [`protected override UniTaskVoid OnFinishStartAnimationAsync()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloEventResultState.cs#L52) | 9/39 | 23.08% |
| [Sekai.Mysekai.Timeline.NPCFixtureTimelineController](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs) | [`public UniTask SetupWithoutNPCAsync(string timelineAssetBundleName, string timelineFileName, FixtureController fixture, Action onEndCallback, CancellationToken ct)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L2546) | 10/44 | 22.73% |
| [Sekai.Mysekai.MysekaiConvertFurniturePresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurniturePresenter.cs) | [`private UniTask ConvertStartProcessAsync(int convertSlotId, IMysekaiConvertItemModel convertItemModel)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurniturePresenter.cs#L256) | 7/31 | 22.58% |
| [Sekai.Mysekai.MysekaiSelectFrameView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiSelectFrameView.cs) | [`public UniTask SetupAsync(AssetBundleLoader assetBundleLoader, Action<int, string> onSavePhoto)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiSelectFrameView.cs#L293) | 7/31 | 22.58% |
| [Sekai.Result.State.SoloItemRewardState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloItemRewardState.cs) | [`protected override UniTaskVoid OnFinishStartAnimationAsync()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloItemRewardState.cs#L51) | 7/31 | 22.58% |
| [Sekai.Result.State.SoloExpRewardState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloExpRewardState.cs) | [`protected override UniTaskVoid OnFinishStartAnimationAsync()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloExpRewardState.cs#L44) | 8/36 | 22.22% |
| [Sekai.Result.State.SoloScoreSummaryState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloScoreSummaryState.cs) | [`protected override UniTaskVoid OnFinishStartAnimationAsync()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloScoreSummaryState.cs#L58) | 5/23 | 21.74% |
| [Sekai.VirtualLivePenlightSelector](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightSelector.cs) | [`protected override void RefreshList()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/VirtualLivePenlightSelector.cs#L1557) | 5/23 | 21.74% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs) | [`private ScenarioCharacterTransformData GetScenarioCharacterTransformData(ScenarioCharacterLayout.Side side, float offsetX)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/ScenarioPlayer.cs#L1943) | 13/61 | 21.31% |
| [Sekai.Mysekai.MysekaiConvertFurniturePresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurniturePresenter.cs) | [`private UniTask ShortenSlotProcessAsync(MysekaiConvertFurnitureSlotModel slotModel)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/MysekaiConvertFurniturePresenter.cs#L588) | 7/33 | 21.21% |
| [Sekai.Mysekai.ScreenLayerMysekaiPhotoShotPresenter](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs) | [`public UniTask InitializeAsync(Action<int> onSelectAvatarMotion, Action onShowSelectPhotoEffectDialog, Action<float> onAdjustDof, Action<int, string> onSavePhoto)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Mysekai/ScreenLayerMysekaiPhotoShotPresenter.cs#L162) | 7/33 | 21.21% |
| [Sekai.FriendInvitingNoticeState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/FriendInvitingNoticeState.cs) | [`private void OnRequestApproveOrRejectAnime(CancellationToken cancelToken, int index, bool approve, bool viewOnly = false)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/FriendInvitingNoticeState.cs#L290) | 15/71 | 21.13% |
| [Sekai.Result.State.SoloScoreDetailState](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloScoreDetailState.cs) | [`protected override UniTaskVoid OnFinishStartAnimationAsync()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/Result/State/SoloScoreDetailState.cs#L47) | 8/38 | 21.05% |
| [Sekai.TapEffectView](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TapEffectView.cs) | [`private void FlickSlash()`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/TapEffectView.cs#L442) | 11/53 | 20.75% |
| [Sekai.UserDataManager](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserDataManager.cs) | [`public void UpdateAll(SuiteUser updateData, bool isMysekaiForceReloadEnabled = true)`](https://github.com/middlered/sekay/blob/fb94bb96a1368fe5be3752af27cafefdd6c5040e/Sekai/UserDataManager.cs#L6020) | 259/1293 | 20.03% |
