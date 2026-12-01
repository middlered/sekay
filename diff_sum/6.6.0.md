# Sekai iOS 6.5.5 → 6.6.0

| Scope | Added | Removed |
|---|---:|---:|
| Namespaces | 0 | 0 |
| Types | 4 | 38 |
| Methods | 83 | 139 |

## Added namespaces

None.

## Removed namespaces

None.

## Added types

- [Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ApiData/MasterMysekaiHousingCompetitionReviewRank.cs)
- [Sekai.Mysekai.ActionSelectorVisibility](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs)
- [Sekai.Mysekai.MysekaiHousingCompetition.ReviewRestrictionInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ReviewRestrictionInfo.cs)
- [Sekai.Mysekai.MysekaiLeaveConfirmDialog](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs)

## Removed types

- `Sekai.Api.DeleteDebugCustomMusicScorePublishedApi`
- `Sekai.Api.DeleteDebugCustomMusicScorePublishedBulkDeleteApi`
- `Sekai.Api.DeleteDebugMysekaiHousingCompetitionCleanupApi`
- `Sekai.Api.DeleteDebugUserFunctionAdRewardResetApi`
- `Sekai.Api.PatchDebugUserMysekaiGateEnsureAndInvokeSpecificCharacterVisitApi`
- `Sekai.Api.PatchDebugUserMysekaiObtainMysekaiMusicRecordApi`
- `Sekai.Api.PatchDebugUserMysekaiObtainMysekaiRankExpApi`
- `Sekai.Api.PatchDebugUserMysekaiOperateGamedataApi`
- `Sekai.Api.PostDebugCustomMusicScoreDraftBulkCreateApi`
- `Sekai.Api.PostDebugCustomMusicScorePublishedBulkCreateApi`
- `Sekai.Api.PostDebugUserCustomProfileObtainAllApi`
- `Sekai.Api.PostDebugUserEventBreakTimeApi`
- `Sekai.Api.PostDebugUserLiveCharacterArchiveVoiceApi`
- `Sekai.Api.PostDebugUserMysekaiCharacterTalkApi`
- `Sekai.Api.PostDebugUserMysekaiForceRefreshApi`
- `Sekai.Api.PostDebugUserMysekaiGateForceChangeApi`
- `Sekai.Api.PostDebugUserMysekaiMysekaiColorfulPassActivateApi`
- `Sekai.Api.PostDebugUserMysekaiNormalMissionProgressApi`
- `Sekai.Api.PostDebugUserMysekaiNormalMissionSelectSheetApi`
- `Sekai.Api.PostDebugUserMysekaiObtainFixturesBulkApi`
- `Sekai.Api.PostDebugUserMysekaiObtainResourcesBulkApi`
- `Sekai.Api.PostDebugUserMysekaiOperateStaminaApi`
- `Sekai.Api.PostDebugUserMysekaiPhotoUploadDummyApi`
- `Sekai.Api.PostDebugUserMysekaiTutorialAllSkipApi`
- `Sekai.Api.PostDebugUserPlayerFrameObtainAllApi`
- `Sekai.Api.PutDebugUserFunctionBirthdayPartyForceRefreshRepeatHarvestFixtureApi`
- `Sekai.Api.PutDebugUserFunctionBirthdayPartySetDeliveryTotalPointApi`
- `Sekai.Api.PutDebugUserFunctionBirthdayPartySetMysekaiMaterialCountApi`
- `Sekai.Api.PutDebugUserFunctionReadActionSetUnderSpecifiedApi`
- `Sekai.Api.PutDebugUserFunctionUpdateGachaBonusPointApi`
- `Sekai.Api.PutDebugUserMysekaiTutorialSectionApi`
- `Sekai.DebugEventMissionAPI`
- `Sekai.DebugPanelMissionInitializeSheetAPI`
- `Sekai.DebugPanelMissionOperationAPI`
- `Sekai.DebugPanelMissionSheetOperationAPI`
- `Sekai.DebugPanelMissionWholeSheetOperationAPI`
- `Sekai.DebugPostUserMission`
- `Sekai.DebugUserLiveMissionAPI`

## Method signature changes (11 candidates)

[Sekai.Core.Live.SpringBoneControlMixerBehaviour](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L227) <code>public void Initialize(CharacterTrackAsset&lt;TClip&gt;.State state, OriginalSpringParams[] <mark>originalSpringParams</mark>, SpringManager <mark>springManager</mark>, TimelineClip[] clips, PlayableDirector director)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L469) <code>public void Initialize(CharacterTrackAsset&lt;TClip&gt;.State state, <mark>SpringManager hipSpringManager, </mark>OriginalSpringParams[] <mark>hipOriginals</mark>, SpringManager <mark>neckSpringManager, OriginalSpringParams[] neckOriginals</mark>, TimelineClip[] clips, PlayableDirector director)</code>

[Sekai.Mysekai.MysekaiBlueprint3DPreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs#L1933) <code>private void SetupSpaceWindowPreview()</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs#L1933) <code>private void SetupSpaceWindowPreview(<mark>string previewModelName</mark>)</code>

[Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButtonData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButtonData.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButtonData.cs#L6) <code>public ReviewButtonData(bool isDisplayable, ReviewStatus reviewStatus, bool isInteractive)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButtonData.cs#L6) <code>public ReviewButtonData(bool isDisplayable, ReviewStatus reviewStatus, bool isInteractive<mark>, bool isRankRestricted = false, int requiredRank = 0</mark>)</code>

[Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultListView.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultListView.cs#L11) <code>public void ApplySubmitEnable(bool enable)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultListView.cs#L11) <code>public void ApplySubmitEnable(bool enable<mark>, bool coverInteractable = true</mark>)</code>

[Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultView.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultView.cs#L11) <code>public void ApplySubmitEnable(bool enable)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultView.cs#L11) <code>public void ApplySubmitEnable(bool enable<mark>, bool coverInteractable = true</mark>)</code>

[Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/SubmissionInfoView.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/SubmissionInfoView.cs#L47) <code>public void SetEnable(bool enable)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/SubmissionInfoView.cs#L47) <code>public void SetEnable(bool enable<mark>, bool coverInteractable = true</mark>)</code>

[Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L11) <code>public void ApplySubmitEnable(bool enable)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L11) <code>public void ApplySubmitEnable(bool enable<mark>, bool coverInteractable = true</mark>)</code>

[Sekai.Mysekai.SiteLayoutUtility](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/SiteLayoutUtility.cs#L1705) <code>private static bool CanPutOnBaseFixture(MysekaiLayoutType layoutType, FixtureController fixture, GridPosition target, SiteLayoutEditor editor<mark>, ref FixtureController otherBaseFixture</mark>)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs#L1705) <code>private static bool CanPutOnBaseFixture(MysekaiLayoutType layoutType, FixtureController fixture, GridPosition target, SiteLayoutEditor editor)</code>

[Sekai.MysekaiHousingCompetitionVisitedBehaviour](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MysekaiHousingCompetitionVisitedBehaviour.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/MysekaiHousingCompetitionVisitedBehaviour.cs#L12) <code>public UniTask ExecuteReview(Action onFinish)</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MysekaiHousingCompetitionVisitedBehaviour.cs#L12) <code>public UniTask ExecuteReview(Action onFinish<mark>, CancellationToken cancellationToken</mark>)</code>

[Sekai.Purchase.PurchaseManager](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Purchase/PurchaseManager.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Purchase/PurchaseManager.cs#L1296) <code><mark>private</mark> <mark>void</mark> SyncDefferedReceipt()</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Purchase/PurchaseManager.cs#L1299) <code><mark>public</mark> <mark>UniTask</mark> SyncDefferedReceipt()</code>

[Sekai.Service.MysekaiHousingCompetitionReviewService](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Service/MysekaiHousingCompetitionReviewService.cs)

[6.5.5](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Service/MysekaiHousingCompetitionReviewService.cs#L14) <code>public UniTask&lt;ReviewRequestResultType&gt; ExecuteAsync()</code><br>
[6.6.0](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Service/MysekaiHousingCompetitionReviewService.cs#L14) <code>public UniTask&lt;ReviewRequestResultType&gt; ExecuteAsync(<mark>CancellationToken cancellationToken</mark>)</code>



## Added methods

<details>
<summary>Sekai.ApiData.MasterMysekaiHousingCompetitionReviewRank · 1</summary>

- [`public MasterMysekaiHousingCompetitionReviewRank()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ApiData/MasterMysekaiHousingCompetitionReviewRank.cs#L6)

</details>

<details>
<summary>Sekai.Core.CharacterModel · 7</summary>

- [`private OriginalSpringParams[] GetInitSpringParams(GameObject ownerGameObject)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L257)
- [`public GameObject get_Neck()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L3956)
- [`public OriginalSpringParams[] get_originalHipSpringParams()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L3986)
- [`public OriginalSpringParams[] get_originalNeckSpringParams()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L3991)
- [`private void set_Neck(GameObject value)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L4094)
- [`private void set_originalHipSpringParams(OriginalSpringParams[] value)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L4114)
- [`private void set_originalNeckSpringParams(OriginalSpringParams[] value)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L4119)

</details>

<details>
<summary>Sekai.Core.Live.SpringBoneControlClip · 7</summary>

- [`static SpringBoneControlClip()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L6)
- [`public ReferenceFloatBlend get_HipDragForce()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L61)
- [`public ReferenceFloatBlend get_HipStiffnessForce()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L66)
- [`public ReferenceFloatBlend get_HipWindInfluence()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L71)
- [`public ReferenceFloatBlend get_NeckDragForce()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L76)
- [`public ReferenceFloatBlend get_NeckStiffnessForce()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L81)
- [`public ReferenceFloatBlend get_NeckWindInfluence()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L86)

</details>

<details>
<summary>Sekai.Core.Live.SpringBoneControlMixerBehaviour · 11</summary>

- [`private void ApplyPartsOverrides(SpringBoneControlClip clip)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L135)
- [`private HashSet<SpringBone> CreateBoneHashSet(SpringManager springManager)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L164)
- [`private void CreateHipOnlyArrays(SpringManager hipSpringManager, OriginalSpringParams[] hipOriginals, HashSet<SpringBone> excludeBones)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L231)
- [`private TimelineClip GetClip(double time)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L440)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L740)
- [`private void ProcessInsideClip(SpringBoneControlClip clip)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L801)
- [`private void ProcessOutsideClip()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L819)
- [`private void RestoreOriginalParams(SpringBone[] targetBones, OriginalSpringParams[] originals)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L834)
- [`private void SetSpringBoneParams(SpringBone[] targetBones, OriginalSpringParams[] originals, SpringBoneControlMixerBehaviour.SpringOverrideValues overrideValues)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L880)
- [`static SpringBoneControlMixerBehaviour()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L6)
- [`private void UpdatePartsSpringBones(SpringBone[] targetBones, OriginalSpringParams[] originals, SpringBoneControlMixerBehaviour.SpringOverrideValues overrideValues, ref OriginalSpringParams beforeParams)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L951)

</details>

<details>
<summary>Sekai.Core.Model.MotionController · 7</summary>

- [`private void ClearMoveEye()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L219)
- [`public void DisableEyeballControl()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L290)
- [`public void EnableEyeballControl()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L299)
- [`private Vector2 GetCurrentEyePosition()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L309)
- [`public bool IsEyeballControlFace(string animationName)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L381)
- [`public void SetEyeballControlFaceList(List<string> list)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L668)
- [`private void WriteEyeBlendShape(Vector2 eyeMove)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L1607)

</details>

<details>
<summary>Sekai.Core.VirtualLive.UniqueControlFaceData · 1</summary>

- [`public List<string> get_EyeballControlFaceList()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/UniqueControlFaceData.cs#L321)

</details>

<details>
<summary>Sekai.MasterDataManager · 1</summary>

- [`public MasterMysekaiHousingCompetitionReviewRank[] GetMysekaiHousingCompetitionReviewRankList()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MasterDataManager.cs#L39218)

</details>

<details>
<summary>Sekai.Mysekai.ActionSelectorVisibility · 10</summary>

- [`public ActionSelectorVisibility(bool isShowSelector, bool isShowDeleteButton, bool isShowRotation, bool isEnableDeleteButton, bool isEnableRotation, bool isEnableDecideButton, bool isEnableCancelButton)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L15)
- [`static ActionSelectorVisibility()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L6)
- [`public static ActionSelectorVisibility FromFixture(FixtureController target, bool isEnableDecideButton, bool isEnableCancelButton)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L20)
- [`public bool get_IsEnableCancelButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L35)
- [`public bool get_IsEnableDecideButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L40)
- [`public bool get_IsEnableDeleteButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L45)
- [`public bool get_IsEnableRotation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L50)
- [`public bool get_IsShowDeleteButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L55)
- [`public bool get_IsShowRotation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L60)
- [`public bool get_IsShowSelector()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionSelectorVisibility.cs#L65)

</details>

<details>
<summary>Sekai.Mysekai.FixtureEditHeadUpDisplay · 2</summary>

- [`private void SetEnableDeleteButton(bool enable)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FixtureEditHeadUpDisplay.cs#L396)
- [`private void SetEnableRotateButton(bool enable)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FixtureEditHeadUpDisplay.cs#L405)

</details>

<details>
<summary>Sekai.Mysekai.FloorEditState · 1</summary>

- [`private ActionSelectorVisibility CalculateActionSelectorVisibility(FixtureController fixture, bool isEnableDecide, bool isEnableCancel)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FloorEditState.cs#L136)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton · 3</summary>

- [`private void Awake()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs#L40)
- [`private void ResetRankRestrictionUI()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs#L197)
- [`private void ShowRankRestrictionBalloon()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs#L418)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility · 2</summary>

- [`public static ReviewRestrictionInfo GetReviewRestrictionInfo(int mysekaiHousingCompetitionId, bool isReviewed)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/MysekaiHousingCompetitionUtility.cs#L211)
- [`private static MasterMysekaiHousingCompetitionReviewRank TryGetReviewRank(int mysekaiHousingCompetitionId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/MysekaiHousingCompetitionUtility.cs#L503)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiHousingCompetition.ReviewRestrictionInfo · 2</summary>

- [`public ReviewRestrictionInfo(bool isRankRestricted, int requiredRank)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ReviewRestrictionInfo.cs#L6)
- [`public static ReviewRestrictionInfo get_None()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ReviewRestrictionInfo.cs#L11)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter · 2</summary>

- [`private bool CanSubmitEntry()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L34)
- [`private UniTask ExecutePendingReviewBeforeNextEntryAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L218)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiHousingCompetition.SubmitEntryData · 4</summary>

- [`public bool BeginReview()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/SubmitEntryData.cs#L68)
- [`public void MarkAsReviewed()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/SubmitEntryData.cs#L103)
- [`public void RollbackReview()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/SubmitEntryData.cs#L112)
- [`public bool get_CanSendReview()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/SubmitEntryData.cs#L126)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiLeaveConfirmDialog · 8</summary>

- [`private void ApplyMessageBody(string text)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L11)
- [`public MysekaiLeaveConfirmDialog()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L6)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L40)
- [`protected override void OnHardwareBackKeyProcess()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L50)
- [`public static MysekaiLeaveConfirmDialog Show(string confirmMessage, Action onLeave, Action onClose)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L55)
- [`private void SuppressOnClosed()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L177)
- [`public Action get_OnClosed()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L182)
- [`public void set_OnClosed(Action value)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiLeaveConfirmDialog.cs#L187)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiMultiplayPlayerController · 2</summary>

- [`private void ApplyRemoteAvatarMotionOnNewJoin(MysekaiAudienceAvatarInfo model, Player player, PlayerAvatarView playerView, PlayerActionState playerActionState)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiMultiplayPlayerController.cs#L20)
- [`private void ApplyRemoteFixtureTimelineOnNewJoin(MysekaiAudienceAvatarInfo model, PlayerAvatarPresenter avatarPlayer, PlayerActionState playerActionState)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiMultiplayPlayerController.cs#L62)

</details>

<details>
<summary>Sekai.Mysekai.SiteLayoutUtility · 2</summary>

- [`public static bool HasStackedFixtureCrossingMultipleBaseFixtures(FixtureController baseFixture, MysekaiLayoutType layoutType, MysekaiSiteModel model)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs#L3610)
- [`private static bool IsStackedFixtureOutsideOfBase(FixtureController stackedFixture, GridPosition baseMin, Vector3Int baseSize)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs#L4837)

</details>

<details>
<summary>Sekai.Mysekai.UpdateEditActionSelectorEventData · 4</summary>

- [`public UpdateEditActionSelectorEventData(FixtureController target, ActionSelectorVisibility visibility, bool isUpdatePosition, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/UpdateEditActionSelectorEventData.cs#L6)
- [`public UpdateEditActionSelectorEventData(Vector3 position, ActionSelectorVisibility visibility, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/UpdateEditActionSelectorEventData.cs#L31)
- [`public bool get_IsEnableDeleteButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/UpdateEditActionSelectorEventData.cs#L82)
- [`public bool get_IsEnableRotation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/UpdateEditActionSelectorEventData.cs#L87)

</details>

<details>
<summary>Sekai.ScenarioSnippetSpecialEffect.DollyZoomParams · 1</summary>

- [`public bool ShouldClearBlur(float distortionStrength)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScenarioSnippetSpecialEffect.DollyZoomParams.cs#L73)

</details>

<details>
<summary>Sekai.SceneTransitionBlank · 1</summary>

- [`private void ForceLoadAggregatablesPluginIfNeeded()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SceneTransitionBlank.cs#L161)

</details>

<details>
<summary>Sekai.ScreenLayerLiveLoading · 4</summary>

- [`private UniTask<bool> DownloadCustomMusicScoreAsync(FreeLiveBootData freeLiveBootData, CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerLiveLoading.cs#L20)
- [`private void FinishCustomMusicScoreDownloadCancel()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerLiveLoading.cs#L73)
- [`private void RevertLoadingViewChanges()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerLiveLoading.cs#L482)
- [`private UniTask<bool> ShowCustomMusicScoreRetryDialogAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerLiveLoading.cs#L556)

</details>


## Removed methods

<details>
<summary>Sekai.Api.DeleteDebugCustomMusicScorePublishedApi · 3</summary>

- [`public DeleteDebugCustomMusicScorePublishedApi(long userId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugCustomMusicScorePublishedApi.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugCustomMusicScorePublishedApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, EmptyResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugCustomMusicScorePublishedApi.cs#L56)

</details>

<details>
<summary>Sekai.Api.DeleteDebugCustomMusicScorePublishedBulkDeleteApi · 3</summary>

- [`public DeleteDebugCustomMusicScorePublishedBulkDeleteApi()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugCustomMusicScorePublishedBulkDeleteApi.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugCustomMusicScorePublishedBulkDeleteApi.cs#L24)
- [`private void OnCallBack(APICore<EmptyRequest, EmptyResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugCustomMusicScorePublishedBulkDeleteApi.cs#L55)

</details>

<details>
<summary>Sekai.Api.DeleteDebugMysekaiHousingCompetitionCleanupApi · 3</summary>

- [`public DeleteDebugMysekaiHousingCompetitionCleanupApi(int mysekaiHousingCompetitionId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugMysekaiHousingCompetitionCleanupApi.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugMysekaiHousingCompetitionCleanupApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, EmptyResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugMysekaiHousingCompetitionCleanupApi.cs#L56)

</details>

<details>
<summary>Sekai.Api.DeleteDebugUserFunctionAdRewardResetApi · 3</summary>

- [`public DeleteDebugUserFunctionAdRewardResetApi(long userId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugUserFunctionAdRewardResetApi.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugUserFunctionAdRewardResetApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/DeleteDebugUserFunctionAdRewardResetApi.cs#L56)

</details>

<details>
<summary>Sekai.Api.PatchDebugUserMysekaiGateEnsureAndInvokeSpecificCharacterVisitApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiGateEnsureAndInvokeSpecificCharacterVisitApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest, DebugUserMysekaiGateCharacterVisitResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiGateEnsureAndInvokeSpecificCharacterVisitApi.cs#L56)
- [`public PatchDebugUserMysekaiGateEnsureAndInvokeSpecificCharacterVisitApi(long userId, DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest debugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiGateEnsureAndInvokeSpecificCharacterVisitApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PatchDebugUserMysekaiObtainMysekaiMusicRecordApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiObtainMysekaiMusicRecordApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiObtainMysekaiMusicRecordRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiObtainMysekaiMusicRecordApi.cs#L56)
- [`public PatchDebugUserMysekaiObtainMysekaiMusicRecordApi(long userId, DebugUserMysekaiObtainMysekaiMusicRecordRequest debugUserMysekaiObtainMysekaiMusicRecordRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiObtainMysekaiMusicRecordApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PatchDebugUserMysekaiObtainMysekaiRankExpApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiObtainMysekaiRankExpApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiObtainMysekaiRankExpRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiObtainMysekaiRankExpApi.cs#L56)
- [`public PatchDebugUserMysekaiObtainMysekaiRankExpApi(long userId, DebugUserMysekaiObtainMysekaiRankExpRequest debugUserMysekaiObtainMysekaiRankExpRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiObtainMysekaiRankExpApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PatchDebugUserMysekaiOperateGamedataApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiOperateGamedataApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiOperateGamedataRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiOperateGamedataApi.cs#L56)
- [`public PatchDebugUserMysekaiOperateGamedataApi(long userId, DebugUserMysekaiOperateGamedataRequest debugUserMysekaiOperateGamedataRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PatchDebugUserMysekaiOperateGamedataApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugCustomMusicScoreDraftBulkCreateApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugCustomMusicScoreDraftBulkCreateApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserCustomMusicScoreDraftCreateRequest, EmptyResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugCustomMusicScoreDraftBulkCreateApi.cs#L56)
- [`public PostDebugCustomMusicScoreDraftBulkCreateApi(long userId, DebugUserCustomMusicScoreDraftCreateRequest debugUserCustomMusicScoreDraftCreateRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugCustomMusicScoreDraftBulkCreateApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugCustomMusicScorePublishedBulkCreateApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugCustomMusicScorePublishedBulkCreateApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserCustomMusicScorePublishedCreateRequest, EmptyResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugCustomMusicScorePublishedBulkCreateApi.cs#L56)
- [`public PostDebugCustomMusicScorePublishedBulkCreateApi(long userId, DebugUserCustomMusicScorePublishedCreateRequest debugUserCustomMusicScorePublishedCreateRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugCustomMusicScorePublishedBulkCreateApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserCustomProfileObtainAllApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserCustomProfileObtainAllApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserCustomProfileObtainAllRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserCustomProfileObtainAllApi.cs#L56)
- [`public PostDebugUserCustomProfileObtainAllApi(long userId, DebugUserCustomProfileObtainAllRequest debugUserCustomProfileObtainAllRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserCustomProfileObtainAllApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserEventBreakTimeApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserEventBreakTimeApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserEventBreakTimeUpdateRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserEventBreakTimeApi.cs#L56)
- [`public PostDebugUserEventBreakTimeApi(long userId, DebugUserEventBreakTimeUpdateRequest debugUserEventBreakTimeUpdateRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserEventBreakTimeApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserLiveCharacterArchiveVoiceApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserLiveCharacterArchiveVoiceApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserLiveCharacterArchiveVoiceRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserLiveCharacterArchiveVoiceApi.cs#L56)
- [`public PostDebugUserLiveCharacterArchiveVoiceApi(long userId, DebugUserLiveCharacterArchiveVoiceRequest debugUserLiveCharacterArchiveVoiceRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserLiveCharacterArchiveVoiceApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiCharacterTalkApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiCharacterTalkApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiCharacterTalkApi.cs#L56)
- [`public PostDebugUserMysekaiCharacterTalkApi(long userId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiCharacterTalkApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiForceRefreshApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiForceRefreshApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiRefreshRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiForceRefreshApi.cs#L56)
- [`public PostDebugUserMysekaiForceRefreshApi(long userId, DebugUserMysekaiRefreshRequest debugUserMysekaiRefreshRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiForceRefreshApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiGateForceChangeApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiGateForceChangeApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, DebugUserMysekaiGateCharacterVisitResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiGateForceChangeApi.cs#L58)
- [`public PostDebugUserMysekaiGateForceChangeApi(long userId, int mysekaiGateId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiGateForceChangeApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiMysekaiColorfulPassActivateApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiMysekaiColorfulPassActivateApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiMysekaiColorfulPassActivateApi.cs#L58)
- [`public PostDebugUserMysekaiMysekaiColorfulPassActivateApi(long userId, int mysekaiColorfulPassId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiMysekaiColorfulPassActivateApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiNormalMissionProgressApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiNormalMissionProgressApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiNormalMissionProgressRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiNormalMissionProgressApi.cs#L56)
- [`public PostDebugUserMysekaiNormalMissionProgressApi(long userId, DebugUserMysekaiNormalMissionProgressRequest debugUserMysekaiNormalMissionProgressRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiNormalMissionProgressApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiNormalMissionSelectSheetApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiNormalMissionSelectSheetApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiNormalMissionSelectSheetRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiNormalMissionSelectSheetApi.cs#L56)
- [`public PostDebugUserMysekaiNormalMissionSelectSheetApi(long userId, DebugUserMysekaiNormalMissionSelectSheetRequest debugUserMysekaiNormalMissionSelectSheetRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiNormalMissionSelectSheetApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiObtainFixturesBulkApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiObtainFixturesBulkApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiObtainFixturesBulkRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiObtainFixturesBulkApi.cs#L56)
- [`public PostDebugUserMysekaiObtainFixturesBulkApi(long userId, DebugUserMysekaiObtainFixturesBulkRequest debugUserMysekaiObtainFixturesBulkRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiObtainFixturesBulkApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiObtainResourcesBulkApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiObtainResourcesBulkApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiObtainResourcesBulkApi.cs#L56)
- [`public PostDebugUserMysekaiObtainResourcesBulkApi(long userId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiObtainResourcesBulkApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiOperateStaminaApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiOperateStaminaApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiRecoveryStaminaRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiOperateStaminaApi.cs#L56)
- [`public PostDebugUserMysekaiOperateStaminaApi(long userId, DebugUserMysekaiRecoveryStaminaRequest debugUserMysekaiRecoveryStaminaRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiOperateStaminaApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiPhotoUploadDummyApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiPhotoUploadDummyApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiPhotoUploadDummyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiPhotoUploadDummyApi.cs#L58)
- [`public PostDebugUserMysekaiPhotoUploadDummyApi(long userId, int seq, DebugUserMysekaiPhotoUploadDummyRequest debugUserMysekaiPhotoUploadDummyRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiPhotoUploadDummyApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserMysekaiTutorialAllSkipApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiTutorialAllSkipApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiTutorialAllSkipApi.cs#L56)
- [`public PostDebugUserMysekaiTutorialAllSkipApi(long userId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserMysekaiTutorialAllSkipApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PostDebugUserPlayerFrameObtainAllApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserPlayerFrameObtainAllApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserPlayerFrameObtainAllApi.cs#L56)
- [`public PostDebugUserPlayerFrameObtainAllApi(long userId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PostDebugUserPlayerFrameObtainAllApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PutDebugUserFunctionBirthdayPartyForceRefreshRepeatHarvestFixtureApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartyForceRefreshRepeatHarvestFixtureApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartyForceRefreshRepeatHarvestFixtureApi.cs#L58)
- [`public PutDebugUserFunctionBirthdayPartyForceRefreshRepeatHarvestFixtureApi(long userId, int birthdayPartyId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartyForceRefreshRepeatHarvestFixtureApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PutDebugUserFunctionBirthdayPartySetDeliveryTotalPointApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartySetDeliveryTotalPointApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserBirthdayPartySetDeliveryTotalPointRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartySetDeliveryTotalPointApi.cs#L58)
- [`public PutDebugUserFunctionBirthdayPartySetDeliveryTotalPointApi(long userId, int birthdayPartyId, DebugUserBirthdayPartySetDeliveryTotalPointRequest debugUserBirthdayPartySetDeliveryTotalPointRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartySetDeliveryTotalPointApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PutDebugUserFunctionBirthdayPartySetMysekaiMaterialCountApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartySetMysekaiMaterialCountApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserBirthdayPartySetMysekaiMaterialCountRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartySetMysekaiMaterialCountApi.cs#L58)
- [`public PutDebugUserFunctionBirthdayPartySetMysekaiMaterialCountApi(long userId, int birthdayPartyId, DebugUserBirthdayPartySetMysekaiMaterialCountRequest debugUserBirthdayPartySetMysekaiMaterialCountRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionBirthdayPartySetMysekaiMaterialCountApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PutDebugUserFunctionReadActionSetUnderSpecifiedApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionReadActionSetUnderSpecifiedApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionReadActionSetUnderSpecifiedApi.cs#L56)
- [`public PutDebugUserFunctionReadActionSetUnderSpecifiedApi(long userId)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionReadActionSetUnderSpecifiedApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PutDebugUserFunctionUpdateGachaBonusPointApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionUpdateGachaBonusPointApi.cs#L21)
- [`private void OnCallBack(APICore<UserGachaBonusPoint, UserGachaBonusPoint> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionUpdateGachaBonusPointApi.cs#L56)
- [`public PutDebugUserFunctionUpdateGachaBonusPointApi(long userId, UserGachaBonusPoint userGachaBonusPoint)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserFunctionUpdateGachaBonusPointApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PutDebugUserMysekaiTutorialSectionApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserMysekaiTutorialSectionApi.cs#L21)
- [`private void OnCallBack(APICore<DebugUserMysekaiUpdateTutorialSectionRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserMysekaiTutorialSectionApi.cs#L56)
- [`public PutDebugUserMysekaiTutorialSectionApi(long userId, DebugUserMysekaiUpdateTutorialSectionRequest debugUserMysekaiUpdateTutorialSectionRequest)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Api/PutDebugUserMysekaiTutorialSectionApi.cs#L6)

</details>

<details>
<summary>Sekai.Core.CharacterModel · 2</summary>

- [`public OriginalSpringParams[] get_originalSpringParams()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/CharacterModel.cs#L3916)
- [`private void set_originalSpringParams(OriginalSpringParams[] value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/CharacterModel.cs#L4034)

</details>

<details>
<summary>Sekai.Core.Live.SpringBoneControlMixerBehaviour · 2</summary>

- [`public override void DisableProcess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L114)
- [`public override void EnableProcess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L176)

</details>

<details>
<summary>Sekai.Core.Model.MotionController · 1</summary>

- [`private void CleareMoveEye()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Core/Model/MotionController.cs#L215)

</details>

<details>
<summary>Sekai.DebugEventMissionAPI · 3</summary>

- [`public DebugEventMissionAPI(DebugPutEventMissionAPIData request)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugEventMissionAPI.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugEventMissionAPI.cs#L21)
- [`private void OnCallBack(APICore<DebugPutEventMissionAPIData, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugEventMissionAPI.cs#L64)

</details>

<details>
<summary>Sekai.DebugPanelMissionInitializeSheetAPI · 7</summary>

- [`public DebugPanelMissionInitializeSheetAPI()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionInitializeSheetAPI.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionInitializeSheetAPI.cs#L24)
- [`private void OnCallBack(APICore<EmptyRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionInitializeSheetAPI.cs#L67)
- [`public bool get_IsConnecting()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionInitializeSheetAPI.cs#L95)
- [`public bool get_IsSuccess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionInitializeSheetAPI.cs#L100)
- [`private void set_IsConnecting(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionInitializeSheetAPI.cs#L105)
- [`private void set_IsSuccess(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionInitializeSheetAPI.cs#L110)

</details>

<details>
<summary>Sekai.DebugPanelMissionOperationAPI · 7</summary>

- [`public DebugPanelMissionOperationAPI(DebugPanelMissionOperationRequest request)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionOperationAPI.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionOperationAPI.cs#L21)
- [`private void OnCallBack(APICore<DebugPanelMissionOperationRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionOperationAPI.cs#L64)
- [`public bool get_IsConnecting()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionOperationAPI.cs#L92)
- [`public bool get_IsSuccess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionOperationAPI.cs#L97)
- [`private void set_IsConnecting(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionOperationAPI.cs#L102)
- [`private void set_IsSuccess(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionOperationAPI.cs#L107)

</details>

<details>
<summary>Sekai.DebugPanelMissionSheetOperationAPI · 7</summary>

- [`public DebugPanelMissionSheetOperationAPI(DebugPanelMissionSheetOperationRequest request)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionSheetOperationAPI.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionSheetOperationAPI.cs#L21)
- [`private void OnCallBack(APICore<DebugPanelMissionSheetOperationRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionSheetOperationAPI.cs#L64)
- [`public bool get_IsConnecting()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionSheetOperationAPI.cs#L92)
- [`public bool get_IsSuccess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionSheetOperationAPI.cs#L97)
- [`private void set_IsConnecting(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionSheetOperationAPI.cs#L102)
- [`private void set_IsSuccess(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionSheetOperationAPI.cs#L107)

</details>

<details>
<summary>Sekai.DebugPanelMissionWholeSheetOperationAPI · 7</summary>

- [`public DebugPanelMissionWholeSheetOperationAPI(DebugPanelMissionWholeSheetOperationAPIRequest request)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionWholeSheetOperationAPI.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionWholeSheetOperationAPI.cs#L21)
- [`private void OnCallBack(APICore<DebugPanelMissionWholeSheetOperationAPIRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionWholeSheetOperationAPI.cs#L64)
- [`public bool get_IsConnecting()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionWholeSheetOperationAPI.cs#L92)
- [`public bool get_IsSuccess()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionWholeSheetOperationAPI.cs#L97)
- [`private void set_IsConnecting(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionWholeSheetOperationAPI.cs#L102)
- [`private void set_IsSuccess(bool value)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPanelMissionWholeSheetOperationAPI.cs#L107)

</details>

<details>
<summary>Sekai.DebugPostUserMission · 3</summary>

- [`public DebugPostUserMission()`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPostUserMission.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPostUserMission.cs#L24)
- [`private void OnCallBack(APICore<DebugPostUserMissionAPIData, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugPostUserMission.cs#L75)

</details>

<details>
<summary>Sekai.DebugUserLiveMissionAPI · 3</summary>

- [`public DebugUserLiveMissionAPI(DebugUserLiveMissionRequest request)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugUserLiveMissionAPI.cs#L6)
- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugUserLiveMissionAPI.cs#L21)
- [`private void OnCallBack(APICore<DebugUserLiveMissionRequest, SuiteUserCommonResponse> apiCore)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/DebugUserLiveMissionAPI.cs#L63)

</details>

<details>
<summary>Sekai.Mysekai.SiteLayoutUtility · 1</summary>

- [`private static bool ValidateBaseFixtureConsistency(FixtureController baseFixture, ref FixtureController otherBaseFixture)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/SiteLayoutUtility.cs#L5448)

</details>

<details>
<summary>Sekai.Mysekai.UpdateEditActionSelectorEventData · 3</summary>

- [`public UpdateEditActionSelectorEventData(FixtureController target, bool isEnableDecideButton, bool isEnableCancelButton, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/UpdateEditActionSelectorEventData.cs#L6)
- [`public UpdateEditActionSelectorEventData(FixtureController target, bool isShowSelector, bool isShowDeleteButton, bool isShowRotation, bool isEnableDecideButton, bool isEnableCancelButton, bool isUpdatePosition, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/UpdateEditActionSelectorEventData.cs#L25)
- [`public UpdateEditActionSelectorEventData(Vector3 position, bool isShowSelector, bool isShowDeleteButton, bool isShowRotation, bool isEnableDecideButton, bool isEnableCancelButton, UpdateEditActionSelectorEventData.ContentListSetType contentListSetType)`](https://github.com/middlered/sekay/blob/e6119349109fe2924deed839435c60c97e45c3a8/Sekai/Mysekai/UpdateEditActionSelectorEventData.cs#L42)

</details>

## Methods with over 20% body-summary change (387)

| Type | Method | Unmatched / total lines | Change |
|---|---|---:|---:|
| [Sekai.CheerfulCarnival.EventBootState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventBootState.cs) | [`public EventBootState(ScreenLayerCheerfulCarnivalTop owner)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventBootState.cs#L6) | 3/3 | 100.00% |
| [Sekai.CheerfulCarnival.EventBootState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventBootState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventBootState.cs#L63) | 2/2 | 100.00% |
| [Sekai.CheerfulCarnival.MatchingPlayerCellLiveBoostOverlay](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingPlayerCellLiveBoostOverlay.cs) | [`public MatchingPlayerCellLiveBoostOverlay()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingPlayerCellLiveBoostOverlay.cs#L6) | 2/2 | 100.00% |
| [Sekai.Core.Live.MeshFlareParaTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs) | [`private void OnValidate()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs#L126) | 17/17 | 100.00% |
| [Sekai.Core.Live.MeshFlareParaTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs) | [`protected override void OnCreateClip(TimelineClip clip)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs#L103) | 17/17 | 100.00% |
| [Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs) | [`public ArchivePremiumPassClothShopItemData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.ColorfulPassItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ColorfulPassItemData.cs) | [`public ColorfulPassItemData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ColorfulPassItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.CrystalShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/CrystalShopItemData.cs) | [`public CrystalShopItemData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/CrystalShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.LiveMissionPathItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/LiveMissionPathItemData.cs) | [`public LiveMissionPathItemData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/LiveMissionPathItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.MysekaiFixtureShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/MysekaiFixtureShopItemData.cs) | [`public MysekaiFixtureShopItemData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/MysekaiFixtureShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.CrystalShop.Data.ValueShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ValueShopItemData.cs) | [`public ValueShopItemData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ValueShopItemData.cs#L6) | 9/9 | 100.00% |
| [Sekai.Live.FrictionHideLongNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideLongNote.cs) | [`public FrictionHideLongNote()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideLongNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live.FrictionHideNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideNote.cs) | [`public FrictionHideNote()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live.FrictionLongNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionLongNote.cs) | [`public FrictionLongNote()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionLongNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Live.GuideEndNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/GuideEndNote.cs) | [`public GuideEndNote()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/GuideEndNote.cs#L6) | 2/2 | 100.00% |
| [Sekai.Multiplay.VirtualLiveLobbyStamp](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/VirtualLiveLobbyStamp.cs) | [`public VirtualLiveLobbyStamp()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/VirtualLiveLobbyStamp.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MaterialExchangeDataService](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Service/MaterialExchangeDataService.cs) | [`public MaterialExchangeDataService()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Service/MaterialExchangeDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Streaming.CharacterStatus](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/CharacterStatus.cs) | [`public CharacterStatus()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/CharacterStatus.cs#L6) | 2/2 | 100.00% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`private void OnDisable()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L137) | 10/10 | 100.00% |
| [Sekai.SuperVirtualLive.LiveMultiplayControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs) | [`protected override void OnConnected()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs#L147) | 9/9 | 100.00% |
| [Sekai.SuperVirtualLive.LiveMultiplayControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs) | [`protected override void OnOffline()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs#L196) | 5/5 | 100.00% |
| [Sekai.SuperVirtualLive.LiveMultiplayControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs) | [`protected override void Update()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs#L277) | 15/15 | 100.00% |
| [Sekai.SuperVirtualLive.LiveMultiplayControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs) | [`public LiveMultiplayControllerBase()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs#L6) | 2/2 | 100.00% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnRoomPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L267) | 9/9 | 100.00% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`public LobbyRoomBase()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L6) | 11/11 | 100.00% |
| [Sekai.Purchase.PurchaseManager](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Purchase/PurchaseManager.cs) | [`public UniTask SyncDefferedReceipt()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Purchase/PurchaseManager.cs#L1299) | 196/206 | 95.15% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override float GetBlendShapeWeight(int index)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L87) | 17/19 | 89.47% |
| [Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/BackNumber/List/BackNumberListView.cs) | [`private void RefreshPageHeader()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/BackNumber/List/BackNumberListView.cs#L203) | 32/36 | 88.89% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs#L367) | 15/17 | 88.24% |
| [Sekai.Core.CharacterModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs) | [`public void SetupOriginalSpringParams(bool useSpringBoneController)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L1958) | 40/46 | 86.96% |
| [Sekai.MusicScoreMaker.OutGame.Load.Content.AutoSaveMusicScoreListSelectContentForLoad](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Load/Content/AutoSaveMusicScoreListSelectContentForLoad.cs) | [`private void OnSelectedSlotCell(int slotNumber)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Load/Content/AutoSaveMusicScoreListSelectContentForLoad.cs#L162) | 24/28 | 85.71% |
| [Sekai.MCTimeline.CharacterMotionBehaviour](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MCTimeline/CharacterMotionBehaviour.cs) | [`public override void OnBehaviourPlay(Playable playable, FrameData info)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MCTimeline/CharacterMotionBehaviour.cs#L22) | 34/40 | 85.00% |
| [Sekai.Core.Model.MotionController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs) | [`private void UpdateMoveEye()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Model/MotionController.cs#L1511) | 132/156 | 84.62% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs) | [`public void ClearFilteredTag()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailModel.cs#L264) | 11/13 | 84.62% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void UpdateCheerVolume(float volume)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs#L1288) | 20/24 | 83.33% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void UpdateGayaVolume(float volume)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs#L1310) | 20/24 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/BookMark/Category/Content/BookMarkMusicScoreListSelectContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/BookMark/Category/Content/BookMarkMusicScoreListSelectContent.cs#L81) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/BookMark/Category/Content/BookMarkMusicScoreListSelectContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/BookMark/Category/Content/BookMarkMusicScoreListSelectContent.cs#L186) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void OnResumeForDetail()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L483) | 20/24 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs#L116) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs#L209) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L155) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L253) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs) | [`public MusicScoreMakerSearchConfig.CategoryInfo[] GetCategoryInfoArray()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs#L27) | 10/12 | 83.33% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override int GetBlendShapeCount()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L69) | 10/12 | 83.33% |
| [Sekai.CrystalShop.Data.MysekaiColorfulPassItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs) | [`public MysekaiColorfulPassItemData(UserMysekaiColorfulPass response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs#L6) | 9/11 | 81.82% |
| [Sekai.Live.FrictionHideLongNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideLongNote.cs) | [`public FrictionHideLongNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = (NoteLineType)0)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideLongNote.cs#L11) | 9/11 | 81.82% |
| [Sekai.Live.FrictionHideNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideNote.cs) | [`public FrictionHideNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideNote.cs#L11) | 9/11 | 81.82% |
| [Sekai.Live.GuideEndNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/GuideEndNote.cs) | [`public GuideEndNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/GuideEndNote.cs#L11) | 9/11 | 81.82% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public bool IsPartyReady(Player player)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L1648) | 8/10 | 80.00% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public bool IsReadyFinal(Player player)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L1660) | 8/10 | 80.00% |
| [Sekai.SuperVirtualLive.LivePlayerController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LivePlayerController.cs) | [`public LivePlayerController(SuperVirtualLiveBaseController controller)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LivePlayerController.cs#L6) | 8/10 | 80.00% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnSwitchMasterClient(Player masterClient)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L301) | 23/29 | 79.31% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void CancelReadyFinal()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L61) | 15/19 | 78.95% |
| [Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs) | [`public void RefreshContent()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs#L294) | 59/75 | 78.67% |
| [Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs) | [`public void Setup(ReviewButtonData data, Action onChangeReviewStatus)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs#L346) | 51/65 | 78.46% |
| [Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs) | [`public void Refresh()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs#L125) | 65/83 | 78.31% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetail](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs#L126) | 21/27 | 77.78% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs) | [`private void RefreshSubmitButtonInteractable()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L946) | 34/44 | 77.27% |
| [Sekai.Core.Live.SpringBoneControlMixerBehaviour](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs) | [`public void Initialize(CharacterTrackAsset<TClip>.State state, SpringManager hipSpringManager, OriginalSpringParams[] hipOriginals, SpringManager neckSpringManager, OriginalSpringParams[] neckOriginals, TimelineClip[] clips, PlayableDirector director)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L469) | 269/349 | 77.08% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultHeaderView.cs) | [`private void RefreshPeriod()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultHeaderView.cs#L27) | 33/43 | 76.74% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnAnnounceMoveRoom(string userId, string roomId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2376) | 46/60 | 76.67% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs) | [`public ScreenLayerMysekaiHousingCompetitionPresenter()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L6) | 6/8 | 75.00% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`public void DownloadImageAsTexture2D(ImageDownloadRequestParameter request)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs#L107) | 52/70 | 74.29% |
| [Sekai.SuperVirtualLive.LobbyControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyControllerBase.cs) | [`protected void SendLog(VirtualLiveLogAccessType type)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyControllerBase.cs#L1024) | 57/77 | 74.03% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnLeavePlayer(string userId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2705) | 62/84 | 73.81% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private void OnClickReady()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L876) | 50/68 | 73.53% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void StopSe()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs#L848) | 11/15 | 73.33% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultListView.cs) | [`public void RefreshForceLotteryButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultListView.cs#L104) | 11/15 | 73.33% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L4119) | 11/15 | 73.33% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`protected void SaveConnectData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L569) | 252/344 | 73.26% |
| [Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs) | [`private void UpdatePrepareDisplay()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs#L1171) | 26/36 | 72.22% |
| [Sekai.Core.Streaming.StreamingLiveController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveController.cs) | [`protected override void OnSystemPause(bool pause)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveController.cs#L2087) | 10/14 | 71.43% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void UpdateFade()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1024) | 35/49 | 71.43% |
| [Sekai.SuperVirtualLive.LobbyPlayerController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs) | [`private bool IsBanMoveMotion()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs#L177) | 10/14 | 71.43% |
| [Sekai.Mysekai.MysekaiMenuUIContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiMenuUIContent.cs) | [`private void OnClickLeaveMysekai()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiMenuUIContent.cs#L105) | 67/95 | 70.53% |
| [Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/BackNumber/List/BackNumberListView.cs) | [`private void RefreshPageChange()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/BackNumber/List/BackNumberListView.cs#L164) | 38/54 | 70.37% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnEnterPlayer(string userId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2452) | 142/202 | 70.30% |
| [Sekai.Mysekai.NPCAvatarChangeSiteController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarChangeSiteController.cs) | [`private static void MoveNPC(NPCAvatarChangeSiteData moveCharacterDataList)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarChangeSiteController.cs#L895) | 28/40 | 70.00% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void ChangeStageStatusAfterCacheClear(bool isChaceClear)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs#L286) | 51/73 | 69.86% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerPreviewStartPreview.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerPreviewStartPreview.cs#L400) | 86/124 | 69.35% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs#L48) | 9/13 | 69.23% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ForceUpdateCutSceneObjective()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L118) | 9/13 | 69.23% |
| [Sekai.SuperVirtualLive.LivePlayerController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LivePlayerController.cs) | [`public void StartJumpTime(float maxHeight, float powerMin, float powerMax, float gravity, bool isInfinite)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LivePlayerController.cs#L482) | 9/13 | 69.23% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`private void SetAITalkData(NPCAvatarAITalkData talkData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs#L1436) | 193/279 | 69.18% |
| [Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/BackNumber/List/BackNumberListView.cs) | [`private bool TryChangePage(int pageIndex)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/BackNumber/List/BackNumberListView.cs#L310) | 31/45 | 68.89% |
| [Sekai.Core.Live.SpringBoneControlMixerBehaviour](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs) | [`private void ApplyGlobalOverrides(SpringBoneControlClip clip)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlMixerBehaviour.cs#L24) | 113/165 | 68.48% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnPlayerPropertyChanged(Player target, HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2937) | 126/184 | 68.48% |
| [Sekai.Mysekai.FloorEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FloorEditState.cs) | [`public override void RemoveFixture()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FloorEditState.cs#L2036) | 26/38 | 68.42% |
| [Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter.cs) | [`private void OnCloseFilterDialog()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMusicSelectForCreatePresenter.cs#L84) | 65/97 | 67.01% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public MusicScoreData get_AppliedMusicScoreData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L337) | 8/12 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs#L63) | 8/12 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs#L161) | 8/12 | 66.67% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ForceUpdateObjective()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L176) | 12/18 | 66.67% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void ForceExecuteNoneTalkFixtureActionObjective(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L964) | 24/36 | 66.67% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnNetworkObjectDestroy(NetworkObject nobj)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L224) | 4/6 | 66.67% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnNetworkObjectInstantiated(NetworkObject nobj, GameObject go)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L233) | 4/6 | 66.67% |
| [Sekai.ScreenLayerRecollectionWishListModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerRecollectionWishListModel.cs) | [`private bool IsCardSupplyTypeFilteringTarget(RecollectionGachaWishListViewData cardData, RecollectionSelectCardFilterDialog.FilterCardSupplyType[] filterTypes)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerRecollectionWishListModel.cs#L313) | 82/124 | 66.13% |
| [Sekai.SuperVirtualLive.LobbyPlayerController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs) | [`public void ReadyForLive()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs#L270) | 74/112 | 66.07% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override void SetBlendShapeWeight(int index, float weight)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L152) | 19/29 | 65.52% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs) | [`private bool UpdateCharacterState(int id, bool isSpawn, bool useFx, int costumeIndex, bool bindOnChange = false, bool enableSpawn = false)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs#L1175) | 56/86 | 65.12% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnSwitchMasterClient(Player masterClient)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L3459) | 113/175 | 64.57% |
| [Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs) | [`private void SetSelectNote(MusicScoreNoteBase[] eventDataSelectedNotes)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs#L500) | 232/364 | 63.74% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public MusicScoreData get_AppliedMusicScoreData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1094) | 7/11 | 63.64% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L29) | 7/11 | 63.64% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void ReadyFinal(string difficultyType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L3718) | 38/60 | 63.33% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnMoveRoom()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2851) | 54/86 | 62.79% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void MatchingLanded()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2020) | 19/31 | 61.29% |
| [Sekai.Core.VirtualLive.GestureManager](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GestureManager.cs) | [`private bool CheackTapLockOnCharacter(Vector2 tapPosition)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GestureManager.cs#L43) | 260/428 | 60.75% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void CheckAllReadyFinal()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L81) | 34/56 | 60.71% |
| [Sekai.Core.VirtualLive.VirtualLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/VirtualLiveCheerMessageCanvas.cs) | [`public void OnTapBalloon(Vector2 pointerPos)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/VirtualLiveCheerMessageCanvas.cs#L139) | 318/528 | 60.23% |
| [Sekai.CheerfulCarnival.EventFinalResultAnnounceState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventFinalResultAnnounceState.cs) | [`public EventFinalResultAnnounceState(ScreenLayerCheerfulCarnivalTop owner, EventMainState parent)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventFinalResultAnnounceState.cs#L6) | 3/5 | 60.00% |
| [Sekai.CheerfulCarnival.EventInterimResultAnnounceState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs) | [`public EventInterimResultAnnounceState(ScreenLayerCheerfulCarnivalTop owner, EventMainState parent)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs#L6) | 3/5 | 60.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public IngameBGMPlayer TakeIngameBGMPlayer()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L328) | 6/10 | 60.00% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/SubmissionInfoView.cs) | [`public void Setup(Action onSubmitSelected, Action onShowSubmittedInfo, bool enableSubmitButton)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/SubmissionInfoView.cs#L62) | 9/15 | 60.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public bool ForceUpdateNoneTalkObjective()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L159) | 9/15 | 60.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ForceUpdateObjectiveImmediatelyTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L193) | 6/10 | 60.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void UpdateNpcAvatarFixtureTimelineData(string fixtureAssetBundleName, string fixtureTimelineAssetName, MysekaiUniqueID fixtureUniqueId, int characterUnitId, bool isImmediately, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L7052) | 12/20 | 60.00% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`public void OnTapBalloon(Vector2 pointerPos)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L308) | 314/524 | 59.92% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void OnResume()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L451) | 38/64 | 59.38% |
| [Sekai.Streaming.StatusData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/StatusData.cs) | [`private static void CopyCharacterStatusArray(List<CharacterStatus[]> targetList, int index, CharacterStatus[] srcStatus)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/StatusData.cs#L426) | 104/176 | 59.09% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L387) | 51/87 | 58.62% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private bool AdvancePreviewTime()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L18) | 25/43 | 58.14% |
| [Sekai.Mysekai.FloorEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FloorEditState.cs) | [`private void OnPushRotationButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FloorEditState.cs#L1697) | 61/105 | 58.10% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L11) | 11/19 | 57.89% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnDecidedSearch()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L69) | 19/33 | 57.58% |
| [Sekai.Core.Live.MeshFlareParaTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs) | [`private void SetParamTypeForClip()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs#L131) | 27/47 | 57.45% |
| [Sekai.Live.FrictionLongNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionLongNote.cs) | [`public override bool Judgment(ref LiveTouch touch, float lane)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionLongNote.cs#L229) | 59/103 | 57.28% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected void OnAPIErrorExit()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2335) | 24/42 | 57.14% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`private void RefreshNoteDrawingOrderEvent(RefreshNoteDrawingOrderEvent obj)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L1226) | 8/14 | 57.14% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnMatchmakeConditionChanged(uint statusCode, bool isSuccess)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2787) | 53/93 | 56.99% |
| [Sekai.Mysekai.FixtureView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FixtureView.cs) | [`public void PlaySe(string assetBundleName)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FixtureView.cs#L1809) | 48/86 | 55.81% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void ForceExecuteReadTalkFixtureTalk(MasterMysekaiCharacterTalk masterTalk)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L990) | 30/54 | 55.56% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`private void OnError(ImageDownloadRequestParameter request, UnityWebRequestClient client)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs#L143) | 58/106 | 54.72% |
| [Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionButton/MysekaiActionButtonsPresenter.cs) | [`private void OnClickLeaveMysekai()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionButton/MysekaiActionButtonsPresenter.cs#L903) | 57/105 | 54.29% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs) | [`public Dictionary<int, NotePreview> get_NoteDict()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs#L910) | 7/13 | 53.85% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultCell](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultCell.cs) | [`private void InvokeOnProfileButtonClicked()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultCell.cs#L77) | 7/13 | 53.85% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultView.cs) | [`public void ApplySubmitEnable(bool enable, bool coverInteractable = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultView.cs#L11) | 7/13 | 53.85% |
| [Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMusicSelectForCreateView.cs) | [`public void RefreshList(ScreenLayerMusicScoreMakerMusicSelectForCreateModel model, bool resetScrollPosition = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMusicSelectForCreateView.cs#L127) | 23/43 | 53.49% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnRoomPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L3258) | 176/330 | 53.33% |
| [Sekai.Streaming.StatusData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/StatusData.cs) | [`public void AddReservedCharacter(CharacterStatus[] src, long timeStamp)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/StatusData.cs#L138) | 66/124 | 53.23% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnClearMusicFilter()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L39) | 9/17 | 52.94% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void ResultReady(CheerfulCarnivalLiveBootData bootData, CheerfulCarnivalLiveResultData resultData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L3930) | 184/348 | 52.87% |
| [Sekai.Live.FrictionHideNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionHideNote.cs#L26) | 51/97 | 52.58% |
| [Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs) | [`public void HidePlayerInfo()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs#L24) | 24/46 | 52.17% |
| [Sekai.CrystalShop.LiveMissionPathView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/LiveMissionPathView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/LiveMissionPathView.cs#L31) | 15/29 | 51.72% |
| [Sekai.CrystalShop.MysekaiMissionPassView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/MysekaiMissionPassView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/MysekaiMissionPassView.cs#L33) | 15/29 | 51.72% |
| [Sekai.Streaming.StatusData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/StatusData.cs) | [`public void AddCharacterStatus(CharacterStatus[] src, long timeStamp)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/StatusData.cs#L64) | 60/116 | 51.72% |
| [Sekai.Mysekai.RoadEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs) | [`public void OnDragStart(Ray ray)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs#L559) | 46/90 | 51.11% |
| [Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs) | [`private void OnClickPrepare()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenSelectDifficulty.cs#L539) | 33/65 | 50.77% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private void OnStartVersusMatching()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L1118) | 35/69 | 50.72% |
| [Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs) | [`private ShopBaseItemData.Setting GenerateSetting(UserShopItemData item, DateTime serverDateTime)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs#L463) | 140/276 | 50.72% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs#L415) | 4/8 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public MusicDifficulty get_AppliedDifficulty()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1081) | 8/16 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public void CancelPrepareSyncPlayback()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L20) | 4/8 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnSelectedMusicDifficulty(int index)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L204) | 4/8 | 50.00% |
| [Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButtonData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButtonData.cs) | [`public bool get_IsReviewed()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButtonData.cs#L17) | 2/4 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L32) | 4/8 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ResetMoveRestFlag()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L305) | 4/8 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void SetPhotoShotMode(bool isPhotoShotMode)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L339) | 4/8 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void UpdateCurrentSiteType(MysekaiSiteType siteType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L413) | 4/8 | 50.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ForceUpdateObjectiveImmediatelyTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L1499) | 6/12 | 50.00% |
| [Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs) | [`private NoteChangeButtonView.ButtonInfo CreateButtonInfo(NoteVariation variation, NoteGroupType groupType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs#L157) | 47/95 | 49.47% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`public void PublishRoom()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L331) | 34/70 | 48.57% |
| [Sekai.Streaming.MotionStreamingCharacterSekai](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs) | [`public override void SetPose(PoseData sample, PoseData nextSample, float progress)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/MotionStreamingCharacterSekai.cs#L167) | 196/406 | 48.28% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public override void SendLoadingProgress(float progress)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L4165) | 26/54 | 48.15% |
| [Sekai.Live.FrictionLongNote](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionLongNote.cs) | [`public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Live/FrictionLongNote.cs#L26) | 128/266 | 48.12% |
| [Sekai.CrystalShop.ArchivePremiumPassClothShopView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/ArchivePremiumPassClothShopView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/ArchivePremiumPassClothShopView.cs#L117) | 37/77 | 48.05% |
| [Sekai.Mysekai.FenceEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs) | [`public void OnDragStart(Ray ray)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs#L696) | 44/92 | 47.83% |
| [Sekai.CrystalShop.CrystalShopView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/CrystalShopView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/CrystalShopView.cs#L25) | 31/65 | 47.69% |
| [Sekai.CrystalShop.Data.ShopBaseItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ShopBaseItemData.cs) | [`public virtual ShopBaseItemData.Setting ReReflectDataCreate()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ShopBaseItemData.cs#L639) | 9/19 | 47.37% |
| [Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs) | [`public ScreenLayerMusicScoreMakerSearchModel()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs#L6) | 16/34 | 47.06% |
| [Sekai.CrystalShop.MysekaiFixtureShopView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/MysekaiFixtureShopView.cs) | [`public void CreateData(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/MysekaiFixtureShopView.cs#L132) | 37/79 | 46.84% |
| [Sekai.Multiplay.MultiLiveUtility](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/MultiLiveUtility.cs) | [`public static void UpdateMultiLivePlayStatus(bool isPlaying, string liveId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/MultiLiveUtility.cs#L3953) | 49/105 | 46.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnClearTagFilter()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L55) | 7/15 | 46.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public void SetupCategoryTab()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L708) | 14/30 | 46.67% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public void Refresh()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L129) | 7/15 | 46.67% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void CheckPartyFixed()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L248) | 239/515 | 46.41% |
| [Sekai.SuperVirtualLive.PlayerManager](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/PlayerManager.cs) | [`public LivePlayerController SetupLivePlayerController(SuperVirtualLiveBaseController controller)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/PlayerManager.cs#L3033) | 19/41 | 46.34% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs#L879) | 145/315 | 46.03% |
| [Sekai.Core.Live.SpringBoneControlClip](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs) | [`public SpringBoneControlClip()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlClip.cs#L15) | 22/48 | 45.83% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void CheckAllReadyVersusMatching()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L122) | 25/55 | 45.45% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void CheckAllResultReady()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L159) | 25/55 | 45.45% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void Update()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1003) | 15/33 | 45.45% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs#L39) | 5/11 | 45.45% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs) | [`public void RefreshView()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L975) | 5/11 | 45.45% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void VersusRoomToVersusRoom(int count, bool isFellow)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L4789) | 41/91 | 45.05% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`public virtual void Destroy(bool deleteStorageCache = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L128) | 65/145 | 44.83% |
| [Sekai.Mysekai.WallEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/WallEditState.cs) | [`private void UpdateActionSelector()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/WallEditState.cs#L1918) | 24/54 | 44.44% |
| [Sekai.CrystalShop.Data.MysekaiColorfulPassItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/MysekaiColorfulPassItemData.cs#L12) | 112/254 | 44.09% |
| [Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs) | [`public void HideAllLines()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs#L330) | 99/225 | 44.00% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnFocusMusicFilter()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L116) | 11/25 | 44.00% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs) | [`private void OnSubmitSelected()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L755) | 39/89 | 43.82% |
| [Sekai.CheerfulCarnival.EventFinalResultAnnounceState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventFinalResultAnnounceState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventFinalResultAnnounceState.cs#L113) | 14/32 | 43.75% |
| [Sekai.CheerfulCarnival.EventInterimResultAnnounceState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs#L113) | 14/32 | 43.75% |
| [Sekai.Core.VirtualLive.VirtualLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/VirtualLiveCheerMessageCanvas.cs) | [`public void ResumeAllBalloonTween()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/VirtualLiveCheerMessageCanvas.cs#L440) | 93/213 | 43.66% |
| [Sekai.Mysekai.FenceEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs) | [`public void OnDragStart(Ray ray)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs#L883) | 34/78 | 43.59% |
| [Sekai.MusicScoreMaker.Ingame.Views.NotePreviewPool](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/NotePreviewPool.cs) | [`private void UpdateSiblingIndices()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/NotePreviewPool.cs#L791) | 168/386 | 43.52% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`public void ResumeAllBalloonTween()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L609) | 92/212 | 43.40% |
| [Sekai.DeckListEditController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/DeckListEditController.cs) | [`private void OnCardRecommendedCallBack(HashSet<int> cardIds)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/DeckListEditController.cs#L759) | 70/162 | 43.21% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs) | [`public void StartLockOn(Transform lockOnObjectTransform, float time, EasingFunction easingFunction = (EasingFunction)1, EasingMode easingMode = (EasingMode)2)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs#L969) | 21/49 | 42.86% |
| [Sekai.LivePerformance.SekaiManaTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/SekaiManaTrack.cs) | [`public void RequestSeekReset()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/SekaiManaTrack.cs#L670) | 3/7 | 42.86% |
| [Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs) | [`public LobbyPlayerHUD SetupPlayerName(PlayerView player)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/ScreenLayerVirtualLiveLobbyHUD.cs#L149) | 48/112 | 42.86% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L112) | 18/42 | 42.86% |
| [Sekai.SuperVirtualLive.LobbyControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyControllerBase.cs) | [`protected virtual void PreExit()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyControllerBase.cs#L904) | 55/129 | 42.64% |
| [Sekai.SuperVirtualLive.LobbyControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyControllerBase.cs) | [`protected void DestroyLobbyPlayerHudManager()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyControllerBase.cs#L242) | 25/59 | 42.37% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void MatchingVersusRoom(bool isCreate)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L2119) | 44/104 | 42.31% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`public void Setup(int notePoolCount = 50, int linePoolCount = 10)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L1250) | 53/127 | 41.73% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`public void Setup(VirtualLiveController controller)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L737) | 103/249 | 41.37% |
| [Sekai.CrystalShop.ColorfulPassView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/ColorfulPassView.cs) | [`private void CreateData(UserShopItemResponse response, UserColorfulPassReceiveResponse colorfulPassResponse, IReadOnlyList<UserOfflineEvent> userOfflineEvents)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/ColorfulPassView.cs#L30) | 14/34 | 41.18% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultHeaderView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultHeaderView.cs) | [`private void RefreshTheme()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultHeaderView.cs#L53) | 14/34 | 41.18% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs) | [`public void ResetCamera()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs#L734) | 8/20 | 40.00% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void SyncWithMusicPlayback()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L86) | 4/10 | 40.00% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public void RefreshCurrentCompetition()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L140) | 4/10 | 40.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L301) | 4/10 | 40.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void IsOverPrioritySomeCharacter(bool isOverPrioritySomeCharacter)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L3171) | 4/10 | 40.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void SetImmediatelyExecuteNextObjective(bool enable)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L4612) | 4/10 | 40.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void TutorialResetMoveRest()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L6856) | 4/10 | 40.00% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`private void PerformActualUpdate()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L880) | 116/294 | 39.46% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private bool ShouldSyncWithLiveMusic()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L848) | 9/23 | 39.13% |
| [Sekai.Mysekai.SiteLayoutUtility](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs) | [`private static bool CanPutOnBaseFixture(MysekaiLayoutType layoutType, FixtureController fixture, GridPosition target, SiteLayoutEditor editor)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs#L1705) | 41/105 | 39.05% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs) | [`private void InvokeAnnouceFromServerData(NoticeGroup.MessageType messageType, NoticeGroupServerDataElement serverData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs#L395) | 39/101 | 38.61% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetail](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs#L96) | 5/13 | 38.46% |
| [Sekai.Mysekai.FenceEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs) | [`public void OnReceiveDuoDragEventData(GestureEventData data)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs#L1039) | 30/78 | 38.46% |
| [Sekai.Mysekai.FenceEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs) | [`public void OnReceivePinchInOutEventData(GestureEventData data)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs#L1096) | 30/78 | 38.46% |
| [Sekai.Mysekai.RoadEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs) | [`public void OnReceivePinchInOutEventData(GestureEventData data)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs#L1111) | 30/78 | 38.46% |
| [Sekai.Mysekai.MysekaiBlueprint3DPreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs) | [`public void SetColorId(int colorTextureId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiBlueprint3DPreview.cs#L910) | 111/289 | 38.41% |
| [Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionButton/MysekaiActionButtonsPresenter.cs) | [`private List<PlayerActionButtonType> GetAddButton(PlayerActionButtonType actionButtonType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/ActionButton/MysekaiActionButtonsPresenter.cs#L253) | 16/42 | 38.10% |
| [Sekai.Mysekai.RoadEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs) | [`public void OnReceiveDuoDragEventData(GestureEventData data)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs#L1056) | 28/74 | 37.84% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`public void ForceUpdateCommunicationWhileDoingWaitObjective(NPCAvatarAITalkData talkData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs#L458) | 18/48 | 37.50% |
| [Sekai.Mysekai.RoadEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs) | [`public void OnDragStart(Ray ray)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs#L915) | 24/64 | 37.50% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`public StreamingLiveCheerMessageCanvas()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L6) | 62/166 | 37.35% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/AreaController.cs) | [`private IEnumerator ChangeAreaProcess(int areaId, Vector3 cameraPosition, bool changeBGM, AreaTimeType areaTimeType, bool isFirst = false, bool enableFadeIn = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/AreaController.cs#L345) | 7/19 | 36.84% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private IEnumerator VersusMatchingBackgroundProcess()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L4772) | 7/19 | 36.84% |
| [Sekai.LotteryGame.DrawState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LotteryGame/DrawState.cs) | [`private IEnumerator FinishProcess()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LotteryGame/DrawState.cs#L13) | 7/19 | 36.84% |
| [Sekai.Multiplay.VirtualLiveLobbyStamp](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/VirtualLiveLobbyStamp.cs) | [`private void SetToFollowPosition()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/VirtualLiveLobbyStamp.cs#L65) | 7/19 | 36.84% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`protected IEnumerator Rejoin()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L556) | 7/19 | 36.84% |
| [Sekai.Mysekai.RoadEditSelectState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditSelectState.cs) | [`public void OnLongTap(GestureEventData eventData, Ray ray)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditSelectState.cs#L397) | 57/155 | 36.77% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private static void TrySetTalkDataSubCharacter(NPCAvatarAITalkData talkData, int mainCharacterUnitId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L6461) | 60/166 | 36.14% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void StartPhotoMode()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L5167) | 9/25 | 36.00% |
| [Sekai.LivePerformance.CharacterMonitorTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/CharacterMonitorTrack.cs) | [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/CharacterMonitorTrack.cs#L134) | 171/477 | 35.85% |
| [Sekai.Result.RankLiveScoreResult](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/RankLiveScoreResult.cs) | [`public UniTask PlayEndAnimation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/RankLiveScoreResult.cs#L71) | 10/28 | 35.71% |
| [Sekai.Multiplay.MultiLiveUtility](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/MultiLiveUtility.cs) | [`public static void TransitionMultiRoomSelect()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Multiplay/MultiLiveUtility.cs#L3817) | 34/96 | 35.42% |
| [Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs) | [`public void Refresh()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs#L231) | 32/92 | 34.78% |
| [Sekai.Core.CharacterModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs) | [`public void Setup(int characterId, CharacterSetupSignals signals, float height, CharacterLightData lightData, Color[] skinColors, CharacterModel.AnotherCharacterSetup anotherCharacterSetup)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L773) | 181/531 | 34.09% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void JoinComplete()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L1723) | 47/141 | 33.33% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void CancelPartyReady()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L50) | 4/12 | 33.33% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public void PartyReady()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L3617) | 4/12 | 33.33% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`private IEnumerator DownloadCoroutine(ImageDownloadRequestParameter request)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs#L93) | 7/21 | 33.33% |
| [Sekai.ImageCache.ImageLoaderOnServer](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs) | [`public ImageLoaderOnServer(string assetName, IRegisterHandler register)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ImageCache/ImageLoaderOnServer.cs#L16) | 2/6 | 33.33% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`public void SetHideNoInGameNotes(bool hide)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L1240) | 3/9 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private UniTask ClearDetailInfoModeAsync(CancellationToken ct, bool playPreview = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L98) | 14/42 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void PublishMusicScoreChangeEvents()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L593) | 17/51 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void UpdatePreviewPlayback()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1053) | 7/21 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public bool get_IsDetailInfoMode()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1103) | 5/15 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L266) | 3/9 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Created/ScreenLayerMusicScoreMakerCreatedModel.cs) | [`public ScreenLayerMusicScoreMakerCreatedModel()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Created/ScreenLayerMusicScoreMakerCreatedModel.cs#L6) | 12/36 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void Setup(MusicScoreDetailViewData viewData, Action onFinishRefreshAnimation)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L69) | 7/21 | 33.33% |
| [Sekai.Mysekai.FenceEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs) | [`public void OnClickDecideButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs#L253) | 16/48 | 33.33% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultListView.cs) | [`public void ApplySubmitEnable(bool enable, bool coverInteractable = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultListView.cs#L11) | 3/9 | 33.33% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public void ApplySubmitEnable(bool enable, bool coverInteractable = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L11) | 3/9 | 33.33% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public void RefreshForceLotteryButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L149) | 3/9 | 33.33% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public void RefreshLotteryResult()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L158) | 3/9 | 33.33% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void Setup(int characterUnitId, float updateInterval, float pauseSeconds, ITalkCharacter talkCharacter, MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion, int visitCount)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarModel.cs#L377) | 4/12 | 33.33% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public NpcBehaviourEditorDebugData get_NpcAvatarDebugData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L7312) | 5/15 | 33.33% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ForceUpdateCutSceneObjective()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L1437) | 3/9 | 33.33% |
| [Sekai.Result.State.SoloResultBaseState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/State/SoloResultBaseState.cs) | [`protected virtual UniTaskVoid OnFinishStartAnimationAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/State/SoloResultBaseState.cs#L184) | 10/30 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs) | [`private IEnumerator Download(string url)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs#L82) | 7/21 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs) | [`private IEnumerator StartDownload(Action<WebFileDownloader.ResultStatus> callback)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs#L228) | 7/21 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs) | [`public IEnumerator StartDownloadBinary(Action<WebFileDownloader.ResultStatus> callback)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs#L246) | 7/21 | 33.33% |
| [Sekai.Streaming.WebFileDownloader](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs) | [`public IEnumerator StartDownloadText(Action<WebFileDownloader.ResultStatus> callback)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Streaming/WebFileDownloader.cs#L264) | 7/21 | 33.33% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs) | [`private void UpdateCurrentAnnounce(NoticeGroup.MessageType messageType, byte targetUserType, byte targetPlace, ref OperationNoticeAnnouceData announceData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs#L1316) | 14/42 | 33.33% |
| [Sekai.CrystalShop.Data.CrystalShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/CrystalShopItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/CrystalShopItemData.cs#L11) | 241/727 | 33.15% |
| [Sekai.SuperVirtualLive.LobbyBallView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyBallView.cs) | [`private void Update()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyBallView.cs#L228) | 68/206 | 33.01% |
| [Sekai.Core.VirtualLive.VirtualLiveAPIManager](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/VirtualLiveAPIManager.cs) | [`public void ExecuteCheerPointAPI(int privateCount, bool isForce = false)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/VirtualLiveAPIManager.cs#L440) | 103/315 | 32.70% |
| [Sekai.Core.Live.MeshFlareParaTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs) | [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs#L23) | 34/104 | 32.69% |
| [Sekai.CrystalShop.Data.ValueShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ValueShopItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ValueShopItemData.cs#L19) | 320/982 | 32.59% |
| [Sekai.MusicScoreMaker.Ingame.Views.LongNoteLinesPreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs) | [`private void HidePreviouslyActiveLines()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/LongNoteLinesPreview.cs#L478) | 65/203 | 32.02% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public int GetResultReadyCount()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L1505) | 32/100 | 32.00% |
| [Sekai.SuperVirtualLive.LobbyPlayerController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs) | [`protected override StateBehaviour MoveState()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs#L194) | 12/38 | 31.58% |
| [Sekai.Mysekai.WallEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/WallEditState.cs) | [`public override void SelectFixture(FixtureController fixtureController)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/WallEditState.cs#L1660) | 31/99 | 31.31% |
| [Sekai.Mysekai.SiteLayoutUtility](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs) | [`private static bool CanStack(GridPosition grid, FixtureController baseFixture)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/SiteLayoutUtility.cs#L2137) | 50/162 | 30.86% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailViewData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailViewData.cs) | [`public SearchDetailViewData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailViewData.cs#L6) | 8/26 | 30.77% |
| [Sekai.Mysekai.LayoutEditorStateBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/LayoutEditorStateBase.cs) | [`public void SelectFixtureIfNeeded(Ray ray)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/LayoutEditorStateBase.cs#L437) | 16/52 | 30.77% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ForceUpdateObjective()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L1462) | 8/26 | 30.77% |
| [Sekai.ScreenLayerMission](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerMission.cs) | [`private void CheckData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerMission.cs#L87) | 215/717 | 29.99% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private UniTask OnConfirmedLiveMusicDownload(string assetBundleName)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L300) | 10/34 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendAdmissionLimit(NoticeGroup.AdmissionType admissionType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs#L1169) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendEmergency(NoticeGroup.EmergencyType type)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs#L1202) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendStageOpen(NoticeGroup.StageState state)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs#L1240) | 5/17 | 29.41% |
| [Sekai.Mysekai.RoadEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs) | [`private void ClearPlanningData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs#L242) | 28/96 | 29.17% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerPreviewStartPreview.cs) | [`private void UpdatePreview(MusicScoreMakerData musicScoreMakerData, long startTicks, long endTicks, int bar, long focusTicks)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerPreviewStartPreview.cs#L652) | 51/177 | 28.81% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void UpdateStage(Nullable<int> stageSetlistIndex)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs#L1367) | 20/70 | 28.57% |
| [Sekai.Mysekai.RoadEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs) | [`public void OnClickDecideButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs#L178) | 12/42 | 28.57% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/AreaController.cs) | [`public void BootInitialize(int bootAreaId, MonoBehaviour coroutineExecutor)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/AreaController.cs#L189) | 29/103 | 28.16% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void SetupForDetail()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L746) | 21/75 | 28.00% |
| [Sekai.Mysekai.CutScenePresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/CutScenePresenter.cs) | [`private UniTask Skip()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/CutScenePresenter.cs#L1975) | 7/25 | 28.00% |
| [Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButton](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs) | [`static ReviewButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/HeaderMenu/ReviewButton.cs#L6) | 10/36 | 27.78% |
| [Sekai.Core.CharacterModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs) | [`public void GachaModelSetup(int characterId, float height, CharacterLightData lightData, Color[] skinColors)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/CharacterModel.cs#L88) | 75/275 | 27.27% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void UpdateCharacterSpotlight(int index, float intensity)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Streaming/ResourceAdapter.cs#L1164) | 3/11 | 27.27% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnRoomSyncComplete()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L281) | 3/11 | 27.27% |
| [Sekai.Core.Live.SpringBoneControlTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlTrack.cs) | [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/SpringBoneControlTrack.cs#L78) | 29/109 | 26.61% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`public void DebugChangeCommonTalkObjective(int talkId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs#L135) | 41/155 | 26.45% |
| [Sekai.Mysekai.RoadEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs) | [`private void ResetCore()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs#L1368) | 66/250 | 26.40% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/AreaController.cs) | [`public IEnumerator BootPostProcess()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/AreaController.cs#L255) | 5/19 | 26.32% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private IEnumerator CountDownMoveTimeout()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L669) | 5/19 | 26.32% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private IEnumerator CountDownVersusFixTimeout()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L686) | 5/19 | 26.32% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private IEnumerator VersusSameTeamMatchingBackgroundProcess()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L4854) | 5/19 | 26.32% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs) | [`private IEnumerator RecenterCoroutine()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs#L721) | 5/19 | 26.32% |
| [Sekai.LivePerformance.SekaiManaMixerBehaviour](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/SekaiManaMixerBehaviour.cs) | [`private IEnumerator seekPlaybackEnumerator()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/SekaiManaMixerBehaviour.cs#L1660) | 5/19 | 26.32% |
| [Sekai.LotteryGame.DrawState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LotteryGame/DrawState.cs) | [`private IEnumerator RevertPositionProcess()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LotteryGame/DrawState.cs#L97) | 5/19 | 26.32% |
| [Sekai.Mysekai.FenceEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs) | [`public void OnClickCancelButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs#L224) | 10/38 | 26.32% |
| [Sekai.Mysekai.FenceEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs) | [`public void OnPushLayoutCheckButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs#L799) | 10/38 | 26.32% |
| [Sekai.Mysekai.RoadEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs) | [`public void OnClickCancelButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs#L149) | 10/38 | 26.32% |
| [Sekai.Mysekai.RoadEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs) | [`public void OnPushLayoutCheckButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditConfirmState.cs#L662) | 10/38 | 26.32% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private IEnumerator ShowResultLoadingMessage()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/ScreenLayerMultiLiveResult.cs#L2386) | 5/19 | 26.32% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendAnnounceText(string message, int count, byte place, byte userType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/StreamingLive/NoticeGroup.cs#L1185) | 5/19 | 26.32% |
| [Sekai.CrystalShop.Data.ArchivePremiumPassClothShopItemData](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs) | [`public override List<ShopBaseItemData.Setting> Create(UserShopItemResponse response)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CrystalShop/Data/ArchivePremiumPassClothShopItemData.cs#L11) | 199/759 | 26.22% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.Category.Content.BookMarkMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/BookMark/Category/Content/BookMarkMusicScoreListSelectContent.cs) | [`private void OnFiltered(MusicScoreFilterData filterData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/BookMark/Category/Content/BookMarkMusicScoreListSelectContent.cs#L154) | 7/27 | 25.93% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs) | [`public UniTask OnExitAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs#L236) | 7/27 | 25.93% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs) | [`private void OnFiltered(MusicScoreFilterData filterData)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs#L177) | 7/27 | 25.93% |
| [Sekai.Result.RankLiveScoreResult](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/RankLiveScoreResult.cs) | [`public UniTask PlayStartAnimation(CancellationToken token)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/RankLiveScoreResult.cs#L90) | 7/27 | 25.93% |
| [Sekai.LinkClickLogService](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LinkClickLogService.cs) | [`private UniTaskVoid PostRecommendStoryLinkClickLogInternalAsync(StoryType storyType, int storyId)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LinkClickLogService.cs#L59) | 9/35 | 25.71% |
| [Sekai.Purchase.PurchaseManager](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Purchase/PurchaseManager.cs) | [`public UniTask ReReflectProduct()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Purchase/PurchaseManager.cs#L593) | 13/51 | 25.49% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void SetupForDetail(MusicScoreData musicScoreData, Defines.ContentType contentType, Action onToCreatorButtonClicked, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L791) | 21/83 | 25.30% |
| [Sekai.Mysekai.FenceEditConfirmState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs) | [`private void ResetCore()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditConfirmState.cs#L1568) | 62/246 | 25.20% |
| [Sekai.LivePerformance.SekaiManaResolver](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/SekaiManaResolver.cs) | [`public ManaMeshInfo CreateMeshInfo(string targetName, Transform stage)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LivePerformance/SekaiManaResolver.cs#L168) | 20/80 | 25.00% |
| [Sekai.Mysekai.FenceEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditState.cs) | [`private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditState.cs#L1276) | 8/32 | 25.00% |
| [Sekai.Mysekai.FloorEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FloorEditState.cs) | [`private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FloorEditState.cs#L1068) | 8/32 | 25.00% |
| [Sekai.Mysekai.Inventory.InventoryPreview](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/Inventory/InventoryPreview.cs) | [`public UniTask OpenDisassembleDialog()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/Inventory/InventoryPreview.cs#L185) | 6/24 | 25.00% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs) | [`private UniTask RefreshForceLotteryButtonAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L895) | 6/24 | 25.00% |
| [Sekai.Mysekai.NPCAvatarAIController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIController.cs) | [`private UniTask RestAsync(NPCBehaviourReferences reference)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIController.cs#L601) | 6/24 | 25.00% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`public void ForceUpdateEntrySiteObjective()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarAIModel.cs#L506) | 2/8 | 25.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void ExecuteGreeting()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L669) | 6/24 | 25.00% |
| [Sekai.Mysekai.RoadEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditState.cs) | [`private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditState.cs#L1103) | 8/32 | 25.00% |
| [Sekai.Mysekai.WallEditState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/WallEditState.cs) | [`private void HideActionSelector(UpdateEditActionSelectorEventData.ContentListSetType setType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/WallEditState.cs#L806) | 8/32 | 25.00% |
| [Sekai.ScreenLayerLiveLoading](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerLiveLoading.cs) | [`private UniTaskVoid StartDownloadAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/ScreenLayerLiveLoading.cs#L623) | 14/56 | 25.00% |
| [Sekai.SuperVirtualLive.LivePlayerController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LivePlayerController.cs) | [`public override void Setup(PlayerView playerView)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LivePlayerController.cs#L438) | 6/24 | 25.00% |
| [Sekai.Mysekai.RoadEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs) | [`private void ShowTapNavigationDecideButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/RoadEditPlanningState.cs#L1440) | 32/130 | 24.62% |
| [Sekai.LinkClickLogService](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LinkClickLogService.cs) | [`private UniTask PostMusicLinkClickLogInternalAsync(int musicId, LinkClickLogService.MusicVideoLinkMusicType musicType)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/LinkClickLogService.cs#L11) | 9/37 | 24.32% |
| [Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs) | [`public UniTask CloseMusicScoreInfo()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/PublishedMusicScoreList/PublishedMusicScoreListView.cs#L29) | 5/21 | 23.81% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs) | [`private UniTask ApplyFilterAsync(int index, CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectContent.cs#L15) | 10/42 | 23.81% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs) | [`private UniTask RefreshLotteryResultViewAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionPresenter.cs#L930) | 5/21 | 23.81% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public UniTask HideLotteryResultAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L65) | 5/21 | 23.81% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public UniTask PlayInAnimationAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L81) | 5/21 | 23.81% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public UniTask PlayOutAnimationAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L97) | 5/21 | 23.81% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public UniTask PlayStampAnimationIfNeededAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L113) | 5/21 | 23.81% |
| [Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs) | [`public UniTask ShowLotteryResultAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/ScreenLayerMysekaiHousingCompetitionView.cs#L207) | 5/21 | 23.81% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void CheckLoadCompleted()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L196) | 19/81 | 23.46% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void ExecuteLiveResultAPI(Action onSuccessed)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L1080) | 59/253 | 23.32% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs) | [`public virtual void Dispose()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs#L71) | 35/151 | 23.18% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs) | [`private Quaternion CalcCameraRotation()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/VirtualLive/GyroCamera.cs#L51) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void Setup(MusicScoreData musicScoreData, Defines.ContentType contentType, Func<CancellationToken, UniTask> onPreEnterDetailAsync, Func<CancellationToken, UniTask> onPostExitDetailAsync, Action<string, bool> onBookMarkButtonClicked, Action onToCreatorButtonClicked, bool isValidBookmark = true, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted, Action<string> onMusicScoreReviewed)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L682) | 27/117 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnApplyFilteredMusicElement(int index)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L15) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnApplyMusicFilterFreeWord(string word)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L27) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`private UniTask RefreshViewAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L474) | 6/26 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`protected override UniTask OnPreBootAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L362) | 6/26 | 23.08% |
| [Sekai.WorldBloomRecommendedDeckOrganizationDialog](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/WorldBloomRecommendedDeckOrganizationDialog.cs) | [`protected override void OnClickOK()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/WorldBloomRecommendedDeckOrganizationDialog.cs#L300) | 16/70 | 22.86% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs) | [`public UniTask OnEnterAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryPresenterBase.cs#L215) | 7/31 | 22.58% |
| [Sekai.Mysekai.FenceEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs) | [`private void ShowTapNavigationDecideButton()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs#L1431) | 32/142 | 22.54% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`private void CheckVersusFixed()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingRoom.cs#L569) | 31/139 | 22.30% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.SubmissionInfoView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/SubmissionInfoView.cs) | [`public void SetEnable(bool enable, bool coverInteractable = true)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/SubmissionInfoView.cs#L47) | 4/18 | 22.22% |
| [Sekai.SuiteMaster](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuiteMaster.cs) | [`public void SetMasterDataResponseIfNeeded(SuiteMaster cacheMaster)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuiteMaster.cs#L11) | 1030/4660 | 22.10% |
| [Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryView.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/Category/CategoryView.cs#L70) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public UniTask FadeInAsync(float duration = 0.2, CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L212) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public UniTask FadeOutAsync(float duration = 0.2, CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L229) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public UniTask PlayMusicScorePreviewInAnimation(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L516) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Load.Content.SaveDraftMusicScoreListSelectContentForLoad](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Load/Content/SaveDraftMusicScoreListSelectContentForLoad.cs) | [`protected override UniTask OnPostBootAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Load/Content/SaveDraftMusicScoreListSelectContentForLoad.cs#L51) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs) | [`private void LoadJacket()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/MusicScorePreviewInfoView.cs#L80) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public UniTask PlayInAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L42) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`protected override UniTask PlayBootAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L222) | 6/28 | 21.43% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`protected override UniTask PlayPostResumeAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L241) | 6/28 | 21.43% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`private UniTask FadeInAsync(float duration, CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L115) | 6/28 | 21.43% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectContent](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs) | [`private UniTask FadeOutAsync(float duration, CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchResultMusicScoreListSelectContent.cs#L135) | 6/28 | 21.43% |
| [Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultModel.cs) | [`private LotteryResultCellData CreateLotteryResultCellData(UserMysekaiHousingCompetitionGetResponseElement getResponseElement, bool isEntered, bool needsEnteredNotice)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/LotteryResult/LotteryResultModel.cs#L60) | 6/28 | 21.43% |
| [Sekai.CheerfulCarnival.EventFinalResultAnnounceState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventFinalResultAnnounceState.cs) | [`public override void OnEnterd(object[] args)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventFinalResultAnnounceState.cs#L61) | 19/89 | 21.35% |
| [Sekai.CheerfulCarnival.EventInterimResultAnnounceState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs) | [`public override void OnEnterd(object[] args)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/EventInterimResultAnnounceState.cs#L61) | 19/89 | 21.35% |
| [Sekai.Core.Live.MeshFlareParaTrack](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs) | [`private void SetParamTypeForClip(TimelineClip clip)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Core/Live/MeshFlareParaTrack.cs#L173) | 7/33 | 21.21% |
| [Sekai.CheerfulCarnival.MatchingController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingController.cs) | [`public void SetupFromLive()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/CheerfulCarnival/MatchingController.cs#L390) | 24/114 | 21.05% |
| [Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMusicSelectForCreateView](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMusicSelectForCreateView.cs) | [`public void Setup(ScreenLayerMusicScoreMakerMusicSelectForCreateModel model, Action<CategoryTabType> onSelectMusicCategory, Action<string> onFreeWordFiltered, Action<MusicCellData> onClickMusicCell, Action onClickFilterButton, Action<SortType> onSortTypeChanged, Action<SortOrderBy> onSortOrderChanged)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMusicSelectForCreateView.cs#L154) | 16/76 | 21.05% |
| [Sekai.MusicScoreMaker.OutGame.Search.ScreenLayerMusicScoreMakerSearch](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/ScreenLayerMusicScoreMakerSearch.cs) | [`private UniTask SetupPresenterAsync()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/MusicScoreMaker/OutGame/Search/ScreenLayerMusicScoreMakerSearch.cs#L257) | 8/38 | 21.05% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ForceChangePhotoMode()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/NPCAvatarPresenter.cs#L940) | 8/38 | 21.05% |
| [Sekai.Result.CheerfulResultTop](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/CheerfulResultTop.cs) | [`public UniTask PlayResultAnimation(CancellationToken ctx)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Result/CheerfulResultTop.cs#L21) | 9/43 | 20.93% |
| [Sekai.Mysekai.MysekaiHousingCompetition.SubmitProcessExecutor](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/SubmitProcessExecutor.cs) | [`public UniTask<SubmitProcessResultType> ExecuteAsync(Func<MysekaiSiteType, CancellationToken, UniTask<CaptureResult>> onCaptureProcess, CancellationToken ct)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/MysekaiHousingCompetition/SubmitProcessExecutor.cs#L42) | 11/53 | 20.75% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`protected override void Setup()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L1397) | 232/1118 | 20.75% |
| [Sekai.SuperVirtualLive.LobbyPlayerController](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs) | [`public LobbyPlayerController(LobbyControllerBase controller)`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/SuperVirtualLive/LobbyPlayerController.cs#L6) | 12/58 | 20.69% |
| [Sekai.Mysekai.FenceEditPlanningState](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs) | [`private void ClearPlanningData()`](https://github.com/middlered/sekay/blob/7fc1ca6d8306057cb822edfcb16b581b94c53620/Sekai/Mysekai/FenceEditPlanningState.cs#L348) | 26/128 | 20.31% |
