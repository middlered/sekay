# Sekai iOS 6.7.0 → 6.8.1

| Scope | Added | Removed |
|---|---:|---:|
| Namespaces | 0 | 0 |
| Types | 33 | 0 |
| Methods | 417 | 8 |

## Added namespaces

None.

## Removed namespaces

None.

## Added types

- [Sekai.Api.PostUserPlayerFramePartsLayoutApi](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Api/PostUserPlayerFramePartsLayoutApi.cs)
- [Sekai.ApiData.MasterAreaDecoration](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterAreaDecoration.cs)
- [Sekai.ApiData.MasterEventShuffleUnitBonus](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterEventShuffleUnitBonus.cs)
- [Sekai.ApiData.MasterMusicCategory](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterMusicCategory.cs)
- [Sekai.ApiData.MasterPlayerFramePart](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterPlayerFramePart.cs)
- [Sekai.ApiData.PlayerFramePartsLayoutItem](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/PlayerFramePartsLayoutItem.cs)
- [Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/UserPlayerFrameEditPartsLayoutRequest.cs)
- [Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/UserPlayerFrameEditPartsLayoutResponse.cs)
- [Sekai.AreaDecorationCacheData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs)
- [Sekai.AreaDecorationController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs)
- [Sekai.AreaObjectAreaDecoration](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs)
- [Sekai.AreaObjectAreaDecorationView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs)
- [Sekai.Dialog.PlayerFrameColorConfirmDialog](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmDialog.cs)
- [Sekai.Dialog.PlayerFrameColorConfirmPartItem](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmPartItem.cs)
- [Sekai.MVCacheEntry](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheEntry.cs)
- [Sekai.MVSaveSettingUtility.MVCacheKey](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.MVCacheKey.cs)
- [Sekai.PlayerFrameColorPaletteCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameColorPaletteCell.cs)
- [Sekai.PlayerFrameCombination6PartsView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs)
- [Sekai.PlayerFrameCombinationLoader](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombinationLoader.cs)
- [Sekai.PlayerFrameSelectedPartsView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsView.cs)
- [Sekai.PlayerFrameSelectedPartsVisibleItem](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsVisibleItem.cs)
- [Sekai.PlayerFrameSinglePartsView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs)
- [Sekai.PlayerFrameUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameUtility.cs)
- [Sekai.ScreenLayerAnotherVocalShop.BootArg](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAnotherVocalShop.BootArg.cs)
- [Sekai.ScreenLayerPlayerFrameColorSetting.BootArg](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.BootArg.cs)
- [Sekai.ScreenLayerPlayerFrameColorSetting](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs)
- [Sekai.ScreenLayerPlayerFrameColorSettingModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs)
- [Sekai.ScreenLayerPlayerFrameColorSettingPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs)
- [Sekai.ScreenLayerPlayerFrameColorSettingView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs)
- [Sekai.Service.PostUserPlayerFramePartsLayoutService](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/PostUserPlayerFramePartsLayoutService.cs)
- [Sekai.UI.UIPartsUnitIcon.UnitSetting](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsUnitIcon.UnitSetting.cs)
- [Sekai.UI.UIPartsUnitIcon](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsUnitIcon.cs)
- [Sekai.UI.UIPartsWorldBloomEventBonusTargetSwitchGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs)

## Removed types

None.

## Method signature changes (48 candidates)

[Sekai.ChangeVocalCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalCell.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ChangeVocalCell.cs#L250) <code>public Action get_OnTransition()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalCell.cs#L279) <code>public Action<mark>&lt;int&gt;</mark> get_OnTransition()</code>

[Sekai.ChangeVocalCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalCell.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ChangeVocalCell.cs#L269) <code>public void set_OnTransition(Action value)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalCell.cs#L298) <code>public void set_OnTransition(Action<mark>&lt;int&gt;</mark> value)</code>

[Sekai.ChangeVocalSubWindowDialog](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ChangeVocalSubWindowDialog.cs#L246) <code>private void OnTransition()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs#L272) <code>private void OnTransition(<mark>int musicVocalId</mark>)</code>

[Sekai.ChangeVocalSubWindowDialog](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ChangeVocalSubWindowDialog.cs#L266) <code>public void Setup(int musicId, int vocalId, bool isSelectOnly = false, Action onApplyVocal)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs#L297) <code>public void Setup(int musicId, int vocalId, bool isSelectOnly = false, Action onApplyVocal<mark>, Func&lt;MasterMusicVocalModel, bool&gt; vocalFilter</mark>)</code>

[Sekai.Core.Live.ActiveSkill](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/ActiveSkill.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Core/Live/ActiveSkill.cs#L6) <code>public ActiveSkill(BaseSkillEffect skillEffect, float time)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/ActiveSkill.cs#L6) <code>public ActiveSkill(BaseSkillEffect skillEffect, float time<mark>, int skillGroupId</mark>)</code>

[Sekai.Core.Live.NullSkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/NullSkillLogic.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Core/Live/NullSkillLogic.cs#L11) <code>protected override void ActivateSkill(BaseSkillEffect skillEffect, float time)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/NullSkillLogic.cs#L11) <code>protected override void ActivateSkill(BaseSkillEffect skillEffect, float time<mark>, int skillGroupId</mark>)</code>

[Sekai.Core.Live.SkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Core/Live/SkillLogic.cs#L11) <code>protected virtual void ActivateSkill(BaseSkillEffect skillEffect, float time)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs#L22) <code>protected virtual void ActivateSkill(BaseSkillEffect skillEffect, float time<mark>, int skillGroupId</mark>)</code>

[Sekai.DialogUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/DialogUtility.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/DialogUtility.cs#L181) <code>public static void ShowCommon1ButtonDialog(string messageBodyKey, string okButtonLabelKey = &quot;WORD_OK&quot;, Action onClickOK)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/DialogUtility.cs#L181) <code>public static void ShowCommon1ButtonDialog(string messageBodyKey, string okButtonLabelKey = &quot;WORD_OK&quot;, Action onClickOK<mark>, DialogSize dialogSize = (DialogSize</mark>)<mark>3)</mark></code>

[Sekai.DialogUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/DialogUtility.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/DialogUtility.cs#L208) <code>public static void ShowCommon2ButtonDialog(string messageBodyKey, string okButtonLabelKey = &quot;WORD_OK&quot;, string cancelButtonLabelKey = &quot;WORD_CANCEL&quot;, Action onClickOk, Action onClickCancel)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/DialogUtility.cs#L209) <code>public static void ShowCommon2ButtonDialog(string messageBodyKey, string okButtonLabelKey = &quot;WORD_OK&quot;, string cancelButtonLabelKey = &quot;WORD_CANCEL&quot;, Action onClickOk, Action onClickCancel<mark>, DialogSize dialogSize = (DialogSize</mark>)<mark>3)</mark></code>

[Sekai.FriendViewData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/FriendViewData.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/FriendViewData.cs#L123) <code>public FriendViewData(string name, string comment, bool isFavorite, LoginStatus status, long registerDate, int playerFrameId = 0, CardThumbnailViewDataBase leaderCardInfo, HonorInfo[] honorInfoes)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/FriendViewData.cs#L123) <code>public FriendViewData(string name, string comment, bool isFavorite, LoginStatus status, long registerDate, int playerFrameId = 0, CardThumbnailViewDataBase leaderCardInfo, HonorInfo[] honorInfoes<mark>, PlayerFrameModel playerFrameModel</mark>)</code>

[Sekai.LiveModeButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/LiveModeButton.cs#L72) <code>private void InitializeLiveMode(MasterMusicAll nextMusicAll, bool isCheckParameter)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L311) <code>private void InitializeLiveMode(MasterMusicAll nextMusicAll, bool isCheckParameter<mark>, int musicVocalId = 0</mark>)</code>

[Sekai.LiveModeButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/LiveModeButton.cs#L293) <code>private void InitializeMode(MasterMusicAll musicAll, bool isMvOnly)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L491) <code>private void InitializeMode(MasterMusicAll musicAll, bool isMvOnly<mark>, int musicVocalId = 0, bool shouldKeepDisplayMode = false</mark>)</code>

[Sekai.LiveModeButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/LiveModeButton.cs#L533) <code>public void Setup(MasterMusicAll musicAll, bool isMVOnly)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L721) <code>public void Setup(MasterMusicAll musicAll, bool isMVOnly<mark>, int musicVocalId = 0, bool shouldKeepDisplayMode = false</mark>)</code>

[Sekai.LiveModeButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/LiveModeButton.cs#L538) <code>public void SetupLiveMode(MasterMusicAll musicAll, bool isCheckParameter = false)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L726) <code>public void SetupLiveMode(MasterMusicAll musicAll, bool isCheckParameter = false<mark>, int musicVocalId = 0</mark>)</code>

[Sekai.Movie.MovieController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieController.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieController.cs#L6) <code>public MovieController(string key, GameObject gameObject, MovieData movieData, Shader shader)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieController.cs#L6) <code>public MovieController(string key, GameObject gameObject, MovieData movieData, Shader shader<mark>, bool ownsAssetBundleRef = false</mark>)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L20) <code>private UniTask&lt;MovieData&gt; Copy(string key, MovieBundleBuildData buildData)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L30) <code>private UniTask&lt;MovieData&gt; Copy(string key, MovieBundleBuildData buildData<mark>, AssetBundleLoader loader</mark>)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L80) <code>public UniTask Free(string key)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L121) <code>public UniTask<mark>&lt;bool&gt;</mark> Free(string key<mark>, GameObject owner, MovieController expectedController</mark>)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L253) <code>private UniTask&lt;<mark>bool</mark>&gt; NextPreLoad(string assetBundleName, GameObject gameObject, Shader shader)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L361) <code>private UniTask&lt;<mark>MovieLoadResult</mark>&gt; NextPreLoad(string assetBundleName, GameObject gameObject, Shader shader)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L290) <code>private UniTask&lt;<mark>bool</mark>&gt; NextPreLoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L393) <code>private UniTask&lt;<mark>MovieLoadResult</mark>&gt; NextPreLoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L430) <code>public UniTask&lt;<mark>bool</mark>&gt; PreLoad(string key, GameObject gameObject, Shader shader)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L534) <code>public UniTask&lt;<mark>MovieLoadResult</mark>&gt; PreLoad(string key, GameObject gameObject, Shader shader)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L463) <code>public UniTask&lt;<mark>bool</mark>&gt; PreLoadFromBuildData(string key, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L564) <code>public UniTask&lt;<mark>MovieLoadResult</mark>&gt; PreLoadFromBuildData(string key, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L498) <code>public UniTask Prepare(string key)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L655) <code>public UniTask<mark>&lt;bool&gt;</mark> Prepare(string key)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L516) <code>public UniTask PrepareForRendering(string key)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L681) <code>public UniTask<mark>&lt;bool&gt;</mark> PrepareForRendering(string key)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/MovieManager.cs#L570) <code>private UniTask Save(int index, long totalbyte, string usmFileName, string outputFilePath)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L743) <code>private UniTask Save(int index, long totalbyte, string usmFileName, string outputFilePath<mark>, AssetBundleLoader loader</mark>)</code>

[Sekai.Movie.Player.MovieBasePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MovieBasePlayer.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/Player/MovieBasePlayer.cs#L45) <code>protected UniTask WaitStatus(Player.Status checkStatus)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MovieBasePlayer.cs#L45) <code>protected UniTask<mark>&lt;bool&gt;</mark> WaitStatus(Player.Status checkStatus<mark>, float timeoutSeconds = 0</mark>)</code>

[Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/Player/MoviePlayer.cs#L159) <code>public UniTask Prepare()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs#L159) <code>public UniTask<mark>&lt;bool&gt;</mark> Prepare()</code>

[Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/Player/MoviePlayer.cs#L175) <code>public UniTask PrepareForRendering()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs#L185) <code>public UniTask<mark>&lt;bool&gt;</mark> PrepareForRendering()</code>

[Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Movie/Player/MoviePlayer.cs#L217) <code>public UniTask Stop()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs#L237) <code>public UniTask<mark>&lt;bool&gt;</mark> Stop()</code>

[Sekai.MultiLiveResultMemberScoreDetailPlayerCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs#L82) <code>protected void SetUpFrame(int playerFrameId)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs#L82) <code>protected void SetUpFrame(int playerFrameId<mark>, List&lt;PlayerFramePartsLayoutItem&gt; partsLayout</mark>)</code>

[Sekai.MultiplayCore](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiplayCore.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/MultiplayCore.cs#L103) <code>private void OnFinishAuthentication(APICore&lt;EmptyRequest, UserDiarkisAuthResponse&gt; apiCore)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiplayCore.cs#L108) <code>private void OnFinishAuthentication(<mark>MultiplayCore.ServerType serverType, </mark>APICore&lt;EmptyRequest, UserDiarkisAuthResponse&gt; apiCore)</code>

[Sekai.MultiplayCore](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiplayCore.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/MultiplayCore.cs#L179) <code>protected void SetupProtocol(UserDiarkisAuthResponse info)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiplayCore.cs#L184) <code>protected void SetupProtocol(<mark>MultiplayCore.ServerType serverType, </mark>UserDiarkisAuthResponse info)</code>

[Sekai.MusicShopUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicShopUtility.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/MusicShopUtility.cs#L195) <code>public static List&lt;T&gt; GetViewDataListByFilteredData&lt;T&gt;(List&lt;T&gt; viewDataList, FilteredData filteredData, Func&lt;T, MusicTag, bool&gt; musicTagFilterPredicate, Func&lt;T, VocalTypeFilteredData, bool&gt; vocalTypeFilterPredicate)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicShopUtility.cs#L195) <code>public static List&lt;T&gt; GetViewDataListByFilteredData&lt;T&gt;(List&lt;T&gt; viewDataList, FilteredData filteredData, Func&lt;T, MusicTag, bool&gt; musicTagFilterPredicate, Func&lt;T, <mark>MusicVideoFilterKey, bool&gt; musicVideoFilterPredicate, Func&lt;T, </mark>VocalTypeFilteredData, bool&gt; vocalTypeFilterPredicate)</code>

[Sekai.PlayerFrameModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/PlayerFrameModel.cs#L13) <code>public PlayerFrameModel(int playerFrameId, PlayerFrameAttachStatus status)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L13) <code>public PlayerFrameModel(int playerFrameId, PlayerFrameAttachStatus status<mark>, List&lt;PlayerFramePartsLayoutItem&gt; partsLayout</mark>)</code>

[Sekai.ScenarioBackgroundMovie](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScenarioBackgroundMovie.cs#L95) <code>private UniTask Load()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L190) <code>private UniTask<mark>&lt;MovieLoadResult&gt;</mark> Load()</code>

[Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScenarioPlayer.cs#L4047) <code>public IEnumerator LoadMovie()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L4232) <code>public IEnumerator LoadMovie(<mark>List&lt;string&gt; backgroundMovieBundleNames</mark>)</code>

[Sekai.ScreenLayerMusicShopBase.MusicShopBaseBootArg<__Il2CppFullySharedGenericType>](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicShopBase.MusicShopBaseBootArg%253C__Il2CppFullySharedGenericType%253E.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScreenLayerMusicShopBase.MusicShopBaseBootArg%253C__Il2CppFullySharedGenericType%253E.cs#L6) <code>public MusicShopBaseBootArg(int musicId)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicShopBase.MusicShopBaseBootArg%253C__Il2CppFullySharedGenericType%253E.cs#L6) <code>public MusicShopBaseBootArg(int musicId<mark>, int musicVocalId = 0</mark>)</code>

[Sekai.ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg.cs#L6) <code>public PlayerFramePreviewBootArg(int playerFrameId, PlayerFrameModel.PlayerFrameCellType type)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg.cs#L6) <code>public PlayerFramePreviewBootArg(int playerFrameId, PlayerFrameModel.PlayerFrameCellType type<mark>, List&lt;PlayerFramePartsLayoutItem&gt; partsLayout, bool useMainUnitColorLayout = false</mark>)</code>

[Sekai.ScreenLayerPlayerFramePreviewModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreviewModel.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScreenLayerPlayerFramePreviewModel.cs#L6) <code>public ScreenLayerPlayerFramePreviewModel(int playerFrameId)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreviewModel.cs#L6) <code>public ScreenLayerPlayerFramePreviewModel(int playerFrameId<mark>, List&lt;PlayerFramePartsLayoutItem&gt; partsLayoutOverride, bool useMainUnitColorLayout = false</mark>)</code>

[Sekai.ScreenLayerPlayerFramePreviewPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreviewPresenter.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScreenLayerPlayerFramePreviewPresenter.cs#L47) <code>public void Setup(ScreenLayerPlayerFramePreviewView view, int playerFrameId, PlayerFrameModel.PlayerFrameCellType type)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreviewPresenter.cs#L47) <code>public void Setup(ScreenLayerPlayerFramePreviewView view, int playerFrameId, PlayerFrameModel.PlayerFrameCellType type<mark>, List&lt;PlayerFramePartsLayoutItem&gt; partsLayout, bool useMainUnitColorLayout = false</mark>)</code>

[Sekai.ScreenLayerPlayerFrameSettingView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingView.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScreenLayerPlayerFrameSettingView.cs#L113) <code><mark>public</mark> void SetupPlayerCell(PlayerInfo playerCellData)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingView.cs#L138) <code><mark>private</mark> void SetupPlayerCell(PlayerInfo playerCellData)</code>

[Sekai.SkillData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SkillData.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/SkillData.cs#L258) <code>private List&lt;BaseSkillEffect&gt; Create(MasterSkill skill, int cardId, int level, LiveDeckData deck, int characterRank, bool isOthers, bool isAuto, bool isSubCard = false)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SkillData.cs#L258) <code>private List&lt;BaseSkillEffect&gt; Create(MasterSkill skill, int cardId, int level, LiveDeckData deck, int characterRank, bool isOthers, bool isAuto, bool isSubCard = false<mark>, int scoreGroupIndex = 0</mark>)</code>

[Sekai.UI.MusicSelectListCellNeutralContents](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellNeutralContents.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/UI/MusicSelectListCellNeutralContents.cs#L114) <code>private void Lock(bool isLock)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellNeutralContents.cs#L114) <code>private void Lock(bool isLock<mark>, bool isVocalLock = false</mark>)</code>

[Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/UIMovieRenderTexture.cs#L51) <code>public override UniTask Load(string assetBundleName)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs#L51) <code>public override UniTask<mark>&lt;MovieLoadResult&gt;</mark> Load(string assetBundleName)</code>

[Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/UIMovieRenderTexture.cs#L78) <code>public override UniTask LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs#L93) <code>public override UniTask<mark>&lt;MovieLoadResult&gt;</mark> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)</code>

[Sekai.UIMovieTexture](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTexture.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/UIMovieTexture.cs#L65) <code>public override UniTask Load(string assetBundleName)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTexture.cs#L65) <code>public override UniTask<mark>&lt;MovieLoadResult&gt;</mark> Load(string assetBundleName)</code>

[Sekai.UIMovieTextureBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/UIMovieTextureBase.cs#L35) <code>public virtual UniTask Load(string assetBundleName)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L139) <code>public virtual UniTask<mark>&lt;MovieLoadResult&gt;</mark> Load(string assetBundleName)</code>

[Sekai.UIMovieTextureBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/UIMovieTextureBase.cs#L57) <code>public virtual UniTask LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L174) <code>public virtual UniTask<mark>&lt;MovieLoadResult&gt;</mark> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)</code>

[Sekai.Utility.ScreenUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Utility/ScreenUtility.cs)

[6.7.0](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Utility/ScreenUtility.cs#L6) <code>public static void ToAnotherVocalShop()</code><br>
[6.8.1](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Utility/ScreenUtility.cs#L6) <code>public static void ToAnotherVocalShop(<mark>int targetMusicId = 0, int targetMusicVocalId = 0</mark>)</code>



## Added methods

<details>
<summary>Sekai.Api.PostUserPlayerFramePartsLayoutApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Api/PostUserPlayerFramePartsLayoutApi.cs#L21)
- [`private void OnCallBack(APICore<UserPlayerFrameEditPartsLayoutRequest, UserPlayerFrameEditPartsLayoutResponse> apiCore)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Api/PostUserPlayerFramePartsLayoutApi.cs#L58)
- [`public PostUserPlayerFramePartsLayoutApi(long userId, int playerFrameId, UserPlayerFrameEditPartsLayoutRequest userPlayerFrameEditPartsLayoutRequest)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Api/PostUserPlayerFramePartsLayoutApi.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterAreaDecoration · 1</summary>

- [`public MasterAreaDecoration()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterAreaDecoration.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterEventShuffleUnitBonus · 1</summary>

- [`public MasterEventShuffleUnitBonus()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterEventShuffleUnitBonus.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterMusicCategory · 1</summary>

- [`public MasterMusicCategory()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterMusicCategory.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterPlayerFramePart · 1</summary>

- [`public MasterPlayerFramePart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/MasterPlayerFramePart.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.PlayerFramePartsLayoutItem · 2</summary>

- [`public PlayerFramePartsLayoutItem()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/PlayerFramePartsLayoutItem.cs#L6)
- [`public PlayerFramePartPosition get_Position()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/PlayerFramePartsLayoutItem.cs#L11)

</details>

<details>
<summary>Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest · 1</summary>

- [`public UserPlayerFrameEditPartsLayoutRequest()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/UserPlayerFrameEditPartsLayoutRequest.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserPlayerFrameEditPartsLayoutResponse · 1</summary>

- [`public UserPlayerFrameEditPartsLayoutResponse()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ApiData/UserPlayerFrameEditPartsLayoutResponse.cs#L6)

</details>

<details>
<summary>Sekai.AreaController · 2</summary>

- [`private IEnumerator LoadAreaDecorationAsync(int areaId, Action onError)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaController.cs#L1610)
- [`private void PrepareAreaLoadState(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaController.cs#L3011)

</details>

<details>
<summary>Sekai.AreaDataController · 5</summary>

- [`public AreaObjectAreaDecoration GetAreaDecorationSpawnObject(string spawnPointName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L755)
- [`public void PauseAreaDecorationAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L1164)
- [`public void ResumeAreaDecorationAnimation(float timeScale = 1)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L1294)
- [`public Transform get_AreaDecorationObjectParent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L2022)
- [`public void set_OnClickAreaDecoration(Action<IAreaObjectAreaDecoration> value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L2107)

</details>

<details>
<summary>Sekai.AreaDecorationCacheData · 10</summary>

- [`public AreaDecorationCacheData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L6)
- [`public void Destroy()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L13)
- [`public void Init(int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L57)
- [`public void Init(string id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L109)
- [`public bool LoadBundle()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L114)
- [`public IEnumerator LoadBundleAsync(MonoBehaviour executor, Action onError)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L166)
- [`public bool LoadResource()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L181)
- [`public IEnumerator LoadResourceAsync(MonoBehaviour executor, Action onError)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L261)
- [`public int get_DecorationId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L276)
- [`public GameObject get_DecorationPrefab()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationCacheData.cs#L281)

</details>

<details>
<summary>Sekai.AreaDecorationController · 10</summary>

- [`public AreaDecorationController()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L6)
- [`private void Awake()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L11)
- [`public MasterAreaDecoration[] CaptureLoadTargetDecorations(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L29)
- [`public AreaDecorationCacheData GetCacheData(int decorationId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L36)
- [`public MasterAreaDecoration[] GetReleasedDecorations(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L46)
- [`public void Initialized(MonoBehaviour coroutineExecutor)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L96)
- [`public void Instantiate(int areaId, AreaDataController areaDataController)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L101)
- [`public void InvalidateReleasedDecorations()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L183)
- [`public IEnumerator LoadAreaDecorationOneAsync(int decorationId, Action onError)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L189)
- [`public void Unload()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDecorationController.cs#L203)

</details>

<details>
<summary>Sekai.AreaObjectAreaDecoration · 22</summary>

- [`public void AdjustPosition(bool isViewToCell = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L23)
- [`public AreaObjectAreaDecoration()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L6)
- [`protected override void Awake()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L129)
- [`private void AwakeProcess()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L134)
- [`public void DeleteObject()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L139)
- [`public void InstantiateObject(AreaDecorationCacheData cacheData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L183)
- [`private void InstantiateResource(AreaDecorationCacheData cacheData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L231)
- [`public void PauseAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L364)
- [`public void PlayAnimation(string animationName, bool isLoop = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L393)
- [`public void ResumeAnimation(float timeScale = 1)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L422)
- [`protected override void Start()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L451)
- [`private void UpdateDrawOrder()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L456)
- [`public void Visible(bool isVisible)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L500)
- [`public ColorFader get_ColorFader()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L541)
- [`public int get_DecorationId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L550)
- [`public Transform get_InstantiateParent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L559)
- [`public bool get_IsPut()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L591)
- [`public override Action<IAreaObject> get_OnClick()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L604)
- [`public override AreaObjectRoleType get_RoleType()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L609)
- [`public override Vector2 get_Size()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L614)
- [`public Vector3 get_WorldPosition()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L623)
- [`public override void set_OnClick(Action<IAreaObject> value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecoration.cs#L633)

</details>

<details>
<summary>Sekai.AreaObjectAreaDecorationView · 11</summary>

- [`public AreaObjectAreaDecorationView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L6)
- [`private void Awake()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L11)
- [`public void Initialize()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L16)
- [`private void InitializeAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L161)
- [`public void PauseAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L204)
- [`public void PlayAnimation(string animationName, bool isLoop)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L246)
- [`public void ResumeAnimation(float timeScale = 1)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L292)
- [`public void SetDrawOrder(int orderInLayer)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L334)
- [`public ColorFader get_ColorFader()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L392)
- [`public int get_DrawOrder()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L397)
- [`public AreaObjectOriginPosition get_OriginPosition()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaObjectAreaDecorationView.cs#L402)

</details>

<details>
<summary>Sekai.AreaUtility · 9</summary>

- [`static AreaUtility()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L6)
- [`public static void CaptureAreaEvolvedSnapshot(int areaId, int displayedAreaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L116)
- [`public static ValueTuple<string, string> GetAreaBgmInfo(int areaId, MasterAreaPlaylist playlist)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L206)
- [`public static string GetAreaName(MasterArea area)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L258)
- [`public static bool IsAreaEvolved(MasterArea area)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L508)
- [`public static bool IsAreaEvolved(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L552)
- [`private static bool IsAreaEvolvedNow(MasterArea area)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L608)
- [`public static void PruneAreaEvolvedSnapshot(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L907)
- [`private static bool ShouldUseEvolvedAreaBgm(int areaId, MasterAreaPlaylist playlist)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L986)

</details>

<details>
<summary>Sekai.AssetBundleNames · 2</summary>

- [`public static string Get2DModeSekaiMVAssetBundleName(int musicId, MasterMusicAssetVariant variant)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AssetBundleNames.cs#L232)
- [`public static string GetAreaDecorationName(string bundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AssetBundleNames.cs#L556)

</details>

<details>
<summary>Sekai.CardSkillInfo · 2</summary>

- [`private bool IsOverSkillScoreUpLimit(MasterCard masterCard, int skillLv, bool isTrained, out int scoreUpRateLimit)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardSkillInfo.cs#L11)
- [`private void SetSkillScoreUpLimitNotice(bool isActive, int scoreUpRateLimit)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardSkillInfo.cs#L59)

</details>

<details>
<summary>Sekai.CardUtility · 3</summary>

- [`private static int GetEffectValueWithMaxEnhance(MasterSkillEffectDetail detail, MasterSkillEffect effect)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardUtility.cs#L3114)
- [`public static int GetScoreUpEffectValue(MasterSkill skill, int skillLv, int characterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardUtility.cs#L4636)
- [`private static bool IsScoreUpEffectType(SkillEffectType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardUtility.cs#L6439)

</details>

<details>
<summary>Sekai.ChangeVocalCell · 1</summary>

- [`private Action CreateTransitionCallback()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalCell.cs#L39)

</details>

<details>
<summary>Sekai.ChangeVocalSubWindowDialog · 1</summary>

- [`private int FindFirstOwnedVocalIndex()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs#L97)

</details>

<details>
<summary>Sekai.CheerfulCarnival.MatchingRoom · 7</summary>

- [`private void ExecuteMasterTakeover()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L1232)
- [`private IEnumerator ExecuteRoomAliveWatch()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L1306)
- [`private bool IsReceivedDissolutionMessage()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L1776)
- [`private bool IsRoomAliveWatchTargetPhase()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L1819)
- [`protected override void OnReceiveMessage(ref MessagePacketData receiveData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L3438)
- [`protected override void OnRoomSyncComplete()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L3660)
- [`private void ReleaseCheerfulPrivateRoom(byte[] payload)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L4000)

</details>

<details>
<summary>Sekai.CheerfulCarnival.MultiplayConst · 1</summary>

- [`public static float get_LivePhaseTransitionTimeoutSec()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MultiplayConst.cs#L20)

</details>

<details>
<summary>Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading · 1</summary>

- [`private bool CanContinueTransitionLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveLoading.cs#L11)

</details>

<details>
<summary>Sekai.ClientConfig.CheerfulCarnival · 2</summary>

- [`public static bool get_CheerfulUdpOptionsEnabled()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ClientConfig.CheerfulCarnival.cs#L6)
- [`public static float get_LivePhaseTransitionTimeout()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ClientConfig.CheerfulCarnival.cs#L56)

</details>

<details>
<summary>Sekai.Core.Live.BaseSkillEffect · 6</summary>

- [`public virtual float CalculateRawScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/BaseSkillEffect.cs#L26)
- [`public virtual float GetRawScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/BaseSkillEffect.cs#L38)
- [`public float get_ScoreFactorWeight()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/BaseSkillEffect.cs#L75)
- [`public int get_ScoreGroupIndex()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/BaseSkillEffect.cs#L80)
- [`protected void set_ScoreFactorWeight(float value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/BaseSkillEffect.cs#L110)
- [`public void set_ScoreGroupIndex(int value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/BaseSkillEffect.cs#L115)

</details>

<details>
<summary>Sekai.Core.Live.CheerfulCarnivalLiveController · 1</summary>

- [`private IEnumerator WatchLiveStartTimeout()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/CheerfulCarnivalLiveController.cs#L874)

</details>

<details>
<summary>Sekai.Core.Live.SkillLogic · 2</summary>

- [`private bool ContainsScoreUpSkill()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs#L161)
- [`protected void SetupEventSkillScoreUpLimit(int playEventId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs#L459)

</details>

<details>
<summary>Sekai.CustomProfile.TextContentView · 1</summary>

- [`private int ResolveValidFontId(int fontId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CustomProfile/TextContentView.cs#L685)

</details>

<details>
<summary>Sekai.Dialog.PlayerFrameColorConfirmDialog · 4</summary>

- [`public PlayerFrameColorConfirmDialog()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmDialog.cs#L6)
- [`public void Setup(ScreenLayerPlayerFrameColorSettingModel model, Action onListPreview)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmDialog.cs#L19)
- [`private void SetupPartItems(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmDialog.cs#L42)
- [`private void SetupPreviewCell(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmDialog.cs#L154)

</details>

<details>
<summary>Sekai.Dialog.PlayerFrameColorConfirmPartItem · 2</summary>

- [`public PlayerFrameColorConfirmPartItem()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmPartItem.cs#L6)
- [`public void Setup(int partIndex, int gameCharacterId, bool isLast)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Dialog/PlayerFrameColorConfirmPartItem.cs#L11)

</details>

<details>
<summary>Sekai.EventLiveResult.EventResultScoreBonusCalculator · 1</summary>

- [`public float CalcShuffleUnitBonusRate(IEnumerable<MasterCard> masterCards)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/EventLiveResult/EventResultScoreBonusCalculator.cs#L203)

</details>

<details>
<summary>Sekai.EventUtility · 1</summary>

- [`public static bool IsSkillScoreUpLimitEventInSession()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/EventUtility.cs#L4672)

</details>

<details>
<summary>Sekai.GachaMemberDetailDialog · 1</summary>

- [`private static bool HasBonusDetailContents(MasterCard card, List<MasterCardCostume3D> cardCostume3DList)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GachaMemberDetailDialog.cs#L29)

</details>

<details>
<summary>Sekai.ItemDebugData · 2</summary>

- [`private void InitializeCombinationFrameData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ItemDebugData.cs#L3159)
- [`public int get_CombinationFramePlayerFrameId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ItemDebugData.cs#L4457)

</details>

<details>
<summary>Sekai.Live.CharacterRankScoreUpSkillEffect · 2</summary>

- [`public override float CalculateRawScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/CharacterRankScoreUpSkillEffect.cs#L128)
- [`public override float GetRawScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/CharacterRankScoreUpSkillEffect.cs#L174)

</details>

<details>
<summary>Sekai.Live.KeepScoreSkillEffect · 2</summary>

- [`public override float CalculateRawScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/KeepScoreSkillEffect.cs#L246)
- [`public override float GetRawScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/KeepScoreSkillEffect.cs#L431)

</details>

<details>
<summary>Sekai.Live.LifeConditionScoreSkillEffect · 2</summary>

- [`public override float CalculateRawScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LifeConditionScoreSkillEffect.cs#L162)
- [`public override float GetRawScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LifeConditionScoreSkillEffect.cs#L276)

</details>

<details>
<summary>Sekai.Live.OtherMemberScoreUpReferenceRateSkillEffect · 3</summary>

- [`private float CalcReferenceEffectValue(float rawValue)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/OtherMemberScoreUpReferenceRateSkillEffect.cs#L39)
- [`public override float CalculateRawScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/OtherMemberScoreUpReferenceRateSkillEffect.cs#L51)
- [`public override float GetRawScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/OtherMemberScoreUpReferenceRateSkillEffect.cs#L99)

</details>

<details>
<summary>Sekai.Live.ScoreSkillEffect · 2</summary>

- [`public override float CalculateRawScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/ScoreSkillEffect.cs#L138)
- [`public override float GetRawScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/ScoreSkillEffect.cs#L248)

</details>

<details>
<summary>Sekai.LiveModeButton · 9</summary>

- [`private void BuildAvailableModes(MasterMusicAll targetMusicAll, int musicVocalId, bool includesLow)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L37)
- [`private bool CanRestoreDisplayMode(bool shouldKeepDisplayMode, Nullable<LiveSettingData.LiveModeType> displayMode)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L181)
- [`private bool CanSelectPriorityMode(LiveSettingData.LiveModeType priorityMode)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L209)
- [`private bool CanSkipReSetup(MasterMusicAll nextMusicAll, int musicVocalId, LiveSettingData nextSettings, bool isCheckParameter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L232)
- [`private Nullable<LiveSettingData.LiveModeType> GetDisplayModeOrNull()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L267)
- [`private bool IsSameLiveMode(LiveSettingData nextSettings)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L600)
- [`private bool IsSameMusic(MasterMusicAll nextMusicAll)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L614)
- [`private bool IsSameVocal(int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L628)
- [`private bool ShouldKeepDisplayMode(MasterMusicAll nextMusicAll, int musicVocalId, bool isCheckParameter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L731)

</details>

<details>
<summary>Sekai.MVCacheEntry · 5</summary>

- [`public MVCacheEntry()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheEntry.cs#L6)
- [`public int get_MusicId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheEntry.cs#L11)
- [`public int get_VariantId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheEntry.cs#L16)
- [`public void set_MusicId(int value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheEntry.cs#L21)
- [`public void set_VariantId(int value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheEntry.cs#L26)

</details>

<details>
<summary>Sekai.MVCacheSettingData · 7</summary>

- [`public void AddCache2DMVEntry(int musicId, int variantId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheSettingData.cs#L11)
- [`public void AddCache3DMVId(int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheSettingData.cs#L60)
- [`public void AddCacheOriginalMVId(int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheSettingData.cs#L80)
- [`public List<MVCacheEntry> GetOrCreateCache2DMVEntries()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheSettingData.cs#L154)
- [`public void SetCache2DMVEntries(List<MVCacheEntry> entries)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheSettingData.cs#L174)
- [`public List<MVCacheEntry> get_Cache2DMVEntries()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheSettingData.cs#L218)
- [`public void set_Cache2DMVEntries(List<MVCacheEntry> value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVCacheSettingData.cs#L253)

</details>

<details>
<summary>Sekai.MVSaveSettingUtility.MVCacheKey · 4</summary>

- [`public bool Equals(MVSaveSettingUtility.MVCacheKey other)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.MVCacheKey.cs#L11)
- [`public override bool Equals(object obj)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.MVCacheKey.cs#L22)
- [`public override int GetHashCode()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.MVCacheKey.cs#L46)
- [`public MVCacheKey(int musicId, int variantId, bool isLegacy)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.MVCacheKey.cs#L6)

</details>

<details>
<summary>Sekai.MVSaveSettingUtility · 6</summary>

- [`private static void AddCache(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category, int musicId, int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L6)
- [`private static void AddKeyIfNotExists(List<MVSaveSettingUtility.MVCacheKey> keyList, HashSet<MVSaveSettingUtility.MVCacheKey> keySet, MVSaveSettingUtility.MVCacheKey key)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L51)
- [`private static void ApplyCacheKeyList(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category, List<MVSaveSettingUtility.MVCacheKey> keyList)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L136)
- [`private static List<MVSaveSettingUtility.MVCacheKey> GetCacheKeyList(MVCacheSettingData mvCacheSettingDataConfig, MusicCategory category)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L285)
- [`private static List<MVSaveSettingUtility.MVCacheKey> GetLocalCacheMVKeyList(MusicCategory category, List<MasterMusicAll> masterMusicAllList)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L409)
- [`private static List<string> GetMVBundleNameList(MusicCategory category, MVSaveSettingUtility.MVCacheKey key)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L804)

</details>

<details>
<summary>Sekai.MasterAreaModel · 5</summary>

- [`public string get_DisplayName()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterAreaModel.cs#L113)
- [`public int get_EvolveReleaseConditionId1()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterAreaModel.cs#L148)
- [`public int get_EvolveReleaseConditionId2()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterAreaModel.cs#L157)
- [`public bool get_IsAreaEvolved()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterAreaModel.cs#L190)
- [`public string get_Name2()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterAreaModel.cs#L311)

</details>

<details>
<summary>Sekai.MasterDataManager · 14</summary>

- [`private void BuildMusicCategoryMapIfNeeded()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L73)
- [`public MasterAreaDecoration GetMasterAreaDecoration(int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L5281)
- [`public MasterAreaDecoration[] GetMasterAreaDecorationsInArea(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L5308)
- [`public MasterEventShuffleUnitBonus GetMasterEventShuffleUnitBonus(int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L16121)
- [`public List<MasterEventShuffleUnitBonus> GetMasterEventShuffleUnitBonusList(int eventId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L16233)
- [`public MasterEventShuffleUnitBonus[] GetMasterEventShuffleUnitBonuses(int eventId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L16259)
- [`public MasterPlayerFramePart GetMasterPlayerFramePart(int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L29742)
- [`public MasterPlayerFramePart[] GetMasterPlayerFrameParts()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L29800)
- [`public MasterPlayerFramePart[] GetMasterPlayerFramePartsByGroupId(int playerFrameGroupId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L29845)
- [`internal IReadOnlyList<MasterMusicCategory> GetMusicCategoryEntries(int musicId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L36707)
- [`public MasterMusicCategory[] GetPublishedMusicCategories(int musicId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L41581)
- [`public List<MusicCategory> GetPublishedMusicCategoryNames(int musicId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L41648)
- [`public MasterPlayerFramePart GetTargetCharacterMasterPlayerFramePart(int playerFrameGroupId, int gameCharacterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L42926)
- [`public bool IsMusicCategoriesMasterAvailable()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L43582)

</details>

<details>
<summary>Sekai.MasterMusicModel · 1</summary>

- [`private List<MusicCategory> BuildCategories(MasterMusic masterMusic)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterMusicModel.cs#L94)

</details>

<details>
<summary>Sekai.Movie.MovieController · 3</summary>

- [`public bool TryMarkAssetBundleRefReturned()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieController.cs#L23)
- [`public bool get_IsAssetBundleRefReturned()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieController.cs#L36)
- [`private void set_IsAssetBundleRefReturned(bool value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieController.cs#L41)

</details>

<details>
<summary>Sekai.Movie.MovieManager · 6</summary>

- [`public UniTask ForceFree(string key)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L96)
- [`private bool IsSameController(string key, MovieController controller)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L270)
- [`private UniTask<AssetBundleLoader> LoadReadyAssetBundle(string assetBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L292)
- [`public UniTask<bool> Prefetch(string assetBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L596)
- [`private UniTask<bool> PrefetchInternal(string assetBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L626)
- [`private UniTask WaitUnloadingOrForceRemove(string key)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L897)

</details>

<details>
<summary>Sekai.Movie.Player.MovieBasePlayer · 1</summary>

- [`protected bool get_IsCriStatusUpdatable()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MovieBasePlayer.cs#L71)

</details>

<details>
<summary>Sekai.MultiLive.MatchingRoom · 2</summary>

- [`protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs#L2144)
- [`private void ReleaseMultiPrivateRoom(byte[] payload)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs#L2665)

</details>

<details>
<summary>Sekai.MultiLive.MultiLiveRoomBase.CountDownInfo · 4</summary>

- [`public bool get_HasPendingFinish()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.CountDownInfo.cs#L17)
- [`public float get_PendingFinishRealtime()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.CountDownInfo.cs#L27)
- [`public void set_HasPendingFinish(bool value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.CountDownInfo.cs#L37)
- [`public void set_PendingFinishRealtime(float value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.CountDownInfo.cs#L47)

</details>

<details>
<summary>Sekai.MultiLive.MultiLiveRoomBase · 3</summary>

- [`protected void ApplyReceivedCountDown(int sec)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs#L82)
- [`public void ClearMissedCountDownEnd()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs#L222)
- [`public bool ConsumeMissedCountDownEnd()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs#L304)

</details>

<details>
<summary>Sekai.MultiLive.RoomUserBasicInfo · 2</summary>

- [`public List<PlayerFramePartsLayoutItem> get_UserPlayerFramePartsLayout()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/RoomUserBasicInfo.cs#L101)
- [`public void set_UserPlayerFramePartsLayout(List<PlayerFramePartsLayoutItem> value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/RoomUserBasicInfo.cs#L201)

</details>

<details>
<summary>Sekai.MultiLivePlayerCellBase · 3</summary>

- [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLivePlayerCellBase.cs#L11)
- [`public void RefreshPlayerFrame(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayout)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLivePlayerCellBase.cs#L47)
- [`protected void SetupFrame(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayout, PlayerFrameModel.PlayerFrameCellType type = (PlayerFrameModel.PlayerFrameCellType)1)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLivePlayerCellBase.cs#L52)

</details>

<details>
<summary>Sekai.MusicSelect · 1</summary>

- [`public static string get_AnotherVocalShopTransitionDescription()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs#L718)

</details>

<details>
<summary>Sekai.MusicUtility · 18</summary>

- [`public static bool CanSwitchToWatchableMvVocal(MasterMusicAllModel musicAll, int currentVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L542)
- [`public static int FindFirstWatchableMvVocalId(MasterMusicAllModel musicAll)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L1617)
- [`public static MasterMusicAssetVariant GetPublishedVocalSpecificVariant(int musicId, int musicVocalId, MusicCategory category)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L3546)
- [`public static void GetWatchableMvCategories(int musicId, int musicVocalId, List<MusicCategory> result)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L4612)
- [`public static bool HasAny2DMV(MasterMusicAllModel musicAll)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L4685)
- [`private static bool HasAnyCommonMv(int musicId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L4722)
- [`public static bool HasAnyMV(MasterMusicAllModel musicAll)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L4763)
- [`public static bool HasAnyVocalSpecific2DMV(int musicId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L4804)
- [`public static bool HasAnyVocalSpecificMusicCategoryRecord(int musicId, MusicCategory category)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L4983)
- [`public static bool HasAnyWatchableMv(int musicId, int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L5147)
- [`public static bool HasCommonMusicCategory(int musicId, MusicCategory category)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L5211)
- [`public static bool HasVocalSpecificMusicCategory(int musicId, int musicVocalId, MusicCategory category)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L5469)
- [`public static bool HasWatchable2DMv(int musicId, int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L5484)
- [`private static bool IsOwnedMusicVocal(IReadOnlyList<UserMusicVocal> userMusicVocals, int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L5584)
- [`private static bool IsPublishedMusicCategory(MasterMusicCategory category, long currentTimestamp)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L5710)
- [`public static bool RequiresAnotherVocalPurchaseForMv(MasterMusicAllModel musicAll)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L6292)
- [`public static MasterMusicAssetVariant ResolveMv2dVariant(int musicId, int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L6306)
- [`public static bool TryGetRequiredAnotherVocalForMv(MasterMusicAllModel musicAll, out int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L7014)

</details>

<details>
<summary>Sekai.MusicVideoConfirmContent · 1</summary>

- [`public void RefreshLiveMode()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoConfirmContent.cs#L365)

</details>

<details>
<summary>Sekai.PlayerFrameCell · 2</summary>

- [`private void ClearAllSprites()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs#L11)
- [`private PlayerFrameCombination6PartsView GetCombinationPartsView(int partsCount)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs#L109)

</details>

<details>
<summary>Sekai.PlayerFrameColorPaletteCell · 3</summary>

- [`private string GetCharacterIconSpriteName(int gameCharacterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameColorPaletteCell.cs#L11)
- [`public PlayerFrameColorPaletteCell()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameColorPaletteCell.cs#L6)
- [`public void Setup(int gameCharacterId, bool isSelected, Action<int> onTap)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameColorPaletteCell.cs#L28)

</details>

<details>
<summary>Sekai.PlayerFrameCombination6PartsView · 14</summary>

- [`public void ClearSprites()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L11)
- [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L17)
- [`private CustomImage[] GetAllImages()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L27)
- [`private CustomImage[] GetPartImages()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L63)
- [`public void Hide()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L160)
- [`public void HideTopCenterImage()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L170)
- [`private void LoadPartSprites(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader, PlayerFrameModel.PlayerFrameCellType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L201)
- [`private void LoadPartSpritesHorizontal(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L210)
- [`private void LoadPartSpritesVertical(PlayerFramePartPosition partPosition, AssetBundleLoader partLoader)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L296)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L382)
- [`public PlayerFrameCombination6PartsView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L6)
- [`public void SetTopCenterImageX(float x)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L392)
- [`public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L423)
- [`public void Show()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombination6PartsView.cs#L504)

</details>

<details>
<summary>Sekai.PlayerFrameCombinationLoader · 5</summary>

- [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombinationLoader.cs#L19)
- [`private void DisposeUnusedLoaders(HashSet<string> usedBundleNames)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombinationLoader.cs#L91)
- [`private AssetBundleLoader GetOrLoadPartLoader(string partBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombinationLoader.cs#L193)
- [`public void Load(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type, Action<PlayerFramePartPosition, AssetBundleLoader> onLoadPart)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombinationLoader.cs#L226)
- [`public PlayerFrameCombinationLoader()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCombinationLoader.cs#L6)

</details>

<details>
<summary>Sekai.PlayerFrameListCell · 2</summary>

- [`private void ClearAllSprites()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameListCell.cs#L11)
- [`private PlayerFrameCombination6PartsView GetCombinationPartsView(int partsCount)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameListCell.cs#L109)

</details>

<details>
<summary>Sekai.PlayerFrameModel · 12</summary>

- [`public string GetPartAssetBundleName(PlayerFrameModel.PlayerFrameCellType type, int gameCharacterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L63)
- [`public PlayerFrameAttachStatus get_AttachStatus()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L163)
- [`public bool get_CanEditColor()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L172)
- [`public int get_EditCount()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L188)
- [`public int get_GroupSeq()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L236)
- [`public bool get_IsColorSettingCompleted()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L245)
- [`public bool get_IsCombination()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L260)
- [`public int get_MaxEditCount()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L300)
- [`public int get_PartsCount()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L309)
- [`public List<PlayerFramePartsLayoutItem> get_PartsLayout()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L318)
- [`public int get_PlayerFrameGroupId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L327)
- [`public int get_PlayerFrameSeq()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L345)

</details>

<details>
<summary>Sekai.PlayerFrameSelectedPartsView · 5</summary>

- [`public void Hide()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsView.cs#L11)
- [`public PlayerFrameSelectedPartsView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsView.cs#L6)
- [`public void RefreshSelectedPart(PlayerFramePartPosition position)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsView.cs#L21)
- [`public void Setup(Action<int> onClick)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsView.cs#L67)
- [`public void Show()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsView.cs#L110)

</details>

<details>
<summary>Sekai.PlayerFrameSelectedPartsVisibleItem · 3</summary>

- [`public PlayerFrameSelectedPartsVisibleItem()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsVisibleItem.cs#L6)
- [`public void SetActive(bool isActive)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsVisibleItem.cs#L11)
- [`public void Setup(int partsIndex, Action<int> onClick)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSelectedPartsVisibleItem.cs#L21)

</details>

<details>
<summary>Sekai.PlayerFrameSinglePartsView · 11</summary>

- [`public void ClearSprites()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L11)
- [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L22)
- [`private CustomImage[] GetAllImages()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L45)
- [`public void Hide()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L118)
- [`public void HideTopCenterImage()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L128)
- [`private static AssetBundleLoader LoadFrameAssetBundle(string assetBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L159)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L184)
- [`public PlayerFrameSinglePartsView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L6)
- [`public void SetTopCenterImageX(float x)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L189)
- [`public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L220)
- [`public void Show()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameSinglePartsView.cs#L306)

</details>

<details>
<summary>Sekai.PlayerFrameUtility · 6</summary>

- [`public static void ClearImages(IReadOnlyList<CustomImage> images)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameUtility.cs#L6)
- [`public static PlayerFrameModel CreateDisplayModel(PlayerFrameModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameUtility.cs#L77)
- [`public static List<PlayerFramePartsLayoutItem> CreateMainUnitPartsLayout(int partsCount)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameUtility.cs#L102)
- [`public static int[] GetMainUnitCharacterIds()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameUtility.cs#L159)
- [`public static int GetMainUnitColorCharacterId(int[] charIds, int partIndex, int partsCount)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameUtility.cs#L321)
- [`public static void RefreshImagesVisibility(IReadOnlyList<CustomImage> images)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameUtility.cs#L336)

</details>

<details>
<summary>Sekai.ScenarioBackgroundMovie · 13</summary>

- [`private UniTask DeferredReleaseAndDestroyAsync()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L11)
- [`public void HideVisual()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L34)
- [`private bool IsAbandoned()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L127)
- [`private bool IsAutoStopTiming()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L156)
- [`private UniTask<MovieLoadResult> LoadWithRetry()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L213)
- [`private void PlayFrontCoverFadeOut()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L311)
- [`public UniTask<bool> Release()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L346)
- [`private UniTask ReleaseWithFallbackAsync()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L377)
- [`public void RequestSelfDestruct(GameObject rootObject)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L397)
- [`private void SetViewTextureVisible(bool isVisible)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L437)
- [`private UniTask<bool> StopAndUnload()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L466)
- [`private UniTask WaitFirstFrameAvailable()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L535)
- [`public string get_MovieAssetBundleName()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L554)

</details>

<details>
<summary>Sekai.ScenarioPlayer · 2</summary>

- [`private void HideSpecialBackgroundVisual(GameObject backgroundObj, ScenarioBackgroundMovie backgroundMovie)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L2397)
- [`private UniTask ReleaseAndDestroySpecialBackgroundAsync(GameObject backgroundObj, ScenarioBackgroundMovie backgroundMovie)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L6624)

</details>

<details>
<summary>Sekai.ScreenLayerAnotherVocalShop.BootArg · 1</summary>

- [`public BootArg(int musicId, int musicVocalId = 0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAnotherVocalShop.BootArg.cs#L6)

</details>

<details>
<summary>Sekai.ScreenLayerAnotherVocalShop · 2</summary>

- [`protected override bool IsFilteredByMusicVideo(AnotherVocalShopCellViewData data, MusicVideoFilterKey musicVideoFilterKey)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAnotherVocalShop.cs#L49)
- [`protected override bool IsTargetViewData(AnotherVocalShopCellViewData data)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAnotherVocalShop.cs#L81)

</details>

<details>
<summary>Sekai.ScreenLayerHeader · 1</summary>

- [`public bool get_IsMenuButtonShown()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHeader.cs#L2067)

</details>

<details>
<summary>Sekai.ScreenLayerMultiLiveCountDown · 2</summary>

- [`private IEnumerator ExecuteFallbackCountDown(float limitSec)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveCountDown.cs#L11)
- [`private void StopFallbackCountDown()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveCountDown.cs#L262)

</details>

<details>
<summary>Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType> · 2</summary>

- [`protected virtual bool IsFilteredByMusicVideo(T data, MusicVideoFilterKey musicVideoFilterKey)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicShopBase%253C__Il2CppFullySharedGenericType%253E.cs#L463)
- [`protected virtual bool IsTargetViewData(T data)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicShopBase%253C__Il2CppFullySharedGenericType%253E.cs#L498)

</details>

<details>
<summary>Sekai.ScreenLayerMusicVideoCellPhone · 1</summary>

- [`private void DisableDecideButtonIfNoWatchableMv(int musicId, int currentVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.cs#L29)

</details>

<details>
<summary>Sekai.ScreenLayerMusicVideoConfirm · 1</summary>

- [`private bool IsWatchableMvVocal(MasterMusicVocalModel vocal)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoConfirm.cs#L265)

</details>

<details>
<summary>Sekai.ScreenLayerMusicVideoSelect · 3</summary>

- [`private void ApplyAutoSwitchedVocal(MusicItemData itemData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoSelect.cs#L19)
- [`private bool IsWatchableMvVocal(MasterMusicVocalModel vocal)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoSelect.cs#L461)
- [`private void SwitchToWatchableVocalIfNeeded()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoSelect.cs#L1507)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameColorSetting.BootArg · 2</summary>

- [`public BootArg(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.BootArg.cs#L6)
- [`public int get_PlayerFrameId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.BootArg.cs#L12)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameColorSetting · 9</summary>

- [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L11)
- [`protected override void OnExitScene()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L69)
- [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L78)
- [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L83)
- [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L92)
- [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L97)
- [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L102)
- [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L107)
- [`public ScreenLayerPlayerFrameColorSetting()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L6)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameColorSettingModel · 21</summary>

- [`public List<PlayerFramePartsLayoutItem> BuildPartsLayoutForApi()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L80)
- [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L126)
- [`public int GetCurrentPartColor()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L139)
- [`private void InitializeWithMainUnitColors()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L149)
- [`public UniTaskVoid SavePartsLayoutAsync(Action onSuccess, CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L284)
- [`public ScreenLayerPlayerFrameColorSettingModel(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L6)
- [`public void SelectColor(int gameCharacterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L304)
- [`public void SelectPart(PlayerFramePartPosition position)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L318)
- [`public MasterPlayerFramePart[] get_AvailableColors()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L323)
- [`public PlayerFramePartPosition get_CurrentPart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L328)
- [`public PlayerFrameModel get_FrameModel()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L333)
- [`public bool get_IsErrorColorSet()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L338)
- [`public bool get_IsSaving()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L343)
- [`public bool get_IsSuccessColorSet()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L348)
- [`public int get_PartsCount()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L353)
- [`public int get_PlayerFrameId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L358)
- [`public Dictionary<PlayerFramePartPosition, int> get_SelectedColors()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L363)
- [`private void set_CurrentPart(PlayerFramePartPosition value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L368)
- [`private void set_IsErrorColorSet(bool value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L373)
- [`private void set_IsSaving(bool value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L378)
- [`private void set_IsSuccessColorSet(bool value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingModel.cs#L383)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameColorSettingPresenter · 10</summary>

- [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L11)
- [`private void ExecuteSave()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L53)
- [`private void OnClickConfirm()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L115)
- [`private void OnColorSelected(int gameCharacterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L146)
- [`private void OnListPreviewTapped()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L176)
- [`private void OnPartSelected(PlayerFramePartPosition position)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L200)
- [`public void OnWillExit(Action onExitDone, Action onExitCancelled)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L244)
- [`public ScreenLayerPlayerFrameColorSettingPresenter()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L6)
- [`public void Setup(ScreenLayerPlayerFrameColorSettingView view, int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L274)
- [`private void ShowFinalConfirmPopup()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingPresenter.cs#L306)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameColorSettingView · 14</summary>

- [`private PlayerInfo CreatePreviewPlayerInfo(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L11)
- [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L40)
- [`private PlayerFrameSelectedPartsView GetSelectedPartsView(int partsCount)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L61)
- [`private void OnPartsSelected(int index)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L71)
- [`public void RefreshColorPalette()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L80)
- [`public void RefreshPartsTab(int selectedIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L97)
- [`public void RefreshPreviewFrame(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L106)
- [`public void RefreshSelectedPartFrame(PlayerFramePartPosition position)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L117)
- [`public ScreenLayerPlayerFrameColorSettingView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L6)
- [`public void Setup(Action<PlayerFramePartPosition> onPartSelected, Action<int> onColorSelected, Action onConfirm, Action onListPreview, ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L146)
- [`private void SetupColorPalette(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L201)
- [`private void SetupPartsTabGroup(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L228)
- [`private void SetupPreview(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L295)
- [`private void SetupSelectedPartsView(ScreenLayerPlayerFrameColorSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L312)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg · 2</summary>

- [`public List<PlayerFramePartsLayoutItem> get_PartsLayout()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg.cs#L13)
- [`public bool get_UseMainUnitColorLayout()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.PlayerFramePreviewBootArg.cs#L28)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFramePreviewModel · 1</summary>

- [`private PlayerFrameModel CreateDisplayPlayerFrameModel(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayoutOverride, bool useMainUnitColorLayout)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreviewModel.cs#L144)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameSettingModel · 4</summary>

- [`public bool CanEditFrameColor(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs#L37)
- [`private List<PlayerFramePartsLayoutItem> GetDisplayPartsLayout(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs#L47)
- [`public bool IsColorUnset(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs#L168)
- [`public bool IsCombinationFrame(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs#L183)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameSettingPresenter · 3</summary>

- [`public void NavigateToColorSetting(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs#L41)
- [`public void ShowColorSettingConfirmPopup(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs#L155)
- [`private void ShowColorUnsetListPreviewPopup()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs#L179)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameSettingView · 1</summary>

- [`public void RefreshPlayerCellFrame(PlayerInfo playerCellData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingView.cs#L57)

</details>

<details>
<summary>Sekai.ScreenLayerScenario · 2</summary>

- [`private IEnumerator CollectBackgroundMovieBundleNames(ScenarioSceneData scenario, List<string> movieBundleNames)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerScenario.cs#L96)
- [`private IEnumerator DownloadFileListWithLoadingScreen(List<string> downloadFiles)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerScenario.cs#L111)

</details>

<details>
<summary>Sekai.ScreenLayerWorldmap · 2</summary>

- [`private static float GetAreaMapDepthY(WorldMapArea area)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerWorldmap.cs#L727)
- [`private void SortAreasByMapDepth(Dictionary<int, WorldMapArea> areas)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerWorldmap.cs#L3070)

</details>

<details>
<summary>Sekai.Service.PostUserPlayerFramePartsLayoutService · 5</summary>

- [`public UniTask<UserPlayerFrameEditPartsLayoutResponse> ExecuteAsync(int playerFrameId, UserPlayerFrameEditPartsLayoutRequest request, CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/PostUserPlayerFramePartsLayoutService.cs#L11)
- [`private void OnFinishAPI(APICore<UserPlayerFrameEditPartsLayoutRequest, UserPlayerFrameEditPartsLayoutResponse> apiCore)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/PostUserPlayerFramePartsLayoutService.cs#L45)
- [`private void OnInterruption()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/PostUserPlayerFramePartsLayoutService.cs#L79)
- [`public PostUserPlayerFramePartsLayoutService()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/PostUserPlayerFramePartsLayoutService.cs#L6)
- [`public bool get_IsSuccess()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/PostUserPlayerFramePartsLayoutService.cs#L84)

</details>

<details>
<summary>Sekai.UI.MusicSelectGridCell · 2</summary>

- [`private bool ShouldShowVocalLockObject()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs#L595)
- [`private void ShowAnotherVocalShopBalloon()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs#L622)

</details>

<details>
<summary>Sekai.UI.MusicSelectListCellContentsBase · 1</summary>

- [`protected bool ShouldShowVocalLockObject(MusicSelect.CellViewMode cellViewMode)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellContentsBase.cs#L561)

</details>

<details>
<summary>Sekai.UI.MusicSelectListCellHighLightContents · 1</summary>

- [`private void OnClickVocalLock()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellHighLightContents.cs#L153)

</details>

<details>
<summary>Sekai.UI.UIPartsUnitIcon.UnitSetting · 1</summary>

- [`public UnitSetting()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsUnitIcon.UnitSetting.cs#L6)

</details>

<details>
<summary>Sekai.UI.UIPartsUnitIcon · 2</summary>

- [`public void Setup(UnitType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsUnitIcon.cs#L11)
- [`public UIPartsUnitIcon()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsUnitIcon.cs#L6)

</details>

<details>
<summary>Sekai.UI.UIPartsWorldBloomEventBonusTargetSwitchGroup · 12</summary>

- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L36)
- [`private void OnDisable()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L41)
- [`private void OnFinishFadeOut(CanvasGroup fadeOutGroup, CanvasGroup fadeInGroup)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L46)
- [`public void SetActive(bool active)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L92)
- [`public void SetOnClickInfoButton(Action action)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L102)
- [`public void Setup()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L107)
- [`private bool SetupUnitIcons()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L126)
- [`private void StartAutoSwitch()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L289)
- [`private void StopAutoSwitch()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L319)
- [`private void SwitchDisplay()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L338)
- [`public UIPartsWorldBloomEventBonusTargetSwitchGroup()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L31)
- [`static UIPartsWorldBloomEventBonusTargetSwitchGroup()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsWorldBloomEventBonusTargetSwitchGroup.cs#L6)

</details>

<details>
<summary>Sekai.UIMovieTextureBase · 3</summary>

- [`protected GameObject AcquireMovieRenderTarget()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L11)
- [`protected CriManaMovieController GetMovieControllerFromRenderTarget()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L47)
- [`protected GameObject get_MovieRenderTarget()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L372)

</details>

<details>
<summary>Sekai.UIPartsMVIconGroup · 1</summary>

- [`public void Setup(MasterMusicAllModel musicAll, int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIPartsMVIconGroup.cs#L35)

</details>


## Removed methods

<details>
<summary>Sekai.Core.Live.SkillLogic · 1</summary>

- [`private bool IsScoreUpSkill()`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/Core/Live/SkillLogic.cs#L198)

</details>

<details>
<summary>Sekai.CustomProfile.TextContentView · 1</summary>

- [`public void set_FontId(int value)`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/CustomProfile/TextContentView.cs#L1298)

</details>

<details>
<summary>Sekai.MVCacheSettingData · 1</summary>

- [`public void AddCacheMVId(MusicCategory category, int id)`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/MVCacheSettingData.cs#L11)

</details>

<details>
<summary>Sekai.MVSaveSettingUtility · 1</summary>

- [`private static List<int> GetLocalCacheMVIdList(MusicCategory category, List<MasterMusicAll> masterMusicAllList)`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/MVSaveSettingUtility.cs#L115)

</details>

<details>
<summary>Sekai.MasterMusicModel · 1</summary>

- [`private List<MusicCategory> ConvertMusicCategories(string[] categories)`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/MasterMusicModel.cs#L98)

</details>

<details>
<summary>Sekai.PlayerFrameCell · 1</summary>

- [`private void AdjustFramePartsXPositionIfNeeded(PlayerFrameModel.PlayerFrameCellType type)`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/PlayerFrameCell.cs#L11)

</details>

<details>
<summary>Sekai.ScenarioBackgroundMovie · 2</summary>

- [`private UniTask Destroy()`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScenarioBackgroundMovie.cs#L11)
- [`private UniTask Stop()`](https://github.com/middlered/sekay/blob/0304080e19ebc6207dbf37bb7bcfe33f2c663cce/Sekai/ScenarioBackgroundMovie.cs#L144)

</details>

## Methods with over 20% body-summary change (523)

| Type | Method | Unmatched / total lines | Change |
|---|---|---:|---:|
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPageModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPageModel.cs) | [`public void SaveSortFilterData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPageModel.cs#L655) | 12/12 | 100.00% |
| [Sekai.Core.Live.NullSkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/NullSkillLogic.cs) | [`public NullSkillLogic()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/NullSkillLogic.cs#L6) | 2/2 | 100.00% |
| [Sekai.MVSaveSettingUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs) | [`public static List<string> GetMVBundleNameList(MusicCategory category, int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L889) | 58/58 | 100.00% |
| [Sekai.MusicVideoContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoContent.cs) | [`public MusicVideoContent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoContent.cs#L6) | 2/2 | 100.00% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs) | [`public MusicVideoListContent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs#L6) | 2/2 | 100.00% |
| [Sekai.Result.State.SoloItemRewardState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Result/State/SoloItemRewardState.cs) | [`public SoloItemRewardState(ScreenLayerFreeLiveResult result)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Result/State/SoloItemRewardState.cs#L6) | 3/3 | 100.00% |
| [Sekai.ScreenLayerAssetRemoving](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAssetRemoving.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAssetRemoving.cs#L45) | 2/2 | 100.00% |
| [Sekai.ScreenLayerAssetRemoving](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAssetRemoving.cs) | [`public ScreenLayerAssetRemoving()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAssetRemoving.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerAutoLiveFront](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAutoLiveFront.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAutoLiveFront.cs#L11) | 2/2 | 100.00% |
| [Sekai.ScreenLayerAutoLiveFront](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAutoLiveFront.cs) | [`public ScreenLayerAutoLiveFront()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAutoLiveFront.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerAutoLiveFront](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAutoLiveFront.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerAutoLiveFront.cs#L183) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBackground](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBackground.cs) | [`public ScreenLayerBackground()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBackground.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBackground](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBackground.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBackground.cs#L267) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBeginnerLoginBonus](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeginnerLoginBonus.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeginnerLoginBonus.cs#L135) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBeltBackground](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeltBackground.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeltBackground.cs#L11) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBeltBackground](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeltBackground.cs) | [`public ScreenLayerBeltBackground()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeltBackground.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBeltBackground](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeltBackground.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBeltBackground.cs#L118) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBlank](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlank.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlank.cs#L11) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBlank](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlank.cs) | [`public ScreenLayerBlank()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlank.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBlank](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlank.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlank.cs#L46) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBlockList](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlockList.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlockList.cs#L11) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBlockList](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlockList.cs) | [`public ScreenLayerBlockList()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlockList.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBlockList](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlockList.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBlockList.cs#L171) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBonds](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBonds.cs) | [`public ScreenLayerBonds()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBonds.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerBonds](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBonds.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerBonds.cs#L221) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCardDetail.cs) | [`public ScreenLayerCardDetail()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCardDetail.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerChallengeLiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs#L276) | 2/2 | 100.00% |
| [Sekai.ScreenLayerChallengeLiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs#L308) | 2/2 | 100.00% |
| [Sekai.ScreenLayerChallengeLiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs) | [`public ScreenLayerChallengeLiveCharacterSelect()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L110) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L157) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`public ScreenLayerCharacterArchiveCharacterSelect()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L330) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L412) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`public ScreenLayerCharacterRankCharacterSelect()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCommonCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCommonCharacterSelect.cs) | [`public ScreenLayerCommonCharacterSelect()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCommonCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L133) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L158) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`public ScreenLayerCostumeShopCharacterSelect()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`public ScreenLayerDeckEdit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerMultiLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs) | [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs#L837) | 6/6 | 100.00% |
| [Sekai.ScreenLayerMultiLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs#L888) | 6/6 | 100.00% |
| [Sekai.ScreenLayerMysekaiOtherProfile](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMysekaiOtherProfile.cs) | [`public ScreenLayerMysekaiOtherProfile()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMysekaiOtherProfile.cs#L6) | 2/2 | 100.00% |
| [Sekai.TutorialFilterStudio](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/TutorialFilterStudio.cs) | [`public TutorialFilterStudio()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/TutorialFilterStudio.cs#L6) | 2/2 | 100.00% |
| [Sekai.UI.CostumeSelectView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/CostumeSelectView.cs) | [`public CostumeSelectView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/CostumeSelectView.cs#L6) | 2/2 | 100.00% |
| [Sekai.UI.CostumeShopColorSelectView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/CostumeShopColorSelectView.cs) | [`public CostumeShopColorSelectView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/CostumeShopColorSelectView.cs#L6) | 2/2 | 100.00% |
| [Sekai.UI.UIPartsReleaseConditionsBalloon](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsReleaseConditionsBalloon.cs) | [`public UIPartsReleaseConditionsBalloon()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsReleaseConditionsBalloon.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live.KeepScoreSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/KeepScoreSkillEffect.cs) | [`public override float CalculateScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/KeepScoreSkillEffect.cs#L425) | 139/141 | 98.58% |
| [Sekai.Live.LifeConditionScoreSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LifeConditionScoreSkillEffect.cs) | [`public override float CalculateScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LifeConditionScoreSkillEffect.cs#L270) | 90/92 | 97.83% |
| [Sekai.Live.LifeConditionScoreSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LifeConditionScoreSkillEffect.cs) | [`public override float GetScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LifeConditionScoreSkillEffect.cs#L361) | 71/73 | 97.26% |
| [Sekai.Live.CharacterRankScoreUpSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/CharacterRankScoreUpSkillEffect.cs) | [`public override float CalculateScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/CharacterRankScoreUpSkillEffect.cs#L168) | 30/32 | 93.75% |
| [Sekai.Core.Live.SkillTextView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillTextView.cs) | [`public void Execute(LiveScore score, bool isEncore = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillTextView.cs#L31) | 149/159 | 93.71% |
| [Sekai.PlayerFrameCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs) | [`public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type = (PlayerFrameModel.PlayerFrameCellType)1)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs#L180) | 139/149 | 93.29% |
| [Sekai.Live.OtherMemberScoreUpReferenceRateSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/OtherMemberScoreUpReferenceRateSkillEffect.cs) | [`public override float CalculateScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/OtherMemberScoreUpReferenceRateSkillEffect.cs#L87) | 25/27 | 92.59% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void SetupVolume(float master, float bgm, float se, float voice)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2769) | 45/49 | 91.84% |
| [Sekai.PlayerFrameListCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameListCell.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameListCell.cs#L58) | 51/57 | 89.47% |
| [Sekai.PlayerFrameListCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameListCell.cs) | [`public void Setup(PlayerFrameModel model, PlayerFrameListCell.PlayerFrameListCellType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameListCell.cs#L134) | 170/190 | 89.47% |
| [Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs) | [`public void RefreshContent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs#L288) | 65/73 | 89.04% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void SetBGMVolume(float volume)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2657) | 31/35 | 88.57% |
| [Sekai.PlayerFrameCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs#L58) | 52/60 | 86.67% |
| [Sekai.Live.CharacterRankScoreUpSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/CharacterRankScoreUpSkillEffect.cs) | [`public override float GetScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/CharacterRankScoreUpSkillEffect.cs#L192) | 11/13 | 84.62% |
| [Sekai.UI.MusicSelectGridCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs) | [`protected override void OnClick()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs#L86) | 41/49 | 83.67% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public bool get_ExistsViewData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L587) | 20/24 | 83.33% |
| [Sekai.CharacterArchive.State.GachaCategoryVoicePageController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/GachaCategoryVoicePageController.cs) | [`public bool get_ExistsViewData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/GachaCategoryVoicePageController.cs#L396) | 20/24 | 83.33% |
| [Sekai.Core.Live.SkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs) | [`public SkillLogic()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs#L6) | 10/12 | 83.33% |
| [Sekai.Core.Live.SkillTextView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillTextView.cs) | [`public SkillTextView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillTextView.cs#L6) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void OnResumeForDetail()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L508) | 20/24 | 83.33% |
| [Sekai.Core.Live.SkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs) | [`public virtual float ScoreFactor(INote note, LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs#L241) | 114/138 | 82.61% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void SetVolumeSEPlayer(float volume, float masterVolume)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2760) | 17/21 | 80.95% |
| [Sekai.Core.VirtualLive.MusicVideoManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MusicVideoManager.cs) | [`public void MCBindObjects(List<PlayableDirector> playableDirectors, StageObject stageObject)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MusicVideoManager.cs#L1967) | 561/703 | 79.80% |
| [Sekai.ScreenLayerMusicVideoSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoSelect.cs) | [`public ScreenLayerMusicVideoSelect()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoSelect.cs#L6) | 7/9 | 77.78% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`private void OnFiltered(CharacterArchiveMysekaiSortFilterData filterData, Action onDecideFilter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L180) | 26/34 | 76.47% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public UnitType get_CurrentFilterUnitType()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L570) | 13/17 | 76.47% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs#L375) | 13/17 | 76.47% |
| [Sekai.ScreenLayerChallengeLiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerChallengeLiveCharacterSelect.cs#L313) | 29/39 | 74.36% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L162) | 29/39 | 74.36% |
| [Sekai.ScreenLayerCommonCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCommonCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCommonCharacterSelect.cs#L75) | 29/39 | 74.36% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L163) | 29/39 | 74.36% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnSwitchMasterClient(Player masterClient)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L3728) | 101/137 | 73.72% |
| [Sekai.PlayerFrameCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs) | [`public void HideTopCenterImage()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameCell.cs#L129) | 39/53 | 73.58% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public void SetTalkData(IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData> characterTalks, IReadOnlyDictionary<int, Character2DModel> character2Ds)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L326) | 11/15 | 73.33% |
| [Sekai.MasterMusic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterMusic.cs) | [`public MusicCategory[] get_Categories()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterMusic.cs#L11) | 71/97 | 73.20% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public void OnSwitchSortOrder(SortOrderBy orderBy)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L213) | 16/22 | 72.73% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public void SetFilterUnit(UnitType unitType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L302) | 16/22 | 72.73% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs#L61) | 16/22 | 72.73% |
| [Sekai.ScreenLayerPlayerFramePreview](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.cs#L11) | 83/115 | 72.17% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private void SetBlurCore(ScreenManager.BlurLayerTarget target, ScreenManager.BlurStackDirection dir = (ScreenManager.BlurStackDirection)0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L4826) | 377/525 | 71.81% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AssetBundleNames.cs) | [`public static string Get2DModeSekaiMVAssetBundleNameByMusicData(LiveMusicData musicData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AssetBundleNames.cs#L268) | 30/42 | 71.43% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs) | [`protected override void OnExitScene()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs#L56) | 10/14 | 71.43% |
| [Sekai.ScreenLayerFreeLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveMusicSelect.cs) | [`private void OnClickGoToMusicShop()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveMusicSelect.cs#L1040) | 10/14 | 71.43% |
| [Sekai.ScreenLayerFreeLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveMusicSelect.cs) | [`private void SwitchViewMode(ScreenLayerFreeLiveMusicSelect.Mode mode, MusicDifficulty musicDifficulty = (MusicDifficulty)5, bool forceUpdate = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveMusicSelect.cs#L1670) | 60/84 | 71.43% |
| [Sekai.ScreenLayerPlayerFrameSettingPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs) | [`private void OnSelectPlayerFrame(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs#L62) | 30/42 | 71.43% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void FadeStopSE(float fadeTime)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L255) | 10/14 | 71.43% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void StopEnvironmentSE(float fadeTime)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2833) | 10/14 | 71.43% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L417) | 29/41 | 70.73% |
| [Sekai.UI.UIPartsReleaseConditionsBalloon](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsReleaseConditionsBalloon.cs) | [`public void Setup(UIPartsReleaseConditionsBalloon.ViewData viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsReleaseConditionsBalloon.cs#L66) | 19/27 | 70.37% |
| [Sekai.LiveModeButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs) | [`private void InitializeLiveMode(MasterMusicAll nextMusicAll, bool isCheckParameter, int musicVocalId = 0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L311) | 237/337 | 70.33% |
| [Sekai.MusicSelectDifficultyButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelectDifficultyButton.cs) | [`public void UpdateDifficultyButton(MusicDifficulty difficultyType, MusicViewDataBase selectMusicCellData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelectDifficultyButton.cs#L115) | 227/323 | 70.28% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs) | [`public void ClearFilteredTag()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs#L268) | 9/13 | 69.23% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs) | [`protected override void CreateItemDataList(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs#L58) | 18/26 | 69.23% |
| [Sekai.LiveModeButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs) | [`private void InitializeMode(MasterMusicAll musicAll, bool isMvOnly, int musicVocalId = 0, bool shouldKeepDisplayMode = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveModeButton.cs#L491) | 152/222 | 68.47% |
| [Sekai.MVSaveSettingUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs) | [`public static void AddMVCache(LobbyMonitorData monitorData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L119) | 17/25 | 68.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void UpdateFade()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1076) | 33/49 | 67.35% |
| [Sekai.Live.KeepScoreSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/KeepScoreSkillEffect.cs) | [`public override float GetScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/KeepScoreSkillEffect.cs#L440) | 4/6 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public MusicScoreData get_AppliedMusicScoreData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L338) | 8/12 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L148) | 8/12 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L251) | 8/12 | 66.67% |
| [Sekai.ScreenLayerMultiLiveCountDown](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveCountDown.cs) | [`protected override void OnExitScene()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveCountDown.cs#L29) | 4/6 | 66.67% |
| [Sekai.ScreenLayerMultiLiveCountDown](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveCountDown.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveCountDown.cs#L79) | 4/6 | 66.67% |
| [Sekai.ScreenLayerPlayerFrameSettingModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs) | [`public void UpdatePlayerCellFrameId(int playerFrameId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs#L276) | 8/12 | 66.67% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaController.cs) | [`private void SeupAreaChangeIcons(AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaController.cs#L3280) | 63/95 | 66.32% |
| [Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Voice/Live/LiveCategoryVoicePageModel.cs) | [`private SortFilterDisplayStatus CreateSortFilterDisplayStatus()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Voice/Live/LiveCategoryVoicePageModel.cs#L988) | 43/65 | 66.15% |
| [Sekai.ScreenLayerCollectionGachaResaleShopTopPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs) | [`private void OnFilterOK(CollectionGachaResaleShopSortFilterConfig newFilter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs#L239) | 30/46 | 65.22% |
| [Sekai.ScreenLayerPlayerFrameSettingView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingView.cs) | [`public void RefreshView(ScreenLayerPlayerFrameSettingModel model)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingView.cs#L72) | 26/40 | 65.00% |
| [Sekai.ScenarioBackgroundMovie](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs) | [`public void Initialize(ColorFader frontCoverFader)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L63) | 68/106 | 64.15% |
| [Sekai.CardUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardUtility.cs) | [`public static bool IsUnitFilteringTarget(MasterCard masterCard, CardList.FilterUnit filterUnit)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardUtility.cs#L6530) | 21/33 | 63.64% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public MusicScoreData get_AppliedMusicScoreData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1162) | 7/11 | 63.64% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnDecidedSearch()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L59) | 21/33 | 63.64% |
| [Sekai.StreamingLive.LobbyMultiplayController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyMultiplayController.cs) | [`protected override void AfterRejoin()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyMultiplayController.cs#L11) | 14/22 | 63.64% |
| [Sekai.UI.CostumeSelectView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/CostumeSelectView.cs) | [`public void UpdateSelectedCostumeInfo(SelectedCostumeView.ViewModel viewModel)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/CostumeSelectView.cs#L119) | 7/11 | 63.64% |
| [Sekai.MyListDifficultyButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MyListDifficultyButton.cs) | [`private void UpdateDisplayButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MyListDifficultyButton.cs#L214) | 113/179 | 63.13% |
| [Sekai.MultiLive.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs) | [`public void ReStartLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs#L2531) | 58/92 | 63.04% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs) | [`public void ResetScrollVelocity()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs#L287) | 17/27 | 62.96% |
| [Sekai.MVSaveSettingUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs) | [`private static long GetLocalMVTotalSize(MusicCategory category, MVCacheSettingType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L638) | 152/242 | 62.81% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`private void OnOtherPlayerPropertyChanged(Player other, HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L1179) | 150/240 | 62.50% |
| [Sekai.ScreenLayerMusicVideoCellPhone](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.cs) | [`public void SetupMusicSelect(ScreenLayerMusicVideoCellPhone.MusicSelectData musicSelectData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.cs#L330) | 71/115 | 61.74% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`public void AttachModelEffect(ScenarioModelView.ModelEffectType effectType, int character2dId, float intensity = 1)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L443) | 48/78 | 61.54% |
| [Sekai.Core.Live.CheerfulCarnivalSkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/CheerfulCarnivalSkillLogic.cs) | [`public void ActivateSkillData(string userId, int userIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/CheerfulCarnivalSkillLogic.cs#L20) | 99/161 | 61.49% |
| [Sekai.MultiLive.MultiLiveRoomBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs) | [`public override void CloseMatchmake()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs#L236) | 51/83 | 61.45% |
| [Sekai.MusicUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs) | [`public static List<MusicItemData> CreateMusicVideoItemDataList(Dictionary<int, MusicViewDataBase> allMusicViewDataBases, CategoryTabType tag, MusicVideoFilterKey filterKey)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicUtility.cs#L1281) | 86/140 | 61.43% |
| [Sekai.MusicDifficultyClearStatusInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicDifficultyClearStatusInfo.cs) | [`public void Setup(MasterMusicAllModel musicAll, MusicClearStatus clearStatus, bool hasCustomScore = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicDifficultyClearStatusInfo.cs#L46) | 35/57 | 61.40% |
| [Sekai.ScreenLayerMusicVideoCellPhone](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.cs) | [`public void SetMusicData(ScreenLayerMusicVideoCellPhone.MusicSelectData musicSelectData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.cs#L200) | 35/57 | 61.40% |
| [Sekai.MultiLive.MultiLiveRoomBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs) | [`protected virtual void OnMessageReceiveCountDown(ref MessagePacketData receiveData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs#L1571) | 22/36 | 61.11% |
| [Sekai.Core.VirtualLive.MCState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MCState.cs) | [`public void Init(long timeMs, LivePerformanceManager livePerformanceManager)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MCState.cs#L1145) | 97/159 | 61.01% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private void OnFinishLoadBackground(AssetBundleLoader loader, float duration)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L5244) | 261/429 | 60.84% |
| [Sekai.CharacterArchive.Mysekai.MysekaiState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/MysekaiState.cs) | [`private void SaveTalkData(CharacterArchiveMysekaiCharacterTalkDataCache talkDataCache, int pageCharacterId, IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData> talkDataList)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/MysekaiState.cs#L1577) | 18/30 | 60.00% |
| [Sekai.CheerfulCarnival.EventInterimResultAnnounceState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs) | [`public EventInterimResultAnnounceState(ScreenLayerCheerfulCarnivalTop owner, EventMainState parent)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs#L6) | 3/5 | 60.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public IngameBGMPlayer TakeIngameBGMPlayer()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L327) | 6/10 | 60.00% |
| [Sekai.Core.VirtualLive.StageManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/StageManager.cs) | [`public StageObject SpawnStage(StageModelData stageModelData, LivePerformanceManager livePerformanceManager, VirtualLiveAddonSettings addonSettings, bool useMcExtension)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/StageManager.cs#L2350) | 583/975 | 59.79% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private void AttachScenarioEffectToCharacter(int character2dId, string assetBundleName, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L496) | 56/94 | 59.57% |
| [Sekai.StreamingLive.Utility.StreamingLiveUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs) | [`public static bool IsActiveLobbyEntranceView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs#L1672) | 76/128 | 59.38% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`private void UpdatePublishRoomButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L2342) | 23/39 | 58.97% |
| [Sekai.ScreenLayerSerialCodeStampRallyPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs#L11) | 46/78 | 58.97% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private void OnTalkWindowOnHalfLetter(int characterId, bool isLastLetter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L5806) | 128/218 | 58.72% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private void DetachScenarioEffectToCharacter(int character2dId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L1695) | 54/92 | 58.70% |
| [Sekai.RankLive.Matching.FindOpponentState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FindOpponentState.cs) | [`private void OnClickFixOpponentButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FindOpponentState.cs#L33) | 65/111 | 58.56% |
| [Sekai.CharacterArchive.CharacterArchiveAreaTalkCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/CharacterArchiveAreaTalkCell.cs) | [`public void Setup(CharacterArchiveAreaTalkCell.ViewData viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/CharacterArchiveAreaTalkCell.cs#L20) | 144/246 | 58.54% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private void EnableBlurCore(ScreenManager.BlurLayerTarget target)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L1418) | 48/82 | 58.54% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private bool AdvancePreviewTime()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L18) | 25/43 | 58.14% |
| [Sekai.ScreenLayerMultiLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs#L713) | 69/119 | 57.98% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs) | [`protected void ListViewOnExecuteSnapEnd()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs#L151) | 27/47 | 57.45% |
| [Sekai.ChangeVocalSubWindowDialog](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs) | [`public void Setup(int musicId, int vocalId, bool isSelectOnly = false, Action onApplyVocal, Func<MasterMusicVocalModel, bool> vocalFilter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs#L297) | 359/627 | 57.26% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs) | [`private void CheckNeedRefreshArea()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs#L556) | 182/318 | 57.23% |
| [Sekai.Core.VirtualLive.MCTimelineStateBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MCTimelineStateBase.cs) | [`public virtual void Init(long timeMs, LivePerformanceManager livePerformanceManager)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MCTimelineStateBase.cs#L112) | 111/195 | 56.92% |
| [Sekai.AreaDataController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs) | [`private void AttachEvents(Transform targetTrans)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L142) | 211/371 | 56.87% |
| [Sekai.GachaMemberDetailDialog](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GachaMemberDetailDialog.cs) | [`private bool ShouldHideBonusDetailContents(MasterGacha master)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GachaMemberDetailDialog.cs#L247) | 50/88 | 56.82% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L3137) | 113/199 | 56.78% |
| [Sekai.Core.VirtualLive.MusicVideoManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MusicVideoManager.cs) | [`public void BindObjects(List<PlayableDirector> playableDirectors, MusicVideoData musicVideoData, StageModelData stageModelData, VirtualLiveAddonSettings addonSettings, int[] character3dIds)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/VirtualLive/MusicVideoManager.cs#L941) | 638/1126 | 56.66% |
| [Sekai.CheerfulCarnival.MatchingScreenPartyMatching](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs) | [`private void UpdatePublishRoomButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs#L651) | 26/46 | 56.52% |
| [Sekai.ScreenLayerSerialCodeStampRally](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRally.cs) | [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRally.cs#L91) | 13/23 | 56.52% |
| [Sekai.UITextTypingPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UITextTypingPlayer.cs) | [`public void Play(MonoBehaviour executor, string text, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UITextTypingPlayer.cs#L58) | 13/23 | 56.52% |
| [Sekai.PlayListWorldsController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldsController.cs) | [`public void Setup(int currentAreaId, Action<PlayListWorldCell> onClickCell, Action<PlayListWorldCell> onSelectedCell, Action<PlayListWorldCell, int> onSelectGroupArea, RectTransform rect, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldsController.cs#L1655) | 1055/1871 | 56.39% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`private void HandleJoinRankMatchResponse(uint cmd, uint status, byte[] payload)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L403) | 121/215 | 56.28% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageModel.cs) | [`private SortFilterDisplayStatus CreateSortFilterDisplayStatus(List<string> candidates)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageModel.cs#L354) | 36/64 | 56.25% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void OnResume()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L459) | 36/64 | 56.25% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public void UpdatePageIndex(int pageIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L560) | 5/9 | 55.56% |
| [Sekai.CharacterArchive.State.GachaCategoryVoicePageController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/GachaCategoryVoicePageController.cs) | [`private void Sekai.CharacterArchive.Voice.IVoicePageController.UpdatePageIndex(int pageIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/GachaCategoryVoicePageController.cs#L303) | 5/9 | 55.56% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L431) | 5/9 | 55.56% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void SetInteractive(bool interactive)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L704) | 5/9 | 55.56% |
| [Sekai.ScreenLayerPlayerFrameSettingPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs) | [`private void ShowPlayerFrameListPreview()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs#L219) | 25/45 | 55.56% |
| [Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageModel.cs) | [`private SortFilterDisplayStatus CreateSortFilterDisplayStatus()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageModel.cs#L126) | 27/49 | 55.10% |
| [Sekai.ScreenLayerGachaResult](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerGachaResult.cs) | [`private void SetupExchangeHeader(MasterGacha masterGacha, MasterGachaBehavior viewBehavior)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerGachaResult.cs#L2074) | 108/196 | 55.10% |
| [Sekai.CustomProfile.TextContentView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CustomProfile/TextContentView.cs) | [`public int get_FontId()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CustomProfile/TextContentView.cs#L1055) | 146/266 | 54.89% |
| [Sekai.UIPartsGroupMusicDifficultyClearStatus](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs) | [`public void Setup(MusicSelectCellBase.ViewData viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs#L291) | 17/31 | 54.84% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs) | [`private void OnSuccessMasterLiveStartApi(MasterRankLiveStartResponse response)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs#L1088) | 58/106 | 54.72% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs#L2467) | 24/44 | 54.55% |
| [Sekai.TutorialUnitSelectSekaiInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/TutorialUnitSelectSekaiInfo.cs) | [`private void ChangeUnitInfo()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/TutorialUnitSelectSekaiInfo.cs#L120) | 24/44 | 54.55% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs) | [`public static MusicScoreData ConvertToMusicScoreData(UserCustomMusicScorePublishedResponse response, HashSet<string> bookmarkedIdSet)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs#L6) | 69/127 | 54.33% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L380) | 26/48 | 54.17% |
| [Sekai.RankLive.Matching.ScreenLayerRankLiveMatching](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs) | [`private void SafelyDisconnect(Action onDisconnected)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs#L496) | 84/156 | 53.85% |
| [Sekai.SelectPlayerFrameCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SelectPlayerFrameCell.cs) | [`public void Setup(PlayerFrameModel model, bool isSelect, Action<int> onTap, Action<int> onLongPress)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SelectPlayerFrameCell.cs#L21) | 63/117 | 53.85% |
| [Sekai.AreaFocusSelector](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaFocusSelector.cs) | [`public List<Transform> GetForcusCandidate(ActionSetController actionSetController, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaFocusSelector.cs#L250) | 449/837 | 53.64% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs) | [`private void SetAreaName()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs#L3420) | 23/43 | 53.49% |
| [Sekai.RankLive.Matching.FinalConfirmationState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FinalConfirmationState.cs) | [`private void OnClickFinalConfirmButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FinalConfirmationState.cs#L301) | 32/60 | 53.33% |
| [Sekai.UIPartsGroupMusicDifficultyClearStatus](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs) | [`public void Setup(MusicViewDataBase viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs#L319) | 16/30 | 53.33% |
| [Sekai.SuiteMaster](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SuiteMaster.cs) | [`public void SetMasterDataResponseIfNeeded(SuiteMaster cacheMaster)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SuiteMaster.cs#L11) | 2520/4738 | 53.19% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private void RemoveBlurTarget(ScreenManager.BlurLayerTarget target)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L4419) | 34/64 | 53.12% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnClearMusicFilter()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L37) | 9/17 | 52.94% |
| [Sekai.ScenarioBackgroundMovie](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs) | [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L245) | 20/38 | 52.63% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private void CheckAndChangeCostume(int characterId, string costumeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L925) | 42/80 | 52.50% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs) | [`public void PlaySystemVoice(string voiceFileName, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs#L150) | 11/21 | 52.38% |
| [Sekai.UI.MusicSelectListCellContentsBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellContentsBase.cs) | [`public virtual void Setup(MusicSelectCellBase.ViewData data, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellContentsBase.cs#L117) | 171/327 | 52.29% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs) | [`private void OnSuccessSlaveLiveStartApi(SlaveRankLiveStartResponse response)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs#L1161) | 26/50 | 52.00% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`private void OnMyPlayerPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L1135) | 39/75 | 52.00% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void OnChangeVocal()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L641) | 28/54 | 51.85% |
| [Sekai.AreaUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs) | [`public static bool CanExistArea(int areaId, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L52) | 43/83 | 51.81% |
| [Sekai.MasterDataManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs) | [`public List<int> GetMasterEventStoryIdsByUnit(UnitType unit)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterDataManager.cs#L16772) | 180/348 | 51.72% |
| [Sekai.ScreenLayerCollectionGachaResaleShopTopView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCollectionGachaResaleShopTopView.cs) | [`public void Setup(ScreenLayerCollectionGachaResaleShopTopModel model, Action<UIPartsLeftTabListCellBase.ViewData> onSelectTab, Action<ListViewItem, int> onCreateCell, Action<SortOrderBy> onChangeSortOrderBy, Action onClickFilter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCollectionGachaResaleShopTopView.cs#L11) | 64/124 | 51.61% |
| [Sekai.UI.MusicSelectListCellNeutralContents](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellNeutralContents.cs) | [`public override void Setup(MusicSelectCellBase.ViewData viewData, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellNeutralContents.cs#L207) | 36/70 | 51.43% |
| [Sekai.ScreenLayerMusicVideoSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoSelect.cs) | [`protected MusicViewDataBase[] SortDisplayDataList(MusicViewDataBase[] cellDatas, MusicVideoSortKey musicSelectSortType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoSelect.cs#L1290) | 174/340 | 51.18% |
| [Sekai.UIMovieTexture](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTexture.cs) | [`public override UniTask<MovieLoadResult> Load(string assetBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTexture.cs#L65) | 25/49 | 51.02% |
| [Sekai.CheerfulCarnival.LiveRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/LiveRoom.cs) | [`protected override void OnSwitchMasterClient(Player masterClient)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/LiveRoom.cs#L207) | 31/61 | 50.82% |
| [Sekai.MVSaveSettingUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs) | [`public static void AddMVCache(BootDataBase bootData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MVSaveSettingUtility.cs#L71) | 35/69 | 50.72% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private List<ScenarioModelView> LoadLayoutCharacter(ScenarioCueData cueData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L3163) | 440/868 | 50.69% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnRoomPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L3477) | 164/324 | 50.62% |
| [Sekai.AreaDataController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs) | [`private void Initialize(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L927) | 131/261 | 50.19% |
| [Sekai.UI.MusicSelectGridCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs) | [`public override void Setup(MusicSelectCellBase.ViewData viewData, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode, Action<bool, int> onCheckCellEvent)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs#L289) | 133/265 | 50.19% |
| [Sekai.ChangeVocalSubWindowDialog](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs) | [`private void OnTransition(int musicVocalId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChangeVocalSubWindowDialog.cs#L272) | 4/8 | 50.00% |
| [Sekai.Live.OtherMemberScoreUpReferenceRateSkillEffect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/OtherMemberScoreUpReferenceRateSkillEffect.cs) | [`public override float GetScoreFactor(LiveScore score)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/OtherMemberScoreUpReferenceRateSkillEffect.cs#L631) | 2/4 | 50.00% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`public UniTask<bool> Free(string key, GameObject owner, MovieController expectedController)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L121) | 20/40 | 50.00% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListContent.cs) | [`protected override void UpdateSelectedDataDisplay(MusicItemData data)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListContent.cs#L269) | 6/12 | 50.00% |
| [Sekai.MusicMyListSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListSelectContent.cs) | [`protected override void UpdateSelectedDataDisplay(MusicItemData data)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListSelectContent.cs#L267) | 6/12 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs) | [`public void ShowHeaderImmediate()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs#L309) | 4/8 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public MusicDifficulty get_AppliedDifficulty()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1146) | 8/16 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public void CancelPrepareSyncPlayback()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L20) | 4/8 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnSelectedMusicDifficulty(int index)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L176) | 4/8 | 50.00% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs) | [`protected override void UpdateSelectedDataDisplay(MusicItemData data)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs#L240) | 6/12 | 50.00% |
| [Sekai.PlayerFrameModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs) | [`private void InitializeMasterData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayerFrameModel.cs#L130) | 22/44 | 50.00% |
| [Sekai.ScreenLayerMusicVideoCellPhone.MusicSelectData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.MusicSelectData.cs) | [`public bool EnabledChangeVocal()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.MusicSelectData.cs#L33) | 22/44 | 50.00% |
| [Sekai.ScreenLayerWorldmap](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerWorldmap.cs) | [`private void OnClickArea(WorldMapArea area)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerWorldmap.cs#L1230) | 180/364 | 49.45% |
| [Sekai.RankLive.Realtime.RankMatchLiveRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/RankMatchLiveRoom.cs) | [`protected override void OnLeavePlayer(string userId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/RankMatchLiveRoom.cs#L185) | 29/59 | 49.15% |
| [Sekai.UI.MusicSelectGridView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridView.cs) | [`private void UnityEngine.UI.LoopScrollDataSource.ProvideData(Transform trans, int index)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridView.cs#L821) | 52/106 | 49.06% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs) | [`private void LeaveRoom(Action onLeaved)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs#L217) | 25/51 | 49.02% |
| [Sekai.ScenarioAssetInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioAssetInfo.cs) | [`private void EnqueueAssetBundles(ScenarioSceneData scenario)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioAssetInfo.cs#L413) | 284/582 | 48.80% |
| [Sekai.FriendViewData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/FriendViewData.cs) | [`public FriendViewData(string name, string comment, bool isFavorite, LoginStatus status, long registerDate, int playerFrameId = 0, CardThumbnailViewDataBase leaderCardInfo, HonorInfo[] honorInfoes, PlayerFrameModel playerFrameModel)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/FriendViewData.cs#L123) | 36/74 | 48.65% |
| [Sekai.ScreenLayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayer.cs) | [`private IScreenInOutAnim CreateAlphaAnimation(float start, float target, bool includeChild)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayer.cs#L44) | 15/31 | 48.39% |
| [Sekai.ScreenLayerPlayerFrameSettingPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs) | [`private void SetPlayerFrame()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingPresenter.cs#L95) | 15/31 | 48.39% |
| [Sekai.TutorialUnitSelectSekaiInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/TutorialUnitSelectSekaiInfo.cs) | [`public void StartScreenUnitInfo()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/TutorialUnitSelectSekaiInfo.cs#L536) | 138/286 | 48.25% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateNameEditInputFieldText()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L1213) | 13/27 | 48.15% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private void EnableBlur(ScreenManager.BlurLayerTarget target)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L1294) | 50/104 | 48.08% |
| [Sekai.RankLive.Matching.ScreenLayerRankLiveMatching](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs) | [`public MatchingSubState GetCurrentSubStateType()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs#L25) | 24/50 | 48.00% |
| [Sekai.BaseMusicSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BaseMusicSelectContent.cs) | [`protected void OnExecuteSnapEnd()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BaseMusicSelectContent.cs#L106) | 27/57 | 47.37% |
| [Sekai.UI.UIPartsEventBreakTimeGauge](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsEventBreakTimeGauge.cs) | [`public void UpdateView(EventBreakTimeViewData viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L428) | 9/19 | 47.37% |
| [Sekai.LiveDeckData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveDeckData.cs) | [`public LiveDeckData(MultiLivePartyMember member)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/LiveDeckData.cs#L12) | 211/447 | 47.20% |
| [Sekai.CharacterArchive.State.GachaCategoryVoicePageController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/GachaCategoryVoicePageController.cs) | [`private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/GachaCategoryVoicePageController.cs#L222) | 35/75 | 46.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnClearTagFilter()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L48) | 7/15 | 46.67% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`protected override void OnRoomPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L1442) | 119/255 | 46.67% |
| [Sekai.RankLive.Realtime.MatchingRoomHandler](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/MatchingRoomHandler.cs) | [`public void Send(Request<MatchingRoomStatusDefine.MessageId> request, bool isReliable = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/MatchingRoomHandler.cs#L17) | 136/292 | 46.58% |
| [Sekai.MasterSystemLive2DModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterSystemLive2DModel.cs) | [`public MasterSystemLive2DModel(MasterSystemLive2D master)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterSystemLive2DModel.cs#L6) | 33/71 | 46.48% |
| [Sekai.ItemDebugData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ItemDebugData.cs) | [`private Dictionary<string, int> GetPlayerFrameAll()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ItemDebugData.cs#L2540) | 45/97 | 46.39% |
| [Sekai.ScreenLayerArea](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerArea.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerArea.cs#L143) | 36/78 | 46.15% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs) | [`private void JoinRoom()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/MatchingState.cs#L142) | 56/122 | 45.90% |
| [Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs) | [`private void OnChangeVocal()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs#L323) | 127/277 | 45.85% |
| [Sekai.ChallengeLiveFinalConfirmStageInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChallengeLiveFinalConfirmStageInfo.cs) | [`public void Setup(int characterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChallengeLiveFinalConfirmStageInfo.cs#L40) | 130/284 | 45.77% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaController.cs) | [`public void InstantiateArea(int areaId, Vector3 cameraPosition, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaController.cs#L1075) | 189/415 | 45.54% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public bool get_IsEnabledUnitFilter()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L617) | 5/11 | 45.45% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs#L70) | 10/22 | 45.45% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void Update()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1050) | 15/33 | 45.45% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void SetVirtualLiveSeVolume(float volume)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2751) | 5/11 | 45.45% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyController.cs) | [`public override void CheckGoToLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyController.cs#L188) | 140/310 | 45.16% |
| [Sekai.MultiplayCore](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiplayCore.cs) | [`protected void SetupProtocol(MultiplayCore.ServerType serverType, UserDiarkisAuthResponse info)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiplayCore.cs#L184) | 245/543 | 45.12% |
| [Sekai.AreaUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs) | [`public static bool CanDisplayArea(int areaId, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L19) | 18/40 | 45.00% |
| [Sekai.MultiLive.MultiLiveRoomBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs) | [`protected void StartMatchingBackgroundProcess(int executeRoomStep, Action freematchRegisterMatchmake)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs#L2786) | 39/87 | 44.83% |
| [Sekai.Core.Live.CheerfulCarnivalLiveController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/CheerfulCarnivalLiveController.cs) | [`private void MultiLiveReady()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/CheerfulCarnivalLiveController.cs#L104) | 21/47 | 44.68% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void Pause()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L1450) | 8/18 | 44.44% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void Resume()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2503) | 8/18 | 44.44% |
| [Sekai.CheerfulCarnival.MatchingScreenPartyMatching](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs) | [`private void SetupPrivateRoom()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs#L549) | 35/79 | 44.30% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyController.cs) | [`public override void CheckGoToAfterEvent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyController.cs#L11) | 118/268 | 44.03% |
| [Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs) | [`public void HideAllLines()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs#L332) | 99/225 | 44.00% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnFocusMusicFilter()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L94) | 11/25 | 44.00% |
| [Sekai.ChallengeLiveCharacterSelectCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChallengeLiveCharacterSelectCell.cs) | [`public override void Setup(MasterGameCharacter master, int index)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChallengeLiveCharacterSelectCell.cs#L161) | 28/64 | 43.75% |
| [Sekai.CheerfulCarnival.EventInterimResultAnnounceState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs#L120) | 14/32 | 43.75% |
| [Sekai.ScreenLayerCollectionGachaResaleShopTopPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs) | [`private void OnSelectTab(UIPartsLeftTabListCellBase.ViewData viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCollectionGachaResaleShopTopPresenter.cs#L273) | 28/64 | 43.75% |
| [Sekai.CheerfulCarnival.CarnivalRoomBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/CarnivalRoomBase.cs) | [`protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/CarnivalRoomBase.cs#L1496) | 238/546 | 43.59% |
| [Sekai.UIMovieTextureBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs) | [`public virtual UniTask<MovieLoadResult> Load(string assetBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L139) | 20/46 | 43.48% |
| [Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageModel.cs) | [`public void SetFilterData(CharacterArchiveMysekaiSortFilterData.ReadStatus readStatus, int[] unCheckedCharacterIds)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageModel.cs#L668) | 23/53 | 43.40% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void RestartMatchingRoom(MatchingRoom.RoomResetType resetType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L4080) | 44/102 | 43.14% |
| [Sekai.OutGameController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/OutGameController.cs) | [`public void PlayAreaBGM(int areaId, MasterAreaPlaylist playlist)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/OutGameController.cs#L659) | 47/109 | 43.12% |
| [Sekai.CheerfulCarnival.CarnivalRoomBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/CarnivalRoomBase.cs) | [`protected override void ResponseJoinPostProcess(uint cmd, uint status, byte[] payload)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/CarnivalRoomBase.cs#L1894) | 56/130 | 43.08% |
| [Sekai.RankLive.Realtime.MatchingMatchMaker](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/MatchingMatchMaker.cs) | [`public MatchingMatchMaker(IConnection<MatchingRoomStatusDefine.MessageId> roomHandler)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/MatchingMatchMaker.cs#L6) | 18/42 | 42.86% |
| [Sekai.RankLive.Realtime.RankMatchLiveRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/RankMatchLiveRoom.cs) | [`private void OnMyPlayerPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/RankMatchLiveRoom.cs#L228) | 21/49 | 42.86% |
| [Sekai.RankLive.Realtime.RankMatchLiveRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/RankMatchLiveRoom.cs) | [`public RankMatchLiveRoom()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/RankMatchLiveRoom.cs#L6) | 12/28 | 42.86% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void OnMainDeckSetting()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L438) | 9/21 | 42.86% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void CancelLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L28) | 6/14 | 42.86% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void OnDownloadError()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L884) | 6/14 | 42.86% |
| [Sekai.ScreenLayerMusicVideoCellPhone](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.cs) | [`public void SetupFinalConfirm(int musicId, int vocalId, MusicDifficulty difficulty, LiveType liveType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicVideoCellPhone.cs#L264) | 45/105 | 42.86% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs) | [`private void SetupPresenter()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs#L165) | 49/115 | 42.61% |
| [Sekai.DeckUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/DeckUtility.cs) | [`public static float GetDeckEventBonus(MasterEvent masterEvent, DeckView.DeckData deckData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/DeckUtility.cs#L1062) | 89/211 | 42.18% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs) | [`protected virtual void ListViewOnCreateCell(ListViewItem item, int listIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs#L104) | 32/76 | 42.11% |
| [Sekai.CharacterArchiveAreaTalkLockSubWindowDialog](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchiveAreaTalkLockSubWindowDialog.cs) | [`public void Setup(CharacterArchiveAreaTalkCell.ViewData data)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchiveAreaTalkLockSubWindowDialog.cs#L11) | 61/145 | 42.07% |
| [Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs) | [`public UniTask<bool> Prepare()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs#L159) | 13/31 | 41.94% |
| [Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs) | [`public UniTask<bool> PrepareForRendering()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs#L185) | 13/31 | 41.94% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void SetupView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L942) | 13/31 | 41.94% |
| [Sekai.ScreenLayerMusicShopBase<__Il2CppFullySharedGenericType>](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicShopBase%253C__Il2CppFullySharedGenericType%253E.cs) | [`protected virtual void CreateViewData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMusicShopBase%253C__Il2CppFullySharedGenericType%253E.cs#L138) | 208/498 | 41.77% |
| [Sekai.RankLive.Matching.OtherScreenState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/OtherScreenState.cs) | [`public void OnUpdate()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/OtherScreenState.cs#L43) | 20/48 | 41.67% |
| [Sekai.UIMovieTextureBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs) | [`public virtual UniTask<MovieLoadResult> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L174) | 20/48 | 41.67% |
| [Sekai.WorldMapArea](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/WorldMapArea.cs) | [`private void SetupBalloon(UserArea userArea, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/WorldMapArea.cs#L669) | 98/236 | 41.53% |
| [Sekai.MasterAreaModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterAreaModel.cs) | [`public MasterAreaModel(MasterArea master)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterAreaModel.cs#L6) | 44/106 | 41.51% |
| [Sekai.ScreenLayerWorldmap](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerWorldmap.cs) | [`private void UpdateReallityCollaboAreas()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerWorldmap.cs#L3440) | 253/611 | 41.41% |
| [Sekai.AreaUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs) | [`public static string GetAssetBundleName(MasterArea area)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L289) | 24/58 | 41.38% |
| [Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs) | [`public override UniTask<MovieLoadResult> Load(string assetBundleName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs#L51) | 24/58 | 41.38% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveLoading.cs) | [`private void OnFinishTransitionFadeOut()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveLoading.cs#L439) | 14/34 | 41.18% |
| [Sekai.ScreenLayerOtherProfileBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerOtherProfileBase.cs) | [`private void OnClickCommunityReportButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerOtherProfileBase.cs#L735) | 32/78 | 41.03% |
| [Sekai.AreaUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs) | [`public static bool IsLimitedArea(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L780) | 18/44 | 40.91% |
| [Sekai.Core.Live.SoloSkillTextViewGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SoloSkillTextViewGroup.cs) | [`public void Load()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SoloSkillTextViewGroup.cs#L140) | 164/402 | 40.80% |
| [Sekai.ScenarioBackgroundMovie](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs) | [`private UniTask<MovieLoadResult> Load()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L190) | 11/27 | 40.74% |
| [Sekai.CardUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardUtility.cs) | [`private static string GetValueByDataType(string dataType, string valueFormat, MasterSkill skill, List<KeyValuePair<int, MasterSkillEffectDetail>> skillEffectDetails, MasterSkillEffect[] skillEffects, int skillLv, bool isCharacterRankMax, int characterId, string matchStr, string skillEffectIdStr)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardUtility.cs#L5671) | 216/532 | 40.60% |
| [Sekai.ScenarioBackgroundMovie](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs) | [`public UniTask Play()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L284) | 15/37 | 40.54% |
| [Sekai.CharacterArchive.State.StampState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/StampState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/State/StampState.cs#L425) | 23/57 | 40.35% |
| [Sekai.CardSkillInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardSkillInfo.cs) | [`public void Setup(CardViewDataBase cardViewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CardSkillInfo.cs#L128) | 4/10 | 40.00% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailModel.cs) | [`public void AddPreviewCurrentMusicTime(float time)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailModel.cs#L19) | 4/10 | 40.00% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`public IEnumerator LoadMovie(List<string> backgroundMovieBundleNames)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L4232) | 8/20 | 40.00% |
| [Sekai.UI.BeginnerMissionView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/BeginnerMissionView.cs) | [`public BeginnerMissionCell.ViewData SetContentFirstIndex(int id)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/BeginnerMissionView.cs#L775) | 20/50 | 40.00% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs) | [`protected override void UpdateHighlightedCellData(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicVideoListContent.cs#L166) | 45/113 | 39.82% |
| [Sekai.MultiLive.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs) | [`protected override void OnRoomPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs#L2283) | 25/63 | 39.68% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs) | [`private static MusicScoreData CreateMusicScoreDataFromResponse(UserCustomMusicScorePublishedResponse response, HashSet<string> bookmarkedIdSet)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs#L246) | 25/63 | 39.68% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListContent.cs) | [`protected override void CreateItemDataList(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListContent.cs#L45) | 26/66 | 39.39% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`protected override void OnEnterPlayer(string userId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L858) | 53/135 | 39.26% |
| [Sekai.CharacterArchive.StampPage](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/StampPage.cs) | [`public StampPage()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/StampPage.cs#L6) | 9/23 | 39.13% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private bool ShouldSyncWithLiveMusic()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L893) | 9/23 | 39.13% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`protected override void OnLeavePlayer(string userId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L1015) | 23/59 | 38.98% |
| [Sekai.UI.UIPartsThumbnailWithBalloon](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsThumbnailWithBalloon.cs) | [`private void OnClick()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsThumbnailWithBalloon.cs#L11) | 69/177 | 38.98% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`private void OnClickFixtureThumbnailButton(int pageIndex, int dataIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L141) | 19/49 | 38.78% |
| [Sekai.CharacterArchive.Mysekai.FixtureTalkCategoryMysekaiPagePresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs) | [`public void OpenFilerDialog(Action onDecideFilter)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/FixtureTalkCategoryMysekaiPagePresenter.cs#L237) | 24/62 | 38.71% |
| [Sekai.ScenarioBackgroundMovie](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs) | [`private void Update()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioBackgroundMovie.cs#L498) | 24/62 | 38.71% |
| [Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs) | [`public override UniTask<MovieLoadResult> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieRenderTexture.cs#L93) | 24/62 | 38.71% |
| [Sekai.MasterMusicVocalModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterMusicVocalModel.cs) | [`private string GetVocalInfoStr()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterMusicVocalModel.cs#L175) | 183/473 | 38.69% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListContent.cs) | [`protected override void UpdateHighlightedCellData(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListContent.cs#L164) | 63/163 | 38.65% |
| [Sekai.MusicMyListSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListSelectContent.cs) | [`protected override void UpdateHighlightedCellData(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListSelectContent.cs#L162) | 63/163 | 38.65% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs) | [`private void InvokeAnnouceFromServerData(NoticeGroup.MessageType messageType, NoticeGroupServerDataElement serverData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs#L395) | 39/101 | 38.61% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void MoveMainDeck(PointerGestureData gestureData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L142) | 5/13 | 38.46% |
| [Sekai.ScreenLayerMultiLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs) | [`protected override void CreateData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs#L232) | 5/13 | 38.46% |
| [Sekai.ScreenLayerVirtualLiveShop](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerVirtualLiveShop.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerVirtualLiveShop.cs#L628) | 41/107 | 38.32% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void CreateData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L11) | 22/58 | 37.93% |
| [Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs) | [`private void SetupView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs#L885) | 180/476 | 37.82% |
| [Sekai.Service.SerialCodeCampaignService](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/SerialCodeCampaignService.cs) | [`private MasterSerialCodeCampaignRewardModel[] GetReceivedRewards(int campaignId, IReadOnlyList<int> serialCodeCampaignRewardIds)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Service/SerialCodeCampaignService.cs#L280) | 158/422 | 37.44% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void PlaySEOneShot(string cueName, int priority = 0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L1892) | 62/166 | 37.35% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`private void OnJoinComplete()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L939) | 45/121 | 37.19% |
| [Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs) | [`public void Refresh()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs#L233) | 34/92 | 36.96% |
| [Sekai.UIPartsDeckEventBonus](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIPartsDeckEventBonus.cs) | [`private void SetupMainDeckInWorldBloom(MasterEvent masterEvent, DeckView.DeckData deckData, SupportDeckData supportDeckData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIPartsDeckEventBonus.cs#L423) | 83/225 | 36.89% |
| [Sekai.BGMPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BGMPlayer.cs) | [`private IEnumerator StartFadeLoopCore(int channelIndex, float fadeTime)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BGMPlayer.cs#L1003) | 7/19 | 36.84% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs) | [`protected override IEnumerator UnloadModel()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs#L181) | 7/19 | 36.84% |
| [Sekai.ScreenLayerHeader](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHeader.cs) | [`private IEnumerator CheckMenuDialog()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHeader.cs#L265) | 7/19 | 36.84% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`private IEnumerator AnnounceDecidedMember()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L18) | 7/19 | 36.84% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`private IEnumerator HandleMusicSelection()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L200) | 7/19 | 36.84% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`private IEnumerator UpdateDecideCurrentMemberButtonCoroutine()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L2288) | 7/19 | 36.84% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator PopUIScreen(bool isWaitExitAnimation = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L3924) | 7/19 | 36.84% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator PreloadUIScreenCore(MenuScreenType screenType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L3995) | 7/19 | 36.84% |
| [Sekai.UI.ListView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/ListView.cs) | [`private IEnumerator SnapListView(Vector2 dragDelta, bool skip = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/ListView.cs#L1409) | 7/19 | 36.84% |
| [Sekai.SekaiAreaTransitionPlayMark](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SekaiAreaTransitionPlayMark.cs) | [`private void OnFinishedPlayMarkStandBy(TweenBase ts)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SekaiAreaTransitionPlayMark.cs#L30) | 24/66 | 36.36% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private void RemoveTarget(ScreenManager.BlurLayerTarget target)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L4582) | 19/53 | 35.85% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`public MovieManager()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L6) | 10/28 | 35.71% |
| [Sekai.AreaDataController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs) | [`public void Setup(AreaController areaController)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaDataController.cs#L1540) | 62/174 | 35.63% |
| [Sekai.CustomProfile.TextContentView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CustomProfile/TextContentView.cs) | [`public void Refresh(GenerateTextData data)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CustomProfile/TextContentView.cs#L405) | 178/500 | 35.60% |
| [Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs) | [`public UniTask<bool> Stop()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs#L237) | 11/31 | 35.48% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs) | [`private void UpdateCell(ListViewItem viewItem, int dataIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs#L578) | 13/37 | 35.14% |
| [Sekai.UITextTypingPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UITextTypingPlayer.cs) | [`public void Play(string text, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UITextTypingPlayer.cs#L71) | 13/37 | 35.14% |
| [Sekai.GroupAreaButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GroupAreaButton.cs) | [`private void SetupBalloon(UserArea userArea, AreaTimeType areaTImeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GroupAreaButton.cs#L471) | 80/230 | 34.78% |
| [Sekai.ScreenLayerMultiLiveFinalConfirmation](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs) | [`private void OnChangeVocal()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs#L1638) | 130/378 | 34.39% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyController.cs) | [`private void GoToLive(StreamingLiveUtility.EnteringState enteringState)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/LobbyController.cs#L493) | 66/192 | 34.38% |
| [Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageCellData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageCellData.cs) | [`public GeneralTalkCategoryMysekaiPageCellData(CharacterArchiveMysekaiCharacterTalkData talkData, IReadOnlyDictionary<int, Character2DModel> character2DModels)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageCellData.cs#L6) | 27/79 | 34.18% |
| [Sekai.CachedMaserDataAll](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CachedMaserDataAll.cs) | [`public void Create(SuiteMaster masterDataAll)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CachedMaserDataAll.cs#L50) | 5275/15481 | 34.07% |
| [Sekai.ChallengeLiveStageGauge](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChallengeLiveStageGauge.cs) | [`public IEnumerator AddCountUp(int getPoint, float duration, CancellationToken token)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ChallengeLiveStageGauge.cs#L11) | 7/21 | 33.33% |
| [Sekai.CheerfulCarnival.LiveRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/LiveRoom.cs) | [`public void StartLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/LiveRoom.cs#L277) | 24/72 | 33.33% |
| [Sekai.Live2DViewData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live2DViewData.cs) | [`public Live2DViewData(MasterSystemLive2DModel item)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live2DViewData.cs#L104) | 15/45 | 33.33% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`public UniTask<bool> Prepare(string key)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L655) | 11/33 | 33.33% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`public UniTask<bool> PrepareForRendering(string key)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L681) | 11/33 | 33.33% |
| [Sekai.Movie.Player.MovieBasePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MovieBasePlayer.cs) | [`protected UniTask<bool> WaitStatus(Player.Status checkStatus, float timeoutSeconds = 0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MovieBasePlayer.cs#L45) | 11/33 | 33.33% |
| [Sekai.MultiLiveMusicShuffleListView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveMusicShuffleListView.cs) | [`private IEnumerator SnapSelectedCell(MultiLiveMusicShuffleListCell cell)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveMusicShuffleListView.cs#L361) | 7/21 | 33.33% |
| [Sekai.MultiLivePlayerCellBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLivePlayerCellBase.cs) | [`public void HideReady()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLivePlayerCellBase.cs#L20) | 3/9 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void PublishMusicScoreChangeEvents()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L626) | 17/51 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void UpdatePreviewPlayback()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1115) | 7/21 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public bool get_IsDetailInfoMode()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1175) | 5/15 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L272) | 3/9 | 33.33% |
| [Sekai.PlatformAuth.IOSGoogleAccountAuthenticator](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlatformAuth/IOSGoogleAccountAuthenticator.cs) | [`public void SignOut()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlatformAuth/IOSGoogleAccountAuthenticator.cs#L113) | 3/9 | 33.33% |
| [Sekai.RankLive.Realtime.Utility.RankMatchRoomMatchmakerUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/Utility/RankMatchRoomMatchmakerUtility.cs) | [`public static RankConditionPayload CreateRankConditionPayload(int myRank, int scaleUpLimit, int scaleDownLimit)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Realtime/Utility/RankMatchRoomMatchmakerUtility.cs#L30) | 1/3 | 33.33% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private IEnumerator CharacterMoveToCoroutine(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L907) | 7/21 | 33.33% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private IEnumerator CreateFirstLayoutCoroutine(Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L1445) | 7/21 | 33.33% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private IEnumerator LoadLayoutFrom(ScenarioCueData cueData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L4039) | 7/21 | 33.33% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private IEnumerator PlayCore(Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L6050) | 7/21 | 33.33% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public bool IsFadingVirtualLiveLoop()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L815) | 3/9 | 33.33% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void ResumeIngameSe()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2525) | 3/9 | 33.33% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs) | [`private void UpdateCurrentAnnounce(NoticeGroup.MessageType messageType, byte targetUserType, byte targetPlace, ref OperationNoticeAnnouceData announceData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs#L1316) | 14/42 | 33.33% |
| [Sekai.UI.MusicSelectGridCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs) | [`public void set_Select(bool value)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectGridCell.cs#L909) | 6/18 | 33.33% |
| [Sekai.UI.SpineRenderStudio](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/SpineRenderStudio.cs) | [`private IEnumerator LoadModelCore(Action<bool> onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/SpineRenderStudio.cs#L213) | 7/21 | 33.33% |
| [Sekai.UI.UIPartsThumbnailWithBalloon](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsThumbnailWithBalloon.cs) | [`public void SetupFontAsset()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsThumbnailWithBalloon.cs#L203) | 3/9 | 33.33% |
| [Sekai.UIMovieTextureBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs) | [`public virtual UniTask Unload()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UIMovieTextureBase.cs#L277) | 9/27 | 33.33% |
| [Sekai.ScreenLayerPlayerFrameSettingModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs) | [`public void SetPlayerFrame(Action onFinish)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs#L193) | 37/113 | 32.74% |
| [Sekai.PlayListWorldsController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldsController.cs) | [`private void SetupAreas(int currentAreaId, Action<PlayListWorldCell> onClickCell, List<MasterAreaModel> areas, List<PlayListWorldCell> targetCellList)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldsController.cs#L2840) | 104/320 | 32.50% |
| [Sekai.StreamingLive.Utility.StreamingLiveUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs) | [`public static void LoadScheduleStatus(int virtualLiveId, Action<StreamingLiveScheduleStatusResponse> callback)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs#L1811) | 19/59 | 32.20% |
| [Sekai.MusicDifficultyClearStatusInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicDifficultyClearStatusInfo.cs) | [`public void Setup(MasterMusicAllModel musicAll, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic, Dictionary<string, MusicClearStatus> customScoreClearStatusDic)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicDifficultyClearStatusInfo.cs#L11) | 17/53 | 32.08% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void OnResetMainDeck()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L456) | 17/53 | 32.08% |
| [Sekai.BaseMusicSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BaseMusicSelectContent.cs) | [`public void UpdateView(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BaseMusicSelectContent.cs#L342) | 29/91 | 31.87% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`public void InitBackground()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L2783) | 24/76 | 31.58% |
| [Sekai.MasterPenlightColorModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterPenlightColorModel.cs) | [`private string GetCharacterSmallIconSpriteName()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MasterPenlightColorModel.cs#L60) | 33/105 | 31.43% |
| [Sekai.CharacterArchive.Mysekai.MysekaiState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/MysekaiState.cs) | [`private UniTask InitializeTalkDataList(int pageCharacterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/MysekaiState.cs#L1038) | 10/32 | 31.25% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateMainDeckResetButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L1130) | 20/64 | 31.25% |
| [Sekai.UI.MusicSelectListCellHighLightContents](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellHighLightContents.cs) | [`public override void Setup(MusicSelectCellBase.ViewData viewData, MusicDifficulty difficulty, MusicSelect.CellViewMode cellViewMode = (MusicSelect.CellViewMode)0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/MusicSelectListCellHighLightContents.cs#L276) | 49/157 | 31.21% |
| [Sekai.UI.UIPartsEventBreakTimeGauge](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsEventBreakTimeGauge.cs) | [`public void UpdateBalloonMassage(EventBreakTimeViewData viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L335) | 29/93 | 31.18% |
| [Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs) | [`private void HidePreviouslyActiveLines()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs#L465) | 63/203 | 31.03% |
| [Sekai.ScreenLayerOtherProfileBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerOtherProfileBase.cs) | [`private void OnPushedFriendButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerOtherProfileBase.cs#L972) | 9/29 | 31.03% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateMainDeckSettingButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L1174) | 17/55 | 30.91% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailViewData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailViewData.cs) | [`public SearchDetailViewData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailViewData.cs#L6) | 8/26 | 30.77% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`private UniTask<MovieData> Copy(string key, MovieBundleBuildData buildData, AssetBundleLoader loader)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L30) | 15/49 | 30.61% |
| [Sekai.AreaUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs) | [`public static bool IsValidPeriod(int areaId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L886) | 7/23 | 30.43% |
| [Sekai.UITextTypingPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UITextTypingPlayer.cs) | [`public IEnumerator PlayCore(string text, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UITextTypingPlayer.cs#L93) | 7/23 | 30.43% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`public ScenarioPlayer()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L19) | 19/63 | 30.16% |
| [Sekai.Core.Live.CheerfulCarnivalLiveController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/CheerfulCarnivalLiveController.cs) | [`private void OnMasterStartLive(int delayMSec)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/CheerfulCarnivalLiveController.cs#L564) | 12/40 | 30.00% |
| [Sekai.ScreenLayerPlayerFramePreview](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFramePreview.cs#L189) | 18/60 | 30.00% |
| [Sekai.StreamingLive.Utility.StreamingLiveUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs) | [`private static IEnumerable<int> TicketsToVirtualLiveIds(IEnumerable<UserStreamingLiveTicket> tickets, int scheduleId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs#L2555) | 6/20 | 30.00% |
| [Sekai.StreamingLive.Utility.StreamingLiveUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs) | [`private static IEnumerable<int> TicketsToVirtualLiveScheduleIds(IEnumerable<UserStreamingLiveTicket> tickets)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs#L2572) | 6/20 | 30.00% |
| [Sekai.ScreenLayerPlayerFrameSettingModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs) | [`public void UpdatePlayerFrameModel()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingModel.cs#L289) | 47/157 | 29.94% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private void AppearCharacter(int characterId, ScenarioCharacterLayout.Side appearSide, float offsetX, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L195) | 23/77 | 29.87% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`private UniTask<MovieLoadResult> NextPreLoad(string assetBundleName, GameObject gameObject, Shader shader)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L361) | 17/57 | 29.82% |
| [Sekai.MusicMyListSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListSelectContent.cs) | [`protected override void CreateItemDataList(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicMyListSelectContent.cs#L50) | 11/37 | 29.73% |
| [Sekai.ScreenLayerMission](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMission.cs) | [`private void CheckData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMission.cs#L87) | 213/717 | 29.71% |
| [Sekai.BaseMusicSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BaseMusicSelectContent.cs) | [`protected void SetCellData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BaseMusicSelectContent.cs#L211) | 21/71 | 29.58% |
| [Sekai.ScreenLayerHeader](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHeader.cs) | [`public void OnClickMenuButton()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHeader.cs#L965) | 5/17 | 29.41% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs#L617) | 5/17 | 29.41% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator AddScreenCore(MenuScreenType screenType, bool isForward = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L243) | 5/17 | 29.41% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator ChangeUIScreenCore(MenuScreenType screenType, bool isWaitExitAnimation = true, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L928) | 5/17 | 29.41% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator PushUIScreenCore(MenuScreenType screenType, bool isWaitExitAnimation = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L4169) | 5/17 | 29.41% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`public void AddScreen(MenuScreenType screenType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L181) | 5/17 | 29.41% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`public void AddScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isForward)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L206) | 5/17 | 29.41% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`public void AddScreen(MenuScreenType screenType, bool isForward)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L218) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendAdmissionLimit(NoticeGroup.AdmissionType admissionType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs#L1169) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendEmergency(NoticeGroup.EmergencyType type)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs#L1202) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendStageOpen(NoticeGroup.StageState state)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs#L1240) | 5/17 | 29.41% |
| [Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageModel.cs) | [`public GeneralTalkCategoryMysekaiPageModel(int pageCharacterId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageModel.cs#L6) | 23/79 | 29.11% |
| [Sekai.PlayListWorldCell.Data](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldCell.Data.cs) | [`private void SetupBalloonData()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldCell.Data.cs#L305) | 64/220 | 29.09% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectModel.cs) | [`public UniTask SetupAsync(Nullable<int> specifiedMusicId, CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectModel.cs#L638) | 9/31 | 29.03% |
| [Sekai.ScreenLayerHeader](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHeader.cs) | [`public void FriendRequestProcessAsync(long userId, FriendRequestSentLocation openLocation)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHeader.cs#L444) | 9/31 | 29.03% |
| [Sekai.UI.LiveBoostRecoverListCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/LiveBoostRecoverListCell.cs) | [`private void OnEndEditField(string text)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/LiveBoostRecoverListCell.cs#L38) | 9/31 | 29.03% |
| [Sekai.RankLive.Matching.FinalConfirmationState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FinalConfirmationState.cs) | [`private void OnEndCountDown()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FinalConfirmationState.cs#L615) | 30/104 | 28.85% |
| [Sekai.UI.AnotherVocalShopCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/AnotherVocalShopCell.cs) | [`public void Setup(AnotherVocalShopCellViewData viewData, TweenRotation masterBadgeTween)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/AnotherVocalShopCell.cs#L132) | 108/376 | 28.72% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`public UniTask Stop(string key)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L842) | 8/28 | 28.57% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public override void Initialize()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/MatchingRoom.cs#L1663) | 34/120 | 28.33% |
| [Sekai.ScreenLayerFriend](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFriend.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFriend.cs#L416) | 37/131 | 28.24% |
| [Sekai.MultiLive.MultiLiveRoomBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs) | [`public bool get_IsPrivateRoomPublished()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MultiLiveRoomBase.cs#L3167) | 11/39 | 28.21% |
| [Sekai.CharacterArchive.ScreenLayerCharacterArchive](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs) | [`public void ChangeTabView(int index)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L122) | 35/125 | 28.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void SetupForDetail()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L785) | 21/75 | 28.00% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private UniTaskVoid SaveDeckWithExit()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L645) | 7/25 | 28.00% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ActionSetController.cs) | [`public void AddPlans(UserActionSet[] actionSets, int areaId, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ActionSetController.cs#L11) | 34/122 | 27.87% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private UniTask PlayMovie(bool fadeOutStart, ScenarioSnippet snippet, ScenarioSnippetSpecialEffect specialEff)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L6099) | 16/58 | 27.59% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs) | [`private void SetupListView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicSelect.cs#L460) | 35/127 | 27.56% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveLoading](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveLoading.cs) | [`private void TransitionLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveLoading.cs#L902) | 9/33 | 27.27% |
| [Sekai.GroupAreaButton](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GroupAreaButton.cs) | [`public void Setup(int areaId, int currentAreaId, AreaTimeType areaTimeType, Action<int> onClickGroupArea)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GroupAreaButton.cs#L405) | 30/110 | 27.27% |
| [Sekai.MultiLiveFinalConfirmationPlayerCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveFinalConfirmationPlayerCell.cs) | [`public override void SetupReady(bool isReady)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L186) | 6/22 | 27.27% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void OnClickCancelNotSavedDeckDialog()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L685) | 6/22 | 27.27% |
| [Sekai.RankLive.Room.RankMatchMatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs) | [`protected override void OnLeaveRoom()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Room/RankMatchMatchingRoom.cs#L1054) | 17/63 | 26.98% |
| [Sekai.SkillData](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SkillData.cs) | [`private List<BaseSkillEffect> Create(MasterSkill skill, int cardId, int level, LiveDeckData deck, int characterRank, bool isOthers, bool isAuto, bool isSubCard = false, int scoreGroupIndex = 0)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SkillData.cs#L258) | 128/476 | 26.89% |
| [Sekai.MultiLive.MatchingRoom](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs) | [`public override void TakeOver(Room source, MonoBehaviour executor)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLive/MatchingRoom.cs#L3387) | 25/93 | 26.88% |
| [Sekai.UI.UIPartsCommonBalloon](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsCommonBalloon.cs) | [`public void Hide(bool useAnimation = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/UIPartsCommonBalloon.cs#L88) | 19/71 | 26.76% |
| [Sekai.MultiLiveFinalConfirmationPlayerCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveFinalConfirmationPlayerCell.cs) | [`public override void ShowReady()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L245) | 8/30 | 26.67% |
| [Sekai.MultiLiveMatchingRoomPlayerCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveMatchingRoomPlayerCell.cs) | [`public override void ShowReady()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L356) | 8/30 | 26.67% |
| [Sekai.BGMPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BGMPlayer.cs) | [`private IEnumerator BpmEventCoroutine(int channnelIndex)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/BGMPlayer.cs#L34) | 5/19 | 26.32% |
| [Sekai.Core.Live.MusicVideoController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/MusicVideoController.cs) | [`protected override IEnumerator MusicReady()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/MusicVideoController.cs#L54) | 5/19 | 26.32% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`public void CharacterMoveTo(int characterId, ScenarioCharacterLayout.Side targetSide, float offsetX, float duration, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L890) | 5/19 | 26.32% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`public void CreateFirstLayout(Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L1428) | 5/19 | 26.32% |
| [Sekai.ScreenLayerCharacterRankMission](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankMission.cs) | [`private IEnumerator SetupLive2DAsync()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCharacterRankMission.cs#L1595) | 5/19 | 26.32% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`private IEnumerator NextQuestionAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs#L324) | 5/19 | 26.32% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`private IEnumerator StartAnimation()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs#L1061) | 5/19 | 26.32% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`public void NextQuestion()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerTutorialUnitQuestion.cs#L307) | 5/19 | 26.32% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator AddScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isForward = true, bool applyHeaderSetting = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L230) | 5/19 | 26.32% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator ChangeUIScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = true, bool isForward = true, bool nextScreenAnimationIsForward = true, bool isClearBootDataOnExitCancel = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L915) | 5/19 | 26.32% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator PushUIScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L4156) | 5/19 | 26.32% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`public void AddScreen(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L193) | 5/19 | 26.32% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendAnnounceText(string message, int count, byte place, byte userType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/NoticeGroup.cs#L1185) | 5/19 | 26.32% |
| [Sekai.StreamingLive.Utility.StreamingLiveUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs) | [`private static IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo info)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StreamingLive/Utility/StreamingLiveUtility.cs#L1867) | 5/19 | 26.32% |
| [Sekai.Core.Live.MultiSkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/MultiSkillLogic.cs) | [`public override void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews, EventBase[] eventArray)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/MultiSkillLogic.cs#L163) | 47/179 | 26.26% |
| [Sekai.PlayListWorldCell.Data](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldCell.Data.cs) | [`public Data(int index, MasterAreaPlaylist masterPlayList, MasterAreaModel masterAreaModel, UserArea userArea, MasterReleaseCondition masterReleaseConditionData, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/PlayListWorldCell.Data.cs#L6) | 115/441 | 26.08% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs) | [`public UniTask OnExitAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs#L228) | 7/27 | 25.93% |
| [Sekai.RankLive.Matching.FindOpponentState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FindOpponentState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/FindOpponentState.cs#L150) | 66/260 | 25.38% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void SetupForDetail(MusicScoreData musicScoreData, Defines.ContentType contentType, Action onToCreatorButtonClicked, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L832) | 21/83 | 25.30% |
| [Sekai.CharacterArchive.Voice.Live.LiveCategoryVoicePageController](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Voice/Live/LiveCategoryVoicePageController.cs) | [`private CharacterArchiveVoicePlayDialogViewData CreateVoicePlayDialogViewData(VoicePageLiveCellViewData viewData)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/Voice/Live/LiveCategoryVoicePageController.cs#L20) | 16/64 | 25.00% |
| [Sekai.Live.LiveFrontView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LiveFrontView.cs) | [`public override void CreateNotePool(Dictionary<ValueTuple<NoteCategory, NoteType>, int> notePoolCount)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/LiveFrontView.cs#L25) | 2/8 | 25.00% |
| [Sekai.Live.RankLive.RankLiveFrontView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/RankLive/RankLiveFrontView.cs) | [`public override void CreateNotePool(Dictionary<ValueTuple<NoteCategory, NoteType>, int> notePoolCount)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Live/RankLive/RankLiveFrontView.cs#L35) | 2/8 | 25.00% |
| [Sekai.RankLive.Matching.NotFixOpponentState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/NotFixOpponentState.cs) | [`private UniTask RecoverToTopState()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/RankLive/Matching/NotFixOpponentState.cs#L170) | 8/32 | 25.00% |
| [Sekai.ReleasedActionSets](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ReleasedActionSets.cs) | [`public string get_AreaName()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ReleasedActionSets.cs#L274) | 2/8 | 25.00% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateTotalPowerView()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L1278) | 6/24 | 25.00% |
| [Sekai.ScreenLayerPlayerFrameSettingView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingView.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerPlayerFrameSettingView.cs#L11) | 4/16 | 25.00% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void PlayIngameSEOneShot(string cueName)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L1739) | 2/8 | 25.00% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void PlayVirtualLiveSEOneShot(string cueName, float startTime)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2052) | 2/8 | 25.00% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void StopVirtualLiveLoopSE(float fadeOutTime)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2902) | 2/8 | 25.00% |
| [Sekai.StoryFavorite.StoryFavoriteService](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StoryFavorite/StoryFavoriteService.cs) | [`public UniTask PostShareStoryFavoriteAsync(int shareNo, string storyType, int storyId)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StoryFavorite/StoryFavoriteService.cs#L169) | 9/37 | 24.32% |
| [Sekai.GachaBonusProvisionRateGroupContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GachaBonusProvisionRateGroupContent.cs) | [`public override UniTask Setup(MasterGacha master)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/GachaBonusProvisionRateGroupContent.cs#L271) | 7/29 | 24.14% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs) | [`private IEnumerator PlayMotionCore(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false, bool forceUpdate = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs#L132) | 5/21 | 23.81% |
| [Sekai.CrystalShop.CrystalShopContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CrystalShop/CrystalShopContent.cs) | [`private UniTask OnFinishedCompletedReward()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CrystalShop/CrystalShopContent.cs#L1744) | 5/21 | 23.81% |
| [Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs) | [`public UniTask WaitEnd()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/Player/MoviePlayer.cs#L262) | 5/21 | 23.81% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public UniTask CloseMusicScoreInfo()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L29) | 5/21 | 23.81% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs) | [`private IEnumerator MonitoringMovieTexture(UIMovieTexture movieTexture)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScenarioPlayer.cs#L4427) | 5/21 | 23.81% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs) | [`private IEnumerator ChangeScreen(MenuScreenType targetScreenType, object commonValue)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerHome.cs#L309) | 5/21 | 23.81% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator ExitScreen(ScreenLayerState layer, bool executeOnWillExit, bool isForward = true, bool isClearBootDataOnExitCancel = false)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L1865) | 5/21 | 23.81% |
| [Sekai.UI.SpineRenderStudio](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/SpineRenderStudio.cs) | [`private IEnumerator LoadBaseModel(Action onError, bool isV2SpineModel)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/UI/SpineRenderStudio.cs#L167) | 5/21 | 23.81% |
| [Sekai.Core.Live.SkillLogic](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs) | [`public virtual void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews, EventBase[] eventArray)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Core/Live/SkillLogic.cs#L382) | 29/123 | 23.58% |
| [Sekai.ImageCache.ImageDownloaderManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ImageCache/ImageDownloaderManager.cs) | [`public UniTask SaveCacheAsync(CancellationToken token)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ImageCache/ImageDownloaderManager.cs#L618) | 11/47 | 23.40% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs) | [`private void OnEndEditSuccessNameEdit(string str)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerDeckEdit.cs#L326) | 11/47 | 23.40% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs) | [`public virtual void Dispose()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs#L71) | 35/151 | 23.18% |
| [Sekai.CharacterArchive.AchievePage](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/AchievePage.cs) | [`public AchievePage()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/AchievePage.cs#L6) | 9/39 | 23.08% |
| [Sekai.MultiLiveMatchingRoomPlayerCell](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveMatchingRoomPlayerCell.cs) | [`public override void SetupReady(bool isReady)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L335) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void Setup(MusicScoreData musicScoreData, Defines.ContentType contentType, Func<CancellationToken, UniTask> onPreEnterDetailAsync, Func<CancellationToken, UniTask> onPostExitDetailAsync, Action<string, bool> onBookMarkButtonClicked, Action onToCreatorButtonClicked, bool isValidBookmark = true, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted, Action<string> onMusicScoreReviewed)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L717) | 27/117 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs) | [`private UniTask RefreshViewAsync()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs#L361) | 6/26 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnApplyFilteredMusicElement(int index)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L15) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnApplyMusicFilterFreeWord(string word)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L26) | 3/13 | 23.08% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCardDetail.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerCardDetail.cs#L538) | 6/26 | 23.08% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void OnFinishedPreLiveAPI(APICoreParam param)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L1517) | 6/26 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void PauseIngame(long time)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L1461) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void PauseVirtualLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L1481) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void ResumeIngame(long time)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2514) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void ResumePreparedPlaybackIngame()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2543) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs) | [`public void ResumeVirtualLive()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/SoundManager.cs#L2554) | 3/13 | 23.08% |
| [Sekai.StoryFavorite.StoryFavoriteService](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StoryFavorite/StoryFavoriteService.cs) | [`public UniTask PutMyStoryFavoriteCommentsAsync(StoryType storyType, int storyId, string comment, bool isSpoiler)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StoryFavorite/StoryFavoriteService.cs#L214) | 9/39 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs) | [`public UniTask OnEnterAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs#L208) | 7/31 | 22.58% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public UniTask HandleMusicScoreDeletedAsync(string deletedId, string wordingKey)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L253) | 7/31 | 22.58% |
| [Sekai.StoryFavorite.StoryFavoriteService](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StoryFavorite/StoryFavoriteService.cs) | [`public UniTask PostMyStoryFavoriteCommentsAsync(StoryType storyType, int storyId, string comment, bool isSpoiler)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/StoryFavorite/StoryFavoriteService.cs#L143) | 9/41 | 21.95% |
| [Sekai.CharacterArchive.AchievePage](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/AchievePage.cs) | [`public IEnumerator Refresh(List<CharacterArchiveAchieveCell.ViewData> viewData, int index, Action<int, int> pageAction)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterArchive/AchievePage.cs#L127) | 5/23 | 21.74% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs) | [`private IEnumerator PlaySystemVoiceCore(string voiceFileName, Action onFinished)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CharacterModelRenderStudio.cs#L162) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryView.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryView.cs#L70) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public UniTask CloseMusicScoreInfo()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L157) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs) | [`private void LoadJacket()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs#L80) | 5/23 | 21.74% |
| [Sekai.ScreenLayerSerialCodeStampRallyPresenter](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs) | [`private UniTask PrepareTextureAsync()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs#L131) | 5/23 | 21.74% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private IEnumerator AddScreenCore(ScreenLayerState layer, ScreenLayer.BootArgBase bootArg, bool isForward = true, object layerObject, bool applyHeaderSetting = true)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L255) | 5/23 | 21.74% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs) | [`public UniTask<MovieLoadResult> PreLoad(string key, GameObject gameObject, Shader shader)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/Movie/MovieManager.cs#L534) | 11/51 | 21.57% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`protected override UniTask PlayBootAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L194) | 6/28 | 21.43% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`protected override UniTask PlayPostResumeAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L213) | 6/28 | 21.43% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`protected override UniTask OnPreBootAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L363) | 6/28 | 21.43% |
| [Sekai.ScreenLayerMultiLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs) | [`protected override void SaveSelectedConfig()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerMultiLiveMusicSelect.cs#L1214) | 6/28 | 21.43% |
| [Sekai.ScreenLayerSerialCodeStampRallyModel](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRallyModel.cs) | [`public UniTask ExecuteReceiveAPI()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerSerialCodeStampRallyModel.cs#L161) | 6/28 | 21.43% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`private UniTask DisableBlurAsync()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L1187) | 6/28 | 21.43% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs) | [`public UniTask AddScreenWithoutHeaderSetting(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, CancellationToken ct)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenManager.cs#L270) | 6/28 | 21.43% |
| [Sekai.CheerfulCarnival.EventInterimResultAnnounceState](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs) | [`public override void OnEnterd(object[] args)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs#L69) | 19/89 | 21.35% |
| [Sekai.ScreenLayerFreeLiveMusicSelect](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveMusicSelect.cs) | [`private void SetupCellPhone()`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/ScreenLayerFreeLiveMusicSelect.cs#L1484) | 30/142 | 21.13% |
| [Sekai.AreaUtility](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs) | [`public static List<MasterArea> GetAvailableAreaOf(string areaType, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/c64edf30b52948171dc07ab157aeb64683dbbf4b/Sekai/AreaUtility.cs#L439) | 8/38 | 21.05% |
