# Sekai iOS 7.1.1 → 7.2.0

| Scope | Added | Removed |
|---|---:|---:|
| Namespaces | 3 | 0 |
| Types | 115 | 0 |
| Methods | 1694 | 9 |

## Added namespaces

- Sekai.CharacterArchive.Voice.CardMemorial
- Sekai.MemorialCard
- Sekai.Scripts.Common

## Removed namespaces

None.

## Added types

- [Sekai.Api.PostUserCardMemorializationApi](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PostUserCardMemorializationApi.cs)
- [Sekai.Api.PutUserCardMemorializationAnimationApi](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PutUserCardMemorializationAnimationApi.cs)
- [Sekai.ApiData.DebugUserBillingDataCreateRequest](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/DebugUserBillingDataCreateRequest.cs)
- [Sekai.ApiData.DebugUserVirtualLiveTotalCheerPointRewardRequest](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/DebugUserVirtualLiveTotalCheerPointRewardRequest.cs)
- [Sekai.ApiData.MasterCardMemorialization](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorialization.cs)
- [Sekai.ApiData.MasterCardMemorializationCost](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorializationCost.cs)
- [Sekai.ApiData.MasterCardMemorializationMission](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorializationMission.cs)
- [Sekai.ApiData.MasterGameCharacterUnitGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterGameCharacterUnitGroup.cs)
- [Sekai.ApiData.MasterPairHonor](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairHonor.cs)
- [Sekai.ApiData.MasterPairStoryEpisode](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs)
- [Sekai.ApiData.MasterWorldBloomPairPointReward](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterWorldBloomPairPointReward.cs)
- [Sekai.ApiData.UserCardMemorialization](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorialization.cs)
- [Sekai.ApiData.UserCardMemorializationAnimationRequest](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorializationAnimationRequest.cs)
- [Sekai.ApiData.UserCardMemorializationMission](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorializationMission.cs)
- [Sekai.ApiData.UserCardMemorializationResponse](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorializationResponse.cs)
- [Sekai.ApiData.UserConvertedVirtualLiveTotalCheerPointSurplusReward](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserConvertedVirtualLiveTotalCheerPointSurplusReward.cs)
- [Sekai.CardDetailMemorialViewData.CostInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs)
- [Sekai.CardDetailMemorialViewData.MissionInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.MissionInfo.cs)
- [Sekai.CardDetailMemorialViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs)
- [Sekai.CardIllustZoomAnimator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs)
- [Sekai.CardMemorialCostCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialCostCell.cs)
- [Sekai.CardMemorialImageCoverMoviePlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs)
- [Sekai.CardMemorialMissionDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionDetailDialog.cs)
- [Sekai.CardMemorialMissionListCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListCell.cs)
- [Sekai.CardMemorialMissionListDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs)
- [Sekai.CardMemorialMissionPeriodNoticeDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs)
- [Sekai.CardMemorialMovieDataCreator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMovieDataCreator.cs)
- [Sekai.CardMemorialMovieInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMovieInfo.cs)
- [Sekai.CardMemorialMoviePlayerData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMoviePlayerData.cs)
- [Sekai.CardMemorialNotificationLocalData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs)
- [Sekai.CardMemorialNotificationResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationResult.cs)
- [Sekai.CardMemorialPeriodNoticeListCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialPeriodNoticeListCell.cs)
- [Sekai.CardMemorialSortFilterConfig](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialSortFilterConfig.cs)
- [Sekai.CardMemorialUnpublishedLayout.RectLayout](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.RectLayout.cs)
- [Sekai.CardMemorialUnpublishedLayout.SpriteLayout](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.SpriteLayout.cs)
- [Sekai.CardMemorialUnpublishedLayout.TweenPositionLayout](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.TweenPositionLayout.cs)
- [Sekai.CardMemorialUnpublishedLayout](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.cs)
- [Sekai.CardMemorialUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs)
- [Sekai.CardMemorializationViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs)
- [Sekai.CardMemorializeResultSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializeResultSubWindowDialog.cs)
- [Sekai.CardThumbnailArea](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs)
- [Sekai.CharacterArchive.CharacterArchiveVoiceCardMemorialCategoryFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CharacterArchiveVoiceCardMemorialCategoryFilterDialog.cs)
- [Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs)
- [Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs)
- [Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageView.cs)
- [Sekai.CharacterArchive.State.CharacterArchiveVoicePageCardMemorialCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs)
- [Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialCategoryAllCharacterSortFilterData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategoryAllCharacterSortFilterData.cs)
- [Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialCategorySortFilterData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategorySortFilterData.cs)
- [Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs)
- [Sekai.CharacterArchiveCardMemorialCategoryReleaseConditionDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveCardMemorialCategoryReleaseConditionDialog.cs)
- [Sekai.ClientConfig.Memorial](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ClientConfig.Memorial.cs)
- [Sekai.Core.Streaming.StreamingCharacterWindVolumeBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeBehaviour.cs)
- [Sekai.Core.Streaming.StreamingCharacterWindVolumeClip](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeClip.cs)
- [Sekai.Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs)
- [Sekai.Core.Streaming.StreamingCharacterWindVolumeParams](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeParams.cs)
- [Sekai.Core.Streaming.StreamingCharacterWindVolumeProvider](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs)
- [Sekai.Core.Streaming.StreamingCharacterWindVolumeTrack](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeTrack.cs)
- [Sekai.Core.Streaming.StreamingLiveParticleShaderSettings](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveParticleShaderSettings.cs)
- [Sekai.Core.Streaming.StreamingLiveTargetArea](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs)
- [Sekai.Core.Streaming.StreamingLiveTargetAreaSet](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs)
- [Sekai.Core.Streaming.StreamingSpringBoneParamBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamBehaviour.cs)
- [Sekai.Core.Streaming.StreamingSpringBoneParamClip](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs)
- [Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.BlendState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.BlendState.cs)
- [Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.FloatAccumulator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.FloatAccumulator.cs)
- [Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator.cs)
- [Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs)
- [Sekai.Core.Streaming.StreamingSpringBoneParamTrack](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamTrack.cs)
- [Sekai.CriMoviePlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs)
- [Sekai.CriMoviePlayerData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayerData.cs)
- [Sekai.CustomProfile.SelectableMemberCard](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectableMemberCard.cs)
- [Sekai.DeckMemorialMoviePlaybackController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs)
- [Sekai.DeviceStorageUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeviceStorageUtility.cs)
- [Sekai.EventPointEarnedSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventPointEarnedSubWindowDialog.cs)
- [Sekai.GachaMemorialAnimationPreviewDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs)
- [Sekai.HomeBoundedWait](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeBoundedWait.cs)
- [Sekai.HomeCardMemorialNotificationPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs)
- [Sekai.HomeMemberIllustCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs)
- [Sekai.HomeMemberIllustConstants](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs)
- [Sekai.HomeMemberIllustEnterLoadingCover](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs)
- [Sekai.HomeMemberIllustEnterPreparer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs)
- [Sekai.HomeMemberIllustFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs)
- [Sekai.HomeMemberIllustListCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs)
- [Sekai.HomeMemberIllustSaveConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSaveConfirmDialog.cs)
- [Sekai.HomeMemberIllustSlotView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSlotView.cs)
- [Sekai.HomeMemberIllustSortFilterConfig](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSortFilterConfig.cs)
- [Sekai.HomeMemberIllustView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs)
- [Sekai.ImageCoverMoviePlayerContainer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs)
- [Sekai.LoopMoviePlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs)
- [Sekai.MemorialButton](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs)
- [Sekai.MemorialCard.CardMemorialAnimationEventReceiver](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs)
- [Sekai.MemorialCard.CardMemorialAnimationView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs)
- [Sekai.MemorialCard.CardMemorializedAnimationExecutor](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs)
- [Sekai.MemorialCard.MemorializeCardInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/MemorializeCardInfo.cs)
- [Sekai.Movie.MovieMemoryBuffer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieMemoryBuffer.cs)
- [Sekai.MultiplayServerTypeGuard](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiplayServerTypeGuard.cs)
- [Sekai.PairStoryListView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs)
- [Sekai.ParticleSortingOrderAdjuster](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ParticleSortingOrderAdjuster.cs)
- [Sekai.ScreenLayerHomeMemberIllustSetting](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs)
- [Sekai.ScreenLayerHomeMemberIllustSettingModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs)
- [Sekai.ScreenLayerHomeMemberIllustSettingPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs)
- [Sekai.ScreenLayerHomeMemberIllustSettingView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs)
- [Sekai.Scripts.Common.LifetimeCancellationScope](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Scripts/Common/LifetimeCancellationScope.cs)
- [Sekai.Service.HomeCardSettingService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HomeCardSettingService.cs)
- [Sekai.SlotEditData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs)
- [Sekai.StorySelectablePairStory](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs)
- [Sekai.UIPartsCardIllustMemorialAnimation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs)
- [Sekai.UIPartsWorldBloomPairRewardCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsWorldBloomPairRewardCell.cs)
- [Sekai.UIPartsZoomButton](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsZoomButton.cs)
- [Sekai.UserCardMemorializationMissionModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationMissionModel.cs)
- [Sekai.UserCardMemorializationModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs)
- [Sekai.UserPairEpisodeStatus](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserPairEpisodeStatus.cs)
- [Sekai.WhiteTransitionScope](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WhiteTransitionScope.cs)
- [Sekai.WorldBloomPairHonorRewardDialog.RewardCardData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.RewardCardData.cs)
- [Sekai.WorldBloomPairHonorRewardDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs)
- [Sekai.WorldBloomPairUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs)

## Removed types

None.

## Method signature changes (70 candidates)

[Sekai.BookMarkListDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkListDialog.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/BookMarkListDialog.cs#L20) <code>public void Setup(UserStoryEpisodeBookmark[] userStoryEpisodeBookmarkList, StoryType <mark>storyType</mark>, Action&lt;UserStoryEpisodeBookmark&gt; onDeleteBookMark, Action&lt;UserStoryEpisodeBookmark&gt; onRenameBookMark, Action&lt;UserStoryEpisodeBookmark&gt; onPlayBookMark, <mark>Nullable&lt;</mark>int<mark>&gt;</mark> <mark>selectTalkId</mark>)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkListDialog.cs#L20) <code>public void Setup(UserStoryEpisodeBookmark[] userStoryEpisodeBookmarkList, StoryType<mark>[]</mark> <mark>storyTypes</mark>, Action&lt;UserStoryEpisodeBookmark&gt; onDeleteBookMark, Action&lt;UserStoryEpisodeBookmark&gt; onRenameBookMark, Action&lt;UserStoryEpisodeBookmark&gt; onPlayBookMark, int <mark>selectIndex</mark>)</code>

[Sekai.BookMarkUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/BookMarkUtility.cs#L6) <code>public static void CreateBookMark(string text, int storyEpisodeId, int talkId, BookMarkService service, MonoBehaviour executor, Action&lt;UserStoryEpisodeBookmark&gt; onPlayBookMark, Action&lt;APICore&lt;PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse&gt;&gt; finished, Action onCancel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs#L6) <code>public static void CreateBookMark(string text, int storyEpisodeId, int talkId, BookMarkService service, <mark>BookMarkService[] listServices, </mark>MonoBehaviour executor, Action&lt;UserStoryEpisodeBookmark<mark>, BookMarkService</mark>&gt; onPlayBookMark, Action&lt;APICore&lt;PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse&gt;&gt; finished, Action onCancel)</code>

[Sekai.BookMarkUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/BookMarkUtility.cs#L40) <code>private static void DeleteBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, Action&lt;UserStoryEpisodeBookmark&gt; onPlayBookMark, Action onCancel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs#L41) <code>private static void DeleteBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, <mark>BookMarkService[] bookMarkServices, </mark>Action&lt;UserStoryEpisodeBookmark<mark>, BookMarkService</mark>&gt; onPlayBookMark, Action onCancel)</code>

[Sekai.BookMarkUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/BookMarkUtility.cs#L152) <code>private static void OnRenameBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, BookMarkService bookMarkService, Action&lt;UserStoryEpisodeBookmark&gt; onPlayBookMark, Action onCancelBookMarkList)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs#L154) <code>private static void OnRenameBookMark(int storyEpisodeId, int talkId, string name, BookmarkNameEditStatusType type, BookMarkService bookMarkService, <mark>BookMarkService[] bookMarkServices, </mark>Action&lt;UserStoryEpisodeBookmark<mark>, BookMarkService</mark>&gt; onPlayBookMark, Action onCancelBookMarkList)</code>

[Sekai.BookMarkUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/BookMarkUtility.cs#L176) <code>private static void RenameBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, Action&lt;UserStoryEpisodeBookmark&gt; onPlayBookMark, Action onCancelBookMarkList)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs#L178) <code>private static void RenameBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService bookMarkService, <mark>BookMarkService[] bookMarkServices, </mark>Action&lt;UserStoryEpisodeBookmark<mark>, BookMarkService</mark>&gt; onPlayBookMark, Action onCancelBookMarkList)</code>

[Sekai.BookMarkUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/BookMarkUtility.cs#L257) <code>private static void ShowCreateBookMarkDialog(string text, int storyEpisodeId, int talkId, BookMarkService service, MonoBehaviour executor, Action&lt;UserStoryEpisodeBookmark&gt; onPlayBookMark, Action&lt;APICore&lt;PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse&gt;&gt; finished, Action onCancel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs#L286) <code>private static void ShowCreateBookMarkDialog(string text, int storyEpisodeId, int talkId, BookMarkService service, <mark>BookMarkService[] listServices, </mark>MonoBehaviour executor, Action&lt;UserStoryEpisodeBookmark<mark>, BookMarkService</mark>&gt; onPlayBookMark, Action&lt;APICore&lt;PostStoryEpisodeBookmarkRequest, PostStoryEpisodeBookmarkResponse&gt;&gt; finished, Action onCancel)</code>

[Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CardList.cs#L753) <code>public void Initialize(CardList.CellData[] data, CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarity, SkillFilterType[] skills, CardList.SortKey key, SortOrderBy sortOrderBy, int[] characterIds, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume = false, CardListFilterDialog.ViewData filterDialogViewData, Nullable&lt;int&gt; supportDeckCharacterId)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L803) <code>public void Initialize(CardList.CellData[] data, CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarity, SkillFilterType[] skills, CardList.SortKey key, SortOrderBy sortOrderBy, int[] characterIds, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume = false, CardListFilterDialog.ViewData filterDialogViewData, Nullable&lt;int&gt; supportDeckCharacterId<mark>, CardList.FilterMemorial memorial = (CardList.FilterMemorial</mark>)<mark>0)</mark></code>

[Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CardList.cs#L955) <code>public UniTask InitializeAsync(CardList.CellData[] data, CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, SortOrderBy sortOrderBy, int[] characterIds, int frameCount, CancellationToken ctx, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume = false)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1006) <code>public UniTask InitializeAsync(CardList.CellData[] data, CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, SortOrderBy sortOrderBy, int[] characterIds, int frameCount, CancellationToken ctx, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume = false<mark>, CardList.FilterMemorial memorial = (CardList.FilterMemorial</mark>)<mark>0)</mark></code>

[Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CardList.cs#L1470) <code><mark>private</mark> void ResetBackupScrollPosition()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1722) <code><mark>public</mark> void ResetBackupScrollPosition()</code>

[Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CardList.cs#L1649) <code>public void UpdateDialogSetting(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] characterIds, CardList.FilterCostumeType[] costumes)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L2002) <code>public void UpdateDialogSetting(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] characterIds, CardList.FilterCostumeType[] costumes<mark>, CardList.FilterMemorial memorial = (CardList.FilterMemorial</mark>)<mark>0)</mark></code>

[Sekai.CardListFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CardListFilterDialog.cs#L1208) <code>public void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardList.FilterAnotherCutIn filterAnotherCutIn, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume, CardList.SortKey sortKey, int[] unCheckedCharacterIds, CardListFilterDialog.ViewData viewData)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs#L1248) <code>public void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardList.FilterAnotherCutIn filterAnotherCutIn, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume, CardList.SortKey sortKey, int[] unCheckedCharacterIds, <mark>CardList.FilterMemorial filterMemorial, </mark>CardListFilterDialog.ViewData viewData)</code>

[Sekai.CardListSortDropdown](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListSortDropdown.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CardListSortDropdown.cs#L18) <code>public void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.SortKey sortKey, int[] unCheckedCharacterIds, Action&lt;CardList.SortKey&gt; onCallback, bool shouldShowEventSupportBonus = false, CardList.FilterCostumeType[] costumes)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListSortDropdown.cs#L29) <code>public void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.SortKey sortKey, int[] unCheckedCharacterIds, Action&lt;CardList.SortKey&gt; onCallback, bool shouldShowEventSupportBonus = false, CardList.FilterCostumeType[] costumes<mark>, CardList.FilterAnotherCutIn anotherCutIn = (CardList.FilterAnotherCutIn</mark>)<mark>0, CardList.FilterMemorial memorial = (CardList.FilterMemorial)0, CardList.SortKey[] allowedSortKeys)</mark></code>

[Sekai.CardTotalPowerChangeSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardTotalPowerChangeSubWindowDialog.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CardTotalPowerChangeSubWindowDialog.cs#L20) <code>public void Setup(CardThumbnailViewDataBase viewData, int beforeTotalPower, int afterTotalPower)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardTotalPowerChangeSubWindowDialog.cs#L20) <code>public void Setup(CardThumbnailViewDataBase viewData, int beforeTotalPower, int afterTotalPower<mark>, bool showMemorialEffect = true</mark>)</code>

[Sekai.ChainDialogPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChainDialogPlayer.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ChainDialogPlayer.cs#L98) <code>public T ChainSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>243</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChainDialogPlayer.cs#L98) <code>public T ChainSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>244</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code>

[Sekai.CharacterArchive.ScreenLayerCharacterArchive](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L257) <code>private BaseCharacterArchivePageState CreateVoiceState()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L265) <code>private BaseCharacterArchivePageState CreateVoiceState(<mark>long memorializationPublishBaseTime</mark>)</code>

[Sekai.CharacterArchive.ScreenLayerCharacterArchive](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L300) <code>private void InitializeStateMachine()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L324) <code>private void InitializeStateMachine(<mark>long memorializationPublishBaseTime</mark>)</code>

[Sekai.CharacterArchive.Voice.VoiceState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CharacterArchive/Voice/VoiceState.cs#L442) <code>private Dictionary&lt;VoiceState.VoiceCategoryTabType, IVoicePageController&gt; CreatePageControllers(CharacterArchiveVoicePageContainer voicePageContainer, UIPartsCommonButton oneWordPlayTypeButton, UIPartsCommonButton gachaPlayTypeButton, int pageCharacterId)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs#L443) <code>private Dictionary&lt;VoiceState.VoiceCategoryTabType, IVoicePageController&gt; CreatePageControllers(CharacterArchiveVoicePageContainer voicePageContainer, UIPartsCommonButton oneWordPlayTypeButton, UIPartsCommonButton gachaPlayTypeButton, <mark>UIPartsCommonButton cardMemorialPlayTypeButton, </mark>int pageCharacterId)</code>

[Sekai.CharacterArchive.Voice.VoiceState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CharacterArchive/Voice/VoiceState.cs#L6) <code>public VoiceState(ScreenLayerCharacterArchive owner, int pageCharacterId, CharacterArchiveVoicePageContainer voicePageContainer, CharacterArchiveTabController categoryTabController, UIPartsCommonButton oneWordPlayTypeButton, UIPartsCommonButton gachaPlayTypeButton, CharacterArchiveUnitTabController unitTabController, Action&lt;bool&gt; setActiveInfoButton, Action&lt;SortFilterDisplayStatus&gt; onSelectCategoryTab)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs#L6) <code>public VoiceState(ScreenLayerCharacterArchive owner, int pageCharacterId, CharacterArchiveVoicePageContainer voicePageContainer, CharacterArchiveTabController categoryTabController, UIPartsCommonButton oneWordPlayTypeButton, UIPartsCommonButton gachaPlayTypeButton, <mark>UIPartsCommonButton cardMemorialPlayTypeButton, </mark>CharacterArchiveUnitTabController unitTabController, Action&lt;bool&gt; setActiveInfoButton, Action&lt;SortFilterDisplayStatus&gt; onSelectCategoryTab<mark>, long memorializationPublishBaseTime</mark>)</code>

[Sekai.Core.Streaming.PlayerActionManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Core/Streaming/PlayerActionManager.cs#L473) <code>private void ThrowItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 <mark>spawnPosition</mark>, bool isMine)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs#L493) <code>private void ThrowItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 <mark>landingPosition</mark>, bool isMine<mark>, Nullable&lt;Vector3&gt; spawnPositionOverride</mark>)</code>

[Sekai.Core.Streaming.PlayerActionManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Core/Streaming/PlayerActionManager.cs#L547) <code>public void UseItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 <mark>spawnPosition</mark>, bool isMine)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs#L571) <code>public void UseItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 <mark>landingPosition</mark>, bool isMine<mark>, Nullable&lt;Vector3&gt; spawnPositionOverride</mark>)</code>

[Sekai.Core.Streaming.StreamingLiveMessageBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L201) <code>private void OnPlayerMessageUpdate(Vector3 stageCenterPosition, Vector3 displayPositionOffset)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L201) <code>private void OnPlayerMessageUpdate(Vector3 stageCenterPosition, Vector3 displayPositionOffset<mark>, bool addTargetHeight, bool placeAtTarget</mark>)</code>

[Sekai.Core.Streaming.StreamingLiveMessageBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L311) <code>private void PlayTween(Vector3 stageCenterPosition, Vector3 displayPosition, float displaySec, Action onFinished)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L326) <code>private void PlayTween(Vector3 stageCenterPosition, Vector3 displayPosition, float displaySec, Action onFinished<mark>, bool addTargetHeight = false, bool placeAtTarget = false</mark>)</code>

[Sekai.Core.Streaming.StreamingLiveMessageBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L483) <code>public void SetupAsOtherPlayerMessage(MasterVirtualLiveCheerMessage master, string userName, string userId, VirtualLiveCurrencyType currencyType, int quantity, string message, StreamingLiveBalloonGrid balloonGrid, Transform playerTransform, float worldPositionScale, Vector3 stageCenterPosition, Vector3 displayPositionOffset, float displayDelayTime, Func&lt;float&gt; balloonZoomScaleFunc, Func&lt;float&gt; playerDistanceFunc)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L498) <code>public void SetupAsOtherPlayerMessage(MasterVirtualLiveCheerMessage master, string userName, string userId, VirtualLiveCurrencyType currencyType, int quantity, string message, StreamingLiveBalloonGrid balloonGrid, Transform playerTransform, float worldPositionScale, Vector3 stageCenterPosition, Vector3 displayPositionOffset, float displayDelayTime, Func&lt;float&gt; balloonZoomScaleFunc, Func&lt;float&gt; playerDistanceFunc<mark>, Nullable&lt;Vector3&gt; overridePosition</mark>)</code>

[Sekai.Core.Streaming.StreamingLiveMessageBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L494) <code>private UniTask SetupAsOtherPlayerMessageAsync(MasterVirtualLiveCheerMessage master, string userName, string userId, VirtualLiveCurrencyType currencyType, int quantity, string message, StreamingLiveBalloonGrid balloonGrid, Transform playerTransform, float worldPositionScale, Vector3 stagePositionOffset, Vector3 displayPositionOffset, float displayDelayTime, Func&lt;float&gt; balloonZoomScaleFunc, Func&lt;float&gt; playerDistanceFunc, CancellationToken ct)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L509) <code>private UniTask SetupAsOtherPlayerMessageAsync(MasterVirtualLiveCheerMessage master, string userName, string userId, VirtualLiveCurrencyType currencyType, int quantity, string message, StreamingLiveBalloonGrid balloonGrid, Transform playerTransform, float worldPositionScale, Vector3 stagePositionOffset, Vector3 displayPositionOffset, float displayDelayTime, Func&lt;float&gt; balloonZoomScaleFunc, Func&lt;float&gt; playerDistanceFunc, <mark>Nullable&lt;Vector3&gt; overridePosition, </mark>CancellationToken ct)</code>

[Sekai.Core.Streaming.StreamingLiveMessageBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L540) <code>public void SetupAsPlayerMessage(MasterVirtualLiveCheerMessage master, string userName, VirtualLiveCurrencyType currencyType, int quantity, string message, Transform playerTransform, Vector3 stageCenterPosition, Vector3 displayPositionOffset, Func&lt;float&gt; balloonZoomScaleFunc, Func&lt;float&gt; playerDistanceFunc, Action onFinished)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L555) <code>public void SetupAsPlayerMessage(MasterVirtualLiveCheerMessage master, string userName, VirtualLiveCurrencyType currencyType, int quantity, string message, Transform playerTransform, Vector3 stageCenterPosition, Vector3 displayPositionOffset, Func&lt;float&gt; balloonZoomScaleFunc, Func&lt;float&gt; playerDistanceFunc, Action onFinished<mark>, bool addTargetHeight = false, bool placeAtTarget = false</mark>)</code>

[Sekai.CustomProfile.CardMemberContentViewBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/CardMemberContentViewBase.cs#L11) <code>public void Refresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L11) <code>public void Refresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail<mark>, bool useMemorial</mark>)</code>

[Sekai.CustomProfile.ClipSizeCardContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ClipSizeCardContentView.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/ClipSizeCardContentView.cs#L11) <code>protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ClipSizeCardContentView.cs#L11) <code>protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail<mark>, bool useMemorial</mark>)</code>

[Sekai.CustomProfile.CustomProfileSelectCardTypeDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L153) <code>public void Refresh(int cardId, bool useAfterSpecialTrainig)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L244) <code>public void Refresh(int cardId, bool useAfterSpecialTrainig<mark>, bool useMemorial</mark>)</code>

[Sekai.CustomProfile.CustomProfileUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/CustomProfileUtility.cs#L1889) <code>public static List&lt;<mark>ValueTuple&lt;UserCard, int, bool&gt;</mark>&gt; GetAllSelectableUserCards()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L1904) <code>public static List&lt;<mark>SelectableMemberCard</mark>&gt; GetAllSelectableUserCards()</code>

[Sekai.CustomProfile.CustomProfileUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/CustomProfileUtility.cs#L3169) <code>public static List&lt;<mark>ValueTuple&lt;UserCard, int, bool&gt;</mark>&gt; GetSelectableUserCards(CardRarityFilterType[] filterRarities, List&lt;int&gt; filterCharacterIds, CustomProfileUtility.SortType sortType, SortOrderBy order)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L3184) <code>public static List&lt;<mark>SelectableMemberCard</mark>&gt; GetSelectableUserCards(CardRarityFilterType[] filterRarities, List&lt;int&gt; filterCharacterIds, CustomProfileUtility.SortType sortType, SortOrderBy order<mark>, CardList.FilterIllustVariant[] filterIllustVariants</mark>)</code>

[Sekai.CustomProfile.CustomProfileUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/CustomProfileUtility.cs#L5224) <code>public static CustomProfileSelectCardTypeDialog OpenSelectMemberCardTypeDialog(int cardId, bool afterSpecialTraining, Action&lt;CardMemberType, bool&gt; onSelected)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L5345) <code>public static CustomProfileSelectCardTypeDialog OpenSelectMemberCardTypeDialog(int cardId, bool afterSpecialTraining, <mark>bool useMemorial, </mark>Action&lt;CardMemberType, bool&gt; onSelected)</code>

[Sekai.CustomProfile.FullSizeCardContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/FullSizeCardContentView.cs#L11) <code>protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L11) <code>protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail<mark>, bool useMemorial</mark>)</code>

[Sekai.CustomProfile.GenerateCardMemberData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/GenerateCardMemberData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/GenerateCardMemberData.cs#L13) <code>public GenerateCardMemberData(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/GenerateCardMemberData.cs#L13) <code>public GenerateCardMemberData(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail<mark>, bool useMemorial = false</mark>)</code>

[Sekai.CustomProfile.MemberCardButton](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/MemberCardButton.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/MemberCardButton.cs#L29) <code>public void Refresh(UserCard card, bool afterSpecialTraining, bool enable)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/MemberCardButton.cs#L29) <code>public void Refresh(UserCard card, bool afterSpecialTraining, bool <mark>isMemorial, bool </mark>enable)</code>

[Sekai.CustomProfile.SelectCardState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/SelectCardState.cs#L13) <code>private SelectContentInfo BuildData(UserCard card, CardMemberType type, bool specialTraining, bool showDetail)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs#L13) <code>private SelectContentInfo BuildData(UserCard card, CardMemberType type, bool specialTraining, bool showDetail<mark>, bool useMemorial</mark>)</code>

[Sekai.CustomProfile.SelectCardState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/CustomProfile/SelectCardState.cs#L262) <code>private void OnSelectedCard(UserCard selectedCard, bool afterSpecialTraining)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs#L358) <code>private void OnSelectedCard(UserCard selectedCard, bool afterSpecialTraining<mark>, bool isMemorial</mark>)</code>

[Sekai.DeckCardView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/DeckCardView.cs#L295) <code>private <mark>void</mark> SetupCardImage()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L536) <code>private <mark>bool</mark> SetupCardImage()</code>

[Sekai.DeckEditCardSelectDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/DeckEditCardSelectDialog.cs#L1352) <code>private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] unCheckedCharacterIds)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs#L1368) <code>private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] unCheckedCharacterIds<mark>, CardList.FilterMemorial memorial</mark>)</code>

[Sekai.Dialog.ChangeCustomMusicScoreCell.ViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Dialog/ChangeCustomMusicScoreCell.ViewData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Dialog/ChangeCustomMusicScoreCell.ViewData.cs#L6) <code>private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, long authorId, string authorName, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int playLevel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Dialog/ChangeCustomMusicScoreCell.ViewData.cs#L6) <code>private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, long authorId, string authorName, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int playLevel<mark>, bool isPlus = false</mark>)</code>

[Sekai.Dialog.ChangeCustomRoomMusicScoreCell.ViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Dialog/ChangeCustomRoomMusicScoreCell.ViewData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Dialog/ChangeCustomRoomMusicScoreCell.ViewData.cs#L6) <code>private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, string authorName, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int playLevel, int playerIndex, bool isMyScore, bool showsClearStatus)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Dialog/ChangeCustomRoomMusicScoreCell.ViewData.cs#L6) <code>private ViewData(bool isOfficialScore, string musicScoreId, string musicScoreName, string authorName, MusicDifficulty musicDifficulty, MusicClearStatus clearStatus, int playLevel, int playerIndex, bool isMyScore, bool showsClearStatus<mark>, bool isPlus = false</mark>)</code>

[Sekai.GachaAppealContentPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/GachaAppealContentPlayer.cs#L11) <code>public void Create(AssetBundleLoader assetLoader, GachaAssetMeta meta, MasterGacha master)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L16) <code>public void Create(AssetBundleLoader assetLoader, GachaAssetMeta meta, MasterGacha master<mark>, CustomButton memorialButtonPrefab</mark>)</code>

[Sekai.Live.RankLive.RankLivePlayerInfoPayload](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/RankLive/RankLivePlayerInfoPayload.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Live/RankLive/RankLivePlayerInfoPayload.cs#L6) <code>public RankLivePlayerInfoPayload(long userId, string userName, int cardId, bool doneSpecialTraining, int consecutiveWinCount, int tier, int masterLv, int cardLv, bool isPlacement)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/RankLive/RankLivePlayerInfoPayload.cs#L6) <code>public RankLivePlayerInfoPayload(long userId, string userName, int cardId, bool doneSpecialTraining, int consecutiveWinCount, int tier, int masterLv, int cardLv, bool isPlacement<mark>, bool shouldPlayMemorialAnimation = false</mark>)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Movie/MovieManager.cs#L363) <code>private UniTask&lt;MovieLoadResult&gt; NextPreLoad(string assetBundleName, GameObject gameObject, Shader shader)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L583) <code>private UniTask&lt;MovieLoadResult&gt; NextPreLoad(string assetBundleName, GameObject gameObject, Shader shader<mark>, CancellationToken ct</mark>)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Movie/MovieManager.cs#L395) <code>private UniTask&lt;MovieLoadResult&gt; NextPreLoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L618) <code>private UniTask&lt;MovieLoadResult&gt; NextPreLoadFromBuildData(string assetBundleName<mark>, string exportKey</mark>, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader<mark>, CancellationToken ct, bool useMemoryPlayback = false</mark>)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Movie/MovieManager.cs#L543) <code>public UniTask&lt;MovieLoadResult&gt; PreLoad(string key, GameObject gameObject, Shader shader)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L764) <code>public UniTask&lt;MovieLoadResult&gt; PreLoad(string key, GameObject gameObject, Shader shader<mark>, CancellationToken ct</mark>)</code>

[Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Movie/MovieManager.cs#L573) <code>public UniTask&lt;MovieLoadResult&gt; PreLoadFromBuildData(string key, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L795) <code>public UniTask&lt;MovieLoadResult&gt; PreLoadFromBuildData(string key<mark>, string exportKey</mark>, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader<mark>, CancellationToken ct, bool useMemoryPlayback = false</mark>)</code>

[Sekai.MusicScoreMaker.OutGame.Create.DifficultySelectButton](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/DifficultySelectButton.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/Create/DifficultySelectButton.cs#L21) <code>public void Setup(MusicDifficulty musicDifficulty, int playLevel, Action onClick)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/DifficultySelectButton.cs#L21) <code>public void Setup(MusicDifficulty musicDifficulty, int playLevel, Action onClick<mark>, bool isPlus = false</mark>)</code>

[Sekai.MusicScoreMaker.OutGame.MusicScoreData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/MusicScoreData.cs#L6) <code>public MusicScoreData(string id, long authorId, string authorName, int musicId, int playLevel, MusicDifficulty difficulty, string title, string musicScorePath, float previewStartTimeSec, string description, int[] tagIdArray, int reviewCount, int playCount, float fullComboRate, bool isBookmarked, bool isReviewed, bool isReviewAllowed, MusicClearStatus clearStatus, string baseMusicScoreId, bool isDerivativeAllowed, long publishedAt, bool isOfficial)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreData.cs#L6) <code>public MusicScoreData(string id, long authorId, string authorName, int musicId, int playLevel, MusicDifficulty difficulty, string title, string musicScorePath, float previewStartTimeSec, string description, int[] tagIdArray, int reviewCount, int playCount, float fullComboRate, bool isBookmarked, bool isReviewed, bool isReviewAllowed, MusicClearStatus clearStatus, string baseMusicScoreId, bool isDerivativeAllowed, long publishedAt, bool isOfficial<mark>, bool isPlus = false</mark>)</code>

[Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoViewData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoViewData.cs#L26) <code>public void Apply(string musicScoreId, long authorId, string musicScoreTitle, MusicDifficulty musicScoreDifficulty, MusicClearStatus clearStatus, int musicScoreLevel, string musicScoreCreator, int playCount, float fullComboRate, string[] tagNames, string musicScoreComment, bool showBaseMusicScoreMarker, bool showDerivativeAllowedMarker, bool isOfficial)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoViewData.cs#L26) <code>public void Apply(string musicScoreId, long authorId, string musicScoreTitle, MusicDifficulty musicScoreDifficulty, MusicClearStatus clearStatus, int musicScoreLevel, string musicScoreCreator, int playCount, float fullComboRate, string[] tagNames, string musicScoreComment, bool showBaseMusicScoreMarker, bool showDerivativeAllowedMarker, bool isOfficial<mark>, bool isPlus = false</mark>)</code>

[Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePublishRequestData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/MusicScorePublishRequestData.cs#L61) <code>public void ApplyPlayLevel(int playLevel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePublishRequestData.cs#L61) <code>public void ApplyPlayLevel(int playLevel<mark>, bool isPlus</mark>)</code>

[Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishCompletedViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishCompletedViewData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishCompletedViewData.cs#L6) <code>public MusicScorePublishCompletedViewData(string musicScoreId, string musicScoreTitle, string musicTitle, MusicDifficulty difficulty, int playLevel, string musicJacketAssetBundleName, string musicJacketFileName)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishCompletedViewData.cs#L6) <code>public MusicScorePublishCompletedViewData(string musicScoreId, string musicScoreTitle, string musicTitle, MusicDifficulty difficulty, int playLevel, string musicJacketAssetBundleName, string musicJacketFileName<mark>, bool isPlus = false</mark>)</code>

[Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs#L58) <code>private void ApplyPlayLevel(int playLevel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs#L60) <code>private void ApplyPlayLevel(int playLevel<mark>, bool isPlus</mark>)</code>

[Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs#L335) <code>public List&lt;int&gt; get_PlayLevelList()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs#L349) <code>public List&lt;<mark>ValueTuple&lt;</mark>int<mark>, bool&gt;</mark>&gt; get_PlayLevelList()</code>

[Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs#L355) <code>private void set_PlayLevelList(List&lt;int&gt; value)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs#L369) <code>private void set_PlayLevelList(List&lt;<mark>ValueTuple&lt;</mark>int<mark>, bool&gt;</mark>&gt; value)</code>

[Sekai.MusicScoreMaker.Outgame.MusicScoreInfoCellCommonView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Outgame/MusicScoreInfoCellCommonView.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/MusicScoreMaker/Outgame/MusicScoreInfoCellCommonView.cs#L92) <code>private void SetAllMusicData(string titleName, MusicDifficulty difficulty, int difficultyLevelName)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Outgame/MusicScoreInfoCellCommonView.cs#L92) <code>private void SetAllMusicData(string titleName, MusicDifficulty difficulty, int difficultyLevelName<mark>, bool isPlus</mark>)</code>

[Sekai.Result.MultiLiveMusicInfo.Data](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLiveMusicInfo.Data.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Result/MultiLiveMusicInfo.Data.cs#L6) <code>public Data(int musicId, MultiPlayCommonLiveClearData clearData, MultiLivePartyInfo partyInfo, ScoreRank rank, MusicDifficulty difficulty, int playLevel, string liveType, bool isMirror = false, bool usedCustomMusicScore = false, Nullable&lt;int&gt; overridePlayLevel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLiveMusicInfo.Data.cs#L6) <code>public Data(int musicId, MultiPlayCommonLiveClearData clearData, MultiLivePartyInfo partyInfo, ScoreRank rank, MusicDifficulty difficulty, int playLevel, string liveType, bool isMirror = false, bool usedCustomMusicScore = false, Nullable&lt;int&gt; overridePlayLevel<mark>, bool isPlus = false</mark>)</code>

[Sekai.Result.SoloLiveMusicInfo.Data](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/SoloLiveMusicInfo.Data.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Result/SoloLiveMusicInfo.Data.cs#L6) <code>public Data(int musicId, int score, ScoreRank rank, MusicDifficulty difficulty, ScoreGaugeCalculator scoreCalculator, bool isMirror = false, bool usedCustomMusicScore = false, Nullable&lt;int&gt; overridePlayLevel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/SoloLiveMusicInfo.Data.cs#L6) <code>public Data(int musicId, int score, ScoreRank rank, MusicDifficulty difficulty, ScoreGaugeCalculator scoreCalculator, bool isMirror = false, bool usedCustomMusicScore = false, Nullable&lt;int&gt; overridePlayLevel<mark>, bool isPlus = false</mark>)</code>

[Sekai.Result.UIPartsMusicInfo.ViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/UIPartsMusicInfo.ViewData.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Result/UIPartsMusicInfo.ViewData.cs#L6) <code>public ViewData(int musicId, ScoreRank rank, MusicDifficulty difficulty, bool usedCustomMusicScore = false, Nullable&lt;int&gt; overridePlayLevel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/UIPartsMusicInfo.ViewData.cs#L6) <code>public ViewData(int musicId, ScoreRank rank, MusicDifficulty difficulty, bool usedCustomMusicScore = false, Nullable&lt;int&gt; overridePlayLevel<mark>, bool isPlus = false</mark>)</code>

[Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioPlayer.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScenarioPlayer.cs#L3092) <code>private UniTask JumpBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioPlayer.cs#L3092) <code>private UniTask JumpBookMark(UserStoryEpisodeBookmark userStoryEpisodeBookmark<mark>, BookMarkService selectedBookMarkService</mark>)</code>

[Sekai.ScreenGachaUniqueContainer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScreenGachaUniqueContainer.cs#L194) <code>public void SetUp()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L639) <code>public void SetUp(<mark>Action&lt;int&gt; onRequestMemorialAnimation</mark>)</code>

[Sekai.ScreenLayerCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardList.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScreenLayerCardList.cs#L171) <code>private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.FilterCostumeType[] costumes, CardList.SortKey key, int[] unCheckedCharacterIds)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardList.cs#L235) <code>private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.FilterCostumeType[] costumes, CardList.SortKey key, int[] unCheckedCharacterIds<mark>, CardList.FilterMemorial memorial</mark>)</code>

[Sekai.ScreenLayerPracticeCardSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScreenLayerPracticeCardSelect.cs#L708) <code>private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.FilterCostumeType[] costumes, CardList.SortKey key, int[] unCheckedCharacterIds)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L901) <code>private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.FilterCostumeType[] costumes, CardList.SortKey key, int[] unCheckedCharacterIds<mark>, CardList.FilterMemorial memorial</mark>)</code>

[Sekai.ScreenManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScreenManager.cs#L6229) <code>public T ShowSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>243</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs#L6255) <code>public T ShowSubWindowDialog&lt;T&gt;(string messageBody, Action onClose, bool allowCloseExternal = true, DialogType dialogType = (DialogType)<mark>244</mark>, DisplayLayerType layerType = (DisplayLayerType)4)</code>

[Sekai.Streaming.ReceiveStatusAccepter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Streaming/ReceiveStatusAccepter.cs#L338) <code>private void AdjustMusic(ReceiveStatusAccepter.MusicAdjustInfo info)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs#L338) <code>private void AdjustMusic(ReceiveStatusAccepter.MusicAdjustInfo info<mark>, bool judgeSmallDrift</mark>)</code>

[Sekai.TitleContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TitleContent.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/TitleContent.cs#L442) <code>private UniTask LoadMovie()</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TitleContent.cs#L454) <code>private UniTask LoadMovie(<mark>CancellationToken ct</mark>)</code>

[Sekai.UI.Dialog.DebugEventScenarioPlayerDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs#L109) <code>private void RefreshEpisodesDropDown(<mark>EventStoryEpisode[]</mark> master)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs#L122) <code>private void RefreshEpisodesDropDown(<mark>List&lt;IMasterStoryEpisode&gt;</mark> master)</code>

[Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/UIMovieRenderTexture.cs#L93) <code>public override UniTask&lt;MovieLoadResult&gt; LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L143) <code>public override UniTask&lt;MovieLoadResult&gt; LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData<mark>, CancellationToken ct, string movieKey</mark>)</code>

[Sekai.UIMovieTextureBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieTextureBase.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/UIMovieTextureBase.cs#L174) <code>public virtual UniTask&lt;MovieLoadResult&gt; LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieTextureBase.cs#L197) <code>public virtual UniTask&lt;MovieLoadResult&gt; LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData<mark>, CancellationToken ct, string movieKey</mark>)</code>

[Sekai.UIPartsMusicDifficultyPlayLevel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L50) <code>public void Setup(MusicDifficulty musicDifficulty, int playLevel)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L239) <code>public void Setup(MusicDifficulty musicDifficulty, int playLevel<mark>, bool isPlus = false, Nullable&lt;float&gt; plusSizeRate</mark>)</code>

[Sekai.UIPartsMusicLevelUnit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicLevelUnit.cs)

[7.1.1](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/UIPartsMusicLevelUnit.cs#L27) <code>public void Setup(MusicDifficulty difficulty, int musicLevel, int cellNum)</code><br>
[7.2.0](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicLevelUnit.cs#L27) <code>public void Setup(MusicDifficulty difficulty, int musicLevel, int cellNum<mark>, bool isPlus = false</mark>)</code>



## Added methods

<details>
<summary>Sekai.Api.PostUserCardMemorializationApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PostUserCardMemorializationApi.cs#L21)
- [`private void OnCallBack(APICore<EmptyRequest, UserCardMemorializationResponse> apiCore)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PostUserCardMemorializationApi.cs#L58)
- [`public PostUserCardMemorializationApi(long userId, int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PostUserCardMemorializationApi.cs#L6)

</details>

<details>
<summary>Sekai.Api.PutUserCardMemorializationAnimationApi · 3</summary>

- [`public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PutUserCardMemorializationAnimationApi.cs#L21)
- [`private void OnCallBack(APICore<UserCardMemorializationAnimationRequest, SuiteUser> apiCore)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PutUserCardMemorializationAnimationApi.cs#L58)
- [`public PutUserCardMemorializationAnimationApi(long userId, int cardId, UserCardMemorializationAnimationRequest userCardMemorializationAnimationRequest)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Api/PutUserCardMemorializationAnimationApi.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.DebugUserBillingDataCreateRequest · 1</summary>

- [`public DebugUserBillingDataCreateRequest()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/DebugUserBillingDataCreateRequest.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.DebugUserVirtualLiveTotalCheerPointRewardRequest · 1</summary>

- [`public DebugUserVirtualLiveTotalCheerPointRewardRequest()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/DebugUserVirtualLiveTotalCheerPointRewardRequest.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterCardMemorialization · 2</summary>

- [`public MasterCardMemorialization()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorialization.cs#L6)
- [`public bool get_IsEventLimited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorialization.cs#L11)

</details>

<details>
<summary>Sekai.ApiData.MasterCardMemorializationCost · 2</summary>

- [`public MasterCardMemorializationCost()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorializationCost.cs#L6)
- [`public ResourceType get_ResourceType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorializationCost.cs#L11)

</details>

<details>
<summary>Sekai.ApiData.MasterCardMemorializationMission · 3</summary>

- [`public bool HasTermLimited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorializationMission.cs#L11)
- [`public MasterCardMemorializationMission()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorializationMission.cs#L6)
- [`public CardMemorializationMissionType get_MissionType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterCardMemorializationMission.cs#L22)

</details>

<details>
<summary>Sekai.ApiData.MasterGameCharacterUnitGroup · 1</summary>

- [`public MasterGameCharacterUnitGroup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterGameCharacterUnitGroup.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterPairHonor · 1</summary>

- [`public MasterPairHonor()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairHonor.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.MasterPairStoryEpisode · 13</summary>

- [`public MasterPairStoryEpisode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L6)
- [`public string get_AssetbundleName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L11)
- [`public int get_ChapterNo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L16)
- [`public int get_EpisodeNo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L21)
- [`public int get_Id()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L26)
- [`public bool get_IsArchive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L31)
- [`public long get_LimitedReleaseEndAt()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L60)
- [`public long get_LimitedReleaseStartAt()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L65)
- [`public int get_ReleaseConditionId()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L70)
- [`public int[] get_RewardResourceBoxIds()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L77)
- [`public string get_ScenarioId()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L115)
- [`public StoryType get_StoryType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L120)
- [`public string get_Title()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterPairStoryEpisode.cs#L125)

</details>

<details>
<summary>Sekai.ApiData.MasterWorldBloomPairPointReward · 1</summary>

- [`public MasterWorldBloomPairPointReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/MasterWorldBloomPairPointReward.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserCardMemorialization · 1</summary>

- [`public UserCardMemorialization()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorialization.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserCardMemorializationAnimationRequest · 1</summary>

- [`public UserCardMemorializationAnimationRequest()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorializationAnimationRequest.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserCardMemorializationMission · 1</summary>

- [`public UserCardMemorializationMission()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorializationMission.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserCardMemorializationResponse · 1</summary>

- [`public UserCardMemorializationResponse()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserCardMemorializationResponse.cs#L6)

</details>

<details>
<summary>Sekai.ApiData.UserConvertedVirtualLiveTotalCheerPointSurplusReward · 1</summary>

- [`public UserConvertedVirtualLiveTotalCheerPointSurplusReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApiData/UserConvertedVirtualLiveTotalCheerPointSurplusReward.cs#L6)

</details>

<details>
<summary>Sekai.ApplicationLocalSettings · 14</summary>

- [`public SortFilterSettingData get_CardMemorialSortFilterConfig()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L1422)
- [`public int get_CharacterArchivesCardMemorialPlayMode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L1457)
- [`public int get_HomeMemberIllustLastDisplaySlotNo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L1552)
- [`public List<int> get_HomeMemberIllustNewMemorialIllustKeys()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L1557)
- [`public SortFilterSettingData get_HomeMemberIllustSortFilterConfig()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L1562)
- [`public bool get_IsHomeMemberIllustDefaultDisplay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L1597)
- [`public bool get_PlayOtherUserMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L1756)
- [`public void set_CardMemorialSortFilterConfig(SortFilterSettingData value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L2450)
- [`public void set_CharacterArchivesCardMemorialPlayMode(int value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L2485)
- [`public void set_HomeMemberIllustLastDisplaySlotNo(int value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L2570)
- [`public void set_HomeMemberIllustNewMemorialIllustKeys(List<int> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L2575)
- [`public void set_HomeMemberIllustSortFilterConfig(SortFilterSettingData value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L2580)
- [`public void set_IsHomeMemberIllustDefaultDisplay(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L2615)
- [`public void set_PlayOtherUserMemorialAnimation(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L2760)

</details>

<details>
<summary>Sekai.ApprovalPendingFriendList.ViewData · 1</summary>

- [`public bool get_IsOtherUserMemorialAnimationEnabled()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApprovalPendingFriendList.ViewData.cs#L143)

</details>

<details>
<summary>Sekai.AssetBundleManager · 8</summary>

- [`private bool AbortDownloadingClient(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L47)
- [`public bool AbortDownloadingRequest(string bundleName, AssetBundleManager.DownloadEventHandler ownerErrorHandler)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L90)
- [`private void AddDownloadInfoWithDependencies(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L142)
- [`public bool CheckNeedsDownloadWithDependencies(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L281)
- [`public long GetRequiredDownloadSize(List<string> bundleNames)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L2335)
- [`private long GetRequiredDownloadSizeSingle(string bundleName, HashSet<string> countedBundles)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L2463)
- [`public long GetServerBundleFileSize(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L2583)
- [`private bool TryAddDownloadInfo(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L4324)

</details>

<details>
<summary>Sekai.AssetBundleNames · 7</summary>

- [`public static string GetCardMemorialMovieInfoName(string assetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L874)
- [`public static string GetEffectMemorialBundleName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L1648)
- [`public static string GetEffectMemorialCardBundleName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L1664)
- [`public static string GetMemorialCardClipSizeName(string assetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3296)
- [`public static string GetMemorialCardFullSizeName(string assetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3312)
- [`public static string GetMemorialCardHighQualitySizeName(string assetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3328)
- [`public static string GetMemorialVoiceBundleName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3344)

</details>

<details>
<summary>Sekai.AssetManager.BundleElement · 2</summary>

- [`public bool get_IsAbortRequested()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.BundleElement.cs#L72)
- [`public void set_IsAbortRequested(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.BundleElement.cs#L117)

</details>

<details>
<summary>Sekai.AssetManager · 2</summary>

- [`public void AbortDownloadIncludingCurrent(AssetManager.BundleElement element)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L143)
- [`public AssetManager.BundleElement DownloadAssetBundleWithElement(string bundleName, bool showDLIndicator, Action<AssetManager.BundleElement> onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L1169)

</details>

<details>
<summary>Sekai.BlockUserViewData · 1</summary>

- [`public bool get_IsOtherUserMemorialAnimationEnabled()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BlockUserViewData.cs#L109)

</details>

<details>
<summary>Sekai.BookMarkUtility · 1</summary>

- [`public static UniTask ShowBookMarkListDialog(BookMarkService[] bookMarkServices, Action<UserStoryEpisodeBookmark, BookMarkService> onPlayBookMark, Action onCancel, Predicate<UserStoryEpisodeBookmark> isSelectTarget)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs#L255)

</details>

<details>
<summary>Sekai.CardDeckCutOutViewDataBase · 1</summary>

- [`public static CardDeckCutOutViewDataBase CreateOtherUserCardDeckCutOutViewData(UserCard userCard, bool isSpecialTraining, UserCardMemorialization[] memorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDeckCutOutViewDataBase.cs#L88)

</details>

<details>
<summary>Sekai.CardDetailMemorialViewData.CostInfo · 7</summary>

- [`public CostInfo(MasterCardMemorializationCost master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs#L6)
- [`public bool get_HasEnough()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs#L20)
- [`public MasterCardMemorializationCost get_Master()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs#L25)
- [`public int get_OwnedQuantity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs#L30)
- [`public int get_RequiredQuantity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs#L35)
- [`public int get_ResourceId()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs#L40)
- [`public ResourceType get_ResourceType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.CostInfo.cs#L45)

</details>

<details>
<summary>Sekai.CardDetailMemorialViewData.MissionInfo · 6</summary>

- [`private static Nullable<DateTime> GetEndAt(MasterCardMemorializationMission mission, MasterEvent masterEvent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.MissionInfo.cs#L27)
- [`public MissionInfo(MasterCardMemorializationMission masterMemorializationMission, int progress, bool isCompleted, MasterEvent masterEvent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.MissionInfo.cs#L6)
- [`public Nullable<DateTime> get_EndAt()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.MissionInfo.cs#L57)
- [`public bool get_IsCompleted()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.MissionInfo.cs#L62)
- [`public MasterCardMemorializationMission get_MasterMemorializationMission()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.MissionInfo.cs#L67)
- [`public int get_Progress()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.MissionInfo.cs#L72)

</details>

<details>
<summary>Sekai.CardDetailMemorialViewData · 24</summary>

- [`private static bool AreAllMissionsCompleted(IReadOnlyList<CardDetailMemorialViewData.MissionInfo> missions)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L140)
- [`private static List<CardDetailMemorialViewData.CostInfo> BuildCosts(int masterMemorializationId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L198)
- [`private static List<CardDetailMemorialViewData.MissionInfo> BuildMissions(MasterCardMemorialization master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L246)
- [`public CardDetailMemorialViewData(int cardId, bool isTrainedIllust)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L6)
- [`private static CardDetailMemorialViewData.AnimationToggleState GetAnimationToggleState(int cardId, bool isMemorialized, bool isTrainedIllust)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L298)
- [`public void RefreshAnimatedState(int cardId, bool isTrainedIllust)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L327)
- [`public void SetAnimated(bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L368)
- [`public MasterCardMemorialization get_CardMemorialization()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L373)
- [`public IReadOnlyList<CardDetailMemorialViewData.CostInfo> get_Costs()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L378)
- [`public CardMemorialDisplayState get_DisplayState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L383)
- [`public bool get_HasMemorialization()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L388)
- [`public bool get_IsAllMissionsCompleted()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L393)
- [`public bool get_IsAnimated()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L398)
- [`public bool get_IsMemorialButtonInteractable()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L403)
- [`public bool get_IsMemorialButtonVisible()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L409)
- [`public bool get_IsMemorializeAllowed()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L416)
- [`public bool get_IsMemorialized()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L421)
- [`public IReadOnlyList<CardDetailMemorialViewData.MissionInfo> get_Missions()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L430)
- [`public int get_PointEventId()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L435)
- [`public CardDetailMemorialViewData.AnimationToggleState get_ToggleState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L440)
- [`private UserCardMemorializationModel get_UserModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L445)
- [`private void set_CardMemorialization(MasterCardMemorialization value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L450)
- [`private void set_IsAnimated(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L455)
- [`private void set_ToggleState(CardDetailMemorialViewData.AnimationToggleState value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardDetailMemorialViewData.cs#L460)

</details>

<details>
<summary>Sekai.CardIllustZoomAnimator · 7</summary>

- [`public CardIllustZoomAnimator(string alphaTweenId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs#L6)
- [`private static Ease GetZoomEase(bool isZoomIn)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs#L12)
- [`public void KillFrontAlpha()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs#L18)
- [`public static void TweenAnchoredPosition(RectTransform rect, Vector2 anchoredPosition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs#L31)
- [`public void TweenFrontAlpha(bool isZoomIn, Action<float> setAlpha, TweenCallback onComplete)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs#L41)
- [`public static void TweenMemorialMovie(UIPartsCardIllustMemorialAnimation memorialAnimationParts, bool isZoomIn, Vector3 shrinkScale)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs#L89)
- [`public static void TweenSizeDelta(RectTransform rect, Vector2 sizeDelta, bool isZoomIn)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardIllustZoomAnimator.cs#L158)

</details>

<details>
<summary>Sekai.CardList.CellData · 10</summary>

- [`public bool IsAnotherCutInMatch(CardList.FilterAnotherCutIn filterAnotherCutIn)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L202)
- [`public bool IsAttributeMatch(CardList.FilterAttribute filterAttribute)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L229)
- [`public bool IsCharacterMatch(int[] unCheckedCharacterIds)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L243)
- [`public bool IsEpisodeMatch(CardList.CellData.EpisodeState[] filteredEpisodeStates)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L272)
- [`public bool IsRarityMatch(CardRarityFilterType[] unCheckedFilterRarityTypes)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L291)
- [`public bool IsSkillMatch(SkillFilterType[] unCheckedFilterSkillTypes)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L307)
- [`public static bool IsSpecialTrainingDisplayTarget(UserCard userCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L336)
- [`public bool IsUnitMatch(CardList.FilterUnit filterUnit)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L356)
- [`public void Refresh()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L373)
- [`public bool get_IsDisplayStateOutdated()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.CellData.cs#L429)

</details>

<details>
<summary>Sekai.CardList · 15</summary>

- [`protected virtual void ApplyExtraFilterToSortResult(CardListFilterSortSettingData result)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L31)
- [`static CardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L6)
- [`public static bool IsAllFilterIllustVariants(CardList.FilterIllustVariant[] variants)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1040)
- [`protected virtual bool IsMatchFilterExtra(CardList.CellData d)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1080)
- [`protected bool IsMatchFilterMemorial(CardList.CellData d)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1085)
- [`public static CardList.FilterIllustVariant[] NormalizeFilterIllustVariants(CardList.FilterIllustVariant[] variants)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1166)
- [`private CardList.SortKey NormalizeSortKey(CardList.SortKey key)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1258)
- [`protected virtual void OnSetupFilterDialog(CardListFilterDialog dialog)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1690)
- [`public void SetMemorializationPublishBaseTime(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1744)
- [`public void SetSortFilterEnabled(bool isEnabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1749)
- [`protected virtual CardList.SortKey[] get_AllowedSortKeys()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L2156)
- [`protected virtual CardList.SortKey get_DefaultSortKey()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L2166)
- [`protected virtual DialogType get_FilterDialogType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L2171)
- [`public static int get_FilterIllustVariantCount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L2176)
- [`protected virtual bool get_IsExtraFiltered()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L2199)

</details>

<details>
<summary>Sekai.CardListFilterDialog · 4</summary>

- [`private void OnFilterMemorialSelectedIndexChanged(int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs#L823)
- [`protected virtual void RefreshExtraFilterView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs#L935)
- [`protected virtual void ResetExtraFilter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs#L940)
- [`public void SetMemorializationPublishBaseTime(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs#L1206)

</details>

<details>
<summary>Sekai.CardListSortDropdown · 1</summary>

- [`public void SetInteractable(bool interactable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListSortDropdown.cs#L18)

</details>

<details>
<summary>Sekai.CardMemorialCostCell · 2</summary>

- [`public CardMemorialCostCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialCostCell.cs#L6)
- [`public void Setup(CardDetailMemorialViewData.CostInfo costInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialCostCell.cs#L11)

</details>

<details>
<summary>Sekai.CardMemorialImageCoverMoviePlayer · 44</summary>

- [`private int BeginPlayRequest(CancellationToken ct, out CancellationToken requestCt)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L24)
- [`private void CancelPlayRequest()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L59)
- [`private CardMemorialImageCoverMoviePlayer(CardMemorialImageCoverMoviePlayer.CoverImageType coverImageType, float fadeDuration, bool syncSpriteSize)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L6)
- [`public CardMemorialImageCoverMoviePlayer(CustomImage image, float fadeDuration = 0.25, bool syncSpriteSize = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L12)
- [`public CardMemorialImageCoverMoviePlayer(CustomRawImage rawImage, float fadeDuration = 0.25)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L18)
- [`public void DeactivateMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L70)
- [`public void Detach()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L116)
- [`public void DetachAndRestoreCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L121)
- [`public UniTask DisposeMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L132)
- [`private static void DisposePlayRequestCtsDeferred(CancellationTokenSource cts)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L149)
- [`private UniTask FadeCoverGraphicAsync(float targetAlpha, bool enableBeforeFade, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L175)
- [`private UniTask FadeInImageAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L198)
- [`private UniTask FadeOutCoverImageAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L215)
- [`private UniTask FadeToCoverImageAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L232)
- [`public UniTask HideAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L257)
- [`private void HideCoverImageImmediate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L278)
- [`public void HideMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L295)
- [`private bool IsCurrentPlayRequest(int requestId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L340)
- [`public bool IsCurrentPlayer(CriMoviePlayer criMoviePlayer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L346)
- [`public bool IsPlayRequestInProgress(CancellationToken requestCt)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L367)
- [`private bool IsSameBinding(CustomImage image)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L429)
- [`public void Play(CardMemorialMoviePlayerData movieData, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L446)
- [`public UniTask PlayAsync(CardMemorialMoviePlayerData movieData, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L569)
- [`private void ReattachPlaying()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L607)
- [`public void RebindCover(CustomImage image)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L694)
- [`private void ResetForReplay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L719)
- [`private void RestoreCoverImageAlpha()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L764)
- [`private UniTask ResumeLoopAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L783)
- [`public void SetMoviePlayer(CriMoviePlayer criMoviePlayer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L801)
- [`public void SetMovieSize(Vector2 size)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L812)
- [`private bool ShouldSyncClipRect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L962)
- [`public void ShowMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L984)
- [`public UniTask StopAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1029)
- [`public void StretchMovieToParent(RectTransform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1051)
- [`private bool TryGetCoverGraphic(out Graphic coverGraphic)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1096)
- [`public void UnbindCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1159)
- [`private CriMoviePlayer get_AttachedCriMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1165)
- [`public bool get_CanReattachPlaying()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1174)
- [`private float get_FadeDuration()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1192)
- [`public bool get_HasMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1197)
- [`public bool get_IsPlaying()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1217)
- [`public Action get_OnMovieLoaded()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1222)
- [`private void set_IsPlaying(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1227)
- [`public void set_OnMovieLoaded(Action value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialImageCoverMoviePlayer.cs#L1232)

</details>

<details>
<summary>Sekai.CardMemorialMissionDetailDialog · 2</summary>

- [`public CardMemorialMissionDetailDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionDetailDialog.cs#L6)
- [`public void Setup(CardDetailMemorialViewData.MissionInfo missionInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionDetailDialog.cs#L11)

</details>

<details>
<summary>Sekai.CardMemorialMissionListCell · 2</summary>

- [`public CardMemorialMissionListCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListCell.cs#L6)
- [`public void Setup(CardDetailMemorialViewData.MissionInfo missionInfo, Action<CardDetailMemorialViewData.MissionInfo> onClickCell)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListCell.cs#L11)

</details>

<details>
<summary>Sekai.CardMemorialMissionListDialog · 9</summary>

- [`public CardMemorialMissionListDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L6)
- [`private void CreateCostCells(IReadOnlyList<CardDetailMemorialViewData.CostInfo> costs)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L11)
- [`private UniTask CreateMissionCells(IReadOnlyList<CardDetailMemorialViewData.MissionInfo> missions)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L72)
- [`private bool HasEnoughAllCosts(IReadOnlyList<CardDetailMemorialViewData.CostInfo> costs)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L99)
- [`private void OnClickMissionCell(CardDetailMemorialViewData.MissionInfo missionInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L157)
- [`public void Setup(CardDetailMemorialViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L186)
- [`private void SetupInfoButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L225)
- [`private void SetupMemorialButtonView(bool canMemorialize, bool isShowLockReasonBalloon)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L258)
- [`public static void Show(CardDetailMemorialViewData viewData, Action onClickOK)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionListDialog.cs#L284)

</details>

<details>
<summary>Sekai.CardMemorialMissionPeriodNoticeDialog · 7</summary>

- [`public CardMemorialMissionPeriodNoticeDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs#L6)
- [`private List<UserResource> CreateCardResources(MasterCard[] cards)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs#L11)
- [`protected virtual void OnCreateCell(ListViewItem item, int listIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs#L59)
- [`public void Setup(MasterCard[] cards, string messageKey)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs#L83)
- [`private void SetupContents()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs#L106)
- [`private void SetupGrid()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs#L126)
- [`private void SetupListView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMissionPeriodNoticeDialog.cs#L325)

</details>

<details>
<summary>Sekai.CardMemorialMovieDataCreator · 3</summary>

- [`public CardMemorialMovieDataCreator(MasterCard masterCard, CardMemorialMovieDataCreator.MovieSize movieSize, bool isLoop = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMovieDataCreator.cs#L6)
- [`public CardMemorialMoviePlayerData Create()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMovieDataCreator.cs#L13)
- [`private string GetMovieAssetBundleName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMovieDataCreator.cs#L45)

</details>

<details>
<summary>Sekai.CardMemorialMovieInfo · 2</summary>

- [`public CardMemorialMovieInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMovieInfo.cs#L6)
- [`public int get_LoopStartFrame()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMovieInfo.cs#L11)

</details>

<details>
<summary>Sekai.CardMemorialMoviePlayerData · 3</summary>

- [`public CardMemorialMoviePlayerData(CriMoviePlayerData criMoviePlayerData, string loopStartFrameAssetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMoviePlayerData.cs#L6)
- [`public CriMoviePlayerData get_CriMoviePlayerData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMoviePlayerData.cs#L13)
- [`public string get_LoopStartFrameAssetBundleName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialMoviePlayerData.cs#L18)

</details>

<details>
<summary>Sekai.CardMemorialNotificationLocalData · 8</summary>

- [`public CardMemorialNotificationLocalData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L6)
- [`public static void Delete()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L22)
- [`public static CardMemorialNotificationLocalData LoadFromStorage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L38)
- [`public static void SaveToStorage(CardMemorialNotificationLocalData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L86)
- [`public List<int> get_NotifiedCardMemorializationIds()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L102)
- [`public List<int> get_NotifiedDeadlineCardMemorializationIds()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L107)
- [`public void set_NotifiedCardMemorializationIds(List<int> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L112)
- [`public void set_NotifiedDeadlineCardMemorializationIds(List<int> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationLocalData.cs#L117)

</details>

<details>
<summary>Sekai.CardMemorialNotificationResult · 4</summary>

- [`public CardMemorialNotificationResult(CardMemorialNotificationType type, MasterCard[] cards, IReadOnlyList<int> cardMemorializationIds)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationResult.cs#L6)
- [`public IReadOnlyList<int> get_CardMemorializationIds()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationResult.cs#L12)
- [`public MasterCard[] get_Cards()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationResult.cs#L17)
- [`public CardMemorialNotificationType get_Type()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialNotificationResult.cs#L22)

</details>

<details>
<summary>Sekai.CardMemorialPeriodNoticeListCell · 2</summary>

- [`public CardMemorialPeriodNoticeListCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialPeriodNoticeListCell.cs#L6)
- [`public void Setup(UserResource resource)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialPeriodNoticeListCell.cs#L11)

</details>

<details>
<summary>Sekai.CardMemorialSortFilterConfig · 3</summary>

- [`public CardMemorialSortFilterConfig()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialSortFilterConfig.cs#L6)
- [`public sealed override void Load()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialSortFilterConfig.cs#L19)
- [`public override void Save()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialSortFilterConfig.cs#L30)

</details>

<details>
<summary>Sekai.CardMemorialUnpublishedLayout.RectLayout · 2</summary>

- [`public void Apply(bool isPublished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.RectLayout.cs#L11)
- [`public RectLayout()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.RectLayout.cs#L6)

</details>

<details>
<summary>Sekai.CardMemorialUnpublishedLayout.SpriteLayout · 2</summary>

- [`public void Apply(bool isPublished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.SpriteLayout.cs#L11)
- [`public SpriteLayout()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.SpriteLayout.cs#L6)

</details>

<details>
<summary>Sekai.CardMemorialUnpublishedLayout.TweenPositionLayout · 2</summary>

- [`public void Apply(bool isPublished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.TweenPositionLayout.cs#L11)
- [`public TweenPositionLayout()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.TweenPositionLayout.cs#L6)

</details>

<details>
<summary>Sekai.CardMemorialUnpublishedLayout · 2</summary>

- [`public void Apply(bool isPublished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.cs#L11)
- [`public CardMemorialUnpublishedLayout()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUnpublishedLayout.cs#L6)

</details>

<details>
<summary>Sekai.CardMemorialUtility · 33</summary>

- [`public static bool AreAllMissionsCompleted(MasterCardMemorialization cardMemorialization)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L6)
- [`public static bool CanPlayMemorialAnimation(bool shouldPlayMemorialAnimation, bool isOtherUser)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L37)
- [`public static bool CanPlayMemorialAnimation(bool shouldPlayMemorialAnimation, string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L52)
- [`public static bool CanShowOtherUserMemorialEffect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L68)
- [`public static bool CanShowOtherUserMemorialEffect(UserCard userCard, UserCardMemorialization memorialization)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L78)
- [`public static bool CanShowOtherUserMemorialEffect(int cardId, UserCardMemorialization memorialization)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L89)
- [`public static bool CanShowOtherUserMemorialEffect(int cardId, UserCardMemorialization[] memorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L115)
- [`public static bool CanShowSyncedMemorialEffect(CardViewDataBase viewData, bool shouldPlayMemorialAnimation, string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L156)
- [`public static bool ExistCardMemorialization(SuiteMaster masterDataAll, int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L182)
- [`public static CardMemorialDisplayState GetCurrentDisplayState(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L202)
- [`public static CardMemorialDisplayState GetDisplayState(MasterCardMemorialization cardMemorialMaster, bool isMemorialized)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L256)
- [`public static Nullable<long> GetMissionDeadline(MasterEvent masterEvent, MasterCardMemorializationMission mission)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L294)
- [`public static int GetMissionProgress(int cardId, MasterCardMemorializationMission mission)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L323)
- [`public static Nullable<long> GetNextDisplayStateChangeAt(MasterCardMemorialization cardMemorialMaster, bool isMemorialized)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L366)
- [`private static int GetReadCardEpisodeCount(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L475)
- [`public static bool HasEnoughStorageForMemorialAnimation(MasterCard masterCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L511)
- [`public static bool HasIncompleteTermLimitedMission(MasterCardMemorialization cardMemorialization)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L553)
- [`private static bool HasTermLimitedMission(MasterCardMemorialization cardMemorialMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L596)
- [`private static bool IsAfterTrainingIllust(UserCard userCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L629)
- [`private static bool IsAllTermLimitedMissionInPeriodOrCompleted(MasterCardMemorialization cardMemorialMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L652)
- [`public static bool IsAnimatedFromShared(int cardId, UserCardMemorialization memorialization)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L705)
- [`public static bool IsAnimatedFromShared(int cardId, UserCardMemorialization[] memorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L727)
- [`private static bool IsEventPeriodOver(MasterEvent masterEvent, long currentTime, MasterCardMemorializationMission mission)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L762)
- [`public static bool IsMemorializeAllowed(MasterCardMemorialization cardMemorialMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L790)
- [`public static bool IsMissionCompleted(int cardId, MasterCardMemorializationMission mission)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L808)
- [`private static bool IsOtherUser(string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L819)
- [`private static bool IsPublished(MasterCardMemorialization cardMemorialMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L841)
- [`public static bool IsPublishedMemorializationFeature(long currentTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L864)
- [`private static bool IsTermLimitedMissionAchievable(MasterCardMemorialization cardMemorialMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L892)
- [`public static UniTask PlayCardMemorialAnimationAsync(MasterCard masterCard, Action onFinished, Action onPlaybackStarted)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L902)
- [`public static bool ShouldPlayMemorialAnimation(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L933)
- [`public static void ShowStorageShortageDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L957)
- [`public static UniTask<ValueTuple<bool, int>> TryLoadLoopStartFrameAsync(string assetBundleName, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorialUtility.cs#L986)

</details>

<details>
<summary>Sekai.CardMemorializationViewData · 11</summary>

- [`public CardMemorializationViewData(MasterCardMemorialization master, UserCardMemorializationModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L6)
- [`public static CardMemorializationViewData CreateFromCardId(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L30)
- [`private static bool GetHasIncompleteTermLimitedMission(MasterCardMemorialization master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L49)
- [`private bool GetShouldShowMissionCompletedNoti()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L58)
- [`public CardMemorialDisplayState get_DisplayState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L70)
- [`public bool get_HasIncompleteTermLimitedMission()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L75)
- [`public bool get_HasMemorialization()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L80)
- [`public bool get_IsAnimated()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L86)
- [`public bool get_IsDisplayStateOutdated()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L95)
- [`public bool get_IsMemorialized()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L122)
- [`public bool get_ShouldShowMissionCompletedNoti()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializationViewData.cs#L127)

</details>

<details>
<summary>Sekai.CardMemorializeResultSubWindowDialog · 4</summary>

- [`public CardMemorializeResultSubWindowDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializeResultSubWindowDialog.cs#L6)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializeResultSubWindowDialog.cs#L11)
- [`public void Setup(UserCard userCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializeResultSubWindowDialog.cs#L16)
- [`public override bool get_EnableBlur()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardMemorializeResultSubWindowDialog.cs#L56)

</details>

<details>
<summary>Sekai.CardThumbnailArea · 14</summary>

- [`private void ApplyMovieScale()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L11)
- [`public CardThumbnailArea()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L6)
- [`private static CardMemorialMoviePlayerData CreateMovieData(CardViewDataBase viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L55)
- [`private UniTask EnqueueRun(Func<UniTask> run)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L75)
- [`private UniTask RestartMovieAsync(CardMemorialMoviePlayerData movieData, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L114)
- [`private static UniTaskVoid RunAfterAsync(UniTask previous, Func<UniTask> run, UniTaskCompletionSource completion)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L135)
- [`public void Setup(CardViewDataBase viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L153)
- [`private void SetupCardMemorialImageCoverMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L222)
- [`private static bool ShouldPlayMemorialAnimation(CardViewDataBase viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L301)
- [`public UniTask StopMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L317)
- [`private UniTask StopMovieCoreAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L330)
- [`public void Unload()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L349)
- [`private UniTask UnloadCoreAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L362)
- [`public void UpdateMasterLevel(CardViewDataBase viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailArea.cs#L379)

</details>

<details>
<summary>Sekai.CardThumbnailViewDataBase · 2</summary>

- [`public bool get_IsAnimatedVariant()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailViewDataBase.cs#L47)
- [`public void set_IsAnimatedVariant(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardThumbnailViewDataBase.cs#L62)

</details>

<details>
<summary>Sekai.CardViewDataBase · 8</summary>

- [`public void ApplyOtherUserMemorialization(UserCardMemorialization[] memorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L344)
- [`public void ApplyOtherUserMemorializationFromMaster()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L371)
- [`private void OverrideMemorializationFromRemote(bool shouldPlayMemorialAnimation, string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L453)
- [`public void RefreshMemorialization()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L483)
- [`public bool get_IsMemorialized()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L1143)
- [`public CardMemorializationViewData get_Memorialization()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L1215)
- [`public bool get_ShouldPlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L1225)
- [`private void set_Memorialization(CardMemorializationViewData value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L1383)

</details>

<details>
<summary>Sekai.ChallengeLiveFinalConfirmDeckView · 5</summary>

- [`public void EnableLeaderMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveFinalConfirmDeckView.cs#L11)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveFinalConfirmDeckView.cs#L142)
- [`public UniTask StopLeaderMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveFinalConfirmDeckView.cs#L1027)
- [`public void UpdateLeaderMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveFinalConfirmDeckView.cs#L1048)
- [`private UniTask UpdateLeaderMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveFinalConfirmDeckView.cs#L1087)

</details>

<details>
<summary>Sekai.CharacterArchive.Archive.CharacterArchiveVoicePageContainer · 1</summary>

- [`public CardMemorialCategoryVoicePageView get_CardMemorialPageView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Archive/CharacterArchiveVoicePageContainer.cs#L11)

</details>

<details>
<summary>Sekai.CharacterArchive.CharacterArchiveVoiceCardMemorialCategoryFilterDialog · 4</summary>

- [`public CharacterArchiveVoiceCardMemorialCategoryFilterDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CharacterArchiveVoiceCardMemorialCategoryFilterDialog.cs#L6)
- [`protected override void OnClickOK()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CharacterArchiveVoiceCardMemorialCategoryFilterDialog.cs#L11)
- [`private void OnSelectViewStatusToggle(int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CharacterArchiveVoiceCardMemorialCategoryFilterDialog.cs#L21)
- [`public void Setup(CardMemorialCategorySortFilterData.ViewStatus viewStatus, Action<CardMemorialCategorySortFilterData.ViewStatus> onDecideFilter)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CharacterArchiveVoiceCardMemorialCategoryFilterDialog.cs#L26)

</details>

<details>
<summary>Sekai.CharacterArchive.ScreenLayerCharacterArchive · 2</summary>

- [`private string GetNoContentsMessage(bool isFiltered)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L288)
- [`public void SetActiveNoContentsMessage(bool isActive, bool isFiltered)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L769)

</details>

<details>
<summary>Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageController · 21</summary>

- [`public CardMemorialCategoryVoicePageController(CardMemorialCategoryVoicePageView view, UIPartsCommonButton playTypeSwitchButton, IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L6)
- [`private void OnClickCell(int pageIndex, int dataIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L38)
- [`private void OnClickPlayTypeButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L71)
- [`private void OnDecideFilter(CardMemorialCategorySortFilterData.ViewStatus viewStatus)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L91)
- [`private void PlayCardMemorialVoice(CardMemorialVoicePageCellViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L102)
- [`private void Sekai.CharacterArchive.Voice.IVoicePageController.Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L195)
- [`private void Sekai.CharacterArchive.Voice.IVoicePageController.OnChangeSortDropdown(int selectedIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L206)
- [`private void Sekai.CharacterArchive.Voice.IVoicePageController.OnSwitchSortOrder(SortOrderBy orderBy)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L211)
- [`private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L222)
- [`private void Sekai.CharacterArchive.Voice.IVoicePageController.SetFilterUnit(UnitType unitType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L265)
- [`private void Sekai.CharacterArchive.Voice.IVoicePageController.Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L270)
- [`private IEnumerator Sekai.CharacterArchive.Voice.IVoicePageController.UpdateCells(CharacterArchivePageBase page, int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L281)
- [`private void Sekai.CharacterArchive.Voice.IVoicePageController.UpdatePageIndex(int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L294)
- [`private UnitType Sekai.CharacterArchive.Voice.IVoicePageController.get_CurrentFilterUnitType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L304)
- [`private bool Sekai.CharacterArchive.Voice.IVoicePageController.get_IsEnabledUnitFilter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L309)
- [`private int Sekai.CharacterArchive.Voice.IVoicePageController.get_PageCount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L314)
- [`private CharacterArchivePageBase Sekai.CharacterArchive.Voice.IVoicePageController.get_PageView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L323)
- [`private SortFilterDisplayStatus Sekai.CharacterArchive.Voice.IVoicePageController.get_SortFilterDisplayStatus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L328)
- [`private void ShowReleaseConditionDialog(CardMemorialVoicePageCellViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L337)
- [`private void UpdateVoicePlayButtonDisplay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L367)
- [`public bool get_ExistsViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageController.cs#L383)

</details>

<details>
<summary>Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageModel · 25</summary>

- [`public CardMemorialCategoryVoicePageModel(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels, int pageCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L6)
- [`private static Dictionary<int, MasterCardMemorialization> CreateCardMemorializationMapById()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L63)
- [`private IReadOnlyList<CardMemorialVoicePageCellViewData> CreateSortedViewDataList(IReadOnlyList<CardMemorialVoicePageCellViewData> viewDataList, SortOrderBy orderBy)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L168)
- [`private IReadOnlyList<CardMemorialVoicePageCellViewData> CreateViewDataList(IReadOnlyList<MasterCharacterArchiveVoiceModel> voiceModels)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L226)
- [`private int GetPageCount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L422)
- [`public CardMemorialVoicePageCellViewData GetViewData(int pageIndex, int dataIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L463)
- [`private IReadOnlyList<CardMemorialVoicePageCellViewData> GetViewDataList(int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L514)
- [`private bool IsDisplayData(MasterCardMemorialization cardMemorialMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L581)
- [`private bool IsMatchViewStatus(CardMemorialVoicePageCellViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L610)
- [`public void SetFilterData(CardMemorialCategorySortFilterData.ViewStatus viewStatus)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L698)
- [`public void SetSortOrder(SortOrderBy sortOrder)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L725)
- [`public void SwitchVoicePlayType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L743)
- [`private void UpdateFilteredViewDataList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L754)
- [`public void UpdatePage(int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L784)
- [`public CardMemorialCategoryAllCharacterSortFilterData get_AllCharacterSortFilterData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L790)
- [`public CardMemorialCategorySortFilterData get_CurrentCharacterSortFilter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L795)
- [`public IReadOnlyList<CardMemorialVoicePageCellViewData> get_CurrentPageViewDataList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L810)
- [`public CardMemorialCategoryVoicePageModel.VoicePlayType get_CurrentPlayType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L815)
- [`public bool get_ExistsViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L820)
- [`public bool get_IsFilterEnabled()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L849)
- [`public int get_PageCount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L866)
- [`public SortFilterDisplayStatus get_SortFilterDisplayStatus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L871)
- [`private void set_CurrentPageViewDataList(IReadOnlyList<CardMemorialVoicePageCellViewData> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L876)
- [`private void set_CurrentPlayType(CardMemorialCategoryVoicePageModel.VoicePlayType value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L881)
- [`private void set_PageCount(int value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageModel.cs#L886)

</details>

<details>
<summary>Sekai.CharacterArchive.State.CardMemorialCategoryVoicePageView · 6</summary>

- [`public CardMemorialCategoryVoicePageView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageView.cs#L6)
- [`public void Initialize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageView.cs#L11)
- [`public override void SetPageActions()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageView.cs#L45)
- [`public override void SetPageInputs()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageView.cs#L78)
- [`private IEnumerator UpdateCellsAsync(IReadOnlyList<CardMemorialVoicePageCellViewData> viewDataList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageView.cs#L108)
- [`public IEnumerator UpdateCellsAsync(IReadOnlyList<CardMemorialVoicePageCellViewData> viewDataList, int index, Action<int, int> pageAction)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardMemorialCategoryVoicePageView.cs#L121)

</details>

<details>
<summary>Sekai.CharacterArchive.State.CharacterArchiveVoicePageCardMemorialCell · 10</summary>

- [`public CharacterArchiveVoicePageCardMemorialCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L6)
- [`public void ClearViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L11)
- [`public void Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L16)
- [`public void Initialize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L26)
- [`public void SetViewData(CardMemorialVoicePageCellViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L31)
- [`private void SetupView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L37)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L133)
- [`public CustomBookButton get_Button()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L143)
- [`public bool get_IsFinishedLoad()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L148)
- [`public CardMemorialVoicePageCellViewData get_ViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CharacterArchiveVoicePageCardMemorialCell.cs#L157)

</details>

<details>
<summary>Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialCategoryAllCharacterSortFilterData · 3</summary>

- [`public CardMemorialCategoryAllCharacterSortFilterData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategoryAllCharacterSortFilterData.cs#L6)
- [`public static CardMemorialCategoryAllCharacterSortFilterData LoadFromStorage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategoryAllCharacterSortFilterData.cs#L19)
- [`public static void SaveToStorage(CardMemorialCategoryAllCharacterSortFilterData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategoryAllCharacterSortFilterData.cs#L56)

</details>

<details>
<summary>Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialCategorySortFilterData · 4</summary>

- [`public CardMemorialCategorySortFilterData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategorySortFilterData.cs#L6)
- [`public void SetFilterData(CardMemorialCategorySortFilterData.ViewStatus viewStatus)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategorySortFilterData.cs#L12)
- [`public void SetSortOrder(SortOrderBy orderBy)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategorySortFilterData.cs#L17)
- [`public bool get_IsEnabledFilter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialCategorySortFilterData.cs#L22)

</details>

<details>
<summary>Sekai.CharacterArchive.Voice.CardMemorial.CardMemorialVoicePageCellViewData · 11</summary>

- [`public CardMemorialVoicePageCellViewData(MasterCharacterArchiveVoiceModel voiceModel, MasterCard masterCard, MasterCardMemorialization cardMemorialMaster, UserCardMemorialization userCardMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L6)
- [`private static string CreateCellDisplayPhrase(bool isMemorialized, string displayPhrase)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L81)
- [`public string get_CardNamePrefix()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L122)
- [`public string get_CellDisplayPhrase()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L127)
- [`public string get_CharacterFullName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L132)
- [`public string get_DisplayPhrase()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L137)
- [`public bool get_IsLocked()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L146)
- [`public bool get_IsMemorialized()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L152)
- [`public MasterCard get_MasterCard()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L158)
- [`public string get_ReleaseCondition()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L163)
- [`public VoiceAssetInfo get_VoiceAssetInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CardMemorial/CardMemorialVoicePageCellViewData.cs#L168)

</details>

<details>
<summary>Sekai.CharacterArchiveCardMemorialCategoryReleaseConditionDialog · 3</summary>

- [`public CharacterArchiveCardMemorialCategoryReleaseConditionDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveCardMemorialCategoryReleaseConditionDialog.cs#L6)
- [`public void Initialize(CardMemorialVoicePageCellViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveCardMemorialCategoryReleaseConditionDialog.cs#L11)
- [`private void InitializeCardThumbnail(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveCardMemorialCategoryReleaseConditionDialog.cs#L66)

</details>

<details>
<summary>Sekai.CheerfulCarnival.CarnivalRoomBase · 5</summary>

- [`private void OnKickPlayerAnnounce(byte[] payload)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/CarnivalRoomBase.cs#L1306)
- [`protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/CarnivalRoomBase.cs#L1641)
- [`private void OnResendPlayerStatusRequest(byte[] payload)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/CarnivalRoomBase.cs#L1716)
- [`public Func<bool> get_OnKicked()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/CarnivalRoomBase.cs#L2595)
- [`public void set_OnKicked(Func<bool> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/CarnivalRoomBase.cs#L2757)

</details>

<details>
<summary>Sekai.CheerfulCarnival.MatchingRoom · 5</summary>

- [`private static void AddLeftCount(Dictionary<string, int> counts, string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L25)
- [`private static bool ConsumeLeftCount(Dictionary<string, int> counts, string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L653)
- [`private void OnLeaveRoomAnnounce(byte[] payload)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L2905)
- [`protected override void OnMemberLeaveInernal(byte[] msg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L3074)
- [`private void ResetAnnouncedLeftStateIfRoomChanged()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L4261)

</details>

<details>
<summary>Sekai.CheerfulCarnival.MatchingRoomPartyView · 6</summary>

- [`public void DetachAllMoviePlayers()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs#L92)
- [`private void PlayFinalConfirmMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs#L345)
- [`public UniTask ReturnAllMoviePlayers()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs#L363)
- [`public void SetupMoviePlayerContainer(ImageCoverMoviePlayerContainer container)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs#L513)
- [`public UniTask StopFinalConfirmMoviePlaybackAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs#L799)
- [`private void UpdateMoviePlayers(List<PlayerInfo> partyMembers)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs#L861)

</details>

<details>
<summary>Sekai.CheerfulCarnival.MultiplayConst · 1</summary>

- [`public static float get_LiveStartWaitTimeoutSec()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MultiplayConst.cs#L27)

</details>

<details>
<summary>Sekai.CheerfulCarnival.MultiplayControllerBase<object> · 1</summary>

- [`protected bool HandOverKickedToScreenHook()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MultiplayControllerBase%253Cobject%253E.cs#L146)

</details>

<details>
<summary>Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult · 2</summary>

- [`private void ChangeToHomeAfterLoadingCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L48)
- [`protected override ExpReward get_MemorialMovieExpReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L1411)

</details>

<details>
<summary>Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom · 1</summary>

- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalMatchingRoom.cs#L1312)

</details>

<details>
<summary>Sekai.ClientConfig.CheerfulCarnival · 1</summary>

- [`public static float get_LiveStartWaitTimeout()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ClientConfig.CheerfulCarnival.cs#L106)

</details>

<details>
<summary>Sekai.ClientConfig.Memorial · 1</summary>

- [`public static int get_MemorialDeadlineNoticeStartOffset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ClientConfig.Memorial.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.CharacterLoaderSekai · 1</summary>

- [`private static void DestroyCreatingObject(GameObject gameObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterLoaderSekai.cs#L772)

</details>

<details>
<summary>Sekai.Core.Streaming.CharacterManager · 2</summary>

- [`private void ReserveMusicItemAssetUnload(int musicItemId, MusicItemSource source)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs#L873)
- [`private void StopCreateReservedCharacter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs#L1356)

</details>

<details>
<summary>Sekai.Core.Streaming.CommentTargetClip · 7</summary>

- [`public bool get_ApplyTargetHeightToOwn()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L98)
- [`public List<StreamingLiveTargetArea> get_Areas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L103)
- [`public List<StreamingLiveTargetArea> get_OtherAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L118)
- [`public Vector3 get_OtherOffset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L123)
- [`public StreamingLiveOtherCommentPlacement get_OtherPlacement()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L128)
- [`public Vector3 get_OwnOffset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L133)
- [`public StreamingLiveOwnCommentPlacement get_OwnPlacement()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L138)

</details>

<details>
<summary>Sekai.Core.Streaming.FollowingEffectBehaviour · 6</summary>

- [`private void ApplyColorAdjustment()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L59)
- [`public void ApplyFadeAlpha(float weight)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L138)
- [`private void ClearRendererProperties()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L897)
- [`static FollowingEffectBehaviour()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L6)
- [`public bool get_HasFadeOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L2074)
- [`public void set_HasFadeOut(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L2084)

</details>

<details>
<summary>Sekai.Core.Streaming.FollowingEffectClip · 1</summary>

- [`public void SetHasFadeOut(bool hasFadeOut)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectClip.cs#L62)

</details>

<details>
<summary>Sekai.Core.Streaming.MobAvatarManager · 1</summary>

- [`private bool IsNonStampMobAvatarInRange(MobAvatar avatar, float maxSqrRadius)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/MobAvatarManager.cs#L493)

</details>

<details>
<summary>Sekai.Core.Streaming.PlayerActionManager · 1</summary>

- [`private Vector3 CalcSpawnPosition(Vector3 landingPosition, Nullable<Vector3> spawnPositionOverride)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs#L32)

</details>

<details>
<summary>Sekai.Core.Streaming.ResourceAdapter · 9</summary>

- [`private Nullable<Vector3> ResolveItemSpawnPosition(MasterVirtualItem virtualItem, Vector3 landingPosition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L759)
- [`public StreamingLiveTargetAreaSet get_ItemFlashSpawnAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1695)
- [`public StreamingLiveTargetAreaSet get_ItemLandingAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1700)
- [`public StreamingLiveTargetAreaSet get_ItemSpawnAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1705)
- [`public Nullable<Vector3> get_ItemSpawnOffsetOverride()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1710)
- [`public void set_ItemFlashSpawnAreas(StreamingLiveTargetAreaSet value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1730)
- [`public void set_ItemLandingAreas(StreamingLiveTargetAreaSet value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1735)
- [`public void set_ItemSpawnAreas(StreamingLiveTargetAreaSet value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1740)
- [`public void set_ItemSpawnOffsetOverride(Nullable<Vector3> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1745)

</details>

<details>
<summary>Sekai.Core.Streaming.StageManager · 2</summary>

- [`private void OnDisable()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs#L1295)
- [`private IEnumerator UnloadUnusedAssetsRunnerCoroutine(bool isUnloadAssets, bool isGcCollect)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs#L3131)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingCharacterWindVolumeBehaviour · 1</summary>

- [`public StreamingCharacterWindVolumeBehaviour()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeBehaviour.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingCharacterWindVolumeClip · 4</summary>

- [`public StreamingCharacterWindVolumeClip()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeClip.cs#L6)
- [`public StreamingCharacterWindVolumeParams get_Params()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeClip.cs#L11)
- [`public StreamingSpringWindPreset get_Preset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeClip.cs#L16)
- [`public ClipCaps get_clipCaps()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeClip.cs#L21)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingCharacterWindVolumeMixerBehaviour · 11</summary>

- [`private void ApplyBlendedParams(Playable playable, float totalWeight)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L11)
- [`private StreamingCharacterWindVolumeProvider CreateProvider(SpringManager springManager)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L98)
- [`private void DestroyProvider(ref StreamingCharacterWindVolumeProvider provider)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L179)
- [`public void Initialize(Func<CharacterModel> characterModelGetter, TimelineClip[] clips, string trackName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L235)
- [`public override void OnGraphStart(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L242)
- [`public override void OnPlayableDestroy(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L247)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L254)
- [`private void RemoveProviders()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L350)
- [`private void ResolveCharacterModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L356)
- [`private void SetActiveProviders(bool active)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L428)
- [`public StreamingCharacterWindVolumeMixerBehaviour()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeMixerBehaviour.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingCharacterWindVolumeParams · 1</summary>

- [`public static StreamingCharacterWindVolumeParams get_Default()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeParams.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingCharacterWindVolumeProvider · 18</summary>

- [`private float AddLooped(float currentValue, float deltaValue, float period)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L36)
- [`private void CacheIsRootBones()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L43)
- [`public void Detach()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L97)
- [`private Vector3 GetForceOnBone(SpringBone springBone, float timeStep)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L126)
- [`private Vector3 GetMainWindForce(SpringBone springBone, float timeStep)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L136)
- [`private float GetPositionalFactor(float x, float z, float positionalMultiplier)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L236)
- [`private bool IsBoneCacheConsistent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L243)
- [`private void LateUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L254)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L355)
- [`public void SetParams(in StreamingCharacterWindVolumeParams newParams)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L384)
- [`public void SetSpringManager(SpringManager manager)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L389)
- [`public void SetWindActive(bool active)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L435)
- [`public StreamingCharacterWindVolumeProvider()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L15)
- [`static StreamingCharacterWindVolumeProvider()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L6)
- [`private void UpdateAdditionalWindDirection()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L440)
- [`private void UpdateMainWindAxes()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L470)
- [`private void UpdatePhaseSpeedMultiplier(float timeStep)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L508)
- [`public SpringManager get_TargetSpringManager()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeProvider.cs#L522)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingCharacterWindVolumeTrack · 4</summary>

- [`protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeTrack.cs#L15)
- [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeTrack.cs#L78)
- [`private CharacterModel GetCharacterModelFromGameObject(GameObject gameObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeTrack.cs#L119)
- [`public StreamingCharacterWindVolumeTrack()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingCharacterWindVolumeTrack.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas · 19</summary>

- [`private Vector3 GetCommentPoint(out bool isFromArea)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L163)
- [`private Vector3 GetOtherCommentPoint(out bool isFromArea)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L309)
- [`private int GetUnusedGrids()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L326)
- [`public bool get_ApplyTargetHeightToOwnComment()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1592)
- [`private Func<float> get_BalloonScaleFunc()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1597)
- [`public StreamingLiveTargetAreaSet get_CommentTargetAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1617)
- [`public Vector3 get_OtherCommentOffset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1632)
- [`public StreamingLiveOtherCommentPlacement get_OtherCommentPlacement()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1637)
- [`public StreamingLiveTargetAreaSet get_OtherCommentTargetAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1642)
- [`public Vector3 get_OwnCommentOffset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1647)
- [`public StreamingLiveOwnCommentPlacement get_OwnCommentPlacement()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1652)
- [`private Func<float> get_PlayerDistanceFunc()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1657)
- [`public void set_ApplyTargetHeightToOwnComment(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1677)
- [`public void set_CommentTargetAreas(StreamingLiveTargetAreaSet value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1682)
- [`public void set_OtherCommentOffset(Vector3 value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1697)
- [`public void set_OtherCommentPlacement(StreamingLiveOtherCommentPlacement value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1702)
- [`public void set_OtherCommentTargetAreas(StreamingLiveTargetAreaSet value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1707)
- [`public void set_OwnCommentOffset(Vector3 value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1712)
- [`public void set_OwnCommentPlacement(StreamingLiveOwnCommentPlacement value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1717)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingLiveController · 2</summary>

- [`public bool get_IsExitStarted()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveController.cs#L4001)
- [`private void set_IsExitStarted(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveController.cs#L4225)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingLiveParticleShaderSettings · 6</summary>

- [`private void Apply()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveParticleShaderSettings.cs#L32)
- [`private void Awake()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveParticleShaderSettings.cs#L175)
- [`private static void EnsureVector4(ParticleSystem.CustomDataModule customData, ParticleSystemCustomData stream)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveParticleShaderSettings.cs#L180)
- [`private static bool IsConstant(ParticleSystem.MinMaxCurve curve, float value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveParticleShaderSettings.cs#L203)
- [`public StreamingLiveParticleShaderSettings()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveParticleShaderSettings.cs#L19)
- [`static StreamingLiveParticleShaderSettings()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveParticleShaderSettings.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingLiveTargetArea · 12</summary>

- [`public static Transform FindInStage(Transform stageRoot, string objectPath)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L11)
- [`public void GetBoxCorners(Vector3 center, Quaternion rotation, Vector3[] corners)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L66)
- [`public Vector3 Sample(Vector3 center, Quaternion rotation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L89)
- [`public StreamingLiveTargetArea()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L6)
- [`public bool TryGetGeometry(Transform target, out Vector3 center, out Quaternion rotation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L105)
- [`public string get_ObjectPath()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L149)
- [`public Vector3 get_Offset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L154)
- [`public float get_Radius()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L159)
- [`public float get_RotationY()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L164)
- [`public StreamingLiveTargetAreaShape get_Shape()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L169)
- [`public Vector2 get_Size()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L174)
- [`public float get_Weight()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetArea.cs#L179)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingLiveTargetAreaSet · 8</summary>

- [`private bool IsUsable(int index, bool checkFacing, Vector3 from, Vector3 forward, out Vector3 center, out Quaternion rotation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L25)
- [`public void Refresh(Transform stageRoot, Transform fallbackTarget)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L91)
- [`public StreamingLiveTargetAreaSet(List<StreamingLiveTargetArea> areas)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L6)
- [`public bool TrySample(out Vector3 position)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L174)
- [`public bool TrySampleFacing(Vector3 from, Vector3 forward, out Vector3 position)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L183)
- [`private bool TrySampleInternal(bool checkFacing, Vector3 from, Vector3 forward, out Vector3 position)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L188)
- [`public bool get_HasUsableArea()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L317)
- [`public bool get_IsEmpty()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveTargetAreaSet.cs#L360)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingSpringBoneParamBehaviour · 1</summary>

- [`public StreamingSpringBoneParamBehaviour()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamBehaviour.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingSpringBoneParamClip · 28</summary>

- [`public StreamingSpringBoneParamClip()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L6)
- [`public float get_GlobalDrag()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L19)
- [`public float get_GlobalStiffness()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L24)
- [`public float get_GlobalWindInfluence()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L29)
- [`public Vector3 get_Gravity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L34)
- [`public float get_HipDrag()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L39)
- [`public Vector3 get_HipGravity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L44)
- [`public float get_HipStiffness()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L49)
- [`public float get_HipWindInfluence()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L54)
- [`public StreamingSpringBoneParamMode get_Mode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L59)
- [`public float get_NeckDrag()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L64)
- [`public Vector3 get_NeckGravity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L69)
- [`public float get_NeckStiffness()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L74)
- [`public float get_NeckWindInfluence()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L79)
- [`public bool get_OverrideGlobalDrag()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L84)
- [`public bool get_OverrideGlobalStiffness()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L89)
- [`public bool get_OverrideGlobalWindInfluence()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L94)
- [`public bool get_OverrideGravity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L99)
- [`public bool get_OverrideHipDrag()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L104)
- [`public bool get_OverrideHipGravity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L109)
- [`public bool get_OverrideHipStiffness()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L114)
- [`public bool get_OverrideHipWindInfluence()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L119)
- [`public bool get_OverrideNeckDrag()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L124)
- [`public bool get_OverrideNeckGravity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L129)
- [`public bool get_OverrideNeckStiffness()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L134)
- [`public bool get_OverrideNeckWindInfluence()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L139)
- [`public StreamingSpringWindPreset get_Preset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L144)
- [`public ClipCaps get_clipCaps()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamClip.cs#L149)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.BlendState · 2</summary>

- [`public bool Equals(StreamingSpringBoneParamMixerBehaviour.BlendState other)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.BlendState.cs#L6)
- [`public bool get_HasOverride()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.BlendState.cs#L45)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.FloatAccumulator · 3</summary>

- [`public void Add(float weight, float value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.FloatAccumulator.cs#L6)
- [`public bool Equals(StreamingSpringBoneParamMixerBehaviour.FloatAccumulator other)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.FloatAccumulator.cs#L11)
- [`public float Evaluate(float original)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.FloatAccumulator.cs#L22)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator · 3</summary>

- [`public void Add(float weight, Vector3 value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator.cs#L6)
- [`public bool Equals(StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator other)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator.cs#L11)
- [`public Vector3 Evaluate(Vector3 original)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.Vector3Accumulator.cs#L22)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingSpringBoneParamMixerBehaviour · 17</summary>

- [`private void ApplyBlendState(in StreamingSpringBoneParamMixerBehaviour.BlendState state)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L191)
- [`private static void ApplyBoneParams(SpringBone[] bones, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] originals, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] written, in StreamingSpringBoneParamMixerBehaviour.FloatAccumulator stiffness, in StreamingSpringBoneParamMixerBehaviour.FloatAccumulator drag, in StreamingSpringBoneParamMixerBehaviour.FloatAccumulator windInfluence, Vector3 gravityOffset)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L246)
- [`private StreamingSpringBoneParamMixerBehaviour.BlendState CalcBlendState(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L345)
- [`private void CaptureOriginals()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L495)
- [`public void Initialize(Func<CharacterModel> characterModelGetter, TimelineClip[] clips, string trackName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L719)
- [`private bool IsBoneSourceChanged()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L726)
- [`public override void OnGraphStart(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L773)
- [`public override void OnPlayableDestroy(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L778)
- [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L789)
- [`private void ReleaseRegistration()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L884)
- [`private void ResolveCharacterModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L907)
- [`private static void RestoreBoneParams(SpringBone[] bones, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] originals, StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] written)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L976)
- [`private void RestoreOriginalParams()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L1068)
- [`private static StreamingSpringBoneParamMixerBehaviour.OriginalBoneParams[] SaveOriginalParams(SpringBone[] bones)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L1119)
- [`public StreamingSpringBoneParamMixerBehaviour()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L19)
- [`static StreamingSpringBoneParamMixerBehaviour()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L6)
- [`private bool TryBeginApply()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamMixerBehaviour.cs#L1150)

</details>

<details>
<summary>Sekai.Core.Streaming.StreamingSpringBoneParamTrack · 4</summary>

- [`protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamTrack.cs#L15)
- [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject gameObject, int inputCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamTrack.cs#L78)
- [`private CharacterModel GetCharacterModelFromGameObject(GameObject gameObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamTrack.cs#L119)
- [`public StreamingSpringBoneParamTrack()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingSpringBoneParamTrack.cs#L6)

</details>

<details>
<summary>Sekai.Core.Streaming.VirtualItemTargetClip · 6</summary>

- [`public List<StreamingLiveTargetArea> get_FlashSpawnAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs#L97)
- [`public VirtualItemFlashSpawnMode get_FlashSpawnMode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs#L102)
- [`public List<StreamingLiveTargetArea> get_LandingAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs#L112)
- [`public List<StreamingLiveTargetArea> get_SpawnAreas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs#L127)
- [`public VirtualItemSpawnMode get_SpawnMode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs#L132)
- [`public Vector3 get_SpawnOffset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs#L137)

</details>

<details>
<summary>Sekai.CriMoviePlayer · 47</summary>

- [`public void Activate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L28)
- [`private void ApplyUvRect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L40)
- [`public void ClearCropUvRect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L69)
- [`public CriMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L15)
- [`static CriMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L6)
- [`public void Deactivate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L82)
- [`private void DisposeAssetBundle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L92)
- [`public UniTask DisposeAsync(bool resetSeekPosition = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L113)
- [`private static void DisposeCtsDeferred(CancellationTokenSource cts)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L136)
- [`public UniTask FadeIn(float duration, CancellationToken ct, Ease ease = (Ease)1)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L162)
- [`public UniTask FadeOut(float duration, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L183)
- [`public void Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L204)
- [`private bool IsPlayingMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L214)
- [`public UniTask Load(CriMoviePlayerData data, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L244)
- [`private AssetBundleLoader LoadAssetBundle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L267)
- [`private UniTask LoadCore(CriMoviePlayerData data, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L281)
- [`private static Rect NormalizeUvRect(Rect uvRect)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L315)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L404)
- [`public void Pause()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L449)
- [`public UniTask<bool> PauseAtFrameAsync(int pauseFrame, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L481)
- [`public UniTask Play(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L512)
- [`public UniTask Play(int startFrame, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L530)
- [`public UniTask PlayFromCurrentPositionAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L547)
- [`private void ResetSeekPositionToStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L610)
- [`public void ResetUvRect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L639)
- [`public bool ResumePausedPlayback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L652)
- [`public UniTask<bool> SeekAsync(int frame, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L666)
- [`public void SetClipRect(Sprite sprite)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L692)
- [`public void SetCropUvRect(Rect cropUvRect)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L786)
- [`public void SetupRenderTexture()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L800)
- [`public void ShowRenderTexture()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L814)
- [`public UniTask StopPlaybackAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L824)
- [`public void StretchToParent(RectTransform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L841)
- [`public int get_CurrentFrame()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L877)
- [`public CriMoviePlayer.LoadStatus get_CurrentLoadStatus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L911)
- [`public UIMovieTextureBase.Status get_CurrentStatus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L916)
- [`public float get_Framerate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L945)
- [`public bool get_HasFrameInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L959)
- [`public bool get_HasPausedPlayback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L990)
- [`public bool get_IsActive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L995)
- [`public bool get_IsMoviePlaying()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L1005)
- [`public Vector2Int get_MovieDisplaySize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L1035)
- [`public CustomRawImage get_RenderingRawImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L1049)
- [`public uint get_TotalFrame()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L1054)
- [`public RectTransform get_Transform()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L1064)
- [`private void set_CurrentLoadStatus(CriMoviePlayer.LoadStatus value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L1087)
- [`private void set_HasPausedPlayback(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayer.cs#L1092)

</details>

<details>
<summary>Sekai.CriMoviePlayerData · 5</summary>

- [`public CriMoviePlayerData(string assetBundleName, bool isLoop = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayerData.cs#L6)
- [`public string get_AssetBundleName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayerData.cs#L13)
- [`public bool get_IsLoop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayerData.cs#L18)
- [`public bool get_UseMemoryPlayback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayerData.cs#L23)
- [`public void set_UseMemoryPlayback(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CriMoviePlayerData.cs#L28)

</details>

<details>
<summary>Sekai.CustomProfile.CardMemberContentViewBase · 7</summary>

- [`public void SetOtherUserMemorializations(UserCardMemorialization[] memorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L20)
- [`protected bool get_IsOtherUserCard()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L53)
- [`protected UserCardMemorialization[] get_OtherUserMemorializations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L58)
- [`public bool get_UseMemorial()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L78)
- [`private void set_IsOtherUserCard(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L111)
- [`private void set_OtherUserMemorializations(UserCardMemorialization[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L116)
- [`private void set_UseMemorial(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L131)

</details>

<details>
<summary>Sekai.CustomProfile.ClipSizeCardContentView · 2</summary>

- [`public override UniTask PlayAnimation(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ClipSizeCardContentView.cs#L53)
- [`public override UniTask StopAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ClipSizeCardContentView.cs#L90)

</details>

<details>
<summary>Sekai.CustomProfile.CustomProfileSelectCardTypeDialog · 6</summary>

- [`protected override void CloseAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L53)
- [`private UniTask DestroyAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L97)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L166)
- [`private UniTask PlayMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L219)
- [`private void SetupFullSizeImageCoverMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L303)
- [`private UniTask StopMoviesAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L341)

</details>

<details>
<summary>Sekai.CustomProfile.CustomProfileSelectMemberSubWindow · 2</summary>

- [`public void SetMemorializationPublishBaseTime(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectMemberSubWindow.cs#L93)
- [`public CardList.FilterIllustVariant[] get_IllustVariantFilter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectMemberSubWindow.cs#L438)

</details>

<details>
<summary>Sekai.CustomProfile.CustomProfileUtility · 6</summary>

- [`private static GenerateCardMemberData BuildCardMemberData(UserCard userCard, CardData cardData, bool canPlayMemorialAnimation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L252)
- [`private static CardMemberContentViewBase InstantiateCardMemberContentCore(GenerateCardMemberData data, bool isOtherUser, UserCardMemorialization[] otherUserMemorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L3967)
- [`private static CardMemberContentViewBase InstantiateOtherUserCardMemberContent(GenerateCardMemberData data, UserCardMemorialization[] memorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L4463)
- [`private static bool IsMemorialized(Dictionary<int, MasterCardMemorialization> cardMemorializationMap, int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L4647)
- [`public static int get_MaxUseCardMemorializationCount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L6428)
- [`private static void set_MaxUseCardMemorializationCount(int value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L6732)

</details>

<details>
<summary>Sekai.CustomProfile.DeckContentView · 4</summary>

- [`public override UniTask PlayAnimation(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs#L11)
- [`private UniTask PlayMemorialAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs#L42)
- [`public override UniTask StopAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs#L259)
- [`private UniTask StopDeckMoviesAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs#L265)

</details>

<details>
<summary>Sekai.CustomProfile.FullSizeCardContentView · 6</summary>

- [`public override UniTask PlayAnimation(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L48)
- [`private UniTask PlayMovieAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L99)
- [`private void PrepareMovieData(MasterCard masterCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L118)
- [`private void SetupCardMemorialImageCoverMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L151)
- [`public override UniTask StopAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L230)
- [`private UniTask StopMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L250)

</details>

<details>
<summary>Sekai.CustomProfile.LeaderCardContentView · 7</summary>

- [`public override UniTask PlayAnimation(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L11)
- [`private UniTask PlayMemorialAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L62)
- [`private void PrepareMovieData(MasterCard masterCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L82)
- [`private void SetupCardMemorialImageCoverMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L321)
- [`private static bool ShouldPrepareOtherUserMemorialMovie(bool isIllustNormal, int cardId, UserCardMemorialization[] memorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L393)
- [`public override UniTask StopAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L402)
- [`private UniTask StopMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L408)

</details>

<details>
<summary>Sekai.CustomProfile.ProfileContentViewBase · 2</summary>

- [`public virtual UniTask PlayAnimation(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ProfileContentViewBase.cs#L23)
- [`public virtual UniTask StopAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ProfileContentViewBase.cs#L70)

</details>

<details>
<summary>Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor · 2</summary>

- [`private UniTask DisposeCardViewAnimations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileCardEditor.cs#L660)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileCardEditor.cs#L3062)

</details>

<details>
<summary>Sekai.CustomProfile.ScreenLayerCustomProfileViewer · 6</summary>

- [`private void PlayPageAnimations(int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L884)
- [`private UniTask ReleasePageAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L919)
- [`private UniTask StopPageAnimations(int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L1121)
- [`private UniTask SwitchPageAnimationsAsync(int oldPageIndex, int newPageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L1190)
- [`private UniTask WaitExitAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L1400)
- [`private UniTaskVoid WaitReleaseAndExitDoneAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L1419)

</details>

<details>
<summary>Sekai.CustomProfile.SelectCardState · 2</summary>

- [`private bool IsReachedMemorialMovieLimit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs#L27)
- [`private void ShowMemorialAnimationLimitErrorDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs#L449)

</details>

<details>
<summary>Sekai.CustomProfile.SelectableMemberCard · 5</summary>

- [`public SelectableMemberCard(UserCard card, int seq, bool afterSpecialTraining, bool isMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectableMemberCard.cs#L6)
- [`public bool get_AfterSpecialTraining()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectableMemberCard.cs#L12)
- [`public UserCard get_Card()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectableMemberCard.cs#L17)
- [`public bool get_IsMemorial()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectableMemberCard.cs#L22)
- [`public int get_Seq()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectableMemberCard.cs#L27)

</details>

<details>
<summary>Sekai.CustomProfileMemberFilterDialog · 4</summary>

- [`public CardList.FilterIllustVariant[] GetFilterIllustVariants()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileMemberFilterDialog.cs#L11)
- [`public void SetActiveIllustVariantFilter(bool active)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileMemberFilterDialog.cs#L103)
- [`public void SetFilterIllustVariants(CardList.FilterIllustVariant[] variants)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileMemberFilterDialog.cs#L121)
- [`public void SetMemorializationPublishBaseTime(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileMemberFilterDialog.cs#L191)

</details>

<details>
<summary>Sekai.DeckCardView · 17</summary>

- [`private CardMemorialMoviePlayerData CreateMoviePlayerData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L11)
- [`public void DeactivateInternalMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L40)
- [`public void DetachMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L76)
- [`public UniTask PlayMemorialAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L131)
- [`public void PlayMemorialMovie(CardMemorialImageCoverMoviePlayer coverPlayer, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L151)
- [`public void RestoreCoverImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L200)
- [`private void SetMemorialEffect(bool isActive)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L402)
- [`private void SetupCardMemorialImageCoverMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L594)
- [`private bool ShouldPlayMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L675)
- [`private bool ShouldShowMemorialEffect(bool isAfterTrainingIllust)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L693)
- [`public UniTask StopMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L706)
- [`public CustomImage get_CardImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L798)
- [`public CardMemorialMoviePlayerData get_MoviePlayerData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L813)
- [`public string get_MoviePlayerKey()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L818)
- [`public RectTransform get_MoviePlayerParent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L828)
- [`public bool get_NeedsMoviePlayback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L833)
- [`private void set_MoviePlayerData(CardMemorialMoviePlayerData value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L844)

</details>

<details>
<summary>Sekai.DeckEditCardSelectCardList · 2</summary>

- [`protected override void OnCreateCell(ListViewItem item, int listIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectCardList.cs#L23)
- [`private void SetupMemorialIcons(CardListCell cell, CardThumbnailViewDataBase viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectCardList.cs#L51)

</details>

<details>
<summary>Sekai.DeckEditCardSelectDialog · 2</summary>

- [`public void RefreshMemorializationIcons()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs#L1634)
- [`public void SetMemorializationPublishBaseTime(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs#L1939)

</details>

<details>
<summary>Sekai.DeckEditCardSelector · 3</summary>

- [`private bool IsShowingCardSelectDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelector.cs#L82)
- [`public void RefreshMemorializationIcons()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelector.cs#L434)
- [`public void SetMemorializationPublishBaseTime(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelector.cs#L466)

</details>

<details>
<summary>Sekai.DeckListView · 1</summary>

- [`public DeckCardView[] GetDeckCardViews()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckListView.cs#L44)

</details>

<details>
<summary>Sekai.DeckMemorialMoviePlaybackController · 14</summary>

- [`private static string[] BuildPlayerKeys(IReadOnlyList<DeckCardView> cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L13)
- [`private static HashSet<string> CollectActiveMovieCardKeys(string[] playerKeys)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L163)
- [`public static void DeactivateInternalMoviePlayers(IReadOnlyList<DeckCardView> cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L202)
- [`public DeckMemorialMoviePlaybackController(ImageCoverMoviePlayerContainer container, Func<bool> isUpdateSuppressed)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L6)
- [`private static void PlayMovies(IReadOnlyList<DeckCardView> cardViews, string[] playerKeys, CardMemorialImageCoverMoviePlayer[] players, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L291)
- [`private CardMemorialImageCoverMoviePlayer[] RentCoverPlayers(IReadOnlyList<DeckCardView> cardViews, string[] playerKeys)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L447)
- [`public void ResetState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L580)
- [`private static void RestoreCoverImagesForNonMovieCards(IReadOnlyList<DeckCardView> cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L585)
- [`private UniTaskVoid RunStopAsync(IReadOnlyList<DeckCardView> cardViews, UniTaskCompletionSource completionSource)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L692)
- [`public UniTask StopAsync(IReadOnlyList<DeckCardView> cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L711)
- [`private UniTask StopCoreAsync(IReadOnlyList<DeckCardView> cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L745)
- [`public UniTask StopWithTimeoutAsync(IReadOnlyList<DeckCardView> cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L769)
- [`public void Update(IReadOnlyList<DeckCardView> targetCardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L794)
- [`private UniTask UpdateAsync(IReadOnlyList<DeckCardView> targetCardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckMemorialMoviePlaybackController.cs#L841)

</details>

<details>
<summary>Sekai.DeviceStorageUtility · 2</summary>

- [`private static long DeviceStorage_GetAvailableBytes()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeviceStorageUtility.cs#L6)
- [`public static long GetAvailableBytes()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeviceStorageUtility.cs#L11)

</details>

<details>
<summary>Sekai.Dialog.ConfirmCustomRoomMusicScoreCellViewData · 2</summary>

- [`public bool get_IsPlus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Dialog/ConfirmCustomRoomMusicScoreCellViewData.cs#L31)
- [`public void set_IsPlus(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Dialog/ConfirmCustomRoomMusicScoreCellViewData.cs#L101)

</details>

<details>
<summary>Sekai.DifficultySelectButtonBase.ViewData · 1</summary>

- [`public bool GetIsPlus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DifficultySelectButtonBase.ViewData.cs#L11)

</details>

<details>
<summary>Sekai.EventPointEarnedSubWindowDialog · 2</summary>

- [`public EventPointEarnedSubWindowDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventPointEarnedSubWindowDialog.cs#L6)
- [`public void Setup(int eventPoint)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventPointEarnedSubWindowDialog.cs#L11)

</details>

<details>
<summary>Sekai.EventRanking.EventRankingCell · 1</summary>

- [`private static bool ShouldShowOtherUserMemorialEffect(UserRanking ranking)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventRanking/EventRankingCell.cs#L712)

</details>

<details>
<summary>Sekai.Extensions.GraphicExtensions · 1</summary>

- [`public static void SetTintInChildren(Graphic target, Color tint)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Extensions/GraphicExtensions.cs#L26)

</details>

<details>
<summary>Sekai.FriendViewData · 4</summary>

- [`public void ApplyOtherUserMemorialEffect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendViewData.cs#L178)
- [`private static bool ShouldShowOtherUserMemorialEffect(UserFriend data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendViewData.cs#L269)
- [`public bool get_IsOtherUserMemorialAnimationEnabled()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendViewData.cs#L303)
- [`public bool get_ShouldOverrideMemorialEffect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendViewData.cs#L346)

</details>

<details>
<summary>Sekai.GachaAppealContentPlayer · 8</summary>

- [`private void ClearAutoProgressSuspension()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L11)
- [`private CustomButton CreateMemorialButton(ScreenGachaUniqueContainer content, CustomButton memorialButtonPrefab)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L136)
- [`private void ResumeAllContents()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L494)
- [`public void ResumeAutoProgress()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L563)
- [`private void SuspendAllContents()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L676)
- [`public void SuspendAutoProgress()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L745)
- [`public Action<int> get_OnRequestMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L843)
- [`public void set_OnRequestMemorialAnimation(Action<int> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L873)

</details>

<details>
<summary>Sekai.GachaAppealContentSeqItem · 5</summary>

- [`private IEnumerator FinishTimerCoroutine(float duration)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentSeqItem.cs#L39)
- [`public void PauseFinishTimer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentSeqItem.cs#L137)
- [`public void PauseMovies()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentSeqItem.cs#L142)
- [`public void ResumeFinishTimer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentSeqItem.cs#L289)
- [`public void ResumeMovies()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentSeqItem.cs#L294)

</details>

<details>
<summary>Sekai.GachaMemorialAnimationPreviewDialog · 30</summary>

- [`private void ApplyMovieDisplaySize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L23)
- [`protected override void Awake()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L59)
- [`protected override void CloseAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L135)
- [`private void CreateBackgroundEffect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L227)
- [`private UniTask DisposeMovieAndDestroyAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L287)
- [`private void FadeBackground(float backgroundAlpha, float effectAlpha, Ease ease)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L308)
- [`private void FadeHeader(float targetAlpha)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L347)
- [`private void FadeZoomButton(bool isShow)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L375)
- [`private static void FillBackgroundEffectParticles(GameObject effect)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L408)
- [`public GachaMemorialAnimationPreviewDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L6)
- [`private float GetBackgroundEffectBaseScale()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L445)
- [`private CanvasGroup GetOrAddWindowCanvasGroup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L485)
- [`protected override void InitializeAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L533)
- [`private bool IsZoomOutAcceptable()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L636)
- [`private void OnClickZoomIn()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L646)
- [`private void OnClickZoomOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L700)
- [`protected override void OnCloseExternal()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L751)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L764)
- [`protected override void OnFinishOpenAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L785)
- [`protected override void OnHardwareBackKeyProcess()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L790)
- [`protected override void OpenAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L803)
- [`private UniTask PlayAsync(int cardId, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L880)
- [`private void ReleaseBackgroundEffectAssetBundle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L923)
- [`private void RequestClose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L943)
- [`private void ResetZoomState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L952)
- [`private void SetFrontAlpha(float alpha)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L1003)
- [`private void SetFrontBlocksRaycasts(bool blocksRaycasts)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L1032)
- [`private void SetZoomOutButtonInteractable(bool interactable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L1078)
- [`private void SetZoomOutButtonRaycast(bool isEnabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L1107)
- [`public void Setup(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemorialAnimationPreviewDialog.cs#L1149)

</details>

<details>
<summary>Sekai.GrowthCardSelectCardList · 2</summary>

- [`private bool IsMemorialFilterTarget(CardList.CellData cellData, CardList.CellData.EpisodeState[] filteredEpisodeStates, CardRarityFilterType[] unCheckedFilterRarityTypes, SkillFilterType[] unCheckedFilterSkillTypes, CardList.FilterCostumeType[] filterCostumes)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs#L66)
- [`private void SetupMemorialIcons(CardListCell cell, CardThumbnailViewDataBase viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs#L279)

</details>

<details>
<summary>Sekai.HomeBoundedWait · 2</summary>

- [`public static UniTask RunAndNotifyAsync(Func<CancellationToken, UniTask> work, CancellationToken ct, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeBoundedWait.cs#L6)
- [`public static UniTask<bool> RunAsync(Func<CancellationToken, UniTask> work, float softSeconds, float hardSeconds, CancellationToken parentCt, CancellationToken ownerCt)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeBoundedWait.cs#L24)

</details>

<details>
<summary>Sekai.HomeCardMemorialNotificationPresenter · 15</summary>

- [`private void AddNotifiedIds(List<int> notifiedIds, IEnumerable<int> cardMemorializationIds)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L11)
- [`private CardMemorialNotificationResult CheckNotificationType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L156)
- [`private CardMemorialNotificationResult CreateResult(CardMemorialNotificationType type, IReadOnlyList<MasterCardMemorialization> cardMemorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L240)
- [`private string GetBodyMessageKey(CardMemorialNotificationType notificationType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L503)
- [`private List<MasterCardMemorialization> GetCurrentEventCardMemorializations(MasterEvent masterEvent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L565)
- [`private List<MasterCardMemorialization> GetDeadlineApproachingCards(MasterEvent masterEvent, IReadOnlyList<MasterCardMemorialization> cardMemorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L669)
- [`private long GetDeadlineNotificationThresholdMs()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L832)
- [`private List<MasterCardMemorialization> GetMissionUnlockedCards(MasterEvent masterEvent, IReadOnlyList<MasterCardMemorialization> cardMemorializations)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L839)
- [`public HomeCardMemorialNotificationPresenter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L6)
- [`private void MarkAsNotified(IEnumerable<int> cardMemorializationIds)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L1073)
- [`private void MarkDeadlineAsNotified(IEnumerable<int> cardMemorializationIds)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L1084)
- [`public UniTask<bool> ShowNotificationDialogAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L1095)
- [`private void TransitionToCardMemorialTab()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L1129)
- [`private bool TryGetDeadline(MasterCardMemorialization master, MasterEvent masterEvent, HashSet<int> notifiedDeadlineIds, long currentTime, out long deadline)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L1153)
- [`private bool TryGetIncompleteTermMission(int cardId, MasterCardMemorializationMission[] missions, MasterEvent masterEvent, long currentTime, out MasterCardMemorializationMission targetMission)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeCardMemorialNotificationPresenter.cs#L1212)

</details>

<details>
<summary>Sekai.HomeMemberIllustCardList · 19</summary>

- [`protected override void ApplyExtraFilterToSortResult(CardListFilterSortSettingData result)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L40)
- [`public HomeMemberIllustCardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L25)
- [`static HomeMemberIllustCardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L6)
- [`protected override bool IsMatchFilterExtra(CardList.CellData d)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L49)
- [`protected override bool NothingMessage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L70)
- [`protected override void OnCreateCell(ListViewItem item, int listIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L112)
- [`protected override void OnFilterOK()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L153)
- [`protected override void OnSetupFilterDialog(CardListFilterDialog dialog)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L192)
- [`public void SetFilterIllustVariants(CardList.FilterIllustVariant[] variants)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L211)
- [`protected override CardList.SortKey[] get_AllowedSortKeys()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L225)
- [`protected override CardList.SortKey get_DefaultSortKey()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L242)
- [`protected override DialogType get_FilterDialogType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L247)
- [`public Func<CardThumbnailViewDataBase, bool> get_IsCardGrayedOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L252)
- [`public Func<CardThumbnailViewDataBase, bool> get_IsCardInSlot()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L257)
- [`protected override bool get_IsExtraFiltered()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L262)
- [`public Func<CardThumbnailViewDataBase, bool> get_IsNewIllust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L276)
- [`public void set_IsCardGrayedOut(Func<CardThumbnailViewDataBase, bool> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L281)
- [`public void set_IsCardInSlot(Func<CardThumbnailViewDataBase, bool> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L286)
- [`public void set_IsNewIllust(Func<CardThumbnailViewDataBase, bool> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustCardList.cs#L291)

</details>

<details>
<summary>Sekai.HomeMemberIllustConstants · 15</summary>

- [`private static void AddKeyIfNotExists(List<int> keys, int key)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L6)
- [`public static void AddNewMemorialIllusts(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L25)
- [`public static void ClearNewMemorialIllusts()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L100)
- [`public static int GetMemorialIllustKey(int cardId, bool isTraining, bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L130)
- [`private static int GetMemorialIllustKind(bool isTraining, bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L136)
- [`public static bool HasAfterTrainingIllust(UserCard userCard, MasterCard masterCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L142)
- [`public static bool HasBeforeTrainingIllust(MasterCard masterCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L157)
- [`public static bool HasNewMemorialIllust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L167)
- [`public static bool IsCardMemorialized(int cardId, IReadOnlyDictionary<int, MasterCardMemorialization> cardMemorializationMap, IReadOnlyDictionary<int, UserCardMemorialization> userMemorializationMap)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L208)
- [`public static bool IsHomeMemberIllustPublished()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L259)
- [`public static bool IsHomeMemberIllustPublished(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L278)
- [`public static bool IsNewMemorialIllust(int cardId, bool isTraining, bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L283)
- [`public static void RefreshHeaderMenuBadge()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L300)
- [`public static void RefreshRarityImages(CustomImage[] rarityImages, CardRarityType rarityType, bool isTraining)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L343)
- [`public static void RemoveNewMemorialIllust(int cardId, bool isTraining, bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustConstants.cs#L413)

</details>

<details>
<summary>Sekai.HomeMemberIllustEnterLoadingCover · 11</summary>

- [`private static GameObject GetHolder()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L6)
- [`private static bool HasAnyDisplaySlot()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L42)
- [`private static bool IsLoadingShownOrWaitedEnough(ScreenLayerLoading loading, float startTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L106)
- [`public static void Release()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L142)
- [`private static UniTask ReleaseAfterLimitAsync(int generation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L195)
- [`public static UniTask ShowIfEnterMemberIllustAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L213)
- [`private static UniTask ShowIfEnterMemberIllustCoreAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L229)
- [`private static UniTask WaitUntilLoadingShownAsync(ScreenLayerLoading loading)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L252)
- [`private static bool WillEnterMemberIllust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L271)
- [`public static bool get_IsShown()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L286)
- [`private static void set_IsShown(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterLoadingCover.cs#L295)

</details>

<details>
<summary>Sekai.HomeMemberIllustEnterPreparer · 13</summary>

- [`public bool BeginBoot(out int generation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L12)
- [`private bool CanPrepareBeforeEnter(HomeMemberIllustView view)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L17)
- [`public HomeMemberIllustEnterPreparer(ScreenLayerHome home)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L6)
- [`public UniTask<bool> LoadCurrentIllustWithLimitAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L76)
- [`public UniTask PreloadEnterAssetsAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L111)
- [`private UniTask PreloadEnterResourcesOnBootAsync(int generation, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L130)
- [`public UniTask PreloadOnBootAsync(int generation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L152)
- [`public UniTask PrepareBeforeEnterAsync(object stackObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L175)
- [`private UniTask PrepareMemorialMovieWithTimeoutAsync(HomeMemberIllustView view, int generation, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L205)
- [`private UniTask PrepareMovieFirstFrameAsync(HomeMemberIllustView view, string label, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L229)
- [`private UniTask ReleaseUnheldMovieAndReturnViewAsync(HomeMemberIllustView view, int generation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L251)
- [`public UniTask<bool> TryStartMovieWithLimitAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L272)
- [`private UniTask WaitUntilFinishedOrLimitAfterHoldAsync(Func<bool> isFinished, float limitSeconds, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustEnterPreparer.cs#L302)

</details>

<details>
<summary>Sekai.HomeMemberIllustFilterDialog · 7</summary>

- [`protected override void Awake()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs#L11)
- [`public HomeMemberIllustFilterDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs#L6)
- [`private bool IsValidCheckBoxSetup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs#L40)
- [`private void OnIllustVariantCheckChanged(bool isChecked)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs#L114)
- [`protected override void RefreshExtraFilterView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs#L163)
- [`protected override void ResetExtraFilter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs#L195)
- [`public void SetupIllustVariants(CardList.FilterIllustVariant[] variants)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustFilterDialog.cs#L220)

</details>

<details>
<summary>Sekai.HomeMemberIllustListCell · 7</summary>

- [`public HomeMemberIllustListCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs#L6)
- [`private void OnClickCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs#L11)
- [`private void RefreshGrayOutCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs#L20)
- [`public void SetGrayedOut(bool isGrayedOut)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs#L33)
- [`public void SetNewBadge(bool isVisible)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs#L42)
- [`public void SetSelected(bool isSelected)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs#L60)
- [`public void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustListCell.cs#L77)

</details>

<details>
<summary>Sekai.HomeMemberIllustSaveConfirmDialog · 5</summary>

- [`public HomeMemberIllustSaveConfirmDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSaveConfirmDialog.cs#L6)
- [`private void InvokeCancel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSaveConfirmDialog.cs#L11)
- [`protected override void OnCloseExternal()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSaveConfirmDialog.cs#L78)
- [`protected override void OnHardwareBackKeyProcess()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSaveConfirmDialog.cs#L83)
- [`public void SetupSlotPreview(SlotEditData[] slots)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSaveConfirmDialog.cs#L88)

</details>

<details>
<summary>Sekai.HomeMemberIllustSlotView · 5</summary>

- [`public HomeMemberIllustSlotView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSlotView.cs#L6)
- [`private void LoadThumbnail(SlotEditData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSlotView.cs#L11)
- [`private void OnClickSlot()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSlotView.cs#L46)
- [`public void Refresh(SlotEditData data, bool isSelected = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSlotView.cs#L55)
- [`public void SetOnClick(Action onClick)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSlotView.cs#L192)

</details>

<details>
<summary>Sekai.HomeMemberIllustSortFilterConfig · 3</summary>

- [`public HomeMemberIllustSortFilterConfig()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSortFilterConfig.cs#L6)
- [`public sealed override void Load()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSortFilterConfig.cs#L19)
- [`public override void Save()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustSortFilterConfig.cs#L30)

</details>

<details>
<summary>Sekai.HomeMemberIllustView · 77</summary>

- [`private void AdjustIllustUvRectCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L11)
- [`private void AdjustMovieUvRectCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L16)
- [`private static void ApplyCoverUvRect(RawImage rawImage)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L57)
- [`private void BindCallbacks()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L118)
- [`public UniTask CancelSwipeChangeAndWaitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L151)
- [`private UniTask ChangeSlotAsync(bool isForward, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L173)
- [`private void ChangeSlotWithTransition(bool isForward)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L190)
- [`private void CleanupSlotCrossFadeOverlay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L323)
- [`private CardMemorialMoviePlayerData CreateCurrentMoviePlayerData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L365)
- [`private void CreateStandbyMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L462)
- [`private UniTask CrossFadeFromIllustAsync(bool moviePreloaded, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L529)
- [`private UniTask CrossFadeFromLiveMovieAsync(bool moviePreloaded, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L550)
- [`public void DiscardPreloadedMovieData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L570)
- [`private static UniTask DisposeMoviePlayerAsync(CriMoviePlayer player)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L575)
- [`public void DisposePreparedResources()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L591)
- [`private CanvasGroup EnsureContentCanvasGroup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L612)
- [`public void EnsureIllustVisible()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L661)
- [`public void EnsureRectMask()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L690)
- [`public UniTask FadeContentAlphaAsync(float to, float duration, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L739)
- [`public UniTask FadeOutAndStopMemorialMovieAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L761)
- [`private static UniTask FadeOutMovieRenderingAsync(CriMoviePlayer player, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L783)
- [`private UniTask FadeOutSlotCrossFadeOverlayAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L806)
- [`public bool HasAnyDisplaySlot()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L829)
- [`public bool HasHeldMemorialMovieForCurrentSlot()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L858)
- [`private bool HasMemorialMovie(MasterCard masterCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L874)
- [`private bool HasMovieToRelease()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L898)
- [`private bool HasMultipleDisplaySlots()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L932)
- [`private bool HasNewerStart(int ownStartSequence)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L961)
- [`public void Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L971)
- [`public void HideIllust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L981)
- [`public HomeMemberIllustView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L6)
- [`private bool IsIllustDisplayed()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1010)
- [`private bool IsTapOnForwardSide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1055)
- [`public UniTask<bool> LoadCurrentIllustAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1078)
- [`private UniTask<bool> LoadIllustAsync(UserHomeCard slot, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1102)
- [`private void LoadSlots()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1134)
- [`public void OnBeginDrag(PointerEventData eventData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1303)
- [`private void OnClickIllustTapArea()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1315)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1369)
- [`private void OnDisable()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1419)
- [`public void OnDrag(PointerEventData eventData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1424)
- [`public void OnEndDrag(PointerEventData eventData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1429)
- [`public void OnInitializePotentialDrag(PointerEventData eventData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1453)
- [`private void OnTapIllust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1471)
- [`public void ParkUnder(Transform parkingParent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1481)
- [`private static void PlaceMoviePlayerBelow(Transform target, Transform reference)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1523)
- [`public UniTask PlayCutInAsync(CancellationToken ct, bool isMoviePlaying = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1540)
- [`public UniTask PreloadCurrentIllustAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1560)
- [`public UniTask<bool> PreloadMemorialMovieAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1587)
- [`public void PrepareCutIn(bool isMoviePlaying = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1623)
- [`public UniTask<bool> PrepareMemorialMovieFirstFrameAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1678)
- [`public void RefreshDisplaySlots()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1711)
- [`public void ReleaseHeldMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1716)
- [`private UniTask ReleaseHeldMemorialMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1746)
- [`private void ReleasePreloadedIllustBundle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1763)
- [`public void ResumeHeldMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1783)
- [`public void ReturnFromParking()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1804)
- [`private void SaveCurrentSlotNo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1840)
- [`public void SetContentAlpha(float alpha)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1917)
- [`public void SetOnPress(Action callback)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1928)
- [`public void SetOnSwipeChanged(Action<bool> callback)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1933)
- [`public void SetOnTapInteraction(Action callback)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1938)
- [`public void SetSlotChangeLocked(bool isLocked)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1943)
- [`public void SetTopPriorityChild(Transform child)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1951)
- [`public void Setup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1978)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L1989)
- [`public UniTask<bool> StartMemorialMovieImmediateAsync(CancellationToken ct, bool holdFirstFrame = false, Action<int> onSequenceIssued)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2003)
- [`public UniTask StopMemorialMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2055)
- [`private UniTask StopRetiringMoviePlayerAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2075)
- [`private bool TryPromoteStandbyMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2095)
- [`private bool TryShowSlotCrossFadeOverlay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2157)
- [`private static UniTask WaitForFirstMovieFrameAsync(CriMoviePlayer player, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2232)
- [`public bool get_IsMemorialMovieHeld()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2260)
- [`private bool get_IsMemorialMoviePlaying()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2266)
- [`public bool get_IsParked()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2272)
- [`private static string get_SpecialTrainingStatusAfter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2277)
- [`private void set_IsParked(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMemberIllustView.cs#L2286)

</details>

<details>
<summary>Sekai.HomeMissionNoti · 1</summary>

- [`private void SetButtonEnabled(bool isEnabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMissionNoti.cs#L63)

</details>

<details>
<summary>Sekai.ImageCoverMoviePlayerContainer · 9</summary>

- [`private UniTask DisposeAndReparent(CardMemorialImageCoverMoviePlayer coverPlayer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L37)
- [`public ImageCoverMoviePlayerContainer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L6)
- [`private bool IsAvailablePlayer(CardMemorialImageCoverMoviePlayer coverPlayer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L58)
- [`private CardMemorialImageCoverMoviePlayer Rent(string key, RectTransform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L78)
- [`public CardMemorialImageCoverMoviePlayer RentCoverPlayer(string key, RectTransform parent, CustomImage coverImage)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L145)
- [`public UniTask ReturnAll()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L155)
- [`public void ReturnInactive(HashSet<string> activeKeys)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L180)
- [`public void Setup(int playerCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L348)
- [`public UniTask WaitForPendingDisposesAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ImageCoverMoviePlayerContainer.cs#L397)

</details>

<details>
<summary>Sekai.ItemDebugData · 1</summary>

- [`private Dictionary<string, int> GetVirtualItemAll()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ItemDebugData.cs#L3056)

</details>

<details>
<summary>Sekai.LivePerformance.CharacterMonitorTrack · 2</summary>

- [`private static void ApplyShaderProperty(ShaderProperty shaderProperty)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs#L24)
- [`private static void SetActiveMesh(CharacterMonitorTrack.MeshInfo meshInfo, bool active)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs#L520)

</details>

<details>
<summary>Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour · 4</summary>

- [`private void ApplyBlackout(float value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L22)
- [`private static void ApplyBlackoutToMaterials(CriManaMovieMaterial[] manaMovieMaterials, float value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L87)
- [`public override void OnPlayableDestroy(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L171)
- [`private void ResolveMovieMaterialPlayers()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L237)

</details>

<details>
<summary>Sekai.LoopMoviePlayer · 23</summary>

- [`public void Activate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L12)
- [`public void Deactivate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L25)
- [`public UniTask DisposeAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L36)
- [`public UniTask FadeIn(float duration, CancellationToken ct, Ease ease = (Ease)1)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L53)
- [`public UniTask FadeOut(float duration, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L71)
- [`public void Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L89)
- [`public UniTask Load(CriMoviePlayerData data, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L100)
- [`public LoopMoviePlayer(CriMoviePlayer criMoviePlayer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L6)
- [`private UniTask LoopPlayback(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L119)
- [`public UniTask<bool> PauseAtFrameAsync(int pauseFrame, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L137)
- [`public UniTask Play(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L146)
- [`public UniTask ResumeLoop(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L162)
- [`public UniTask ResumePausedPlaybackAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L182)
- [`public void SetClipRect(Sprite sprite)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L202)
- [`public void SetLoopStartFrame(int loopStartFrame)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L211)
- [`public void SetupRenderTexture()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L216)
- [`public void ShowRenderTexture()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L225)
- [`public UniTask StopPlaybackAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L236)
- [`public void StretchToParent(RectTransform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L253)
- [`public CriMoviePlayer get_CriMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L262)
- [`public CriMoviePlayer.LoadStatus get_CurrentLoadStatus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L267)
- [`public bool get_IsMoviePlaying()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L276)
- [`public RectTransform get_Transform()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LoopMoviePlayer.cs#L307)

</details>

<details>
<summary>Sekai.MasterDataManager · 11</summary>

- [`public MasterCardMemorialization GetMasterCardMemorialization(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L9354)
- [`public MasterCardMemorializationCost[] GetMasterCardMemorializationCosts(int cardMemorializationId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L9409)
- [`public Dictionary<int, MasterCardMemorialization> GetMasterCardMemorializationMap()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L9472)
- [`public MasterCardMemorializationMission[] GetMasterCardMemorializationMissions(int cardMemorializationId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L9522)
- [`public MasterCardMemorialization[] GetMasterCardMemorializationsByCardId(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L9585)
- [`public MasterGameCharacterUnitGroup GetMasterGameCharacterUnitGroup(int id)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L20220)
- [`public MasterPairHonor GetMasterPairHonor(int id)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L29692)
- [`public MasterPairHonor[] GetMasterPairHonorAll()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L29759)
- [`public MasterPairStoryEpisode GetMasterPairStoryEpisode(int id)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L29768)
- [`public IEnumerable<MasterPairStoryEpisode> GetMasterPairStoryEpisodesByEventStoryId(int eventStoryId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L29835)
- [`public IEnumerable<MasterWorldBloomPairPointReward> GetMasterWorldBloomPairPointRewardsByEventId(int eventId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L37819)

</details>

<details>
<summary>Sekai.MasterMusicAllModel · 1</summary>

- [`public bool GetIsPlusByDifficulty(MusicDifficulty difficulty)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterMusicAllModel.cs#L194)

</details>

<details>
<summary>Sekai.MasterMusicDifficultyModel · 1</summary>

- [`public bool get_IsPlus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterMusicDifficultyModel.cs#L82)

</details>

<details>
<summary>Sekai.MemorialButton · 10</summary>

- [`public void Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L11)
- [`public void HideEventPointBalloon()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L21)
- [`public MemorialButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L6)
- [`public void PlayAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L52)
- [`public void Setup(Action onClick, CardDetailMemorialViewData memorialViewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L82)
- [`private void SetupEventPointBalloon(MasterEvent pointEvent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L95)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L199)
- [`public void ShowAsGrayOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L211)
- [`private void StopAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L226)
- [`private bool TryGetPointEvent(CardDetailMemorialViewData memorialViewData, out MasterEvent pointEvent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialButton.cs#L256)

</details>

<details>
<summary>Sekai.MemorialCard.CardMemorialAnimationEventReceiver · 11</summary>

- [`public CardMemorialAnimationEventReceiver()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L6)
- [`public void OnAnimEventEndUpCut(int upCutIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L11)
- [`public void OnAnimEventPlayMainVideo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L20)
- [`public void OnAnimEventPlayMemorialVoice()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L29)
- [`public void OnAnimEventPlayUpCut(int upCutIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L38)
- [`public void OnAnimEventPrepareUpCut(AnimationEvent ev)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L47)
- [`public void SetEndUpCutAction(Action<int> action)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L61)
- [`public void SetPlayMainVideoAction(Action action)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L66)
- [`public void SetPlayMemorialVoiceAction(Action action)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L71)
- [`public void SetPlayUpCutAction(Action<int> action)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L76)
- [`public void SetPrepareUpCutAction(Action<int, float> action)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationEventReceiver.cs#L81)

</details>

<details>
<summary>Sekai.MemorialCard.CardMemorialAnimationView · 22</summary>

- [`private static void ApplyTexture(CustomRawImage img, Texture texture)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L11)
- [`public CardMemorialAnimationView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L6)
- [`public UniTask DisposeAllMoviesAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L52)
- [`public UniTask DisposeUpCutMovieAsync(int upCutIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L70)
- [`private CriMoviePlayer GetUpCutPlayer(int upCutIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L88)
- [`public void Initialize(Action<string> onPlaySe, Action onPlayMainVideo, Action onPlayMemorialVoice, Action<int, float> onPrepareUpCut, Action<int> onPlayUpCut, Action<int> onEndUpCut)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L102)
- [`public UniTask LoadMainMovieAsync(CriMoviePlayerData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L152)
- [`public UniTask LoadUpCutMovieAsync(int upCutIndex, CriMoviePlayerData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L187)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L230)
- [`private void OnSkipButtonClicked()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L250)
- [`public void PlayAnimators(string stateName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L259)
- [`public UniTask PlayMainMovieAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L309)
- [`public UniTask PlayUpCutMovieAsync(int upCutIndex, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L346)
- [`public UniTask PrepareUpCutSeekAsync(int upCutIndex, int startFrame, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L366)
- [`public void SetBeforeCardTexture(Texture texture)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L385)
- [`public void SetEffectAnimatorController(RuntimeAnimatorController controller)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L391)
- [`public void SetMemorialPhrase(string phrase)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L431)
- [`public void SetSkipAction(Action onSkip)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L460)
- [`public void SetSkipButtonInteractable(bool interactable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L497)
- [`public void SetVisible(bool visible)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L526)
- [`public void SetupOrderInLayer(int baseOrder)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L556)
- [`public void StopAnimators()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorialAnimationView.cs#L580)

</details>

<details>
<summary>Sekai.MemorialCard.CardMemorializedAnimationExecutor · 24</summary>

- [`public CardMemorializedAnimationExecutor(Action onFinished, Action onPlaybackStarted)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L6)
- [`public CardMemorializedAnimationExecutor(bool isLoadFromResources, Action onFinished, Action onPlaybackStarted)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L21)
- [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L36)
- [`private UniTaskVoid DisposeMoviePlayersAndDestroyAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L86)
- [`private UniTask<bool> LoadAnimationPrefabAsync(Transform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L102)
- [`private UniTask<RuntimeAnimatorController> LoadOverrideController()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L135)
- [`private UniTask LoadVoiceAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L160)
- [`private void NotifyFinished()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L183)
- [`private void NotifyPlaybackStarted()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L260)
- [`private void OnEndUpCut(int upCutIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L296)
- [`private void OnPlayAnimationSE(string cueName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L326)
- [`private void OnPlayMainVideo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L345)
- [`private void OnPlayMemorialVoice()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L393)
- [`private void OnPlayUpCut(int upCutIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L417)
- [`private void OnPrepareUpCut(int upCutIndex, float seekFrame)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L465)
- [`public UniTask PlayAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L526)
- [`private UniTaskVoid PlayMainVideoAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L554)
- [`private UniTaskVoid PlayUpCutAsync(int upCutIndex, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L572)
- [`private UniTask PrepareMoviePlayersAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L591)
- [`private static int ResolveBaseOrderInLayer(Transform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L611)
- [`public UniTask<bool> SetupAsync(MemorializeCardInfo cardInfo, Transform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L657)
- [`private void Skip()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L695)
- [`private void ThrowIfDisposed()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L723)
- [`private UniTask WaitFinishAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/CardMemorializedAnimationExecutor.cs#L738)

</details>

<details>
<summary>Sekai.MemorialCard.MemorializeCardInfo · 2</summary>

- [`public MemorializeCardInfo(MasterCard masterCard, MasterCardMemorialization masterCardMemorialization)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/MemorializeCardInfo.cs#L6)
- [`public MemorializeCardInfo(MasterCard masterCard, string memorialPhrase)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MemorialCard/MemorializeCardInfo.cs#L15)

</details>

<details>
<summary>Sekai.Movie.MovieData · 2</summary>

- [`public MovieMemoryBuffer get_MemoryBuffer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieData.cs#L24)
- [`public void set_MemoryBuffer(MovieMemoryBuffer value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieData.cs#L34)

</details>

<details>
<summary>Sekai.Movie.MovieManager · 7</summary>

- [`private MovieData CopyToMemory(MovieBundleBuildData buildData, AssetBundleLoader loader)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L69)
- [`public UniTask FreeAllExcept(HashSet<string> excludeKeys)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L372)
- [`private void ReleaseMemoryBufferOrRetryLater(MoviePlayer player)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L941)
- [`private void RetryPendingBufferReleases()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L1002)
- [`public UniTask<bool> SeekAndPrepareForRendering(string key, int frameNumber)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L1063)
- [`private static UniTask<MovieLoadResult> WaitReusedPlayerReadyToLoadAsync(GameObject renderTarget, string assetBundleName, string callerName, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L1217)
- [`private static UniTask<MovieLoadResult> WaitReusedPlayerStopCompletionAsync(GameObject renderTarget, string assetBundleName, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L1243)

</details>

<details>
<summary>Sekai.Movie.MovieMemoryBuffer · 6</summary>

- [`public void Free()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieMemoryBuffer.cs#L35)
- [`public MovieMemoryBuffer(long size)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieMemoryBuffer.cs#L6)
- [`public void Write(long offset, byte[] bytes)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieMemoryBuffer.cs#L58)
- [`public IntPtr get_Pointer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieMemoryBuffer.cs#L108)
- [`public long get_Size()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieMemoryBuffer.cs#L113)
- [`private void set_Pointer(IntPtr value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieMemoryBuffer.cs#L118)

</details>

<details>
<summary>Sekai.Movie.Player.MoviePlayer · 5</summary>

- [`public bool ReleaseMemoryBuffer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/Player/MoviePlayer.cs#L214)
- [`public UniTask<bool> SeekAndPrepareForRendering(int frameNumber)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/Player/MoviePlayer.cs#L275)
- [`private void SetMovieMemory(MovieMemoryBuffer buffer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/Player/MoviePlayer.cs#L305)
- [`private void StopForSeek()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/Player/MoviePlayer.cs#L370)
- [`private UniTask<bool> WaitStopCompletionIfStopProcessing(string callerName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/Player/MoviePlayer.cs#L396)

</details>

<details>
<summary>Sekai.MultiLive.RoomUserBasicInfo · 2</summary>

- [`public bool get_ShouldPlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLive/RoomUserBasicInfo.cs#L71)
- [`public void set_ShouldPlayMemorialAnimation(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLive/RoomUserBasicInfo.cs#L176)

</details>

<details>
<summary>Sekai.MultiLiveFinalConfirmationPlayerCell · 2</summary>

- [`public void PlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L11)
- [`public UniTask StopMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L398)

</details>

<details>
<summary>Sekai.MultiLiveMatchingRoomPlayerCell · 9</summary>

- [`public void DetachMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L11)
- [`public void DetachMoviePlayerAndRestoreCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L21)
- [`public void PlayMemorialMovie(CardMemorialImageCoverMoviePlayer coverPlayer, CardMemorialMoviePlayerData movieData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L71)
- [`public UniTask StopMoviePlayerAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L481)
- [`public CustomImage get_CardImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L526)
- [`public CardMemorialImageCoverMoviePlayer get_CoverMoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L572)
- [`public CardMemorialMoviePlayerData get_MoviePlayerData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L577)
- [`public RectTransform get_MoviePlayerParent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L586)
- [`public bool get_ShouldPlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L596)

</details>

<details>
<summary>Sekai.MultiLiveMemberScoreDetailDialogPlayerCell · 2</summary>

- [`public void PlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMemberScoreDetailDialogPlayerCell.cs#L11)
- [`public UniTask StopMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMemberScoreDetailDialogPlayerCell.cs#L269)

</details>

<details>
<summary>Sekai.MultiLiveMemberScoreDetailSubWindowDialog · 4</summary>

- [`protected override void CloseProcess()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMemberScoreDetailSubWindowDialog.cs#L11)
- [`private UniTask CloseProcessAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMemberScoreDetailSubWindowDialog.cs#L28)
- [`public void PlayMemorialAnimations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMemberScoreDetailSubWindowDialog.cs#L45)
- [`private UniTask StopMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMemberScoreDetailSubWindowDialog.cs#L314)

</details>

<details>
<summary>Sekai.MultiLivePlayerCellCommonInfo · 1</summary>

- [`public CustomRawImage get_CardRawImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerCellCommonInfo.cs#L827)

</details>

<details>
<summary>Sekai.MultiLivePlayerDeckCardView · 7</summary>

- [`private CardMemorialMoviePlayerData CreateMoviePlayerData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerDeckCardView.cs#L11)
- [`private bool HasMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerDeckCardView.cs#L34)
- [`private bool ShouldPlayMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerDeckCardView.cs#L292)
- [`public CustomImage get_CardImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerDeckCardView.cs#L310)
- [`public CardMemorialMoviePlayerData get_MoviePlayerData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerDeckCardView.cs#L333)
- [`public bool get_ShouldPlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerDeckCardView.cs#L338)
- [`private void set_MoviePlayerData(CardMemorialMoviePlayerData value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLivePlayerDeckCardView.cs#L356)

</details>

<details>
<summary>Sekai.MultiLiveResultMemberScoreDetailPlayerCell · 2</summary>

- [`public void PlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs#L82)
- [`public UniTask StopMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs#L919)

</details>

<details>
<summary>Sekai.Multiplay.MultiLiveUtility · 1</summary>

- [`public static MenuScreenType GetMultiRoomSelectScreenType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Multiplay/MultiLiveUtility.cs#L2374)

</details>

<details>
<summary>Sekai.MultiplayServerTypeGuard · 3</summary>

- [`public static void LogAuthentication(MultiplayCore.ServerType serverType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiplayServerTypeGuard.cs#L6)
- [`public static bool TryGetExpectedForMultiLive(LiveRuleType liveRuleType, out MultiplayCore.ServerType expected)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiplayServerTypeGuard.cs#L11)
- [`public static void VerifyMultiLive(string route, MultiplayCore.ServerType actual, LiveRuleType liveRuleType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiplayServerTypeGuard.cs#L18)

</details>

<details>
<summary>Sekai.MusicItemData · 1</summary>

- [`public bool GetIsPlus(MusicDifficulty difficultyType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicItemData.cs#L216)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.MusicScoreData · 1</summary>

- [`public bool get_IsPlus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreData.cs#L111)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView · 2</summary>

- [`private void FitLevelPlate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs#L33)
- [`private void KeepLevelBaseline()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs#L133)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData · 2</summary>

- [`public bool get_IsPlus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoViewData.cs#L310)
- [`private void set_IsPlus(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoViewData.cs#L414)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider · 2</summary>

- [`private static MasterCustomMusicScoreDifficultyPlayLevel FindDifficultyEntry(MusicDifficulty difficulty)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePlayLevelRangeProvider.cs#L11)
- [`public bool IsPlusAllowed(MusicDifficulty difficulty, int playLevel)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePlayLevelRangeProvider.cs#L227)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData · 2</summary>

- [`public bool get_IsPlus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePublishRequestData.cs#L91)
- [`private void set_IsPlus(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePublishRequestData.cs#L131)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishCompletedDialog · 1</summary>

- [`private void FitLevelPlate(RectTransform row)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishCompletedDialog.cs#L40)

</details>

<details>
<summary>Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorInfoData · 1</summary>

- [`public Nullable<bool> get_IsOtherUserMemorialAnimationEnabled()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorInfoData.cs#L108)

</details>

<details>
<summary>Sekai.MusicUtility · 4</summary>

- [`public static string FormatPlayLevel(int playLevel, bool isPlus, float plusSizeRate = 1)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicUtility.cs#L1830)
- [`public static string FormatPlayLevelWithPlusFontSize(int playLevel, bool isPlus, float plusFontSize, float digitFontSize)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicUtility.cs#L1951)
- [`public static float GetPlusLiftSize(float digitFontSize)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicUtility.cs#L3765)
- [`private static string ToTagNumber(float value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicUtility.cs#L7106)

</details>

<details>
<summary>Sekai.MusicViewDataBase · 3</summary>

- [`public bool GetIsPlus(MusicDifficulty difficultyType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicViewDataBase.cs#L229)
- [`private Dictionary<MusicDifficulty, bool> get_IsPlusTable()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicViewDataBase.cs#L2695)
- [`private void set_IsPlusTable(Dictionary<MusicDifficulty, bool> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicViewDataBase.cs#L2846)

</details>

<details>
<summary>Sekai.Mysekai.FixtureController · 1</summary>

- [`private bool HasExitNavMeshNearEndLoc(FixtureAttachPoint actionPoint, float siteHeight)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/FixtureController.cs#L1620)

</details>

<details>
<summary>Sekai.Mysekai.Multi.RoomUserBasicInfo · 2</summary>

- [`public bool get_ShouldPlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Multi/RoomUserBasicInfo.cs#L41)
- [`public void set_ShouldPlayMemorialAnimation(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Multi/RoomUserBasicInfo.cs#L86)

</details>

<details>
<summary>Sekai.Mysekai.MysekaiSecretShopResourcePurchaseConfirmDialog · 1</summary>

- [`private void ShowItemDetailDialog(UserResource userResource)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MysekaiSecretShopResourcePurchaseConfirmDialog.cs#L251)

</details>

<details>
<summary>Sekai.Mysekai.Timeline.NPCFixtureTimelineController · 2</summary>

- [`private UniTask MoveToExitNavMeshPositionAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L1470)
- [`private bool TryGetExitNavMeshPosition(NPCAvatarPresenter npc, out Vector3 exitPosition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L3477)

</details>

<details>
<summary>Sekai.OptionSystemSetting · 2</summary>

- [`public void SetMemorializationPublishBaseTime(long baseTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/OptionSystemSetting.cs#L1022)
- [`private void UpdateSystemGroupHeight(bool isMemorialReleased)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/OptionSystemSetting.cs#L1457)

</details>

<details>
<summary>Sekai.PairStoryListView · 9</summary>

- [`public void CreateStoryList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L19)
- [`public void Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L54)
- [`private void OnCreateCell(ListViewItem item, int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L64)
- [`private void OnInstantiateCell(ListViewItem item)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L106)
- [`public PairStoryListView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L6)
- [`public void Setup(int eventId, TweenRotation newIconMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L149)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L161)
- [`public Action<StorySelectCell.ViewData> get_OnClickCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L171)
- [`public void set_OnClickCell(Action<StorySelectCell.ViewData> value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PairStoryListView.cs#L176)

</details>

<details>
<summary>Sekai.ParticleSortingOrderAdjuster · 5</summary>

- [`public void Apply(Canvas parentCanvas, bool force = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ParticleSortingOrderAdjuster.cs#L45)
- [`public void Apply(bool force = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ParticleSortingOrderAdjuster.cs#L85)
- [`public ParticleSortingOrderAdjuster()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ParticleSortingOrderAdjuster.cs#L6)
- [`public void SetActive(bool active)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ParticleSortingOrderAdjuster.cs#L117)
- [`private void SetSortingOrder()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ParticleSortingOrderAdjuster.cs#L127)

</details>

<details>
<summary>Sekai.RankLive.Matching.FinalConfirmationView · 6</summary>

- [`private CardMemorialImageCoverMoviePlayer CreateMoviePlayer(CustomRawImage rawImage, CriMoviePlayer criMoviePlayer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L11)
- [`public UniTask HideAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L59)
- [`private UniTask PlayMemorialAnimationAsync(CardMemorialImageCoverMoviePlayer player, int cardId, bool shouldPlayMemorialAnimation, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L88)
- [`private UniTask PlayMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L109)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L186)
- [`private UniTask StopMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L257)

</details>

<details>
<summary>Sekai.RankLive.Matching.FixOpponentView.PlayerViewData · 2</summary>

- [`public PlayerViewData(RankLivePlayerInfoPayload playerInfo, bool isOtherUser)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentView.PlayerViewData.cs#L6)
- [`public PlayerViewData(long userId, string userName, int cardId, bool isTrained, int rankId, bool shouldPlayMemorialAnimation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentView.PlayerViewData.cs#L12)

</details>

<details>
<summary>Sekai.RankLive.Matching.FixOpponentView · 5</summary>

- [`private CardMemorialImageCoverMoviePlayer CreateMoviePlayer(CustomRawImage rawImage, CriMoviePlayer criMoviePlayer, CardMemorialMoviePlayerData moviePlayerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentView.cs#L11)
- [`public UniTask HideAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentView.cs#L92)
- [`private UniTask PlayMemorialAnimationAsync(FixOpponentView.PlayerViewData myData, FixOpponentView.PlayerViewData opponentData, CancellationToken ctx)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentView.cs#L111)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentView.cs#L165)
- [`private UniTask StopMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentView.cs#L194)

</details>

<details>
<summary>Sekai.RankLive.Matching.MatchingView · 2</summary>

- [`public UniTask HideAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingView.cs#L151)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingView.cs#L239)

</details>

<details>
<summary>Sekai.RankLive.Matching.ScreenLayerRankLiveMatching · 1</summary>

- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs#L415)

</details>

<details>
<summary>Sekai.RankLive.Result.ScreenLayerRankLiveResult · 2</summary>

- [`private void ChangeToHomeAfterLoadingCover()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs#L36)
- [`protected override ExpReward get_MemorialMovieExpReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs#L1632)

</details>

<details>
<summary>Sekai.RankMatchScoreDetailPlayerView · 3</summary>

- [`private CardMemorialMoviePlayerData CreateMoviePlayerData(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankMatchScoreDetailPlayerView.cs#L11)
- [`public UniTask PlayMemorialAnimationAsync(int cardId, bool shouldPlayMemorialAnimation, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankMatchScoreDetailPlayerView.cs#L121)
- [`public UniTask StopMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankMatchScoreDetailPlayerView.cs#L144)

</details>

<details>
<summary>Sekai.RankUp.RankUpCommonTitle · 1</summary>

- [`private void Start()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankUp/RankUpCommonTitle.cs#L28)

</details>

<details>
<summary>Sekai.ReceiveFriendInviteViewData · 1</summary>

- [`public bool get_IsOtherUserMemorialAnimationEnabled()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ReceiveFriendInviteViewData.cs#L168)

</details>

<details>
<summary>Sekai.Result.DeckCardExpCell · 2</summary>

- [`public void PlayMemorialMovie(CancellationToken token)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/DeckCardExpCell.cs#L56)
- [`public UniTask StopMemorialMovieAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/DeckCardExpCell.cs#L137)

</details>

<details>
<summary>Sekai.Result.ExpReward · 2</summary>

- [`private UniTask StopMemorialMoviesAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ExpReward.cs#L512)
- [`public DeckCardExpCell[] get_DeckCardExpCells()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ExpReward.cs#L556)

</details>

<details>
<summary>Sekai.Result.MultiLivePartyScoreDetail · 3</summary>

- [`private void PlayMemorialAnimations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLivePartyScoreDetail.cs#L239)
- [`private void SetVisibleAndTouchable(bool isVisible)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLivePartyScoreDetail.cs#L460)
- [`public UniTask StopMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLivePartyScoreDetail.cs#L557)

</details>

<details>
<summary>Sekai.Result.RankLiveScorePanel · 2</summary>

- [`private UniTask PlayMoviesAsync(CancellationToken externalCt)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/RankLiveScorePanel.cs#L30)
- [`private UniTask StopMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/RankLiveScorePanel.cs#L162)

</details>

<details>
<summary>Sekai.Result.ScreenLayerChallengeLiveResult · 1</summary>

- [`protected override ExpReward get_MemorialMovieExpReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerChallengeLiveResult.cs#L907)

</details>

<details>
<summary>Sekai.Result.ScreenLayerFreeLiveResult · 1</summary>

- [`protected override ExpReward get_MemorialMovieExpReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerFreeLiveResult.cs#L1660)

</details>

<details>
<summary>Sekai.Result.ScreenLayerMultiLiveResult · 1</summary>

- [`protected override ExpReward get_MemorialMovieExpReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs#L2691)

</details>

<details>
<summary>Sekai.Result.UIPartsMusicInfo.ViewData · 1</summary>

- [`public bool get_IsPlus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/UIPartsMusicInfo.ViewData.cs#L12)

</details>

<details>
<summary>Sekai.Result.UIPartsMusicInfo · 1</summary>

- [`private void DisableLevelTextWrap()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/UIPartsMusicInfo.cs#L11)

</details>

<details>
<summary>Sekai.ScenarioPlayer · 1</summary>

- [`public void SetListBookMarkServices(BookMarkService[] listBookMarkServices)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioPlayer.cs#L7071)

</details>

<details>
<summary>Sekai.ScreenGachaUniqueContainer · 10</summary>

- [`private void ApplyMemorialButtonActive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L11)
- [`private void ApplyMemorialButtonSortingOrder()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L41)
- [`public void AttachMemorialButton(CustomButton instance)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L90)
- [`private void ClearSeqProgressSuspension()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L186)
- [`private void OnClickMemorialButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L260)
- [`private void PauseSeqItems()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L309)
- [`public void ResumePresentation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L461)
- [`private void ResumeSeqItems()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L489)
- [`public void SetMemorialButtonInteractable(bool isInteractable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L560)
- [`public void SuspendPresentation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L780)

</details>

<details>
<summary>Sekai.ScreenLayerCardDetail · 32</summary>

- [`private void ApplyMemorializedDisplay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L19)
- [`private void ChangeMemorialAnimationState(bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L42)
- [`private void CheckAndExecuteMemorialAnimationToggleAPI(Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L143)
- [`private CardDetailMemorialViewData CreateCardDetailMemorialViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L208)
- [`private CardMemorialMoviePlayerData CreateMemorialAnimationMovieData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L238)
- [`private void ExecuteMemorializationAPI()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L348)
- [`private void InitializeMemorializationModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L705)
- [`private void LoadIllustSmall(string resourceName, Action<Texture2D> onLoaded)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L794)
- [`private void OnClickMemorial()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1142)
- [`private void OnCloseEventPointEarnedDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1279)
- [`private void OnCloseMemorializeResultDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1284)
- [`private void OnFinishMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1556)
- [`private void OnFinishedMemorialAnimationToggleAPI(APICore<UserCardMemorializationAnimationRequest, SuiteUser> apiCore, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1721)
- [`private void OnFinishedMemorializationAPI(APICore<EmptyRequest, UserCardMemorializationResponse> apiCore)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1734)
- [`private void OnMemorialAnimationToggleOff()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1916)
- [`private void OnMemorialAnimationToggleOn()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1921)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1945)
- [`private UniTask PlayMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2191)
- [`private void RefreshIllustSmall()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2391)
- [`private void RefreshMemorialAnimationPlayState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2437)
- [`private void RequestMemorialAnimationTransition(ScreenLayerCardDetail.MemorialAnimationRequest request)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2468)
- [`private void SetupMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2765)
- [`private void SetupMemorialAnimationToggleState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2802)
- [`private bool ShouldHideCardOnZoomOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2818)
- [`private void ShowMemorializationNoti()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2912)
- [`private UniTask StopMemorialAnimation(bool isDispose)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2967)
- [`private UniTask StopMemorialAnimationBeforeExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3000)
- [`private UniTask TransitionMemorialAnimationAsync(ScreenLayerCardDetail.MemorialAnimationRequest request)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3039)
- [`private void UpdateMemorialButtons()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3393)
- [`private ScreenLayerCardDetail.MemorialAnimationRequest get_CurrentMemorialAnimationState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3476)
- [`private bool get_IsPlayingMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3485)
- [`private bool get_ShouldPlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3493)

</details>

<details>
<summary>Sekai.ScreenLayerCardList · 2</summary>

- [`private bool IsAnyMemorialDisplayStateOutdated()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardList.cs#L67)
- [`private bool IsCellDataUpToDate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardList.cs#L91)

</details>

<details>
<summary>Sekai.ScreenLayerChallengeLiveFinalConfirm · 2</summary>

- [`private void ExecuteWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs#L210)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs#L1258)

</details>

<details>
<summary>Sekai.ScreenLayerDeckEdit · 9</summary>

- [`private HashSet<string> CollectActiveMovieCardKeys(DeckCardView[] cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L11)
- [`private void DeactivateInternalMoviePlayers()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L164)
- [`private UniTask ExitAfterStopMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L217)
- [`private void PlayMovies(DeckCardView[] cardViews, CardMemorialImageCoverMoviePlayer[] players, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L851)
- [`private CardMemorialImageCoverMoviePlayer[] RentCoverPlayers(DeckCardView[] cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L956)
- [`private void RestoreCoverImagesForNonMovieCards(DeckCardView[] cardViews)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1021)
- [`private void StopMemorialAnimations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1624)
- [`private UniTask StopMemorialAnimationsAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1637)
- [`private UniTask UpdateMemorialAnimations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1787)

</details>

<details>
<summary>Sekai.ScreenLayerDeckEditBase · 1</summary>

- [`protected void ApplyMemorializationPublishBaseTime()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEditBase.cs#L11)

</details>

<details>
<summary>Sekai.ScreenLayerEventStorySelect · 3</summary>

- [`private void OnClickBookMarkList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs#L357)
- [`private void OnPlayBookMarkFromList(UserStoryEpisodeBookmark userStoryEpisodeBookmark, BookMarkService selectedBookMarkService)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs#L1282)
- [`private void ShowPairStoryPlayConfirmDialog(UserStoryEpisodeBookmark userStoryEpisodeBookmark)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs#L1898)

</details>

<details>
<summary>Sekai.ScreenLayerEventTop · 1</summary>

- [`private void OnClickPairHonorReward()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventTop.cs#L269)

</details>

<details>
<summary>Sekai.ScreenLayerFreeLiveFinalConfirmation · 5</summary>

- [`private void ExecuteWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L278)
- [`private IReadOnlyList<DeckCardView> GetDeckCardViewsOrEmpty()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L342)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L2051)
- [`private void UpdateMemorialAnimations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L2901)
- [`private bool get_IsMemorialMovieUpdateSuppressed()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L2954)

</details>

<details>
<summary>Sekai.ScreenLayerGachaSelect · 2</summary>

- [`private void OnCloseMemorialAnimationDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerGachaSelect.cs#L964)
- [`private void OnRequestMemorialAnimation(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerGachaSelect.cs#L1313)

</details>

<details>
<summary>Sekai.ScreenLayerHeader · 2</summary>

- [`public void RefreshMenuBadge()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHeader.cs#L1237)
- [`private static bool ShouldShowMenuBadge()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHeader.cs#L1458)

</details>

<details>
<summary>Sekai.ScreenLayerHome · 68</summary>

- [`private void ApplyDisplayMode(ScreenLayerHome.HomeDisplayMode mode)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L107)
- [`private bool CanShowMemberIllust(bool isPreferred)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L393)
- [`private void CancelMemberIllustModeSwitchToArea()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L420)
- [`private void CleanupMemberIllustEffect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L1029)
- [`private UniTask CloseEnterLoadingCoverAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L1135)
- [`private UniTask CompleteBootAfterPreloadAsync(int generation, bool skipEnterPreload)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L1153)
- [`private void CreateHomeMemberIllustView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L1584)
- [`internal UniTask DebugStallAsync(HomeStallPoint point, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L1700)
- [`public void DisposePreloadedMemberIllustEnterResources()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L1776)
- [`private void EnsureMemberIllustUiCanvasGroups()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2089)
- [`private void EnsureMemberIllustViewOnBoot()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2186)
- [`private void EnsureRenderAreaForDisplayMode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2254)
- [`private UniTask FadeOutModeEffectAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2475)
- [`private void FallBackToAreaOnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2502)
- [`private static CanvasGroup GetOrAddCanvasGroup(GameObject target)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2553)
- [`public override object GetStackObject()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2573)
- [`private bool HasAnyUnreadActionSet()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2588)
- [`private static bool HasUnreadScenario(UserActionSet[] actionSets, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2687)
- [`private static bool HasUnreadScenarioInTime(UserArea userArea, AreaTimeType areaTimeType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2738)
- [`private ValueTuple<GameObject, ParticleSystem[]> InstantiateEffectFromBundle(AssetBundleLoader loader, string prefabName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L2941)
- [`private static bool IsAvailableArea(UserArea userArea)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3050)
- [`private bool IsCurrentModeSwitchFlow(CancellationTokenSource flowCts)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3128)
- [`private bool IsCurrentModeSwitchFlowToken(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3134)
- [`private bool IsEffectLoaded(bool loaded)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3172)
- [`private static bool IsHomeCoveredByLoadingOrFade()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3177)
- [`private bool IsMemberIllustPreferred(ApplicationLocalSettings settings, object stackObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3214)
- [`private UniTask LoadIllustAndEnterModeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3364)
- [`private UniTask LoadIllustAndSwitchModeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3400)
- [`private void OnClickMemberIllustSwitchButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3797)
- [`private void OnClickMemberIllustUiHideButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3862)
- [`public IEnumerator OnPrepareBeforeEnter(object stackObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4615)
- [`private void OnPressMemberIllust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4659)
- [`private UniTaskVoid OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4696)
- [`private void OnWillExitImpl()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4714)
- [`private void OpenMemberIllustSetting()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4849)
- [`private void PlayMemberIllustEffectOnSwipe(bool isLeftSwipe)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4903)
- [`private UniTask PlayMemberIllustEffectOnSwipeAsync(bool isLeftSwipe, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4991)
- [`internal UniTask PredownloadMemberIllustEffectBundleAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5370)
- [`public UniTask PreloadMemberIllustEnterResourcesAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5392)
- [`private void RecoverFromInterruptedModeSwitch()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5614)
- [`private void RefreshMemberIllustAreaTalkBadge()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5656)
- [`private void ReleaseMemberIllustEnterFocusHold()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5704)
- [`private void ReleaseModeSwitchFlowState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5709)
- [`private UniTask RunModeSwitchFlowAsync(Func<CancellationToken, UniTask> flow, ScreenLayerHome.HomeDisplayMode targetMode)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5802)
- [`private void SetMemberIllustUiVisible(bool visible)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5955)
- [`private void SetupHomeMemberIllust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L6025)
- [`internal bool ShouldEnterMemberIllustMode(ApplicationLocalSettings settings)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L6260)
- [`internal bool ShouldEnterMemberIllustMode(ApplicationLocalSettings settings, object stackObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L6265)
- [`private bool ShouldHoldMemberIllustEnterFocus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L6321)
- [`private bool ShouldRestoreViewOnEnterEffectInterrupted(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L6331)
- [`private void ShowMemberIllustUiHideButtonTemporarily()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7001)
- [`private void SkipAlphaInStartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7590)
- [`private UniTask SpawnMemberIllustEffectAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7633)
- [`private UniTask SpawnSlideEffectsAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7681)
- [`private UniTask<float> StartModeSwitchEffectAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7713)
- [`private void StopSlideEffects(bool immediate = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7741)
- [`private UniTaskVoid SwitchDisplayModeWithEffectAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7771)
- [`private void SwitchToAreaMode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7787)
- [`private UniTask SwitchToAreaModeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7792)
- [`private void SwitchToMemberIllustMode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7815)
- [`private UniTask SwitchToMemberIllustModeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7876)
- [`private UniTask SwitchToMemberIllustModeWithEnterEffectAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L7898)
- [`private void UpdateMemberIllustUiHideButton(bool visible)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L8658)
- [`private UniTask WaitForMemberIllustEnterFocusReleasedAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L8695)
- [`private UniTask WaitWhileMemberIllustEnterFocusOnHoldAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L8713)
- [`private HomeMemberIllustEnterPreparer get_EnterPreparer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L8730)
- [`internal bool get_IsMemberIllustEnterFocusOnHold()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L8805)
- [`internal HomeMemberIllustView get_MemberIllustView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L8810)

</details>

<details>
<summary>Sekai.ScreenLayerHomeMemberIllustSetting · 7</summary>

- [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs#L11)
- [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs#L28)
- [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs#L34)
- [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs#L44)
- [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs#L53)
- [`public ScreenLayerHomeMemberIllustSetting()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs#L6)
- [`private void ShowSaveConfirmDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSetting.cs#L65)

</details>

<details>
<summary>Sekai.ScreenLayerHomeMemberIllustSettingModel · 38</summary>

- [`private static void AddCardEntries(List<ValueTuple<UserCard, bool>> cardEntries, UserCard userCard)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L11)
- [`public void ClearSlot(int slotIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L62)
- [`public void CommitSnapshot()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L94)
- [`private static UserCard CopyUserCard(UserCard source)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L130)
- [`private static UserCard CreateCardWithDefaultImage(UserCard source, string defaultImage)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L151)
- [`private void CreateMemorializedCellDatas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L181)
- [`public int FindFirstEmptySlotIndex()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L316)
- [`public int FindSlotIndexByCard(int cardId, bool isTraining)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L335)
- [`public int FindSlotIndexByCard(int cardId, bool isTraining, bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L374)
- [`public bool HasSlotChange()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L420)
- [`public bool IsCardInSlot(int cardId, bool isTraining)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L446)
- [`public bool IsCardInSlotWithAnimation(int cardId, bool isTraining, bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L483)
- [`private bool IsCardMemorialized(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L520)
- [`public bool IsUnselectedCardBlocked()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L538)
- [`private void LoadCurrentSlots()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L561)
- [`private void NormalizeDefaultDisplayIfNoMember()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L645)
- [`public void ResetAllSlots()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L654)
- [`public ScreenLayerHomeMemberIllustSettingModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L6)
- [`public void SetCard(int slotIndex, int cardId, bool isTraining, bool isAnimated)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L686)
- [`public void SetTrainingStatus(int slotIndex, bool isAfter)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L730)
- [`public void Setup(int slotCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L771)
- [`public void SwapSlots(int indexA, int indexB)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L785)
- [`public UserHomeCardSlotRequest[] ToSlotRequests()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L826)
- [`public void ToggleAnimation(int slotIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L880)
- [`public int get_EditingSlotIndex()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L920)
- [`public bool get_HasAnyMember()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L925)
- [`public bool get_HasAnyMemorializedCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L960)
- [`public bool get_IsDefaultDisplay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L970)
- [`public bool get_IsReorderMode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L975)
- [`public CardList.CellData[] get_MemorializedCellDatas()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L980)
- [`public SlotEditData[] get_Slots()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L985)
- [`private static string get_SpecialTrainingStatusAfter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L990)
- [`private static string get_SpecialTrainingStatusBefore()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L999)
- [`public void set_EditingSlotIndex(int value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L1008)
- [`public void set_IsDefaultDisplay(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L1013)
- [`public void set_IsReorderMode(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L1018)
- [`private void set_MemorializedCellDatas(CardList.CellData[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L1023)
- [`private void set_Slots(SlotEditData[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingModel.cs#L1028)

</details>

<details>
<summary>Sekai.ScreenLayerHomeMemberIllustSettingPresenter · 23</summary>

- [`public void DiscardScrollBackup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L11)
- [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L59)
- [`private void DisposePreloadedHomeResources()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L64)
- [`public SlotEditData[] GetCurrentSlots()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L107)
- [`public bool HasSlotChange()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L116)
- [`private bool IsCardGrayedOut(CardThumbnailViewDataBase data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L147)
- [`private void OnChangeSortOrderBy(SortOrderBy sortOrderBy)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L179)
- [`private void OnClickCardCell(CardThumbnailViewDataBase data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L193)
- [`private void OnClickDecide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L238)
- [`private void OnClickHomeMemberDisplayToggle(bool isOn)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L280)
- [`private void OnClickReorderToggle(bool isOn)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L290)
- [`private void OnClickReset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L301)
- [`private void OnClickSlot(int slotIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L317)
- [`private void OnFilterOK(CardListFilterSortSettingData settingData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L358)
- [`private UniTaskVoid ResetAndSaveAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L373)
- [`public UniTask ReturnToHomeWhenIdleAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L394)
- [`public void SaveAndBack(Func<UniTask> onSuccess, Action onFailed)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L419)
- [`private UniTaskVoid SaveAndBackAsync(Func<UniTask> onSuccess, Action onFailed)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L457)
- [`private void SaveSortFilterSetting(CardListFilterSortSettingData settingData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L487)
- [`public ScreenLayerHomeMemberIllustSettingPresenter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L6)
- [`private static void SetHeaderBackEnabled(bool isEnabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L506)
- [`public void SetupModel(ScreenLayerHomeMemberIllustSettingView view)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L549)
- [`public void SetupView(bool restoresScrollPosition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingPresenter.cs#L567)

</details>

<details>
<summary>Sekai.ScreenLayerHomeMemberIllustSettingView · 12</summary>

- [`private void ApplyHomeMemberDisplayToggleState(UIPartsToggleBase.State state)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L11)
- [`public void BackupCardListScrollPosition()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L40)
- [`private static UIPartsToggleBase.State GetHomeMemberDisplayToggleState(ScreenLayerHomeMemberIllustSettingModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L69)
- [`private void RefreshHomeMemberDisplayToggle(ScreenLayerHomeMemberIllustSettingModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L87)
- [`public void ResetCardListScrollBackup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L125)
- [`public ScreenLayerHomeMemberIllustSettingView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L6)
- [`private static void SetButtonEnabled(CustomButton button, bool isEnabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L154)
- [`public void Setup(ScreenLayerHomeMemberIllustSettingModel model, Action<int> onClickSlot, Action<bool> onClickHomeMemberDisplayToggle, Action<bool> onClickReorderToggle, Action onClickReset, Action onClickDecide, Action<CardThumbnailViewDataBase> onClickCardCell, Action<CardListFilterSortSettingData> onFilterOK, Action<SortOrderBy> onChangeSortOrderBy, Func<CardThumbnailViewDataBase, bool> isCardInSlot, Func<CardThumbnailViewDataBase, bool> isNewIllust, SortFilterSettingData sortFilterSetting, bool restoresScrollPosition, Func<CardThumbnailViewDataBase, bool> isCardGrayedOut)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L188)
- [`public void UpdateAllViews(ScreenLayerHomeMemberIllustSettingModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L382)
- [`public void UpdateCardListFilter(CardListFilterSortSettingData settingData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L452)
- [`public void UpdateCardListView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L465)
- [`public int get_SlotCount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHomeMemberIllustSettingView.cs#L474)

</details>

<details>
<summary>Sekai.ScreenLayerLiveResultBase · 2</summary>

- [`protected void StopMemorialMovies()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveResultBase.cs#L1555)
- [`protected void TransitionToHomeWithLoadingCover(Action transition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveResultBase.cs#L1659)

</details>

<details>
<summary>Sekai.ScreenLayerMultiLiveFinalConfirmation · 1</summary>

- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs#L3087)

</details>

<details>
<summary>Sekai.ScreenLayerMultiLiveMatchingRoom · 5</summary>

- [`private void AddCellPhoneForAbortedShuffle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L18)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L1667)
- [`private UniTaskVoid SetupShuffleAndFixMusicAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L2027)
- [`private UniTask<bool> SetupShuffleScreenAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L2054)
- [`private void UpdateMoviePlayers(List<PlayerInfo> partyMembers)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L2411)

</details>

<details>
<summary>Sekai.ScreenLayerMusicVideoConfirm · 7</summary>

- [`private void CancelChangeUIScreen()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L11)
- [`private void ExecuteWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L198)
- [`private IReadOnlyList<DeckCardView> GetAllDeckCardViews()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L274)
- [`private IReadOnlyList<DeckCardView> GetMemorialMovieTargetCardViews()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L431)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L1355)
- [`private void UpdateMemorialAnimations()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L1664)
- [`private bool get_IsMemorialMovieUpdateSuppressed()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L1731)

</details>

<details>
<summary>Sekai.ScreenLayerOtherProfileBase · 2</summary>

- [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerOtherProfileBase.cs#L809)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerOtherProfileBase.cs#L1021)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameColorSetting · 1</summary>

- [`private UniTask ExitDoneAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L11)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameColorSettingView · 4</summary>

- [`private void PlayMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L82)
- [`private bool ShouldPlayMemorialMovie(string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L436)
- [`public void StartMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L474)
- [`public UniTask StopMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameColorSettingView.cs#L488)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameSetting · 1</summary>

- [`private UniTask WillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSetting.cs#L120)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerFrameSettingView · 4</summary>

- [`private void PlayMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSettingView.cs#L57)
- [`private bool ShouldPlayMemorialMovie(string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSettingView.cs#L249)
- [`public void StartMemorialMovie()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSettingView.cs#L287)
- [`public UniTask StopMemorialAnimationAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSettingView.cs#L301)

</details>

<details>
<summary>Sekai.ScreenLayerPlayerProfile · 2</summary>

- [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerProfile.cs#L379)
- [`private UniTask OnWillExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerProfile.cs#L535)

</details>

<details>
<summary>Sekai.ScreenLayerPracticeCardSelect · 10</summary>

- [`private void ExecuteMemorializationAPI(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L120)
- [`private ScreenLayerPracticeCardSelect.TabCellData[] GetDisplayTabCellDataList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L164)
- [`private bool IsMemorialDisplayTarget(UserCard card)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L606)
- [`private void OnCloseEventPointEarnedDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L783)
- [`private void OnCloseMemorializeResultDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L788)
- [`private void OnFinishMemorialAnimation(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L943)
- [`private void OnFinishedMemorializationAPI(APICore<EmptyRequest, UserCardMemorializationResponse> apiCore, int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L1060)
- [`private void RefreshCardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L1254)
- [`private void ShowMemorialMissionListDialog(int cardId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L1391)
- [`private void ShowMemorializationNoti()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L1425)

</details>

<details>
<summary>Sekai.ScreenLayerPracticeItemSelectBase · 1</summary>

- [`private UniTaskVoid StopMovieAndExitAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeItemSelectBase.cs#L913)

</details>

<details>
<summary>Sekai.ScreenLayerScenario · 2</summary>

- [`public void SetListBookMarkServices(BookMarkService[] listBookMarkServices)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerScenario.cs#L1120)
- [`public StoryType get_UserStoryEpisodeBookmarkStoryType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerScenario.cs#L2106)

</details>

<details>
<summary>Sekai.ScreenManager · 1</summary>

- [`private static bool TryGetEnterPreparer(ScreenLayerState next, out IScreenPrepareBeforeEnter preparer)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs#L6348)

</details>

<details>
<summary>Sekai.Scripts.Common.LifetimeCancellationScope · 3</summary>

- [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Scripts/Common/LifetimeCancellationScope.cs#L18)
- [`public LifetimeCancellationScope()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Scripts/Common/LifetimeCancellationScope.cs#L6)
- [`public UniTask RunAsync(Func<CancellationToken, UniTask> asyncTask, CancellationToken token)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Scripts/Common/LifetimeCancellationScope.cs#L49)

</details>

<details>
<summary>Sekai.Service.HomeCardSettingService · 3</summary>

- [`public UniTask Execute(IReadOnlyList<UserHomeCardSlotRequest> slots, bool isDefaultDisplay, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HomeCardSettingService.cs#L11)
- [`public HomeCardSettingService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HomeCardSettingService.cs#L6)
- [`private void OnFinishAPI(APICore<UserHomeCardRequest, UserHomeCardResponse> apiCore)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HomeCardSettingService.cs#L39)

</details>

<details>
<summary>Sekai.SlotEditData · 7</summary>

- [`public SlotEditData Clone()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs#L11)
- [`public static SlotEditData CreateEmpty()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs#L27)
- [`public bool Equals(SlotEditData other)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs#L44)
- [`public override bool Equals(object obj)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs#L60)
- [`public override int GetHashCode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs#L87)
- [`public SlotEditData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs#L6)
- [`public bool get_IsEmpty()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SlotEditData.cs#L109)

</details>

<details>
<summary>Sekai.SortFilterSettingData · 4</summary>

- [`public CardList.FilterIllustVariant[] get_FilterIllustVariants()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SortFilterSettingData.cs#L46)
- [`public CardList.FilterMemorial get_FilterMemorial()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SortFilterSettingData.cs#L51)
- [`public void set_FilterIllustVariants(CardList.FilterIllustVariant[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SortFilterSettingData.cs#L111)
- [`public void set_FilterMemorial(CardList.FilterMemorial value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SortFilterSettingData.cs#L116)

</details>

<details>
<summary>Sekai.StorySelectablePairStory · 8</summary>

- [`public override List<StorySelectCell.ViewData> CreateStoryList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L37)
- [`public StorySelectablePairStory(int eventId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L6)
- [`public override void Unload()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L231)
- [`public override string get_BackgroundImageBundleName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L236)
- [`public bool get_IsValid()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L245)
- [`public override ScreenLayerStorySelect.StorySelectType get_StorySelectType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L250)
- [`public override string get_TitleImageBundleName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L255)
- [`private void set_IsValid(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectablePairStory.cs#L264)

</details>

<details>
<summary>Sekai.StoryUnlockDialog · 2</summary>

- [`public void Setup(MasterPairStoryEpisode episode)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryUnlockDialog.cs#L150)
- [`public void Setup(MasterPairStoryEpisode episode, DialogBase.OpenSE se)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryUnlockDialog.cs#L235)

</details>

<details>
<summary>Sekai.StoryViewUtility · 5</summary>

- [`private static IEnumerable<MasterPairStoryEpisode> GetPairStoryEpisodesForCount(int eventStoryId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs#L1005)
- [`public static bool HasPairStory(int eventId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs#L1990)
- [`public static bool HasSkippedPairEpisode(int eventStoryId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs#L2055)
- [`public static bool HasUnreadArchivePairEpisode()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs#L2091)
- [`public static bool HasUnreadPairEpisode(int eventStoryId, bool isArchive)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs#L2169)

</details>

<details>
<summary>Sekai.Streaming.DistributeReplayRecorder · 8</summary>

- [`public string[] get_MusicCueAssetNames()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L757)
- [`public string[] get_StageDecorationAssetNames()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L762)
- [`public string get_StreamingLiveDataName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L767)
- [`public string[] get_TimelineAssetNames()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L777)
- [`public void set_MusicCueAssetNames(string[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L844)
- [`public void set_StageDecorationAssetNames(string[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L849)
- [`public void set_StreamingLiveDataName(string value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L854)
- [`public void set_TimelineAssetNames(string[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L864)

</details>

<details>
<summary>Sekai.Streaming.ReceiveStatusAccepter · 4</summary>

- [`private void ResetSmallDrift()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs#L1082)
- [`private bool UpdateSmallDrift(double diff)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs#L1734)
- [`public bool get_EnableSmallDriftAdjust()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs#L2389)
- [`public void set_EnableSmallDriftAdjust(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs#L2409)

</details>

<details>
<summary>Sekai.SuperVirtualLive.RoomUserBasicInfo · 2</summary>

- [`public bool get_ShouldPlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/RoomUserBasicInfo.cs#L41)
- [`public void set_ShouldPlayMemorialAnimation(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/RoomUserBasicInfo.cs#L86)

</details>

<details>
<summary>Sekai.SupportDeckBonusView · 1</summary>

- [`private static bool ApplyIconTexture(UITextureLoader loader, AssetManager.BundleElement element)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SupportDeckBonusView.cs#L11)

</details>

<details>
<summary>Sekai.UI.CardListCell · 2</summary>

- [`public void SetActiveDeckInfoImage(bool active)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CardListCell.cs#L104)
- [`public void SetMemorialIcons(bool showTermImage, bool showMemorializableImage)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CardListCell.cs#L237)

</details>

<details>
<summary>Sekai.UI.CardListFilterSortSettingData · 4</summary>

- [`public CardList.FilterIllustVariant[] get_FilterIllustVariants()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CardListFilterSortSettingData.cs#L31)
- [`public CardList.FilterMemorial get_FilterMemorial()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CardListFilterSortSettingData.cs#L36)
- [`public void set_FilterIllustVariants(CardList.FilterIllustVariant[] value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CardListFilterSortSettingData.cs#L91)
- [`public void set_FilterMemorial(CardList.FilterMemorial value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CardListFilterSortSettingData.cs#L96)

</details>

<details>
<summary>Sekai.UI.CustomButton · 1</summary>

- [`public GraphicRaycaster get_GraphicRaycaster()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomButton.cs#L960)

</details>

<details>
<summary>Sekai.UI.CustomDropdown · 1</summary>

- [`public void SetDisabledLook(bool isDisabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomDropdown.cs#L270)

</details>

<details>
<summary>Sekai.UI.CustomUIParticle · 6</summary>

- [`public override void Cull(Rect clipRect, bool validRect)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomUIParticle.cs#L34)
- [`static CustomUIParticle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomUIParticle.cs#L6)
- [`private Rect GetRootCanvasRect(RectTransform target)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomUIParticle.cs#L95)
- [`public static void SetCullingRectInChildren(GameObject root, RectTransform cullingRect)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomUIParticle.cs#L197)
- [`public RectTransform get_CullingRect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomUIParticle.cs#L227)
- [`public void set_CullingRect(RectTransform value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomUIParticle.cs#L232)

</details>

<details>
<summary>Sekai.UI.MusicSelectCellBase.ViewData · 1</summary>

- [`public bool GetIsPlus(MusicDifficulty difficulty)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/MusicSelectCellBase.ViewData.cs#L35)

</details>

<details>
<summary>Sekai.UIMovieRenderTexture · 11</summary>

- [`private RenderTexture CreateRenderTexture(int width, int height)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L11)
- [`private bool IsPreparedAtSeekPosition()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L29)
- [`public UniTask Play(bool isLoop, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L189)
- [`public UniTask PreparePlaybackAsync(int startFrame)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L245)
- [`private void ReleaseRenderTexture()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L263)
- [`private UniTask<bool> RenderPreparedFrame()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L298)
- [`public void ResetSeekPositionToStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L323)
- [`public UniTask<bool> SeekAsync(int frame)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L356)
- [`public bool get_IsPausedAtSeek()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L398)
- [`public bool get_UseMemoryPlayback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L422)
- [`public void set_UseMemoryPlayback(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L427)

</details>

<details>
<summary>Sekai.UIMovieTextureBase · 1</summary>

- [`protected UniTask FreeAndThrowIfCancellationRequested(string movieKey, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieTextureBase.cs#L47)

</details>

<details>
<summary>Sekai.UIPartsCardIllustMemorialAnimation · 12</summary>

- [`public void Activate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L20)
- [`public void ApplyZoomState(bool isZoomed)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L49)
- [`private void ConfigureLayout()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L103)
- [`public void Deactivate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L168)
- [`private Vector2 GetFullRenderSize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L197)
- [`public void RefreshRenderLayout()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L225)
- [`public void SetCropEnabled(bool enabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L272)
- [`public void Setup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L277)
- [`public UIPartsCardIllustMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L15)
- [`static UIPartsCardIllustMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L6)
- [`public CriMoviePlayer get_MoviePlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L282)
- [`public Vector3 get_ShrinkScale()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardIllustMemorialAnimation.cs#L287)

</details>

<details>
<summary>Sekai.UIPartsCardSmallStill · 6</summary>

- [`public void HideThumbnail()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs#L11)
- [`private void PreloadSwitchTarget(CardViewDataBase viewData, bool beforeSpecialTraining)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs#L22)
- [`private void ReleasePreload()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs#L58)
- [`public void ShowThumbnail()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs#L243)
- [`public bool get_IsThumbnailLoading()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs#L303)
- [`public CustomRawImage get_ThumbnailImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs#L365)

</details>

<details>
<summary>Sekai.UIPartsCardThumbnail · 3</summary>

- [`private void RefreshMemorialEffectScale()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs#L194)
- [`public void SetMemorialEffect(bool isMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs#L344)
- [`protected bool ShouldShowMemorialEffect(bool isAfterTrainingIllust)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs#L754)

</details>

<details>
<summary>Sekai.UIPartsItemThumbnail · 1</summary>

- [`public void SetEnableLongPress(bool isEnable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsItemThumbnail.cs#L397)

</details>

<details>
<summary>Sekai.UIPartsMusicDifficultyPlayLevel · 5</summary>

- [`private void ApplyAppendNoPlusOffset(bool isPlus)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L11)
- [`private static string BuildPlayLevelText(CustomTextMesh levelText, float plusFontSize, int playLevel, bool isPlus, Nullable<float> plusSizeRate)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L59)
- [`private static float GetFirstDigitTop(CustomTextMesh levelText)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L108)
- [`private static void KeepDigitHeight(CustomTextMesh levelText, ref Nullable<float> baseMarginBottom, float plusFontSize, int playLevel, bool isPlus, Nullable<float> plusSizeRate)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L153)
- [`public void KeepDigitHeight()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L220)

</details>

<details>
<summary>Sekai.UIPartsSortOrder · 1</summary>

- [`public void SetEnabled(bool enabled)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsSortOrder.cs#L72)

</details>

<details>
<summary>Sekai.UIPartsToggleBase · 2</summary>

- [`public void Hide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsToggleBase.cs#L11)
- [`public void Show()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsToggleBase.cs#L75)

</details>

<details>
<summary>Sekai.UIPartsWorldBloomPairRewardCell · 6</summary>

- [`private static string GetChapterText(int chapterNo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsWorldBloomPairRewardCell.cs#L19)
- [`public void OnClickButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsWorldBloomPairRewardCell.cs#L56)
- [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsWorldBloomPairRewardCell.cs#L65)
- [`private void ReleaseHonor()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsWorldBloomPairRewardCell.cs#L70)
- [`public void Setup(int thresholdPoint, List<UserResource> resources, int leftChapterNo, int rightChapterNo, bool isCleared, Action<List<UserResource>> onClick)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsWorldBloomPairRewardCell.cs#L160)
- [`public UIPartsWorldBloomPairRewardCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsWorldBloomPairRewardCell.cs#L6)

</details>

<details>
<summary>Sekai.UIPartsZoomButton · 2</summary>

- [`public void SetOnClick(Action onClick)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsZoomButton.cs#L11)
- [`public UIPartsZoomButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsZoomButton.cs#L6)

</details>

<details>
<summary>Sekai.UserCardMemorializationMissionModel · 4</summary>

- [`public UserCardMemorializationMissionModel(UserCardMemorializationMission userData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationMissionModel.cs#L6)
- [`public UserCardMemorializationMissionModel(int memorializationMissionId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationMissionModel.cs#L12)
- [`public int get_MemorializationMissionId()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationMissionModel.cs#L28)
- [`public int get_Progress()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationMissionModel.cs#L37)

</details>

<details>
<summary>Sekai.UserCardMemorializationModel · 7</summary>

- [`public static UserCardMemorializationModel CreateModel(MasterCardMemorialization master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs#L28)
- [`public UserCardMemorializationModel DeepCopy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs#L53)
- [`public UserCardMemorializationModel(UserCardMemorialization userData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs#L6)
- [`public UserCardMemorializationModel(int cardMemorializationId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs#L12)
- [`public int get_CardMemorializationId()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs#L80)
- [`public bool get_IsAnimated()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs#L89)
- [`public bool get_IsMemorialized()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserCardMemorializationModel.cs#L97)

</details>

<details>
<summary>Sekai.UserDataManager · 13</summary>

- [`public UserCardMemorialization GetUserCardMemorialization(int cardMemorializationId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L4004)
- [`public IReadOnlyDictionary<int, UserCardMemorialization> GetUserCardMemorializationMap()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L4027)
- [`public UserCardMemorializationMission GetUserCardMemorializationMission(int memorializationMissionId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L4032)
- [`public IReadOnlyDictionary<int, UserCardMemorializationMission> GetUserCardMemorializationMissionMap()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L4055)
- [`public UserHomeCard GetUserHomeCard(int slotNo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L4454)
- [`public IReadOnlyList<UserHomeCard> GetUserHomeCards()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L4476)
- [`public UserPairEpisodeStatus GetUserPairEpisodeStatus(int id)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L4964)
- [`public void UpdatePairEpisodeStatus(UserPairEpisodeStatus[] updateData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L10766)
- [`private void UpdateUserCardMemorialization(UserCardMemorialization[] updateData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L11457)
- [`private void UpdateUserCardMemorializationMission(UserCardMemorializationMission[] updateData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L11488)
- [`private void UpdateUserHomeCard(UserHomeCard[] updateData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L11849)
- [`public ulong get_CardMemorializationVersion()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L12854)
- [`private void set_CardMemorializationVersion(ulong value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserDataManager.cs#L13658)

</details>

<details>
<summary>Sekai.UserPairEpisodeStatus · 5</summary>

- [`public UserPairEpisodeStatus()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserPairEpisodeStatus.cs#L6)
- [`public int get_EpisodeId()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserPairEpisodeStatus.cs#L11)
- [`public bool get_IsNotSkipped()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserPairEpisodeStatus.cs#L16)
- [`public EpisodeStatus get_Status()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserPairEpisodeStatus.cs#L21)
- [`public StoryType get_StoryType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserPairEpisodeStatus.cs#L31)

</details>

<details>
<summary>Sekai.UserProfileView · 3</summary>

- [`public UniTask DisposeMoviesAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserProfileView.cs#L11)
- [`public void PlayMemorialAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserProfileView.cs#L28)
- [`private UniTask PlayMemorialAnimationInternalAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserProfileView.cs#L68)

</details>

<details>
<summary>Sekai.Utility.ScreenUtility · 3</summary>

- [`private static bool IsHomeActive(ScreenLayerHome home)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Utility/ScreenUtility.cs#L6)
- [`private static bool IsHomeActiveOrWaitOver(ScreenLayerHome home, float deadline)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Utility/ScreenUtility.cs#L37)
- [`public static UniTask RunWhenHomeActiveAsync(ScreenLayerHome home, Action onHomeActive)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Utility/ScreenUtility.cs#L75)

</details>

<details>
<summary>Sekai.VirtualShopUtility · 1</summary>

- [`public static MasterVirtualBoothShop GetGoodsBoothShopInCurrentVirtualLive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs#L547)

</details>

<details>
<summary>Sekai.WhiteTransitionScope · 5</summary>

- [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WhiteTransitionScope.cs#L12)
- [`public static WhiteTransitionScope Enter(float duration)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WhiteTransitionScope.cs#L54)
- [`public UniTask ExitAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WhiteTransitionScope.cs#L110)
- [`public UniTask WaitWhiteOutAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WhiteTransitionScope.cs#L133)
- [`private WhiteTransitionScope(float duration)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WhiteTransitionScope.cs#L6)

</details>

<details>
<summary>Sekai.WorldBloomPairHonorRewardDialog.RewardCardData · 1</summary>

- [`public RewardCardData(int thresholdPoint, List<UserResource> resources, bool isCleared)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.RewardCardData.cs#L6)

</details>

<details>
<summary>Sekai.WorldBloomPairHonorRewardDialog · 11</summary>

- [`private static List<UserResource> CollectRewardResources(int resourceBoxId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L24)
- [`private void OnClickCell(List<UserResource> resources)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L75)
- [`private void OnCreateCell(ListViewItem item, int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L106)
- [`private static int ResolveGameCharacterUnitId(MasterGameCharacterUnitGroup pair, int gameCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L131)
- [`private void SelectTab(int tabIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L148)
- [`public void Setup(int eventId, int selfCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L280)
- [`private void SetupChapterPoint(CustomImage labelImage, CustomTextMesh labelText, CustomTextMesh pointText, int gameCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L353)
- [`private void SetupHeading(MasterGameCharacterUnitGroup pair)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L420)
- [`private static void SetupSdIcon(CustomImage icon, MasterGameCharacterUnitGroup pair, int gameCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L486)
- [`private void SetupTabs()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L549)
- [`public WorldBloomPairHonorRewardDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairHonorRewardDialog.cs#L6)

</details>

<details>
<summary>Sekai.WorldBloomPairUtility · 10</summary>

- [`public static IReadOnlyList<MasterWorldBloomPairPointReward> CollectPairPointRewards(int eventId, int gameCharacterUnitGroupId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L6)
- [`public static IReadOnlyList<MasterGameCharacterUnitGroup> CollectPairs(int eventId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L43)
- [`public static MasterGameCharacterUnitGroup FindPair(int eventId, int gameCharacterIdA, int gameCharacterIdB)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L104)
- [`public static MasterGameCharacterUnitGroup FindPairByHonorGroupId(int honorGroupId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L127)
- [`public static int GetChapterEventPoint(int eventId, int gameCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L195)
- [`public static int GetLeftCharacterId(int eventId, MasterGameCharacterUnitGroup pair)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L213)
- [`public static long GetPairEventPoint(int eventId, MasterGameCharacterUnitGroup pair)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L286)
- [`public static string GetPairName(MasterGameCharacterUnitGroup pair)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L339)
- [`public static bool IsPairEvent(int eventId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L398)
- [`public static bool TryResolveUnlockPairStory(MasterTopic topic, out MasterPairStoryEpisode episode, out string message)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WorldBloomPairUtility.cs#L415)

</details>


## Removed methods

<details>
<summary>Sekai.Mysekai.Timeline.NPCFixtureTimelineController · 2</summary>

- [`private void CaptureBeforeActionPositions()`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L390)
- [`private UniTask MoveToBeforePositionAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L1579)

</details>

<details>
<summary>Sekai.RankLive.Matching.FinalConfirmationView · 1</summary>

- [`public void Hide()`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/RankLive/Matching/FinalConfirmationView.cs#L11)

</details>

<details>
<summary>Sekai.RankLive.Matching.FixOpponentView.PlayerViewData · 2</summary>

- [`public PlayerViewData(RankLivePlayerInfoPayload playerInfo)`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/RankLive/Matching/FixOpponentView.PlayerViewData.cs#L6)
- [`public PlayerViewData(long userId, string userName, int cardId, bool isTrained, int rankId)`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/RankLive/Matching/FixOpponentView.PlayerViewData.cs#L11)

</details>

<details>
<summary>Sekai.RankUp.RankUpCommonTitle · 1</summary>

- [`private void Awake()`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/RankUp/RankUpCommonTitle.cs#L11)

</details>

<details>
<summary>Sekai.ScreenLayerCardDetail · 2</summary>

- [`private void OnFinishLoadAssetBundleIllustAfterTrainingSmall(AssetManager.BundleElement element)`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScreenLayerCardDetail.cs#L1140)
- [`private void OnFinishLoadAssetBundleIllustNormalSmall(AssetManager.BundleElement element)`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScreenLayerCardDetail.cs#L1199)

</details>

<details>
<summary>Sekai.ScreenLayerMultiLiveMatchingRoom · 1</summary>

- [`private void SetupShuffleScreen()`](https://github.com/middlered/sekay/blob/ea9b2138181c6ce5e801988c78efb4a88c7deed6/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L1975)

</details>

## Methods with over 20% body-summary change (1007)

| Type | Method | Unmatched / total lines | Change |
|---|---|---:|---:|
| [Sekai.AreaExpUnitExpElement](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaExpUnitExpElement.cs) | [`public AreaExpUnitExpElement()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaExpUnitExpElement.cs#L6) | 2/2 | 100.00% |
| [Sekai.AreaJewelElement](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaJewelElement.cs) | [`public AreaJewelElement()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaJewelElement.cs#L6) | 2/2 | 100.00% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`protected override void Start()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L2501) | 2/2 | 100.00% |
| [Sekai.AreaObjectDynamic](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectDynamic.cs) | [`protected override void Start()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectDynamic.cs#L43) | 2/2 | 100.00% |
| [Sekai.AreaObjectDynamic](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectDynamic.cs) | [`protected virtual void LateUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectDynamic.cs#L33) | 6/6 | 100.00% |
| [Sekai.AreaObjectStatic](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectStatic.cs) | [`protected override void Start()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectStatic.cs#L214) | 2/2 | 100.00% |
| [Sekai.AreaObjectWorldTree](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs) | [`protected override void Start()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs#L543) | 2/2 | 100.00% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs) | [`public void DownloadAssetBundle(string bundleName, bool showDLIndicator, Action<AssetManager.BundleElement> onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L1134) | 59/59 | 100.00% |
| [Sekai.BondsCharacterSelectCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BondsCharacterSelectCell.cs) | [`public BondsCharacterSelectCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BondsCharacterSelectCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.ChallengeLiveCharacterSelectCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveCharacterSelectCell.cs) | [`public ChallengeLiveCharacterSelectCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveCharacterSelectCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.ChallengeLiveCharacterSelectDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveCharacterSelectDialog.cs) | [`public ChallengeLiveCharacterSelectDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveCharacterSelectDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.ChallengeLivePlayDayRewardInfoDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLivePlayDayRewardInfoDialog.cs) | [`public ChallengeLivePlayDayRewardInfoDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLivePlayDayRewardInfoDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.ChallengeLiveRewardConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveRewardConfirmDialog.cs) | [`public ChallengeLiveRewardConfirmDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveRewardConfirmDialog.cs#L6) | 9/9 | 100.00% |
| [Sekai.CharaTicketExchangeConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharaTicketExchangeConfirmDialog.cs) | [`public CharaTicketExchangeConfirmDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharaTicketExchangeConfirmDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharaTicketItemFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharaTicketItemFilterDialog.cs) | [`public CharaTicketItemFilterDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharaTicketItemFilterDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterArchive.CostumeViewerPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CostumeViewerPage.cs) | [`public CostumeViewerPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CostumeViewerPage.cs#L6) | 9/9 | 100.00% |
| [Sekai.CharacterArchive.DummyPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/DummyPage.cs) | [`public DummyPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/DummyPage.cs#L6) | 9/9 | 100.00% |
| [Sekai.CharacterArchive.ScreenLayerCharacterArchive](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs) | [`public void SetActiveNoContentsMessage(bool isActive)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L764) | 5/5 | 100.00% |
| [Sekai.CharacterArchiveCharacterSelectCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveCharacterSelectCell.cs) | [`public CharacterArchiveCharacterSelectCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveCharacterSelectCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterCostumeFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterCostumeFilterDialog.cs) | [`public CharacterCostumeFilterDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterCostumeFilterDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterFilterDialog.cs) | [`public CharacterFilterDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterFilterDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterFilterEventStoryArchiveDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterFilterEventStoryArchiveDialog.cs) | [`public CharacterFilterEventStoryArchiveDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterFilterEventStoryArchiveDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterMissionDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterMissionDetailDialog.cs) | [`public CharacterMissionDetailDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterMissionDetailDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterMissionReceivedMissionDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterMissionReceivedMissionDialog.cs) | [`public CharacterMissionReceivedMissionDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterMissionReceivedMissionDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterRankCharacterSelectCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankCharacterSelectCell.cs) | [`public CharacterRankCharacterSelectCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankCharacterSelectCell.cs#L6) | 2/2 | 100.00% |
| [Sekai.CharacterRankExpRewardDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpRewardDialog.cs) | [`public CharacterRankExpRewardDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpRewardDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalMatchingRoom.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalMatchingRoom.cs#L1298) | 10/10 | 100.00% |
| [Sekai.CompleteReadExpRewardDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CompleteReadExpRewardDialog.cs) | [`protected override void Update()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CompleteReadExpRewardDialog.cs#L255) | 2/2 | 100.00% |
| [Sekai.ConsecutiveScenarioSkipDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ConsecutiveScenarioSkipDialog.cs) | [`public ConsecutiveScenarioSkipDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ConsecutiveScenarioSkipDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CopyProfileCardDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CopyProfileCardDialog.cs) | [`public CopyProfileCardDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CopyProfileCardDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.Core.Streaming.CommentTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs) | [`public override void OnGraphStop(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs#L56) | 21/21 | 100.00% |
| [Sekai.Core.Streaming.CommentTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs) | [`public override void OnPlayableDestroy(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs#L61) | 21/21 | 100.00% |
| [Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs) | [`public override void OnGraphStop(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs#L30) | 7/7 | 100.00% |
| [Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs) | [`public override void OnPlayableDestroy(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs#L35) | 7/7 | 100.00% |
| [Sekai.Core.VirtualLive.FinalState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/FinalState.cs) | [`public FinalState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/FinalState.cs#L6) | 2/2 | 100.00% |
| [Sekai.CostumeHairConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeHairConfirmDialog.cs) | [`public CostumeHairConfirmDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeHairConfirmDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CostumeShopDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopDetailDialog.cs) | [`public CostumeShopDetailDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopDetailDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CostumeShopFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopFilterDialog.cs) | [`public CostumeShopFilterDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopFilterDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CostumeShopResultDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopResultDialog.cs) | [`public CostumeShopResultDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopResultDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CostumeShopWearDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopWearDialog.cs) | [`public CostumeShopWearDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeShopWearDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CrystalUnitPriceDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CrystalUnitPriceDialog.cs) | [`public CrystalUnitPriceDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CrystalUnitPriceDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CustomProfile.CustomProfileSelectGeneralSubWindow](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectGeneralSubWindow.cs) | [`public CustomProfileSelectGeneralSubWindow()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectGeneralSubWindow.cs#L6) | 9/9 | 100.00% |
| [Sekai.CustomProfile.DeckContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs) | [`public override void Release()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs#L62) | 2/2 | 100.00% |
| [Sekai.CustomProfile.TotalPowerContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/TotalPowerContentView.cs) | [`public TotalPowerContentView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/TotalPowerContentView.cs#L6) | 2/2 | 100.00% |
| [Sekai.CustomProfile.TwitterContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/TwitterContentView.cs) | [`public TwitterContentView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/TwitterContentView.cs#L6) | 2/2 | 100.00% |
| [Sekai.CustomProfileCheckSaveDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileCheckSaveDialog.cs) | [`protected override void OnClickOK()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileCheckSaveDialog.cs#L36) | 3/3 | 100.00% |
| [Sekai.CustomProfileCheckSaveDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileCheckSaveDialog.cs) | [`public CustomProfileCheckSaveDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfileCheckSaveDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.CustomRoomRuleSettingCheckDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomRoomRuleSettingCheckDialog.cs) | [`public CustomRoomRuleSettingCheckDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomRoomRuleSettingCheckDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.DanceFormationDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DanceFormationDialog.cs) | [`protected override void OnClickOK()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DanceFormationDialog.cs#L177) | 3/3 | 100.00% |
| [Sekai.DanceFormationDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DanceFormationDialog.cs) | [`public DanceFormationDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DanceFormationDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.DeckEditBonusDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditBonusDetailDialog.cs) | [`public DeckEditBonusDetailDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditBonusDetailDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.DefaultMusicSelectDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DefaultMusicSelectDialog.cs) | [`public DefaultMusicSelectDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DefaultMusicSelectDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.DeleteBookMarkDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeleteBookMarkDialog.cs) | [`public DeleteBookMarkDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeleteBookMarkDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.DoubleSkillInfoDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DoubleSkillInfoDialog.cs) | [`public DoubleSkillInfoDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DoubleSkillInfoDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.DownloadConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DownloadConfirmDialog.cs) | [`public DownloadConfirmDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DownloadConfirmDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.MCTimeline.StageObjectClip](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MCTimeline/StageObjectClip.cs) | [`public StageObjectClip()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MCTimeline/StageObjectClip.cs#L6) | 2/2 | 100.00% |
| [Sekai.Menu.InventoryStreamingLiveItemView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Menu/InventoryStreamingLiveItemView.cs) | [`public InventoryStreamingLiveItemView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Menu/InventoryStreamingLiveItemView.cs#L6) | 8/8 | 100.00% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs) | [`public MusicVideoListContent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs#L6) | 2/2 | 100.00% |
| [Sekai.Mysekai.CutSceneLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CutSceneLowerState.cs) | [`public CutSceneLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CutSceneLowerState.cs#L6) | 5/5 | 100.00% |
| [Sekai.Mysekai.EntrySiteLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/EntrySiteLowerState.cs) | [`public EntrySiteLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/EntrySiteLowerState.cs#L6) | 5/5 | 100.00% |
| [Sekai.Mysekai.EntryStandbyLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/EntryStandbyLowerState.cs) | [`public EntryStandbyLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/EntryStandbyLowerState.cs#L6) | 5/5 | 100.00% |
| [Sekai.Mysekai.GreetingLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/GreetingLowerState.cs) | [`public GreetingLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/GreetingLowerState.cs#L6) | 5/5 | 100.00% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`public void OnDissolution()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs#L42) | 11/11 | 100.00% |
| [Sekai.Result.RankLiveBattleResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/RankLiveBattleResult.cs) | [`public RankLiveBattleResult()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/RankLiveBattleResult.cs#L6) | 2/2 | 100.00% |
| [Sekai.RoomIDCopyCompleteSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RoomIDCopyCompleteSubWindowDialog.cs) | [`public RoomIDCopyCompleteSubWindowDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RoomIDCopyCompleteSubWindowDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerAreaShop](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShop.cs) | [`public ScreenLayerAreaShop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShop.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerAreaShopBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShopBase.cs) | [`public ScreenLayerAreaShopBase()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShopBase.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerAreaShopBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShopBase.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShopBase.cs#L127) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L110) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L157) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`public ScreenLayerCharacterArchiveCharacterSelect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L330) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L412) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`public ScreenLayerCharacterRankCharacterSelect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L133) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`protected override void OnScreenStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L158) | 2/2 | 100.00% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`public ScreenLayerCostumeShopCharacterSelect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`public ScreenLayerDeckEdit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L6) | 2/2 | 100.00% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void CancelChangeUIScreen()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L23) | 7/7 | 100.00% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`protected override void OnEventSetDeck()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L1035) | 7/7 | 100.00% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4683) | 9/9 | 100.00% |
| [Sekai.ScreenLayerLiveLoading](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveLoading.cs) | [`public ScreenLayerLiveLoading()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveLoading.cs#L15) | 2/2 | 100.00% |
| [Sekai.ScreenLayerMultiLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs#L3073) | 10/10 | 100.00% |
| [Sekai.ScreenLayerPlayerFrameSetting](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSetting.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSetting.cs#L81) | 30/30 | 100.00% |
| [Sekai.ScreenLayerPlayerProfile](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerProfile.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerProfile.cs#L521) | 10/10 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeItemSelect.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeItemSelect.cs#L491) | 9/9 | 100.00% |
| [Sekai.ScreenLayerPracticeItemSelectBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeItemSelectBase.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeItemSelectBase.cs#L833) | 9/9 | 100.00% |
| [Sekai.SerialCodeCopyCompleteSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SerialCodeCopyCompleteSubWindowDialog.cs) | [`public SerialCodeCopyCompleteSubWindowDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SerialCodeCopyCompleteSubWindowDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.DeckEditDataService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/DeckEditDataService.cs) | [`public DeckEditDataService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/DeckEditDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.DeleteCustomMusicScoreBookmarkService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/DeleteCustomMusicScoreBookmarkService.cs) | [`public DeleteCustomMusicScoreBookmarkService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/DeleteCustomMusicScoreBookmarkService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.EventBreakTimeDataService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/EventBreakTimeDataService.cs) | [`public EventBreakTimeDataService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/EventBreakTimeDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.EventRankingRewardConditionService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/EventRankingRewardConditionService.cs) | [`public EventRankingRewardConditionService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/EventRankingRewardConditionService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.GachaItemExchangeDataService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GachaItemExchangeDataService.cs) | [`public GachaItemExchangeDataService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GachaItemExchangeDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.HomeBannerService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HomeBannerService.cs) | [`public HomeBannerService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HomeBannerService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.HonorMissionDataService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HonorMissionDataService.cs) | [`public HonorMissionDataService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/HonorMissionDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MaterialExchangeDataService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MaterialExchangeDataService.cs) | [`public MaterialExchangeDataService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MaterialExchangeDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MultiLiveDataService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MultiLiveDataService.cs) | [`public MultiLiveDataService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MultiLiveDataService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MusicScoreSaveDraftGetService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MusicScoreSaveDraftGetService.cs) | [`public MusicScoreSaveDraftGetService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MusicScoreSaveDraftGetService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MysekaiBirthdayPartyDeliveryService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiBirthdayPartyDeliveryService.cs) | [`public MysekaiBirthdayPartyDeliveryService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiBirthdayPartyDeliveryService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MysekaiBirthdayPartyGatherService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiBirthdayPartyGatherService.cs) | [`public MysekaiBirthdayPartyGatherService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiBirthdayPartyGatherService.cs#L6) | 2/2 | 100.00% |
| [Sekai.Service.MysekaiSystemFixtureActionService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiSystemFixtureActionService.cs) | [`public MysekaiSystemFixtureActionService()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiSystemFixtureActionService.cs#L6) | 2/2 | 100.00% |
| [Sekai.StampShopResultSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StampShopResultSubWindowDialog.cs) | [`public StampShopResultSubWindowDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StampShopResultSubWindowDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.StartAppWaitingDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StartAppWaitingDialog.cs) | [`public StartAppWaitingDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StartAppWaitingDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.StoryUnlockDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryUnlockDialog.cs) | [`public StoryUnlockDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryUnlockDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.SuperVirtualLive.LiveMultiplayController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs) | [`protected override void Awake()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs#L20) | 9/9 | 100.00% |
| [Sekai.SuperVirtualLive.LiveMultiplayController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs) | [`public LiveMultiplayController()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs#L6) | 9/9 | 100.00% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`protected override void OnRoomPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L568) | 9/9 | 100.00% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`protected override void OnRoomSyncComplete()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L582) | 3/3 | 100.00% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`protected override void OnRoomSyncError()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L588) | 2/2 | 100.00% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`public LiveRoomBase()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L6) | 11/11 | 100.00% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnRoomPropertyChanged(HashSet<string> changeProps)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L267) | 9/9 | 100.00% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`public LobbyRoomBase()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L6) | 11/11 | 100.00% |
| [Sekai.TournamentMusicScoreDetailSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TournamentMusicScoreDetailSubWindowDialog.cs) | [`public TournamentMusicScoreDetailSubWindowDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TournamentMusicScoreDetailSubWindowDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.TutorialFilterStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TutorialFilterStudio.cs) | [`public TutorialFilterStudio()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TutorialFilterStudio.cs#L6) | 2/2 | 100.00% |
| [Sekai.UI.UIPartsReleaseConditionsBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsReleaseConditionsBalloon.cs) | [`public UIPartsReleaseConditionsBalloon()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsReleaseConditionsBalloon.cs#L6) | 2/2 | 100.00% |
| [Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs) | [`public UIMovieRenderTexture()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L6) | 2/2 | 100.00% |
| [Sekai.VirtualLiveMatchingSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveMatchingSubWindowDialog.cs) | [`public VirtualLiveMatchingSubWindowDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveMatchingSubWindowDialog.cs#L6) | 2/2 | 100.00% |
| [Sekai.WaitingRoomCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WaitingRoomCardList.cs) | [`public WaitingRoomCardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/WaitingRoomCardList.cs#L6) | 11/11 | 100.00% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs#L129) | 25/27 | 92.59% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void SetupVolume(float master, float bgm, float se, float voice)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2850) | 45/49 | 91.84% |
| [Sekai.MasterGameCharacterUnitModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterGameCharacterUnitModel.cs) | [`public MasterGameCharacterUnitModel(MasterGameCharacterUnit master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterGameCharacterUnitModel.cs#L6) | 66/72 | 91.67% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`private MasterVirtualLiveCheerMessage GetMasterFromQuantity(int quantity, CheerMessageResourceType resourceType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L251) | 55/61 | 90.16% |
| [Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs) | [`public void Setup(PlayableDirector director, SekaiManaTrack[] manaTracks)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L347) | 53/59 | 89.83% |
| [Sekai.Core.Streaming.CommentTargetClip](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs) | [`public CommentTargetClip()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetClip.cs#L6) | 16/18 | 88.89% |
| [Sekai.Core.Streaming.VirtualItemTargetClip](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs) | [`public VirtualItemTargetClip()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetClip.cs#L6) | 16/18 | 88.89% |
| [Sekai.CharacterArchiveVoicePlayDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveVoicePlayDialog.cs) | [`protected override void CloseProcess()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchiveVoicePlayDialog.cs#L11) | 31/35 | 88.57% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void SetBGMVolume(float volume)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2691) | 31/35 | 88.57% |
| [Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs) | [`private void ResetTweetExpression()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs#L935) | 15/17 | 88.24% |
| [Sekai.CustomProfile.ScreenLayerCustomProfileViewer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L673) | 184/210 | 87.62% |
| [Sekai.RankLive.Matching.ScreenLayerRankLiveMatching](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs#L401) | 69/79 | 87.34% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`public int InitCategoryDownloadInfo(List<string> categoryNames, List<string> bundleNames)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L2794) | 665/765 | 86.93% |
| [Sekai.Core.Streaming.StageManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs) | [`public void UnloadUnusedAssets(bool isUnloadAssets = true, bool isGcCollect = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs#L3056) | 35/41 | 85.37% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs#L51) | 11/13 | 84.62% |
| [Sekai.AnotherVocalArchiveLockSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AnotherVocalArchiveLockSubWindowDialog.cs) | [`private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AnotherVocalArchiveLockSubWindowDialog.cs#L111) | 43/51 | 84.31% |
| [Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileCardEditor.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileCardEditor.cs#L3048) | 53/63 | 84.13% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`public bool get_ExistsViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L575) | 20/24 | 83.33% |
| [Sekai.DeckListEditController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckListEditController.cs) | [`public void MoveNextSupportDeck()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckListEditController.cs#L727) | 10/12 | 83.33% |
| [Sekai.DeckListEditController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckListEditController.cs) | [`public void MovePrevSupportDeck()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckListEditController.cs#L736) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void OnResumeForDetail()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L473) | 20/24 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs) | [`private void OnBookMarkButtonClicked(string id, bool isBookmarked)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs#L63) | 10/12 | 83.33% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreListSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs) | [`private void OnMusicScoreReviewed(string id)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreListSelectContent.cs#L156) | 10/12 | 83.33% |
| [Sekai.RankLive.Matching.FinalConfirmationView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs) | [`public void set_InteractableOpenStampButton(bool value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L449) | 20/24 | 83.33% |
| [Sekai.ScreenLayerAdRewardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAdRewardList.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAdRewardList.cs#L55) | 10/12 | 83.33% |
| [Sekai.ScreenLayerAreaShop](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShop.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerAreaShop.cs#L151) | 10/12 | 83.33% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`public int InitBundleListDownloadInfo(List<string> bundleNames, Action onAssetBundleError)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L2703) | 289/347 | 83.29% |
| [Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs) | [`public void SetClips(TimelineClip[] clips)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs#L292) | 98/118 | 83.05% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void UpdateView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1901) | 48/58 | 82.76% |
| [Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/ScreenLayerSuperVirtualLiveLobbyHeader.cs) | [`private bool IsShowPrivateRoomContent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/ScreenLayerSuperVirtualLiveLobbyHeader.cs#L198) | 85/103 | 82.52% |
| [Sekai.Core.Streaming.CharacterManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs) | [`private CharacterManager.SpawnCharacterData InternalSpawnCharacter(int characterIndex, StreamingLiveData.CharacterCostumeData costumeData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs#L649) | 75/91 | 82.42% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`protected override void PreExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L1037) | 214/260 | 82.31% |
| [Sekai.Core.Streaming.MobAvatarManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/MobAvatarManager.cs) | [`public MobAvatar GetRandomNonStampMobAvatar()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/MobAvatarManager.cs#L348) | 82/100 | 82.00% |
| [Sekai.AreaObjectStatic](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectStatic.cs) | [`private void UpdateDrawOrder()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectStatic.cs#L224) | 18/22 | 81.82% |
| [Sekai.AreaObjectWorldTree](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs) | [`private void UpdateDrawOrder()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs#L553) | 18/22 | 81.82% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void UpdateStageLightIntensity(float intensity)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1600) | 18/22 | 81.82% |
| [Sekai.DeckEditCardSelectCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectCardList.cs) | [`public DeckEditCardSelectCardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectCardList.cs#L6) | 9/11 | 81.82% |
| [Sekai.GrowthCardSelectCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs) | [`public GrowthCardSelectCardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs#L6) | 9/11 | 81.82% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs#L62) | 18/22 | 81.82% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L22) | 9/11 | 81.82% |
| [Sekai.Streaming.DistributeReplayRecorder](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs) | [`private void SaveFrameThread()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L343) | 153/187 | 81.82% |
| [Sekai.SuperVirtualLive.LiveMultiplayControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs) | [`public void ExecuteCheerPointAPI(bool isForce = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs#L142) | 45/55 | 81.82% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`public bool FinishVirtualLive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L98) | 26/32 | 81.25% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void SetVolumeSEPlayer(float volume, float masterVolume)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2825) | 17/21 | 80.95% |
| [Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/ScreenLayerSuperVirtualLiveLobbyHeader.cs) | [`private bool get_IsCheerfulCarnivalAnnounceButtonVisible()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/ScreenLayerSuperVirtualLiveLobbyHeader.cs#L1153) | 57/71 | 80.28% |
| [Sekai.CustomProfile.ScreenLayerCustomProfileViewer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs) | [`protected override void OnExitStart()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L393) | 8/10 | 80.00% |
| [Sekai.ScreenLayerPlayerFrameColorSetting](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameColorSetting.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameColorSetting.cs#L114) | 8/10 | 80.00% |
| [Sekai.ScreenLayerPlayerFrameSetting](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSetting.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPlayerFrameSetting.cs#L52) | 8/10 | 80.00% |
| [Sekai.SuperVirtualLive.LivePlayerController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LivePlayerController.cs) | [`public LivePlayerController(SuperVirtualLiveBaseController controller)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LivePlayerController.cs#L6) | 8/10 | 80.00% |
| [Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/ZoomScaleInputView.cs) | [`private float ConvertDisplayValueToScale(int displayValue)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/ZoomScaleInputView.cs#L23) | 39/49 | 79.59% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnSwitchMasterClient(Player masterClient)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L301) | 23/29 | 79.31% |
| [Sekai.Core.Streaming.CommentTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs) | [`public void SetClips(TimelineClip[] clips)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs#L291) | 75/95 | 78.95% |
| [Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs) | [`public override void OnGraphStop(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L148) | 67/85 | 78.82% |
| [Sekai.MusicScoreMaker.OutGame.Load.Content.AutoSaveMusicScoreListSelectContentForLoad](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Load/Content/AutoSaveMusicScoreListSelectContentForLoad.cs) | [`private void OnSelectedSlotCell(int slotNumber)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Load/Content/AutoSaveMusicScoreListSelectContentForLoad.cs#L162) | 22/28 | 78.57% |
| [Sekai.RankLive.Matching.FindOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs) | [`public void OnDisconnected(MatchMakeDefine.DisconnectReason reason)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs#L100) | 22/28 | 78.57% |
| [Sekai.CustomProfile.ScreenLayerCustomProfileViewer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs) | [`public ScreenLayerCustomProfileViewer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileViewer.cs#L6) | 7/9 | 77.78% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ForceUpdateAfterEditReactionObjective()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L2952) | 14/18 | 77.78% |
| [Sekai.RankLive.Matching.MatchingView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingView.cs) | [`public void HideFinalConfirmationView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingView.cs#L171) | 14/18 | 77.78% |
| [Sekai.RankLive.Matching.MatchingView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingView.cs) | [`public void HideFixOpponentView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingView.cs#L202) | 14/18 | 77.78% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`public ScreenLayerCardDetail()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L6) | 7/9 | 77.78% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void OnEventSetDeck()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L535) | 34/44 | 77.27% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`public void OnClickIllustChange()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L997) | 40/52 | 76.92% |
| [Sekai.AudienceRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AudienceRenderStudio.cs) | [`public AudienceRenderStudio()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AudienceRenderStudio.cs#L6) | 13/17 | 76.47% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private UnitType Sekai.CharacterArchive.Voice.IVoicePageController.get_CurrentFilterUnitType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L480) | 13/17 | 76.47% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`public CharacterModelRenderStudio()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L6) | 13/17 | 76.47% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected override void OnPush(uint ver, uint cmd, byte[] payload, bool reliable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L3362) | 304/398 | 76.38% |
| [Sekai.CharacterArchive.Voice.OneWord.CharacterArchiveVoicePageOneWordCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/CharacterArchiveVoicePageOneWordCell.cs) | [`public void SetViewData(VoicePageOneWordCellViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/CharacterArchiveVoicePageOneWordCell.cs#L47) | 32/42 | 76.19% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`public StreamingLiveMessageBalloon GetUsableBalloon(MasterVirtualLiveCheerMessage master, int quantity, bool isMine)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L375) | 101/133 | 75.94% |
| [Sekai.StoryViewUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs) | [`public static int GetCompleteEventStoryCount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs#L550) | 149/197 | 75.63% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`protected override void LateUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L1649) | 6/8 | 75.00% |
| [Sekai.Mysekai.SubCommunicationLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubCommunicationLowerState.cs) | [`protected override void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubCommunicationLowerState.cs#L11) | 18/24 | 75.00% |
| [Sekai.ScreenLayerStorySelectBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerStorySelectBase.cs) | [`private StoryType SelectTypeToStoryType(ScreenLayerStorySelect.StorySelectType storySelectType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerStorySelectBase.cs#L693) | 6/8 | 75.00% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`public override LiveRoomBase get_MultiplayRoomBase()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L1794) | 12/16 | 75.00% |
| [Sekai.ScreenLayerLiveResultBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveResultBase.cs) | [`protected virtual void OnProgressEvent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveResultBase.cs#L792) | 35/47 | 74.47% |
| [Sekai.Core.Streaming.CharacterLoaderSekai](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterLoaderSekai.cs) | [`public override CharacterModel CreateCharacterModel(int formationId, CharacterModelPartsGroup partsGroup, StreamingLiveData.CharacterCostumeData costumeData, Transform parent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterLoaderSekai.cs#L146) | 604/812 | 74.38% |
| [Sekai.CustomProfile.CustomProfileUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs) | [`public static CardMemberContentViewBase InstantiateCardMemberContent(GenerateCardMemberData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L3954) | 29/39 | 74.36% |
| [Sekai.ScreenLayerCharacterArchiveCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterArchiveCharacterSelect.cs#L162) | 29/39 | 74.36% |
| [Sekai.ScreenLayerCostumeShopCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCostumeShopCharacterSelect.cs#L163) | 29/39 | 74.36% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static LiveScheduleStatus GetLiveScheduleStatus(long startAt, long endAt)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L1510) | 92/124 | 74.19% |
| [Sekai.SuperVirtualLive.LobbyControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyControllerBase.cs) | [`protected void SendLog(VirtualLiveLogAccessType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyControllerBase.cs#L1013) | 57/77 | 74.03% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ForceUpdateObjective()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs#L127) | 17/23 | 73.91% |
| [Sekai.UI.Dialog.DebugEventScenarioPlayerDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs) | [`private void RefreshEpisodesDropDown(List<IMasterStoryEpisode> master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs#L122) | 106/144 | 73.61% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private void OnClickReady()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L864) | 50/68 | 73.53% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`private void UpdateMainPlanWatchdog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L486) | 50/68 | 73.53% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L8038) | 11/15 | 73.33% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`protected void SaveConnectData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L569) | 252/344 | 73.26% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveHeadOptionalColorTextureName(string oprionalBundleName, string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2589) | 93/127 | 73.23% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveHeadOptionalModelName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2659) | 93/127 | 73.23% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static TimeSpan GetUntilLiveTimeSpan(MasterVirtualLiveBeginnerSchedule schedule)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L2618) | 38/52 | 73.08% |
| [Sekai.CustomProfile.DeckContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs) | [`public override void Setup(GetAnotherProfileResponse source)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/DeckContentView.cs#L67) | 65/89 | 73.03% |
| [Sekai.UIPartsCardThumbnail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs) | [`public void SetWaitingRoomResourceDisplay(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs#L422) | 75/103 | 72.82% |
| [Sekai.ScreenLayerOtherProfileBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerOtherProfileBase.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerOtherProfileBase.cs#L1007) | 26/36 | 72.22% |
| [Sekai.SuperVirtualLive.LiveMultiplayControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs) | [`public void ExecuteCheerMessageAPI(VirtualLiveCurrencyType currencyType, int messageId, int quantity, Action onSuccess, Action onFailed, string requestId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs#L112) | 26/36 | 72.22% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L766) | 5/7 | 71.43% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs) | [`protected override void OnExitScene()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs#L56) | 10/14 | 71.43% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void UpdateFade()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1009) | 35/49 | 71.43% |
| [Sekai.Mysekai.CommonFixtureTweetLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonFixtureTweetLowerState.cs) | [`public CommonFixtureTweetLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk preLotteriedTalk)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonFixtureTweetLowerState.cs#L6) | 5/7 | 71.43% |
| [Sekai.Mysekai.GeneralTalkLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/GeneralTalkLowerState.cs) | [`public GeneralTalkLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk preLotteriedTalk)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/GeneralTalkLowerState.cs#L6) | 5/7 | 71.43% |
| [Sekai.Mysekai.IdleLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/IdleLowerState.cs) | [`public IdleLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, float idleDuration)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/IdleLowerState.cs#L13) | 5/7 | 71.43% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`private bool IsMainOnSharedPlan(NPCAvatarPresenter main)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L244) | 40/56 | 71.43% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`private void FinishArrival()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L50) | 10/14 | 71.43% |
| [Sekai.ScreenLayerChallengeLiveFinalConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs#L1211) | 40/56 | 71.43% |
| [Sekai.ScreenLayerFreeLiveMusicSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveMusicSelect.cs) | [`private void SwitchViewMode(ScreenLayerFreeLiveMusicSelect.Mode mode, MusicDifficulty musicDifficulty = (MusicDifficulty)5, bool forceUpdate = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveMusicSelect.cs#L1683) | 60/84 | 71.43% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L1653) | 10/14 | 71.43% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void FadeStopSE(float fadeTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L255) | 10/14 | 71.43% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void StopEnvironmentSE(float fadeTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2954) | 10/14 | 71.43% |
| [Sekai.RankLive.Matching.FinalConfirmationState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs) | [`private void OnReceiveRoomResponse(ResponseStatus status, Response<MatchingRoomStatusDefine.MessageId> response)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs#L1056) | 109/153 | 71.24% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static MasterVirtualLiveSchedule GetAdmissibleSchedule(MasterVirtualLive master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L483) | 44/62 | 70.97% |
| [Sekai.Core.Streaming.CharacterManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs) | [`private CharacterManager.SpawnCharacterData StreamingCharacterSetup(int characterIndex, StreamingLiveData.CharacterCostumeData costumeData, CharacterModel characterModel)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs#L1429) | 282/398 | 70.85% |
| [Sekai.UIPartsHonorImage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsHonorImage.cs) | [`private void SetupLevelView(MasterHonor masterHonor, string honorType, HonorSlot slotType, AssetBundleLoader assetBundleLoader, bool emitEffect)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsHonorImage.cs#L431) | 165/233 | 70.82% |
| [Sekai.ScreenLayerCharacterRankCharacterSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs) | [`protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankCharacterSelect.cs#L417) | 29/41 | 70.73% |
| [Sekai.StoryUnlockDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryUnlockDialog.cs) | [`private void OnDownloadFinish(AssetManager.BundleElement el)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryUnlockDialog.cs#L11) | 29/41 | 70.73% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`private void TweenZoom(bool isZoomIn, TweenCallback onComplete)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3057) | 115/163 | 70.55% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`private void OnRejoinCompleted()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L821) | 38/54 | 70.37% |
| [Sekai.UI.UIPartsReleaseConditionsBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsReleaseConditionsBalloon.cs) | [`public void Setup(UIPartsReleaseConditionsBalloon.ViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsReleaseConditionsBalloon.cs#L70) | 19/27 | 70.37% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L2004) | 56/80 | 70.00% |
| [Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs) | [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs#L40) | 232/334 | 69.46% |
| [Sekai.AreaObjectWorldTree](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs) | [`protected override void OnClickObject()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs#L413) | 9/13 | 69.23% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`public IEnumerator LoadAssetBundleAsync(string bundleName, Action<AssetBundleResource> onFinished, uint readBufferSize = 65536)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L3439) | 9/13 | 69.23% |
| [Sekai.Core.Streaming.StageManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs) | [`private void OnStop(Action onStop)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs#L1309) | 9/13 | 69.23% |
| [Sekai.GachaHeaderExtension](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaHeaderExtension.cs) | [`public void StopGachaBonusItemSingleGaugeAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaHeaderExtension.cs#L825) | 9/13 | 69.23% |
| [Sekai.GachaHeaderExtension](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaHeaderExtension.cs) | [`public void StopGachaBonusItemSingleShortGaugeAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaHeaderExtension.cs#L840) | 9/13 | 69.23% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs#L358) | 9/13 | 69.23% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs) | [`protected override void CreateItemDataList(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs#L58) | 18/26 | 69.23% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`private void UpdateRotating()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L630) | 18/26 | 69.23% |
| [Sekai.Mysekai.TutorialWaitLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/TutorialWaitLowerState.cs) | [`protected override void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/TutorialWaitLowerState.cs#L18) | 18/26 | 69.23% |
| [Sekai.PlayListWorldCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldCell.cs) | [`public bool get_IsPlayingReleaseAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldCell.cs#L1049) | 9/13 | 69.23% |
| [Sekai.UI.Dialog.DebugEventScenarioPlayerDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs) | [`private void SetSelectedScenario()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs#L350) | 57/83 | 68.67% |
| [Sekai.BaseMusicSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BaseMusicSelectContent.cs) | [`protected void OnExecuteSnapEnd()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BaseMusicSelectContent.cs#L106) | 39/57 | 68.42% |
| [Sekai.SuperVirtualLive.LobbyPlayerHUD](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerHUD.cs) | [`public void Destroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerHUD.cs#L11) | 34/50 | 68.00% |
| [Sekai.UIPartsImageSelectorCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsImageSelectorCell.cs) | [`public UIPartsImageSelectorCell()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsImageSelectorCell.cs#L29) | 17/25 | 68.00% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveCharacterColorTextureName(MasterGameCharacter character, string bodyBundleName, string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2338) | 97/143 | 67.83% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void ForceExecuteNoneTalkFixtureActionObjective(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L2496) | 21/31 | 67.74% |
| [Sekai.SuperVirtualLive.LiveMultiplayController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs) | [`protected override void Update()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs#L458) | 63/93 | 67.74% |
| [Sekai.CustomProfile.CustomProfileUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs) | [`public static List<SelectableMemberCard> GetSelectableUserCards(CardRarityFilterType[] filterRarities, List<int> filterCharacterIds, CustomProfileUtility.SortType sortType, SortOrderBy order, CardList.FilterIllustVariant[] filterIllustVariants)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileUtility.cs#L3184) | 212/314 | 67.52% |
| [Sekai.Result.ScreenLayerChallengeLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerChallengeLiveResult.cs) | [`public void OnEventResultEnd()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerChallengeLiveResult.cs#L104) | 29/43 | 67.44% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static TimeSpan GetUntilLiveTimeSpan(MasterVirtualLiveSchedule schedule)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L2644) | 29/43 | 67.44% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L582) | 33/49 | 67.35% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ApplyReceivedAITalkData(NPCAvatarAITalkData talkData, int tweetId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L158) | 37/55 | 67.27% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`protected override void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L284) | 122/182 | 67.03% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs) | [`private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L2812) | 65/97 | 67.01% |
| [Sekai.RankLive.Matching.FindOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs#L314) | 142/212 | 66.98% |
| [Sekai.DeckEditCardSelector](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelector.cs) | [`private void OnUpdateUserCard()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelector.cs#L130) | 267/399 | 66.92% |
| [Sekai.CardListFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs) | [`private void SetupView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs#L2021) | 12/18 | 66.67% |
| [Sekai.CharacterArchive.Mysekai.MysekaiState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/MysekaiState.cs) | [`private void SaveTalkData(CharacterArchiveMysekaiCharacterTalkDataCache talkDataCache, int pageCharacterId, IReadOnlyList<CharacterArchiveMysekaiCharacterTalkData> talkDataList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/MysekaiState.cs#L1563) | 20/30 | 66.67% |
| [Sekai.Common1ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs) | [`public void Initialize(string messageBodyKey, string okButtonLabelKey, Action onClickOK, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs#L128) | 4/6 | 66.67% |
| [Sekai.Common2ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common2ButtonDialog.cs) | [`public virtual void Initialize(string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, Action onClickOK, Action onClickCancel, DialogSize dialogSize = (DialogSize)3, bool allowCloseExternal = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common2ButtonDialog.cs#L129) | 4/6 | 66.67% |
| [Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs) | [`public MusicScoreMakerSearchConfig.CategoryInfo[] GetCategoryInfoArray()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs#L32) | 8/12 | 66.67% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void UpdateNpcAvatarFixtureTimelineData(string fixtureAssetBundleName, string fixtureTimelineAssetName, MysekaiUniqueID fixtureUniqueId, int characterUnitId, bool isImmediately, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L11727) | 8/12 | 66.67% |
| [Sekai.StoryFavorite.ScreenLayerAddStoryFavorite](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs) | [`private void UpdateButtons()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs#L1214) | 16/24 | 66.67% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`protected override void OnNetworkObjectDestroy(NetworkObject nobj)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L494) | 4/6 | 66.67% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`protected override void OnNetworkObjectInstantiated(NetworkObject nobj, GameObject go)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L503) | 4/6 | 66.67% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnNetworkObjectDestroy(NetworkObject nobj)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L224) | 4/6 | 66.67% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnNetworkObjectInstantiated(NetworkObject nobj, GameObject go)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L233) | 4/6 | 66.67% |
| [Sekai.VirtualLiveSettingSkinPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveSettingSkinPage.cs) | [`public override string GetName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveSettingSkinPage.cs#L424) | 12/18 | 66.67% |
| [Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/ZoomScaleInputView.cs) | [`private void UpdateZoomButtonsState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/ZoomScaleInputView.cs#L503) | 108/164 | 65.85% |
| [Sekai.Mysekai.NPCAvatarChangeSiteController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarChangeSiteController.cs) | [`private static void MoveNPC(NPCAvatarChangeSiteData moveCharacterDataList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarChangeSiteController.cs#L916) | 23/35 | 65.71% |
| [Sekai.Mysekai.ChangeSiteUpperState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ChangeSiteUpperState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ChangeSiteUpperState.cs#L116) | 42/64 | 65.62% |
| [Sekai.Mysekai.MoveToNPCUpperState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToNPCUpperState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToNPCUpperState.cs#L92) | 42/64 | 65.62% |
| [Sekai.Mysekai.MoveToPlayerUpperState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToPlayerUpperState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToPlayerUpperState.cs#L109) | 42/64 | 65.62% |
| [Sekai.Mysekai.RandomWalkUpperState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/RandomWalkUpperState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/RandomWalkUpperState.cs#L174) | 42/64 | 65.62% |
| [Sekai.SuperVirtualLive.PlayerView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs) | [`public void UpdateFloat()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs#L1892) | 148/226 | 65.49% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs) | [`private void OnFxStartFadeOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs#L139) | 15/23 | 65.22% |
| [Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs) | [`private void SetSelectNote(MusicScoreNoteBase[] eventDataSelectedNotes)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs#L498) | 236/364 | 64.84% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs) | [`private void LeaveRoom(Action onLeaved)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs#L219) | 33/51 | 64.71% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1442) | 11/17 | 64.71% |
| [Sekai.ScreenLayerMusicVideoConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L947) | 206/320 | 64.38% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`protected override void OnUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L421) | 18/28 | 64.29% |
| [Sekai.SuperVirtualLive.PlayerView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs) | [`public void UpdateSlide()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs#L2574) | 50/78 | 64.10% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs) | [`private void OnSuccessSlaveLiveStartApi(SlaveRankLiveStartResponse response)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs#L1143) | 32/50 | 64.00% |
| [Sekai.VirtualShopUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs) | [`public static MasterVirtualBoothShop GetBoothShopInCurrentVirtualLive(VirtualBoothShopType target)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs#L140) | 96/150 | 64.00% |
| [Sekai.ScenarioUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioUtility.cs) | [`public static ScenarioUtility.EpisodeInfo GetEpisodeInfo(StoryType storyType, IMasterStoryEpisode episode, int offSetEpisodeNo = 0)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioUtility.cs#L387) | 223/349 | 63.90% |
| [Sekai.CardUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardUtility.cs) | [`public static bool IsUnitFilteringTarget(MasterCard masterCard, CardList.FilterUnit filterUnit)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardUtility.cs#L6779) | 21/33 | 63.64% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public MusicScoreData get_AppliedMusicScoreData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1079) | 7/11 | 63.64% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs#L100) | 28/44 | 63.64% |
| [Sekai.Streaming.PoseDataOld](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/PoseDataOld.cs) | [`public void SetPoseData(PoseData src)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/PoseDataOld.cs#L40) | 129/203 | 63.55% |
| [Sekai.RankLive.Matching.FinalConfirmationState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs) | [`private void OnClickFinalConfirmButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs#L298) | 38/60 | 63.33% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`private void OnInstantiatePlayer(NetworkObject nobj, GameObject gameObject)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L447) | 38/60 | 63.33% |
| [Sekai.FriendItemView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendItemView.cs) | [`public void Setup(FriendViewData data, bool isInviteDialog)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendItemView.cs#L20) | 255/403 | 63.28% |
| [Sekai.SuperVirtualLive.PlayerView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs) | [`public void UpdateBench()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs#L1766) | 126/200 | 63.00% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3441) | 143/227 | 63.00% |
| [Sekai.AreaObjectBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectBase.cs) | [`protected Vector3 ConvertCellToCalcPosition(float x, float y, float cellOffsetX, float cellOffsetY)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectBase.cs#L235) | 119/189 | 62.96% |
| [Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs) | [`protected virtual void OnClickFilter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1337) | 34/54 | 62.96% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void OnClickCancelNotSavedDeckDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L813) | 17/27 | 62.96% |
| [Sekai.Core.Streaming.CharacterManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs) | [`public void SetReservedCharacter(int[] costumeIndexes, bool isPreload, float preloadReserveFirstCharacterDelay, float preloadReserveCharacterInterval)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterManager.cs#L893) | 220/350 | 62.86% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L1094) | 81/129 | 62.79% |
| [Sekai.StorySelectEventCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectEventCell.cs) | [`protected override void SetEpisodeNoLabel(StorySelectCell.ViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StorySelectEventCell.cs#L11) | 87/139 | 62.59% |
| [Sekai.RankLive.Matching.FindOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs) | [`private void OnClickFixOpponentButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs#L33) | 69/111 | 62.16% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs) | [`protected override void PreExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs#L805) | 98/158 | 62.03% |
| [Sekai.Core.VirtualLive.FarAvatarGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/FarAvatarGroup.cs) | [`public void EndAdjustRhythm()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/FarAvatarGroup.cs#L274) | 26/42 | 61.90% |
| [Sekai.RankLive.Matching.FindOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs#L141) | 143/231 | 61.90% |
| [Sekai.ScreenLayerMusicVideoConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L822) | 104/168 | 61.90% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishCompletedDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishCompletedDialog.cs) | [`private void Setup(MusicScorePublishCompletedViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishCompletedDialog.cs#L110) | 55/89 | 61.80% |
| [Sekai.PlayerFrameUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayerFrameUtility.cs) | [`public static PlayerFrameModel CreateDisplayModel(PlayerFrameModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayerFrameUtility.cs#L77) | 29/47 | 61.70% |
| [Sekai.Core.Streaming.CharacterLoaderSekai](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterLoaderSekai.cs) | [`public override CharacterModelPartsGroup LoadCharacterModelPartsGroup(StreamingLiveData.CharacterCostumeData costumeData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterLoaderSekai.cs#L1035) | 61/99 | 61.62% |
| [Sekai.CharacterRankExpLayout](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpLayout.cs) | [`public void Stop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpLayout.cs#L117) | 32/52 | 61.54% |
| [Sekai.CheerfulCarnival.MatchingRoomPartyView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs) | [`public void ShowFinalConfirmView(bool isAnimation = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoomPartyView.cs#L608) | 16/26 | 61.54% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs) | [`public void Refresh()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoView.cs#L245) | 179/291 | 61.51% |
| [Sekai.SuperVirtualLive.PlayerView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs) | [`public void SetSittingSlide(bool isSlide)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs#L1118) | 150/244 | 61.48% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`public void SpawnMessage(VirtualLiveCurrencyType currencyType, string userName, int quantity, string message)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1082) | 185/301 | 61.46% |
| [Sekai.MusicDifficultyClearStatusInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicDifficultyClearStatusInfo.cs) | [`public void Setup(MasterMusicAllModel musicAll, MusicClearStatus clearStatus, bool hasCustomScore = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicDifficultyClearStatusInfo.cs#L48) | 35/57 | 61.40% |
| [Sekai.VirtualBoothShop.State.GoodsState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualBoothShop/State/GoodsState.cs) | [`private List<VirtualShopItemCell.ViewData> CreateViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualBoothShop/State/GoodsState.cs#L39) | 108/176 | 61.36% |
| [Sekai.EventRanking.EventRankingCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventRanking/EventRankingCell.cs) | [`public void Setup(UserRanking ranking, bool shouldShowOwnFrame)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventRanking/EventRankingCell.cs#L430) | 238/388 | 61.34% |
| [Sekai.Streaming.ReceiveStatusAccepter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs) | [`private void AdjustMusic(ReceiveStatusAccepter.MusicAdjustInfo info, bool judgeSmallDrift)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs#L338) | 168/274 | 61.31% |
| [Sekai.UIUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIUtility.cs) | [`public static ChainDialogPlayer ShowRewardDialog(UserResource[] userResources, string rewardTitleKey, string rewardBodyText, MasterTopic[] unlockTopics, Action onFinished, int[] pairCharacterIds, DialogBase.OpenSE se = (DialogBase.OpenSE)1, ChainDialogPlayer chainDialogPlayer, bool shouldPlayDialog = true, bool isForceShowInnerText = false, GachaExtraResourceDisplayType displayType = (GachaExtraResourceDisplayType)0)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIUtility.cs#L1569) | 2715/4443 | 61.11% |
| [Sekai.APIManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/APIManager.cs) | [`public int get_ExecuteAPICount()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/APIManager.cs#L974) | 25/41 | 60.98% |
| [Sekai.AreaObjectWorldTree](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs) | [`public void AdjustPosition(bool isViewToCell = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs#L23) | 106/174 | 60.92% |
| [Sekai.ScreenLayerChallengeLiveFinalConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs#L640) | 118/194 | 60.82% |
| [Sekai.VirtualShopUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs) | [`public static List<MasterVirtualBoothShop> GetBoothShopsInCurrentVirtualLive(VirtualBoothShopType target)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs#L318) | 121/199 | 60.80% |
| [Sekai.Core.VirtualLive.GestureManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GestureManager.cs) | [`private bool CheackTapLockOnCharacter(Vector2 tapPosition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GestureManager.cs#L43) | 260/428 | 60.75% |
| [Sekai.UI.UIPartsUseResourceCostButton](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsUseResourceCostButton.cs) | [`public void Refresh(ResourceType costResourceType, int costResourceId, int costResourceQuantity, string buttonText, bool highlight)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsUseResourceCostButton.cs#L26) | 37/61 | 60.66% |
| [Sekai.StampCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StampCell.cs) | [`public void Setup(StampCell.ViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StampCell.cs#L26) | 43/71 | 60.56% |
| [Sekai.CustomProfile.LeaderCardContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs) | [`public override void Setup(GetAnotherProfileResponse source)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L125) | 58/96 | 60.42% |
| [Sekai.AreaObjectBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectBase.cs) | [`protected float GetGridShadow(int cellPosX, int cellPosY)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectBase.cs#L394) | 12/20 | 60.00% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`private void AdjustShadowFactor()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L40) | 12/20 | 60.00% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`private void CalcShadowFactor()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L500) | 24/40 | 60.00% |
| [Sekai.DifficultySelectButtonBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DifficultySelectButtonBase.cs) | [`public void Setup(DifficultySelectButtonBase.ViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DifficultySelectButtonBase.cs#L113) | 123/205 | 60.00% |
| [Sekai.MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePlayLevelRangeProvider.cs) | [`public ValueTuple<int, int> GetPlayLevelRange(MusicDifficulty difficulty)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScorePlayLevelRangeProvider.cs#L55) | 69/115 | 60.00% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs) | [`private void OnDerivativeAllowedChanged(int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs#L45) | 12/20 | 60.00% |
| [Sekai.Mysekai.SubCommunicationLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubCommunicationLowerState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubCommunicationLowerState.cs#L31) | 9/15 | 60.00% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs) | [`private void HideMyView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs#L12) | 9/15 | 60.00% |
| [Sekai.ResourceLoader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ResourceLoader.cs) | [`public ResourceLoader()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ResourceLoader.cs#L6) | 3/5 | 60.00% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`private void Unload()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L3166) | 51/85 | 60.00% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L639) | 6/10 | 60.00% |
| [Sekai.ScreenLayerHeader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHeader.cs) | [`public void RefreshUnreadNewsNoti()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHeader.cs#L1254) | 9/15 | 60.00% |
| [Sekai.SuperVirtualLive.LobbyPlayerHUD](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerHUD.cs) | [`public void Start()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerHUD.cs#L168) | 15/25 | 60.00% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`private void OnDestroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4065) | 148/248 | 59.68% |
| [Sekai.ScreenLayerMusicVideoConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L1308) | 59/99 | 59.60% |
| [Sekai.Core.Streaming.CommentTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs) | [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs#L66) | 191/321 | 59.50% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private void OnFinishErrorDialog()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs#L1137) | 44/74 | 59.46% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void OnResume()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L441) | 38/64 | 59.38% |
| [Sekai.FriendInviteController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendInviteController.cs) | [`private List<FriendInviteViewData> CreateInviteList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FriendInviteController.cs#L11) | 58/98 | 59.18% |
| [Sekai.TutorialUnitSelectSekaiInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TutorialUnitSelectSekaiInfo.cs) | [`private void ChangeUnitInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TutorialUnitSelectSekaiInfo.cs#L120) | 26/44 | 59.09% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`private void InitializeDisplay()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L444) | 250/424 | 58.96% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L387) | 51/87 | 58.62% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs#L41) | 48/82 | 58.54% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`protected override void OnLoad()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L513) | 290/496 | 58.47% |
| [Sekai.Core.VirtualLive.Penlight](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/Penlight.cs) | [`public void ChangeColor(PenlightColorData colorData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/Penlight.cs#L51) | 90/154 | 58.44% |
| [Sekai.SuperVirtualLive.PlayerView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs) | [`public void SetSittingBench(int benchId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs#L980) | 154/264 | 58.33% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static VirtualLiveSelectData.Setting CreateGroupedVirtualLiveSelectData(MasterVirtualLive[] lives, int groupId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L162) | 162/278 | 58.27% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreCreatorTopCreatorInfoView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopCreatorInfoView.cs) | [`public void Setup(MusicScoreCreatorInfoData data, Action onClickToProfileButton)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/MusicScoreCreatorTopCreatorInfoView.cs#L98) | 39/67 | 58.21% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private bool AdvancePreviewTime()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L18) | 25/43 | 58.14% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L1713) | 219/377 | 58.09% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L11) | 11/19 | 57.89% |
| [Sekai.UnitLogoTabSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UnitLogoTabSubWindowDialog.cs) | [`public void SetUnreadBadge(List<MasterEvent> masterEvents)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UnitLogoTabSubWindowDialog.cs#L187) | 225/389 | 57.84% |
| [Sekai.PlayListWorldCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldCell.cs) | [`public void SetupBalloon()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldCell.cs#L699) | 85/147 | 57.82% |
| [Sekai.StoryFavorite.ScreenLayerAddStoryFavorite](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs) | [`private bool CheckSetButtonActive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs#L25) | 125/217 | 57.60% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`private void UpdateMovingToActionPoint()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L533) | 76/132 | 57.58% |
| [Sekai.SuperVirtualLive.LiveMultiplayController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs) | [`public bool ReturnVirtualLiveLobby()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs#L208) | 19/33 | 57.58% |
| [Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs) | [`private void UpdateTweeting()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs#L1566) | 27/47 | 57.45% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`protected void OnAPIErrorExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L2422) | 24/42 | 57.14% |
| [Sekai.CustomProfile.CustomProfileSelectHonorSubWindow](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs) | [`public void RefreshList(int dataCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs#L769) | 40/70 | 57.14% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`private void RefreshNoteDrawingOrderEvent(RefreshNoteDrawingOrderEvent obj)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L1203) | 8/14 | 57.14% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`protected override void Setup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L1174) | 577/1011 | 57.07% |
| [Sekai.SuperVirtualLive.PlayerView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs) | [`public void SetSittingSwing(int swingId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerView.cs#L1235) | 206/362 | 56.91% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private bool ForceExecuteReadTalkFixtureTalk(MasterMysekaiCharacterTalk masterTalk)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L2521) | 29/51 | 56.86% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void UpdateCurrentStateType(NPCActionStateType stateType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L11444) | 87/153 | 56.86% |
| [Sekai.UIPartsCardThumbnail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs) | [`protected virtual void Awake()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs#L11) | 58/102 | 56.86% |
| [Sekai.StoryViewUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs) | [`public static bool IsEventStoryComplete(int eventId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryViewUtility.cs#L2319) | 50/88 | 56.82% |
| [Sekai.CostumeSelectReleaseConditionsSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeSelectReleaseConditionsSubWindowDialog.cs) | [`private void TransitionCostumeShop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CostumeSelectReleaseConditionsSubWindowDialog.cs#L179) | 92/162 | 56.79% |
| [Sekai.Streaming.DistributeReplayRecorder](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs) | [`public bool SetupSender(DistributeSettings settings)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/DistributeReplayRecorder.cs#L529) | 55/97 | 56.70% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs) | [`private void OnSuccessMasterLiveStartApi(MasterRankLiveStartResponse response)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs#L1080) | 60/106 | 56.60% |
| [Sekai.Mysekai.MysekaiFixtureUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MysekaiFixtureUtility.cs) | [`private static bool CanShowFixtureActionButton(MysekaiUniqueID uniqueID)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MysekaiFixtureUtility.cs#L469) | 104/184 | 56.52% |
| [Sekai.ScreenLayerSerialCodeStampRally](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRally.cs) | [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRally.cs#L99) | 13/23 | 56.52% |
| [Sekai.UITextTypingPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UITextTypingPlayer.cs) | [`public void Play(MonoBehaviour executor, string text, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UITextTypingPlayer.cs#L58) | 13/23 | 56.52% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L787) | 57/101 | 56.44% |
| [Sekai.ScreenLayerSerialCodeStampRallyPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs#L11) | 44/78 | 56.41% |
| [Sekai.GrowthCardSelectCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs) | [`protected override List<CardList.CellData> SortCellDataList(List<CardList.CellData> sortList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs#L291) | 139/247 | 56.28% |
| [Sekai.VirtualShopUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs) | [`private static bool IsOpenedCollectionBox()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs#L1109) | 108/192 | 56.25% |
| [Sekai.ScreenLayerPracticeCardSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs) | [`private void UpdateCardListType(CardGrowthType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L1454) | 69/123 | 56.10% |
| [Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs) | [`public void UpdateCellDataList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1848) | 126/226 | 55.75% |
| [Sekai.APIManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/APIManager.cs) | [`public bool IsAnyAPIExecuting()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/APIManager.cs#L577) | 25/45 | 55.56% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private void Sekai.CharacterArchive.Voice.IVoicePageController.UpdatePageIndex(int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L470) | 5/9 | 55.56% |
| [Sekai.Common1ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs) | [`public string get_TitleKey()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs#L313) | 5/9 | 55.56% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs) | [`public void ApplyForDetail()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs#L78) | 5/9 | 55.56% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs) | [`public void ApplyForList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs#L88) | 5/9 | 55.56% |
| [Sekai.Mysekai.IdleLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/IdleLowerState.cs) | [`public IdleLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/IdleLowerState.cs#L6) | 5/9 | 55.56% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void SetInteractive(bool interactive)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1128) | 5/9 | 55.56% |
| [Sekai.Utility.ScreenUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Utility/ScreenUtility.cs) | [`public static void ToCostumeShop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Utility/ScreenUtility.cs#L206) | 110/198 | 55.56% |
| [Sekai.VirtualBoothShop.CollectionGachaPageView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualBoothShop/CollectionGachaPageView.cs) | [`private void InstantiateSpinButtons(int count)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualBoothShop/CollectionGachaPageView.cs#L11) | 5/9 | 55.56% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static ValueTuple<DateTime, DateTime> GetLatestBeginnerLiveScheduleTime(MasterVirtualLiveBeginnerSchedule schedule)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L1296) | 30/54 | 55.56% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L295) | 204/370 | 55.14% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void EndSomeCharacterCommunicationOnLeave(bool keepsTweetExpression)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L2012) | 17/31 | 54.84% |
| [Sekai.Streaming.ReceiveStatusAccepter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs) | [`protected virtual void AdjustMusic()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/ReceiveStatusAccepter.cs#L526) | 51/93 | 54.84% |
| [Sekai.UIPartsGroupMusicDifficultyClearStatus](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs) | [`public void Setup(MusicSelectCellBase.ViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs#L291) | 17/31 | 54.84% |
| [Sekai.CustomProfile.CustomProfileSelectMemberSubWindow](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectMemberSubWindow.cs) | [`private void UpdateFilterView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectMemberSubWindow.cs#L320) | 92/168 | 54.76% |
| [Sekai.MenuDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MenuDialog.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MenuDialog.cs#L45) | 46/84 | 54.76% |
| [Sekai.Core.Streaming.StreamingLiveCheerMessageCanvas](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs) | [`public void SpawnOtherPlayerMessage(VirtualLiveCurrencyType currencyType, string userName, string userId, int quantity, string message)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveCheerMessageCanvas.cs#L1242) | 193/353 | 54.67% |
| [Sekai.Mysekai.MoveToFixtureUpperState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToFixtureUpperState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToFixtureUpperState.cs#L138) | 53/97 | 54.64% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`private void UpdateWalkPath()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L2909) | 101/185 | 54.59% |
| [Sekai.AreaDataController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaDataController.cs) | [`public void UpdateIconShops()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaDataController.cs#L2176) | 24/44 | 54.55% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`private bool ShouldNormalizeToIdleBeforeTutorialWait()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarAIModel.cs#L2012) | 12/22 | 54.55% |
| [Sekai.UI.Dialog.DebugEventScenarioPlayerDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs) | [`private void OnSelectEventStory(int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/DebugEventScenarioPlayerDialog.cs#L87) | 24/44 | 54.55% |
| [Sekai.MusicScoreMaker.OutGame.Create.DifficultySelectButton](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/DifficultySelectButton.cs) | [`public void Setup(MusicDifficulty musicDifficulty, int playLevel, Action onClick, bool isPlus = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/DifficultySelectButton.cs#L21) | 43/79 | 54.43% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetAreaSDName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L596) | 19/35 | 54.29% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveStageModelName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3068) | 19/35 | 54.29% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetMultiRoomBundleName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3469) | 19/35 | 54.29% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetMusicShortName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3548) | 19/35 | 54.29% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetStampDummyBundleName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L4713) | 19/35 | 54.29% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetVirtualLiveMCName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L5674) | 19/35 | 54.29% |
| [Sekai.SelectPlayerFrameCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SelectPlayerFrameCell.cs) | [`public void Setup(PlayerFrameModel model, bool isSelect, Action<int> onTap, Action<int> onLongPress)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SelectPlayerFrameCell.cs#L21) | 76/140 | 54.29% |
| [Sekai.CustomProfile.ClipSizeCardContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ClipSizeCardContentView.cs) | [`protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail, bool useMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ClipSizeCardContentView.cs#L11) | 28/52 | 53.85% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs) | [`public Dictionary<int, NotePreview> get_NoteDict()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerView.cs#L908) | 7/13 | 53.85% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId, Action onOverwriteTalk, bool restoreRotate = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarAIModel.cs#L1275) | 42/78 | 53.85% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`protected override void OnSwitchMasterClient(Player masterClient)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L593) | 7/13 | 53.85% |
| [Sekai.SuiteMaster](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuiteMaster.cs) | [`public void SetMasterDataResponseIfNeeded(SuiteMaster cacheMaster)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuiteMaster.cs#L11) | 2626/4900 | 53.59% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ActionSetController.cs) | [`private void RegisterArraivalEvent(int arrivaiHour, int arrivaiMinute)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ActionSetController.cs#L2166) | 30/56 | 53.57% |
| [Sekai.ScreenGachaUniqueContainer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs) | [`private void OnSeqContentFinished(GachaAppealContentSeqItem finishItem)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L269) | 30/56 | 53.57% |
| [Sekai.Mysekai.MoveToPositionUpperState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToPositionUpperState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MoveToPositionUpperState.cs#L91) | 46/86 | 53.49% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs) | [`private void GoToLive(StreamingLiveUtility.EnteringState enteringState)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs#L459) | 94/176 | 53.41% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveCharacterBodyModelName(MasterGameCharacter character, string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2269) | 71/133 | 53.38% |
| [Sekai.SupportDeckBonusView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SupportDeckBonusView.cs) | [`public void Setup(SupportDeckBonusView.ViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SupportDeckBonusView.cs#L58) | 103/193 | 53.37% |
| [Sekai.UIPartsGroupMusicDifficultyClearStatus](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs) | [`public void Setup(MusicViewDataBase viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsGroupMusicDifficultyClearStatus.cs#L310) | 16/30 | 53.33% |
| [Sekai.Core.Streaming.StageManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs) | [`public void UpdateScreenFade(Color color, float fade)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs#L3244) | 25/47 | 53.19% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs) | [`protected void ListViewOnExecuteSnapEnd()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs#L154) | 25/47 | 53.19% |
| [Sekai.ScreenLayerEventStorySelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs) | [`protected override void RefreshStoryList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs#L1434) | 25/47 | 53.19% |
| [Sekai.ScreenLayerPracticeCardSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs) | [`private void CreateCardData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L11) | 68/128 | 53.12% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveMusicItemModelName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2931) | 18/34 | 52.94% |
| [Sekai.FacilityReleaseDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FacilityReleaseDialog.cs) | [`private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/FacilityReleaseDialog.cs#L169) | 45/85 | 52.94% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`public override void OnWillExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1931) | 9/17 | 52.94% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs) | [`private void JoinRoom()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs#L142) | 67/127 | 52.76% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ActionSetController.cs) | [`private void ArrivalActionSetPlanTime(int mapClockHour, int mapClockMinute)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ActionSetController.cs#L182) | 29/55 | 52.73% |
| [Sekai.UIPartsCardThumbnail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs) | [`public virtual void Setup(CardThumbnailViewDataBase data, string imageSuffix, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress, Action<AssetManager.BundleElement> onSuccessLoadThumbnail, Action<AssetManager.BundleElement> onErrorLoadThumbnail)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnail.cs#L559) | 58/110 | 52.73% |
| [Sekai.ApplicationLocalSettings](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs) | [`private void SetDefaultValueIfNeeded()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLocalSettings.cs#L494) | 411/781 | 52.62% |
| [Sekai.ScreenLayerMultiLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs) | [`private void SetupView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs#L3399) | 213/405 | 52.59% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public Nullable<Vector3> CalcItemTargetPosition(Vector3 stageCenterPosition, Vector3 startPosition, Vector3 forward)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L166) | 144/274 | 52.55% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveCharacterWaterEyePresetTableName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2515) | 44/84 | 52.38% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveTimelinelName(int musicId, string bundleName, bool isConvertNotExistFileToDefaultFile = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3104) | 22/42 | 52.38% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`public void PlaySystemVoice(string voiceFileName, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L145) | 11/21 | 52.38% |
| [Sekai.Core.Streaming.FollowingEffectBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs) | [`public void ApplyMixedAlpha(float mixedAlpha)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L610) | 46/88 | 52.27% |
| [Sekai.ScreenLayerGachaResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerGachaResult.cs) | [`private void SetupExchangeHeader(MasterGacha masterGacha, MasterGachaBehavior viewBehavior)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerGachaResult.cs#L2074) | 102/196 | 52.04% |
| [Sekai.CardListFilterDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs) | [`private void InitializeComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardListFilterDialog.cs#L600) | 39/75 | 52.00% |
| [Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs) | [`protected List<CardList.CellData> GetSortListOrderBy(List<CardList.CellData> sortList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L231) | 226/436 | 51.83% |
| [Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs) | [`protected List<CardList.CellData> GetSortListOrderByDescending(List<CardList.CellData> sortList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L512) | 226/436 | 51.83% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`private void LoadIllustAfterTrainingSmall()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L739) | 15/29 | 51.72% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`private void LoadIllustNormalSmall()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L780) | 15/29 | 51.72% |
| [Sekai.Core.Streaming.PlayerActionManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs) | [`private void ThrowItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 landingPosition, bool isMine, Nullable<Vector3> spawnPositionOverride)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs#L493) | 47/91 | 51.65% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveCutinVoiceAssetBundleName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2570) | 17/33 | 51.52% |
| [Sekai.CustomProfile.CustomProfileSelectCardTypeDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs) | [`public void Refresh(int cardId, bool useAfterSpecialTrainig, bool useMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectCardTypeDialog.cs#L244) | 38/74 | 51.35% |
| [Sekai.ScreenLayerMusicVideoConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs) | [`protected override void SetupView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L1438) | 80/156 | 51.28% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveSekaiLensFlareMegaPresetsPath()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3000) | 42/82 | 51.22% |
| [Sekai.MultiLiveResultMemberScoreDetailPlayerCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs) | [`public void Setup(MultiLiveResultMemberScoreDetailPlayerCell.ViewData data, bool disconnected, Action<long> onPushedOpenProfileButton)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveResultMemberScoreDetailPlayerCell.cs#L202) | 446/872 | 51.15% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs) | [`public override void CheckGoToLive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs#L171) | 158/310 | 50.97% |
| [Sekai.Core.Streaming.FollowingEffectBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs) | [`public void SetEffectInstance(GameObject instance)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectBehaviour.cs#L1752) | 133/261 | 50.96% |
| [Sekai.Mysekai.SubFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs) | [`private void StartRotating()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SubFixtureActionLowerState.cs#L437) | 33/65 | 50.77% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`public void PlayMob(Transform objParent, Transform viewParent, PanoramaAreaWalkPathData walkPathData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L1906) | 68/134 | 50.75% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private void OnStartVersusMatching()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L1106) | 35/69 | 50.72% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void OnPreviewLooped()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L402) | 35/69 | 50.72% |
| [Sekai.UI.MusicSelectListCellContentsBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/MusicSelectListCellContentsBase.cs) | [`private void SetupPlayLevel(MusicDifficulty difficultyType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/MusicSelectListCellContentsBase.cs#L362) | 140/276 | 50.72% |
| [Sekai.RankLive.Result.ScreenLayerRankLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs) | [`private void TransitionToHome()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs#L1497) | 51/101 | 50.50% |
| [Sekai.ApplicationLogger](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLogger.cs) | [`public void CreateLogBinFile()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLogger.cs#L55) | 277/549 | 50.46% |
| [Sekai.Mysekai.CommunicationWhileDoingWaitLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommunicationWhileDoingWaitLowerState.cs) | [`private bool TryRecruitSubCharacter(NPCAvatarPresenter sub)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommunicationWhileDoingWaitLowerState.cs#L1363) | 61/121 | 50.41% |
| [Sekai.ScreenLayerPracticeCardSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs) | [`private void OnClickCell(CardThumbnailViewDataBase data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L657) | 101/201 | 50.25% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs#L415) | 4/8 | 50.00% |
| [Sekai.HomeMissionNoti](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMissionNoti.cs) | [`private void OnTweenCallBack(TweenBase t)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/HomeMissionNoti.cs#L48) | 8/16 | 50.00% |
| [Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs) | [`public override void OnGraphStart(Playable playable)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L142) | 2/4 | 50.00% |
| [Sekai.Multiplay.MultiLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Multiplay/MultiLiveUtility.cs) | [`public static void TransitionMatchingRoom(MenuScreenType roomSelectScreen, MenuScreenType matchingScreen)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Multiplay/MultiLiveUtility.cs#L3781) | 52/104 | 50.00% |
| [Sekai.Multiplay.MultiLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Multiplay/MultiLiveUtility.cs) | [`public static void TransitionMultiRoomSelect()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Multiplay/MultiLiveUtility.cs#L3846) | 56/112 | 50.00% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListContent.cs) | [`protected override void UpdateSelectedDataDisplay(MusicItemData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListContent.cs#L254) | 6/12 | 50.00% |
| [Sekai.MusicMyListSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListSelectContent.cs) | [`protected override void UpdateSelectedDataDisplay(MusicItemData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListSelectContent.cs#L256) | 6/12 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs) | [`public void ShowHeaderImmediate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs#L303) | 4/8 | 50.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public MusicDifficulty get_AppliedDifficulty()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1066) | 8/16 | 50.00% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs) | [`protected override void UpdateSelectedDataDisplay(MusicItemData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs#L220) | 6/12 | 50.00% |
| [Sekai.Mysekai.CommunicationWhileDoingWaitLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommunicationWhileDoingWaitLowerState.cs) | [`protected override void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommunicationWhileDoingWaitLowerState.cs#L815) | 62/124 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs#L32) | 4/8 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void ResetMoveRestFlag()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs#L261) | 4/8 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void SetPhotoShotMode(bool isPhotoShotMode)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs#L295) | 4/8 | 50.00% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void UpdateCurrentSiteType(MysekaiSiteType siteType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs#L369) | 4/8 | 50.00% |
| [Sekai.OptionDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/OptionDialog.cs) | [`public void Setup(int tabIndex = 0, bool canAssetSetting = false, bool canBlockListSetting = false, bool showCustomScoreTab = false, bool showCommunicationTab = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/OptionDialog.cs#L403) | 38/76 | 50.00% |
| [Sekai.RankLive.Matching.FixOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs) | [`public void OnUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FixOpponentState.cs#L159) | 6/12 | 50.00% |
| [Sekai.ScreenLayerLiveResultBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveResultBase.cs) | [`protected virtual void OnFinishAllScreen()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerLiveResultBase.cs#L687) | 20/40 | 50.00% |
| [Sekai.Service.GetMultiLiveCustomMusicScoreService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GetMultiLiveCustomMusicScoreService.cs) | [`public GetMultiLiveCustomMusicScoreService(int musicId, List<string> playerIds)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GetMultiLiveCustomMusicScoreService.cs#L6) | 2/4 | 50.00% |
| [Sekai.Service.GetMysekaiHousingCompetitionLotteryListService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GetMysekaiHousingCompetitionLotteryListService.cs) | [`public GetMysekaiHousingCompetitionLotteryListService(int mysekaiHousingCompetitionId, bool isLottery)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GetMysekaiHousingCompetitionLotteryListService.cs#L6) | 2/4 | 50.00% |
| [Sekai.Service.MusicScorePublishedDeleteService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MusicScorePublishedDeleteService.cs) | [`public MusicScorePublishedDeleteService(string userCustomMusicScoreId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MusicScorePublishedDeleteService.cs#L6) | 2/4 | 50.00% |
| [Sekai.Service.MysekaiHousingCompetitionEntryService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiHousingCompetitionEntryService.cs) | [`public MysekaiHousingCompetitionEntryService(int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, Nullable<long> mysekaiOwnerUserSubmittedAt, bool isBackNumber)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiHousingCompetitionEntryService.cs#L6) | 2/4 | 50.00% |
| [Sekai.Service.MysekaiHousingCompetitionGetReviewService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiHousingCompetitionGetReviewService.cs) | [`public MysekaiHousingCompetitionGetReviewService(int mysekaiHousingCompetitionId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiHousingCompetitionGetReviewService.cs#L6) | 2/4 | 50.00% |
| [Sekai.Service.MysekaiHousingCompetitionSubmitService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiHousingCompetitionSubmitService.cs) | [`public MysekaiHousingCompetitionSubmitService(SubmitRequestData submitRequestData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/MysekaiHousingCompetitionSubmitService.cs#L6) | 2/4 | 50.00% |
| [Sekai.Streaming.AuthoringToolFileUploadMessage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolFileUploadMessage.cs) | [`public AuthoringToolFileUploadMessage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolFileUploadMessage.cs#L6) | 2/4 | 50.00% |
| [Sekai.Streaming.AuthoringToolFileUploadRequestMessage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolFileUploadRequestMessage.cs) | [`public AuthoringToolFileUploadRequestMessage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolFileUploadRequestMessage.cs#L6) | 2/4 | 50.00% |
| [Sekai.Streaming.AuthoringToolInformationMessage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolInformationMessage.cs) | [`public AuthoringToolInformationMessage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolInformationMessage.cs#L6) | 2/4 | 50.00% |
| [Sekai.Streaming.AuthoringToolInformationMessage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolInformationMessage.cs) | [`public AuthoringToolInformationMessage(int r, int g, int b, int a)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolInformationMessage.cs#L12) | 2/4 | 50.00% |
| [Sekai.Streaming.AuthoringToolPlaybackOperationMessage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolPlaybackOperationMessage.cs) | [`public AuthoringToolPlaybackOperationMessage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolPlaybackOperationMessage.cs#L6) | 2/4 | 50.00% |
| [Sekai.Streaming.AuthoringToolSynchronizeMessage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolSynchronizeMessage.cs) | [`public AuthoringToolSynchronizeMessage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/AuthoringToolSynchronizeMessage.cs#L6) | 2/4 | 50.00% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs#L47) | 75/151 | 49.67% |
| [Sekai.Mysekai.SingleFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SingleFixtureActionLowerState.cs) | [`protected override void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/SingleFixtureActionLowerState.cs#L20) | 57/115 | 49.57% |
| [Sekai.MusicScoreMaker.Ingame.Views.NoteChangeButtonView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs) | [`private NoteChangeButtonView.ButtonInfo CreateButtonInfo(NoteVariation variation, NoteGroupType groupType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/NoteChangeButtonView.cs#L157) | 47/95 | 49.47% |
| [Sekai.MasterLoginBonusLive2DModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterLoginBonusLive2DModel.cs) | [`public MasterLoginBonusLive2DModel(int id)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterLoginBonusLive2DModel.cs#L6) | 41/83 | 49.40% |
| [Sekai.VirtualShopUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs) | [`public static void OpenTimeOverDialog(VirtualBoothShopType target, Action onClickOk)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualShopUtility.cs#L1309) | 41/83 | 49.40% |
| [Sekai.GrowthCardSelectCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs) | [`protected override void OnCreateCell(ListViewItem item, int listIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GrowthCardSelectCardList.cs#L95) | 144/292 | 49.32% |
| [Sekai.MenuSettingData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MenuSettingData.cs) | [`public Dictionary<MenuSettingData.MenuTransitionType, MenuSettingData.Setting> Initialize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MenuSettingData.cs#L102) | 266/542 | 49.08% |
| [Sekai.LivePerformance.CharacterMonitorTrack](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs) | [`public void SetActiveTargetMesh(int[] activeMonitors)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs#L618) | 23/47 | 48.94% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ForceCancelSomeCharacterCommunication()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L2403) | 21/43 | 48.84% |
| [Sekai.PlayListWorldsController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldsController.cs) | [`public void ClickWorld(PointerEventData e)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldsController.cs#L447) | 248/510 | 48.63% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`public void PublishRoom()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L331) | 34/70 | 48.57% |
| [Sekai.ScreenLayerChallengeLiveFinalConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerChallengeLiveFinalConfirm.cs#L979) | 160/330 | 48.48% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`public override long get_CurrentLiveElapsedTime()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L1731) | 30/62 | 48.39% |
| [Sekai.CustomProfile.CustomProfileSelectHonorSubWindow](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs) | [`public List<ValueTuple<HonorUtility.HonorGroupData, ProfileHonorButton.ViewData>> GetHonorListInCurrentState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs#L579) | 88/182 | 48.35% |
| [Sekai.UI.Dialog.CollectionUseResourceConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/CollectionUseResourceConfirmDialog.cs) | [`public void Setup(CollectionUseResourceConfirmDialog.ViewData viewData, Action<CollectionUseResourceConfirmDialog> externalSettingAction)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/Dialog/CollectionUseResourceConfirmDialog.cs#L186) | 88/182 | 48.35% |
| [Sekai.Result.ScreenLayerChallengeLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerChallengeLiveResult.cs) | [`public void OnRewardEnd()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerChallengeLiveResult.cs#L603) | 28/58 | 48.28% |
| [Sekai.TutorialUnitSelectSekaiInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TutorialUnitSelectSekaiInfo.cs) | [`public void StartScreenUnitInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TutorialUnitSelectSekaiInfo.cs#L527) | 138/286 | 48.25% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4443) | 95/197 | 48.22% |
| [Sekai.CustomProfile.LeaderCardContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs) | [`public override void Setup(GetUserProfileResponse source)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/LeaderCardContentView.cs#L212) | 65/135 | 48.15% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs) | [`public void ResetScrollVelocity()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs#L297) | 13/27 | 48.15% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateNameEditInputFieldText()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1819) | 13/27 | 48.15% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`private static void ShowPrivateMemberCountRewardsDialog(VirtualLiveRewardData reward, Action finished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L3486) | 52/108 | 48.15% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveCharacterFaceModelName(string bundleName, HeadCostume3dAssetbundleType headCostume3dAssetbundleType = (HeadCostume3dAssetbundleType)0)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2417) | 89/185 | 48.11% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`public AreaObjectCharacter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L15) | 11/23 | 47.83% |
| [Sekai.UI.UIPartsCommonBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsCommonBalloon.cs) | [`protected virtual void AdjustSize(RectOffset padding)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsCommonBalloon.cs#L16) | 55/115 | 47.83% |
| [Sekai.PlayerFrameSinglePartsView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayerFrameSinglePartsView.cs) | [`public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayerFrameSinglePartsView.cs#L220) | 80/168 | 47.62% |
| [Sekai.RankLive.Matching.FinalConfirmationState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs#L670) | 215/453 | 47.46% |
| [Sekai.Core.Streaming.CharacterLoaderSekai](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterLoaderSekai.cs) | [`public override GameObject[] LoadPropModels(StreamingLiveData.CharacterCostumeData costumeData, Transform transform, int formationId, CharacterModel characterModel)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CharacterLoaderSekai.cs#L1164) | 56/118 | 47.46% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static Dictionary<int, MasterVirtualLive> GetPublishedLiveMap()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L2278) | 110/232 | 47.41% |
| [Sekai.CheerfulCarnival.MatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs) | [`public MatchingRoom()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingRoom.cs#L6) | 9/19 | 47.37% |
| [Sekai.UI.UIPartsEventBreakTimeGauge](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsEventBreakTimeGauge.cs) | [`public void UpdateView(EventBreakTimeViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L443) | 9/19 | 47.37% |
| [Sekai.Core.VirtualLive.LiveState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/LiveState.cs) | [`public void Init(long timeMs, LivePerformanceManager livePerformanceManager)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/LiveState.cs#L3408) | 487/1029 | 47.33% |
| [Sekai.ScreenLayerCardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardList.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardList.cs#L276) | 61/129 | 47.29% |
| [Sekai.ItemDebugData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ItemDebugData.cs) | [`private void InitializeHonorGroupData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ItemDebugData.cs#L3665) | 267/565 | 47.26% |
| [Sekai.Streaming.NameView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/NameView.cs) | [`private void LateUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Streaming/NameView.cs#L136) | 39/83 | 46.99% |
| [Sekai.SuperVirtualLive.SuperVirtualLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs) | [`private void ExitAfterTransition()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/SuperVirtualLiveController.cs#L30) | 68/146 | 46.58% |
| [Sekai.Result.ScreenLayerChallengeLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerChallengeLiveResult.cs) | [`private void OnFinishLiveClearAPI(APICore<UserChallengeLiveClearRequest, UserChallengeLiveClearResponse> param)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerChallengeLiveResult.cs#L173) | 364/784 | 46.43% |
| [Sekai.ColorFader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs) | [`public void PlayColorTable(Color[] targetColors, float delay, float oneFadeDuration, ColorFader.Style style, Action onFinish)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs#L544) | 19/41 | 46.34% |
| [Sekai.SuperVirtualLive.PlayerManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerManager.cs) | [`public LivePlayerController SetupLivePlayerController(SuperVirtualLiveBaseController controller)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerManager.cs#L3033) | 19/41 | 46.34% |
| [Sekai.GachaSelectCellThumbnail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaSelectCellThumbnail.cs) | [`public void Setup(MasterGachaDetail detail)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaSelectCellThumbnail.cs#L228) | 29/63 | 46.03% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetMusicShortFileName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3527) | 17/37 | 45.95% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveMeshFlareParaControllerFolderPath()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2790) | 56/122 | 45.90% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveHeightFogPath(int id, bool isCutIn = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2729) | 44/96 | 45.83% |
| [Sekai.Live.StageNode](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/StageNode.cs) | [`public override void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData mvData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/StageNode.cs#L45) | 536/1174 | 45.66% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs#L77) | 10/22 | 45.45% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void Update()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L988) | 15/33 | 45.45% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailPresenter.cs#L39) | 5/11 | 45.45% |
| [Sekai.Mysekai.HighPriorityFixtureReactionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/HighPriorityFixtureReactionLowerState.cs) | [`public HighPriorityFixtureReactionLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, MasterMysekaiCharacterTalk talk, FixtureController targetFixture, Nullable<Vector3> actionPointPos)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/HighPriorityFixtureReactionLowerState.cs#L6) | 5/11 | 45.45% |
| [Sekai.RankLive.Matching.FinalConfirmationView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs) | [`public bool get_InteractableOpenStampButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationView.cs#L404) | 5/11 | 45.45% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void SetVirtualLiveSeVolume(float volume)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2813) | 5/11 | 45.45% |
| [Sekai.SpecialSeasonUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SpecialSeasonUtility.cs) | [`public static MasterSpecialSeason GetCurrentSpecialSeason()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SpecialSeasonUtility.cs#L84) | 130/286 | 45.45% |
| [Sekai.UserMusicMyListService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserMusicMyListService.cs) | [`public static void PatchMusicMyList(int num, APICore<A, B>.OnAPIEventHandler callBack)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserMusicMyListService.cs#L11) | 20/44 | 45.45% |
| [Sekai.RankLive.Matching.AnnounceMusicState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/AnnounceMusicState.cs) | [`public void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/AnnounceMusicState.cs#L48) | 72/160 | 45.00% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`public void ChangeModel(LiveCharacterModelData modelData, Action onFinished, bool immediateAssetBundle = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L19) | 13/29 | 44.83% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public void SetupCategoryTab()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L708) | 13/29 | 44.83% |
| [Sekai.Mysekai.NPCMultiFixtureRecruitUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCMultiFixtureRecruitUtility.cs) | [`public static bool TryRecruitSubCharacter(NPCAvatarPresenter sub, NPCAvatarAITalkData talkData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCMultiFixtureRecruitUtility.cs#L234) | 39/87 | 44.83% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`private void JoinRoom()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs#L12) | 13/29 | 44.83% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`public virtual void Destroy(bool deleteStorageCache = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L128) | 65/145 | 44.83% |
| [Sekai.StreamingLive.LobbyController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs) | [`public override void CheckGoToAfterEvent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyController.cs#L11) | 120/268 | 44.78% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs) | [`protected virtual void ListViewOnCreateCell(ListViewItem item, int listIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs#L104) | 34/76 | 44.74% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetLiveMeshFlareParaTexDataFolderPath(int mvId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L2871) | 42/94 | 44.68% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`private void UpdateActionSetDetail()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L2577) | 90/202 | 44.55% |
| [Sekai.ScenarioUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioUtility.cs) | [`public static ScenarioUtility.EpisodeInfo GetBookMarkEpisodeInfo(StoryType storyType, UserStoryEpisodeBookmark userStoryEpisodeBookmark)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioUtility.cs#L205) | 90/202 | 44.55% |
| [Sekai.CharacterArchive.Mysekai.MysekaiState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/MysekaiState.cs) | [`private Dictionary<MysekaiState.CategoryTabType, IMysekaiPagePresenter> CreatePagePresenters(CharacterArchiveMysekaiPageContainer pageContainer, int pageCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/MysekaiState.cs#L399) | 24/54 | 44.44% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs) | [`private void OnDecidedSearch()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailContent.cs#L69) | 16/36 | 44.44% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void Pause()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L1453) | 8/18 | 44.44% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void Resume()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2526) | 8/18 | 44.44% |
| [Sekai.UIPartsCardThumbnailXL](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnailXL.cs) | [`public override void Setup(CardThumbnailViewDataBase data, Action<CardThumbnailViewDataBase> onClick, Action<CardThumbnailViewDataBase> onLongPress)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardThumbnailXL.cs#L145) | 56/126 | 44.44% |
| [Sekai.AssetBundleMetaManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleMetaManager.cs) | [`public void UpdateClientMetaLastCheckDate(string assetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleMetaManager.cs#L332) | 51/115 | 44.35% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static Dictionary<int, MasterVirtualLive> GetAdmissibleLiveMap()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L385) | 78/176 | 44.32% |
| [Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs) | [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/SekaiManaBlackoutMixerBehaviour.cs#L181) | 62/140 | 44.29% |
| [Sekai.SpecialSeasonUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SpecialSeasonUtility.cs) | [`public static List<MasterSpecialSeason> GetCurrentSpecialSeasons()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SpecialSeasonUtility.cs#L359) | 46/104 | 44.23% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`private static LiveSchedule[] GetFinishedScheduleStatuses()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L900) | 210/478 | 43.93% |
| [Sekai.StoryFavorite.ScreenLayerAddStoryFavorite](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs) | [`private void OnCreateCell(ListViewItem item, int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs#L898) | 25/57 | 43.86% |
| [Sekai.ApprovalPendingFriendList.ViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApprovalPendingFriendList.ViewData.cs) | [`public ViewData(UserFriend data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApprovalPendingFriendList.ViewData.cs#L6) | 78/178 | 43.82% |
| [Sekai.SuperVirtualLive.LiveMultiplayControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs) | [`protected void ConnectGroup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayControllerBase.cs#L51) | 14/32 | 43.75% |
| [Sekai.BookMarkListItem](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkListItem.cs) | [`private void SetEpisodeTitle(StoryType storyType, UserStoryEpisodeBookmark userStoryEpisodeBookmark)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkListItem.cs#L11) | 59/135 | 43.70% |
| [Sekai.Mysekai.NPCObjectiveDecider](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCObjectiveDecider.cs) | [`public NPCObjectivePlan CreateCommonSomeCharacterTalkPlan(MasterMysekaiCharacterTalk masterTalk)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCObjectiveDecider.cs#L146) | 168/386 | 43.52% |
| [Sekai.Mysekai.CommunicationWhileDoingWaitLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommunicationWhileDoingWaitLowerState.cs) | [`private bool TryReserveSubCharacter(NPCAvatarPresenter sub)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommunicationWhileDoingWaitLowerState.cs#L1499) | 32/74 | 43.24% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void SetupDefaultDeckEditView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1168) | 35/81 | 43.21% |
| [Sekai.ScreenLayerEventStorySelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs) | [`private void SetViewType(int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs#L1508) | 47/109 | 43.12% |
| [Sekai.MusicShopUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicShopUtility.cs) | [`public static List<T> GetViewDataListBySortData<T>(List<T> viewDataList, SortData sortData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicShopUtility.cs#L298) | 344/798 | 43.11% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalRoomSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalRoomSelect.cs) | [`protected override void PlayStartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalRoomSelect.cs#L854) | 39/91 | 42.86% |
| [Sekai.Core.Streaming.LightColorClip](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorClip.cs) | [`public LightColorClip()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorClip.cs#L6) | 9/21 | 42.86% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs) | [`public void StartLockOn(Transform lockOnObjectTransform, float time, EasingFunction easingFunction = (EasingFunction)1, EasingMode easingMode = (EasingMode)2)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs#L969) | 21/49 | 42.86% |
| [Sekai.Live2D.ScenarioModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs) | [`public override void ChangeFacial(string motionName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs#L11) | 6/14 | 42.86% |
| [Sekai.Live2D.ScenarioModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs) | [`public override void ChangeFacial(string motionName, PlayableAnimatorLoopType loopType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs#L21) | 6/14 | 42.86% |
| [Sekai.MasterDataManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs) | [`public MasterEventTotalPowerLimit GetMasterEventTotalPowerLimit(int eventId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterDataManager.cs#L17851) | 45/105 | 42.86% |
| [Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/ZoomScaleInputView.cs) | [`private void OnScaleInputEndEdit(string text)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/ZoomScaleInputView.cs#L291) | 21/49 | 42.86% |
| [Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs) | [`protected override void OnResume()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs#L279) | 12/28 | 42.86% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private NPCUpperStateBase CreateUpperState(NPCUpperStateType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L1608) | 66/154 | 42.86% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void OnMainDeckSetting()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L650) | 9/21 | 42.86% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void CancelLive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L34) | 6/14 | 42.86% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void OnDownloadError()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L1022) | 6/14 | 42.86% |
| [Sekai.SuperVirtualLive.LobbyControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyControllerBase.cs) | [`protected virtual void PreExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyControllerBase.cs#L893) | 55/129 | 42.64% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreFilterData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreFilterData.cs) | [`public bool IsDefault()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreFilterData.cs#L12) | 31/73 | 42.47% |
| [Sekai.Core.Streaming.FollowingEffectMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectMixerBehaviour.cs) | [`public override void ProcessFrame(Playable playable, FrameData info, object playerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/FollowingEffectMixerBehaviour.cs#L11) | 28/66 | 42.42% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private void TransitionHome()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs#L2459) | 28/66 | 42.42% |
| [Sekai.ScreenLayerHeader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHeader.cs) | [`public void UpdatePlayerInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHeader.cs#L2008) | 25/59 | 42.37% |
| [Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentHonorList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentHonorList.cs) | [`private bool IsHonorTypeMatch(string honorType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentHonorList.cs#L457) | 22/52 | 42.31% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`public void PrewarmMob(Transform objParent, Transform viewParent, PanoramaAreaWalkPathData walkPathData, int snippetIndex, float progress)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L1981) | 51/121 | 42.15% |
| [Sekai.Core.Streaming.PlayerActionManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs) | [`private void SpawnItem(MasterVirtualItem virtualItem, Vector3 position, bool isMine)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/PlayerActionManager.cs#L277) | 83/197 | 42.13% |
| [Sekai.CustomProfile.ScreenLayerCustomProfileCardEditor](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileCardEditor.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/ScreenLayerCustomProfileCardEditor.cs#L2428) | 132/314 | 42.04% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void SetupView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1434) | 13/31 | 41.94% |
| [Sekai.AreaUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaUtility.cs) | [`public static void TransitionMusicShop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaUtility.cs#L1049) | 118/282 | 41.84% |
| [Sekai.ReceiveFriendInviteViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ReceiveFriendInviteViewData.cs) | [`public ReceiveFriendInviteViewData(UserInvitation data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ReceiveFriendInviteViewData.cs#L6) | 89/213 | 41.78% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`public void Setup(int notePoolCount = 50, int linePoolCount = 10)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L1223) | 53/127 | 41.73% |
| [Sekai.MusicVideoListContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs) | [`protected override void UpdateHighlightedCellData(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicVideoListContent.cs#L155) | 47/113 | 41.59% |
| [Sekai.AreaMobEmitter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs) | [`public void RecallAll()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs#L596) | 61/147 | 41.50% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`private void PerformActualUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L874) | 122/294 | 41.50% |
| [Sekai.CardTotalPowerChangeSubWindowDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardTotalPowerChangeSubWindowDialog.cs) | [`public void Setup(CardThumbnailViewDataBase viewData, int beforeTotalPower, int afterTotalPower, bool showMemorialEffect = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardTotalPowerChangeSubWindowDialog.cs#L20) | 60/146 | 41.10% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMark](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs) | [`private void SetupPresenter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMark.cs#L179) | 47/115 | 40.87% |
| [Sekai.ScreenLayerMusicVideoConfirm](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs) | [`protected override void OnEventSetDeck()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMusicVideoConfirm.cs#L742) | 11/27 | 40.74% |
| [Sekai.ScreenLayerEventStorySelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs#L836) | 293/721 | 40.64% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private void Sekai.CharacterArchive.Voice.IVoicePageController.OpenFilerDialog(Action onDecideFilter)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L379) | 26/64 | 40.62% |
| [Sekai.Live2D.ScenarioModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs) | [`private void SetGameCharacterLipSyncPowKValue(int gameCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs#L451) | 26/64 | 40.62% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs) | [`private void TransitionToHome()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L1248) | 56/138 | 40.58% |
| [Sekai.BookMarkUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs) | [`public static UniTask ShowBookMarkListDialog(BookMarkService bookMarkService, Action<UserStoryEpisodeBookmark> onPlayBookMark, Action onCancel, Nullable<int> selectTalkId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkUtility.cs#L235) | 15/37 | 40.54% |
| [Sekai.ScreenLayerPracticeCardSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L1130) | 38/94 | 40.43% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static MasterVirtualLiveBeginnerSchedule GetDisplayedBeginnerSchedule(MasterVirtualLive master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L616) | 76/188 | 40.43% |
| [Sekai.CharacterArchive.State.CardState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/CardState.cs#L670) | 23/57 | 40.35% |
| [Sekai.CharacterArchive.State.StampState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/StampState.cs) | [`public override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/State/StampState.cs#L425) | 23/57 | 40.35% |
| [Sekai.RankLive.Result.ScreenLayerRankLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs) | [`protected override void SetScreenData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Result/ScreenLayerRankLiveResult.cs#L1021) | 123/305 | 40.33% |
| [Sekai.StoryFavorite.ScreenLayerAddStoryFavorite](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs) | [`private StoryFavoriteSelectListView.ViewData[] GetFilteredEvents()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs#L312) | 220/546 | 40.29% |
| [Sekai.UI.UIPartsLeftTabListCellView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsLeftTabListCellView.cs) | [`public void SetLockBalloon(bool showsBalloon, string text)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsLeftTabListCellView.cs#L72) | 35/87 | 40.23% |
| [Sekai.MusicItemData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicItemData.cs) | [`private void InitializePlayLevelTable()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicItemData.cs#L293) | 39/97 | 40.21% |
| [Sekai.Core.VirtualLive.LivePerformanceManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/LivePerformanceManager.cs) | [`public void Setup(VirtualLiveController controller)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/LivePerformanceManager.cs#L739) | 47/117 | 40.17% |
| [Sekai.ScreenLayerPracticeCardSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs) | [`private void InitializeSortFilterSetting()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerPracticeCardSelect.cs#L385) | 139/347 | 40.06% |
| [Sekai.Core.Live.RankLiveController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Live/RankLiveController.cs) | [`protected override void OnAwake()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Live/RankLiveController.cs#L98) | 171/427 | 40.05% |
| [Sekai.AreaMobEmitter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs) | [`public void Initialize(AreaMobResourceContainer mobPool)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs#L251) | 64/160 | 40.00% |
| [Sekai.CharacterArchive.Voice.VoiceState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs) | [`public override void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs#L574) | 24/60 | 40.00% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs) | [`public void ResetCamera()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs#L734) | 8/20 | 40.00% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailModel.cs) | [`public void AddPreviewCurrentMusicTime(float time)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailModel.cs#L19) | 4/10 | 40.00% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void SyncWithMusicPlayback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L73) | 4/10 | 40.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L974) | 4/10 | 40.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void IsOverPrioritySomeCharacter(bool isOverPrioritySomeCharacter)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L5902) | 4/10 | 40.00% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public void TutorialResetMoveRest()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L11401) | 4/10 | 40.00% |
| [Sekai.RankLive.Matching.ScreenLayerRankLiveMatching](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs) | [`public MatchingSubState GetCurrentSubStateType()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs#L25) | 20/50 | 40.00% |
| [Sekai.UIPartsSelectNumberItemCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsSelectNumberItemCell.cs) | [`public void Setup(UIPartsSelectNumberItemCell.ViewData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsSelectNumberItemCell.cs#L174) | 28/70 | 40.00% |
| [Sekai.MusicScoreMaker.Ingame.Views.NotePreviewPool](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/NotePreviewPool.cs) | [`private void UpdateSiblingIndices()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/NotePreviewPool.cs#L792) | 154/386 | 39.90% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private static void TrySetTalkDataSubCharacter(NPCAvatarAITalkData talkData, int mainCharacterUnitId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L10659) | 57/143 | 39.86% |
| [Sekai.UIPartsMusicLevelUnit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicLevelUnit.cs) | [`public void Setup(MusicDifficulty difficulty, int musicLevel, int cellNum, bool isPlus = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicLevelUnit.cs#L27) | 33/83 | 39.76% |
| [Sekai.Core.VirtualLive.AvatarManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/AvatarManager.cs) | [`public void OnItemAction(int itemId, VirtualLiveCurrencyType currencyType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/AvatarManager.cs#L431) | 112/282 | 39.72% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListContent.cs) | [`protected override void CreateItemDataList(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListContent.cs#L45) | 26/66 | 39.39% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs) | [`public static MusicScoreFilterData CreateDefaultFilterData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDataFactory.cs#L212) | 13/33 | 39.39% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetStreamingLiveMusicItemModelName(string bundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L4910) | 18/46 | 39.13% |
| [Sekai.CharacterArchive.AnotherVocalPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/AnotherVocalPage.cs) | [`public AnotherVocalPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/AnotherVocalPage.cs#L6) | 9/23 | 39.13% |
| [Sekai.CharacterArchive.AreaTalkPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/AreaTalkPage.cs) | [`public AreaTalkPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/AreaTalkPage.cs#L6) | 9/23 | 39.13% |
| [Sekai.CharacterArchive.CardPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CardPage.cs) | [`public CardPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CardPage.cs#L6) | 9/23 | 39.13% |
| [Sekai.CharacterArchive.CostumeColorPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CostumeColorPage.cs) | [`public CostumeColorPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CostumeColorPage.cs#L6) | 9/23 | 39.13% |
| [Sekai.CharacterArchive.CostumePage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CostumePage.cs) | [`public CostumePage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/CostumePage.cs#L6) | 9/23 | 39.13% |
| [Sekai.CharacterArchive.StampPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/StampPage.cs) | [`public StampPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/StampPage.cs#L6) | 9/23 | 39.13% |
| [Sekai.Live2D.UIModelView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/UIModelView.cs) | [`public void SetUp(int character2dId, string costumeType, ScenarioModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/UIModelView.cs#L82) | 9/23 | 39.13% |
| [Sekai.Movie.Player.MoviePlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/Player/MoviePlayer.cs) | [`private void Initialize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/Player/MoviePlayer.cs#L108) | 9/23 | 39.13% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private bool ShouldSyncWithLiveMusic()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L833) | 9/23 | 39.13% |
| [Sekai.UI.UIPartsThumbnailWithBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsThumbnailWithBalloon.cs) | [`private void OnClick()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsThumbnailWithBalloon.cs#L11) | 69/177 | 38.98% |
| [Sekai.CardViewDataBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs) | [`public CardViewDataBase(PlayerInfo playerInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardViewDataBase.cs#L72) | 19/49 | 38.78% |
| [Sekai.Result.ScreenLayerFreeLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerFreeLiveResult.cs) | [`private void OnFinishTournamentLiveClearAPI(APICore<UserPreliminaryTournamentLiveClearRequest, UserPreliminaryTournamentLiveClearResponse> param)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerFreeLiveResult.cs#L743) | 168/434 | 38.71% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs) | [`private void InvokeAnnouceFromServerData(NoticeGroup.MessageType messageType, NoticeGroupServerDataElement serverData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs#L393) | 39/101 | 38.61% |
| [Sekai.Live2D.ScenarioModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs) | [`public override void ChangeFacial(string motionName, float blendTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs#L31) | 5/13 | 38.46% |
| [Sekai.Live2D.ScenarioModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs) | [`public override void ChangeFacial(string motionName, float blendTime, PlayableAnimatorLoopType loopType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs#L41) | 5/13 | 38.46% |
| [Sekai.Live2D.ScenarioModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs) | [`public override void ChangeFacialForce(string motionName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs#L51) | 5/13 | 38.46% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs) | [`protected override void OnExited()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetail.cs#L96) | 5/13 | 38.46% |
| [Sekai.Mysekai.NPCTalkReservationUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCTalkReservationUtility.cs) | [`public static bool TryReserve(NPCAvatarPresenter member, NPCTalkReservation reservation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCTalkReservationUtility.cs#L398) | 10/26 | 38.46% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void MoveMainDeck(PointerGestureData gestureData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L296) | 5/13 | 38.46% |
| [Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/ScreenLayerSuperVirtualLiveLobbyHeader.cs) | [`private bool get_IsPrivateRoom()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/ScreenLayerSuperVirtualLiveLobbyHeader.cs#L1188) | 20/52 | 38.46% |
| [Sekai.Live2D.ScenarioModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs) | [`protected override void OnFinishMotion(string motionName, int loopCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModel.cs#L376) | 31/81 | 38.27% |
| [Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs) | [`private void SetScreenData(PutUserLiveResultResponce result)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/ScreenLayerCheerfulCarnivalLiveResult.cs#L795) | 130/340 | 38.24% |
| [Sekai.GachaAppealContentPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs) | [`private void Prepare()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L343) | 77/203 | 37.93% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`protected override void CreateData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L101) | 22/58 | 37.93% |
| [Sekai.DeckCardView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs) | [`public override void Setup(CardDeckCutOutViewDataBase data, Action<CardDeckCutOutViewDataBase> onClick, Action<CardDeckCutOutViewDataBase> onLongPress)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L454) | 47/125 | 37.60% |
| [Sekai.CharacterArchive.Voice.CharacterArchiveVoicePlayPairTextView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CharacterArchiveVoicePlayPairTextView.cs) | [`private float GetContentsWidth(RectTransform marqueeTarget)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/CharacterArchiveVoicePlayPairTextView.cs#L11) | 6/16 | 37.50% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs) | [`public void RefreshMusicScoreReviewButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs#L467) | 24/64 | 37.50% |
| [Sekai.RankLive.Matching.OtherScreenState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/OtherScreenState.cs) | [`public void OnUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/OtherScreenState.cs#L43) | 18/48 | 37.50% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`private void OnInstantiateArea()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L4587) | 12/32 | 37.50% |
| [Sekai.MusicMyListContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListContent.cs) | [`protected override void UpdateHighlightedCellData(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListContent.cs#L156) | 61/163 | 37.42% |
| [Sekai.MusicMyListSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListSelectContent.cs) | [`protected override void UpdateHighlightedCellData(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListSelectContent.cs#L158) | 61/163 | 37.42% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void PlaySEOneShot(string cueName, int priority = 0)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L1908) | 62/166 | 37.35% |
| [Sekai.LivePerformance.CharacterMonitorTrack](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs) | [`public void SetActiveTargetMesh(bool active)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs#L560) | 45/121 | 37.19% |
| [Sekai.CustomProfile.FullSizeCardContentView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs) | [`protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail, bool useMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/FullSizeCardContentView.cs#L11) | 20/54 | 37.04% |
| [Sekai.MasterMusicVocalModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterMusicVocalModel.cs) | [`private string GetVocalInfoStr()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterMusicVocalModel.cs#L175) | 177/479 | 36.95% |
| [Sekai.EventLiveResult.WorldBloomEventResultScoreBonus](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventLiveResult/WorldBloomEventResultScoreBonus.cs) | [`public void Setup(MasterEvent masterEvent, UserDeck deck, MasterWorldBloom worldBloom)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventLiveResult/WorldBloomEventResultScoreBonus.cs#L380) | 109/295 | 36.95% |
| [Sekai.Mysekai.NPCAvatarAIModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarAIModel.cs) | [`private void ForceInterruptNoneTalkFixtureAction(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarAIModel.cs#L109) | 82/222 | 36.94% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`private IEnumerator PollingUpdateClientInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L4105) | 7/19 | 36.84% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs) | [`private IEnumerator DownloadMain()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L1242) | 7/19 | 36.84% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs) | [`public IEnumerator WaitForAllLoadBundleElementFinished()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L3209) | 7/19 | 36.84% |
| [Sekai.BGMPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BGMPlayer.cs) | [`private IEnumerator StartFadeLoopCore(int channelIndex, float fadeTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BGMPlayer.cs#L1010) | 7/19 | 36.84% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`protected override IEnumerator UnloadModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L180) | 7/19 | 36.84% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private IEnumerator SendPresentAfterProcess(string userId, MasterBoostPresent boostPresent)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L1425) | 7/19 | 36.84% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private IEnumerator ToVersusMatchingReady()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L1438) | 7/19 | 36.84% |
| [Sekai.CommandAnimator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs) | [`private IEnumerator WaitAllStop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs#L1788) | 7/19 | 36.84% |
| [Sekai.Core.Streaming.VirtualItemTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs) | [`private void ClearOverride()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/VirtualItemTargetMixerBehaviour.cs#L11) | 7/19 | 36.84% |
| [Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentRecordList.cs) | [`public override void UpdateView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentRecordList.cs#L671) | 7/19 | 36.84% |
| [Sekai.RankLive.Realtime.RankMatchRoomMatchingController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Realtime/RankMatchRoomMatchingController.cs) | [`private IEnumerator PingCoroutine()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Realtime/RankMatchRoomMatchingController.cs#L204) | 7/19 | 36.84% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void SetupSupportDeckEditView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1358) | 35/95 | 36.84% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`private IEnumerator AnnounceDecidedMember()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L53) | 7/19 | 36.84% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`private IEnumerator HandleMusicSelection()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L231) | 7/19 | 36.84% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs) | [`private IEnumerator PopUIScreen(bool isWaitExitAnimation = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs#L3933) | 7/19 | 36.84% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs) | [`private IEnumerator PreloadUIScreenCore(MenuScreenType screenType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs#L4009) | 7/19 | 36.84% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`protected IEnumerator Rejoin()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L556) | 7/19 | 36.84% |
| [Sekai.BookMarkListDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkListDialog.cs) | [`public void Setup(UserStoryEpisodeBookmark[] userStoryEpisodeBookmarkList, StoryType[] storyTypes, Action<UserStoryEpisodeBookmark> onDeleteBookMark, Action<UserStoryEpisodeBookmark> onRenameBookMark, Action<UserStoryEpisodeBookmark> onPlayBookMark, int selectIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BookMarkListDialog.cs#L20) | 50/136 | 36.76% |
| [Sekai.AdRewardManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AdRewardManager.cs) | [`public void CompleteDisplayAd(AppLovinManager.AppLovinAdState result)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AdRewardManager.cs#L81) | 109/297 | 36.70% |
| [Sekai.AreaMobEmitter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs) | [`public void InitializeForDebug(AreaMobResourceContainer mobPool)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs#L341) | 66/180 | 36.67% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static ValueTuple<long, long> GetLatestBeginnerLiveSchedule(MasterVirtualLiveBeginnerSchedule schedule)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L1171) | 76/208 | 36.54% |
| [Sekai.MultiLiveMatchingRoomPlayerCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs) | [`public void Setup(PlayerInfo data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L243) | 69/189 | 36.51% |
| [Sekai.CharacterArchive.Voice.VoiceState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs) | [`private void SetupCategoryTab()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs#L899) | 33/91 | 36.26% |
| [Sekai.Core.Streaming.StreamingLiveMessageBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs) | [`private void OnPlayerMessageUpdate(Vector3 stageCenterPosition, Vector3 displayPositionOffset, bool addTargetHeight, bool placeAtTarget)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingLiveMessageBalloon.cs#L201) | 51/141 | 36.17% |
| [Sekai.CustomProfile.SelectCardState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs) | [`private void OnSelectedCard(UserCard selectedCard, bool afterSpecialTraining, bool isMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs#L358) | 17/47 | 36.17% |
| [Sekai.Core.Streaming.CommentTargetMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs) | [`private void ClearOverride()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/CommentTargetMixerBehaviour.cs#L11) | 19/53 | 35.85% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`private void PlayTopicDialog(List<MasterTopic> topicList, Action<bool> onFinish)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L5017) | 211/591 | 35.70% |
| [Sekai.Core.Streaming.LightColorOverridePreset](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorOverridePreset.cs) | [`public void DeepCopy(LightColorOverridePreset preset)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorOverridePreset.cs#L19) | 54/152 | 35.53% |
| [Sekai.UI.UIPartsEventBreakTimeGauge](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsEventBreakTimeGauge.cs) | [`public void UpdateBalloonMassage(EventBreakTimeViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsEventBreakTimeGauge.cs#L335) | 33/93 | 35.48% |
| [Sekai.Honor.UIPartsHonorImageViewModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Honor/UIPartsHonorImageViewModel.cs) | [`public bool EnableDedicatedFrame()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Honor/UIPartsHonorImageViewModel.cs#L25) | 24/68 | 35.29% |
| [Sekai.MusicScoreMaker.OutGame.Search.Model.ScreenLayerMusicScoreMakerSearchModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs) | [`public ScreenLayerMusicScoreMakerSearchModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Model/ScreenLayerMusicScoreMakerSearchModel.cs#L6) | 12/34 | 35.29% |
| [Sekai.ScreenLayerWaitingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerWaitingRoom.cs) | [`protected override void OnInitComponent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerWaitingRoom.cs#L817) | 48/136 | 35.29% |
| [Sekai.SuperVirtualLive.LiveMultiplayController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs) | [`public void Setup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveMultiplayController.cs#L236) | 110/312 | 35.26% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs) | [`private void UpdateCell(ListViewItem viewItem, int dataIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs#L604) | 13/37 | 35.14% |
| [Sekai.UITextTypingPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UITextTypingPlayer.cs) | [`public void Play(string text, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UITextTypingPlayer.cs#L79) | 13/37 | 35.14% |
| [Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs) | [`protected override void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs#L799) | 53/151 | 35.10% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`private void SetButtonCallback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L2501) | 41/117 | 35.04% |
| [Sekai.Core.Streaming.StreamingExpressionTrack](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingExpressionTrack.cs) | [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingExpressionTrack.cs#L23) | 190/544 | 34.93% |
| [Sekai.CompleteReadExpRewardDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CompleteReadExpRewardDialog.cs) | [`public void Setup(int beforeTotalExp, int afterTotalExp)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CompleteReadExpRewardDialog.cs#L171) | 30/86 | 34.88% |
| [Sekai.Mysekai.NPCTweetUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCTweetUtility.cs) | [`public static int ApplyCommonSomeCharacterTweetExpression(MasterMysekaiCharacterTalk masterTalk, MasterMysekaiCharacterTalkTweet masterTweet)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCTweetUtility.cs#L6) | 32/92 | 34.78% |
| [Sekai.AreaMobResourceContainer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobResourceContainer.cs) | [`public void AddPool(AreaMobResourceContainer.MobType type, AreaDataController areaDataController, CharacterCacheData mobResource, AreaClock clock, int count)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobResourceContainer.cs#L19) | 67/193 | 34.72% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`public void BlendActionSet()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L269) | 17/49 | 34.69% |
| [Sekai.Result.ScreenLayerFreeLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerFreeLiveResult.cs) | [`private void OnFinishLiveClearAPI(APICore<UserLiveClearRequest, UserLiveClearResponse> param)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerFreeLiveResult.cs#L288) | 285/829 | 34.38% |
| [Sekai.GachaAppealContentSeqItem](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentSeqItem.cs) | [`public virtual void Play()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentSeqItem.cs#L194) | 23/67 | 34.33% |
| [Sekai.ScreenLayerMultiLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs) | [`private void UpdateScoreConfirmCellViewData(string userId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveFinalConfirmation.cs#L4114) | 81/237 | 34.18% |
| [Sekai.UI.MusicSelectGridCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/MusicSelectGridCell.cs) | [`private void UpdatePlayLv(MusicDifficulty difficultyType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/MusicSelectGridCell.cs#L727) | 69/203 | 33.99% |
| [Sekai.SupportDeckEditCardSelectView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SupportDeckEditCardSelectView.cs) | [`public void Setup(MasterEvent masterEvent, SupportDeckData supportDeckData, CardDeckCutOutViewDataBase currentData, CardDeckCutOutViewDataBase changedData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SupportDeckEditCardSelectView.cs#L21) | 72/212 | 33.96% |
| [Sekai.GachaAppealContentPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs) | [`private void OnFinishContent(ScreenGachaUniqueContainer content)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L248) | 41/121 | 33.88% |
| [Sekai.VirtualLiveSettingSkinPage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveSettingSkinPage.cs) | [`private void CreateData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveSettingSkinPage.cs#L34) | 168/496 | 33.87% |
| [Sekai.ScreenLayerArchiveEventSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerArchiveEventSelect.cs) | [`private bool IsUnReadStory(int storyId, IMasterStory masterStory, StoryType storyType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerArchiveEventSelect.cs#L1600) | 87/257 | 33.85% |
| [Sekai.RankLive.Matching.ScreenLayerRankLiveMatching](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs) | [`public void GotoLiveGame(int musicDifficultyId, bool isOriginalMember, int vocalId, RankLivePlayerInfoPayload ownInfo, RankLivePlayerInfoPayload opponentInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/ScreenLayerRankLiveMatching.cs#L61) | 93/275 | 33.82% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static Dictionary<int, MasterVirtualLive> GetPastLiveMap(int intervalDay, int offset = 0)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L2065) | 62/184 | 33.70% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs) | [`private IEnumerator LoadAreaItemAsync(int areaId, Action onError)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs#L1645) | 7/21 | 33.33% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs) | [`private IEnumerator LoadWorldTreeAsync(int areaId, Action onError)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs#L1701) | 7/21 | 33.33% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs) | [`private IEnumerator StartAreaChangeTransition(AreaTransitioner.TransitionType transitionType, Action onFinished, Vector3 uiLocalPosition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs#L3661) | 7/21 | 33.33% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`public IEnumerator RemoveUnnecessaryAssetBundles(string version)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L4122) | 7/21 | 33.33% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`public void DownloadResourceList(AssetBundleManager.DownloadResourceResultHandler onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L1230) | 9/27 | 33.33% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs) | [`private IEnumerator LoadMain(AssetManager.BundleElementLoadDevice device)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L2348) | 7/21 | 33.33% |
| [Sekai.AssetManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs) | [`private IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo downloadInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetManager.cs#L2931) | 7/21 | 33.33% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`public override IEnumerator Destroy()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L59) | 8/24 | 33.33% |
| [Sekai.CharacterRankExpLayout](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpLayout.cs) | [`public UniTask CheckAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpLayout.cs#L11) | 9/27 | 33.33% |
| [Sekai.ColorFader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs) | [`private IEnumerator PlaySimpleAlphaFade(float targetAlpha, float delay, float duration, Action onFinish)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs#L576) | 7/21 | 33.33% |
| [Sekai.ColorFader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs) | [`private IEnumerator PlaySimpleFade(Color targetColor, float delay, float duration, Action onFinish)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs#L590) | 7/21 | 33.33% |
| [Sekai.Common1ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs) | [`protected override void OnCloseExternal()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs#L148) | 1/3 | 33.33% |
| [Sekai.Common1ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs) | [`public string get_TitleText()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs#L323) | 3/9 | 33.33% |
| [Sekai.Common1ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs) | [`public void set_TitleKey(string value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs#L333) | 3/9 | 33.33% |
| [Sekai.Common1ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs) | [`public void set_TitleText(string value)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common1ButtonDialog.cs#L343) | 3/9 | 33.33% |
| [Sekai.Common2ButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common2ButtonDialog.cs) | [`protected override void OnCloseExternal()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Common2ButtonDialog.cs#L155) | 1/3 | 33.33% |
| [Sekai.CommonMultiButtonDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommonMultiButtonDialog.cs) | [`protected override void OnCloseExternal()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommonMultiButtonDialog.cs#L366) | 1/3 | 33.33% |
| [Sekai.Core.Streaming.UniqueEffectBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/UniqueEffectBehaviour.cs) | [`static UniqueEffectBehaviour()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/UniqueEffectBehaviour.cs#L6) | 6/18 | 33.33% |
| [Sekai.Live.Background3DPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/Background3DPlayer.cs) | [`public void Setup(bool isCreateNode, MusicVideoData mvData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/Background3DPlayer.cs#L335) | 70/210 | 33.33% |
| [Sekai.Menu.InventoryPamphletDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Menu/InventoryPamphletDetailDialog.cs) | [`public IEnumerator Initialize(string assetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Menu/InventoryPamphletDetailDialog.cs#L11) | 7/21 | 33.33% |
| [Sekai.MultiLiveMusicShuffleListView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMusicShuffleListView.cs) | [`private IEnumerator SnapSelectedCell(MultiLiveMusicShuffleListCell cell)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMusicShuffleListView.cs#L361) | 7/21 | 33.33% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScorePreview](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs) | [`public void SetHideNoInGameNotes(bool hide)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScorePreview.cs#L1214) | 3/9 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void UpdatePreviewPlayback()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L1038) | 7/21 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void Dispose()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L166) | 12/36 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void InitializeInAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L267) | 3/9 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs) | [`public void ShowReviewedBalloon()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs#L615) | 3/9 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerMyMusicScoreForCreateModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMyMusicScoreForCreateModel.cs) | [`public ScreenLayerMusicScoreMakerMyMusicScoreForCreateModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/ScreenLayerMusicScoreMakerMyMusicScoreForCreateModel.cs#L6) | 12/36 | 33.33% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public void Setup(MusicScoreDetailViewData viewData, Action onFinishRefreshAnimation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L59) | 7/21 | 33.33% |
| [Sekai.Mysekai.NPCAvatarModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs) | [`public void Setup(int characterUnitId, float updateInterval, float pauseSeconds, ITalkCharacter talkCharacter, MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion, int visitCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarModel.cs#L333) | 4/12 | 33.33% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`public NpcBehaviourEditorDebugData get_NpcAvatarDebugData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L12188) | 5/15 | 33.33% |
| [Sekai.Mysekai.NPCCommonSomeCharacterTalkUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCCommonSomeCharacterTalkUtility.cs) | [`public static bool TryRecruitMember(NPCAvatarPresenter member, NPCAvatarAITalkData memberTalkData, NPCAvatarAITalkData mainPlanTalkData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCCommonSomeCharacterTalkUtility.cs#L897) | 23/69 | 33.33% |
| [Sekai.Mysekai.Timeline.NPCFixtureTimelineController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs) | [`public NPCFixtureTimelineController()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Timeline/NPCFixtureTimelineController.cs#L20) | 5/15 | 33.33% |
| [Sekai.PlatformAuth.IOSAppleAccountAuthenticator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlatformAuth/IOSAppleAccountAuthenticator.cs) | [`public void SignOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlatformAuth/IOSAppleAccountAuthenticator.cs#L292) | 3/9 | 33.33% |
| [Sekai.PlatformAuth.IOSGoogleAccountAuthenticator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlatformAuth/IOSGoogleAccountAuthenticator.cs) | [`public void SignOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlatformAuth/IOSGoogleAccountAuthenticator.cs#L113) | 3/9 | 33.33% |
| [Sekai.RankLive.Matching.AnnounceMusicState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/AnnounceMusicState.cs) | [`public void OnUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/AnnounceMusicState.cs#L164) | 4/12 | 33.33% |
| [Sekai.RankLive.Matching.FindOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs) | [`private UniTask GoToFixOpponentState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FindOpponentState.cs#L12) | 10/30 | 33.33% |
| [Sekai.RankLive.Realtime.Utility.RankMatchRoomMatchmakerUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Realtime/Utility/RankMatchRoomMatchmakerUtility.cs) | [`public static RankConditionPayload CreateRankConditionPayload(int myRank, int scaleUpLimit, int scaleDownLimit)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Realtime/Utility/RankMatchRoomMatchmakerUtility.cs#L30) | 1/3 | 33.33% |
| [Sekai.ScreenLayerCardDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs) | [`public void OnClickIllustZoomOut()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCardDetail.cs#L1087) | 19/57 | 33.33% |
| [Sekai.ScreenLayerDeckEditBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEditBase.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEditBase.cs#L123) | 1/3 | 33.33% |
| [Sekai.Service.GetMysekaiHousingCompetitionSubmitService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GetMysekaiHousingCompetitionSubmitService.cs) | [`public GetMysekaiHousingCompetitionSubmitService(string submitId, bool isBackNumber)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Service/GetMysekaiHousingCompetitionSubmitService.cs#L6) | 2/6 | 33.33% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public bool IsFadingVirtualLiveLoop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L817) | 3/9 | 33.33% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void ResumeIngameSe()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2556) | 3/9 | 33.33% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs) | [`private void UpdateCurrentAnnounce(NoticeGroup.MessageType messageType, byte targetUserType, byte targetPlace, ref OperationNoticeAnnouceData announceData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs#L1294) | 14/42 | 33.33% |
| [Sekai.UI.UIPartsThumbnailWithBalloon](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsThumbnailWithBalloon.cs) | [`public void SetupFontAsset()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/UIPartsThumbnailWithBalloon.cs#L218) | 3/9 | 33.33% |
| [Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs) | [`public override UniTask Unload()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L381) | 8/24 | 33.33% |
| [Sekai.UIPartsCardSmallStill](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs) | [`public void Unload()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsCardSmallStill.cs#L254) | 3/9 | 33.33% |
| [Sekai.UserLiveCharacterArchiveVoiceModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserLiveCharacterArchiveVoiceModel.cs) | [`public bool IsAlreadyRead(MasterCharacterArchiveVoiceModel characterArchiveVoice)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UserLiveCharacterArchiveVoiceModel.cs#L208) | 4/12 | 33.33% |
| [Sekai.CachedMaserDataAll](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CachedMaserDataAll.cs) | [`public void Create(SuiteMaster masterDataAll)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CachedMaserDataAll.cs#L50) | 5320/16166 | 32.91% |
| [Sekai.ChallengeLiveFinalConfirmDeckView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveFinalConfirmDeckView.cs) | [`public void Setup(ChallengeLiveFinalConfirmDeckView.DeckData deckData, TotalPowerDataModel totalPowerData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ChallengeLiveFinalConfirmDeckView.cs#L147) | 485/1483 | 32.70% |
| [Sekai.RankLive.Matching.FinalConfirmationState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs) | [`private void OnEndCountDown()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/FinalConfirmationState.cs#L607) | 34/104 | 32.69% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`public void PlayActionSet(float progressTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L1825) | 45/139 | 32.37% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`private void OnClickPlayStoryButton(int lastOpenedSpecialStoryCellViewDataId, int specialStoryId, UniTaskCompletionSource<MasterSpecialStoryEpisode> uniTaskCompletionSource)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L3911) | 39/121 | 32.23% |
| [Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentRecordList.cs) | [`private void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentRecordList.cs#L637) | 18/56 | 32.14% |
| [Sekai.MusicDifficultyClearStatusInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicDifficultyClearStatusInfo.cs) | [`public void Setup(MasterMusicAllModel musicAll, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic, Dictionary<string, MusicClearStatus> customScoreClearStatusDic)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicDifficultyClearStatusInfo.cs#L11) | 17/53 | 32.08% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void OnResetMainDeck()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L663) | 17/53 | 32.08% |
| [Sekai.BaseMusicSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BaseMusicSelectContent.cs) | [`public void UpdateView(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BaseMusicSelectContent.cs#L326) | 29/91 | 31.87% |
| [Sekai.CommandAnimator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs) | [`public virtual void Stop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs#L1601) | 97/305 | 31.80% |
| [Sekai.SuperVirtualLive.LobbyPlayerController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerController.cs) | [`protected override StateBehaviour MoveState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerController.cs#L186) | 12/38 | 31.58% |
| [Sekai.MusicViewDataBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicViewDataBase.cs) | [`private void SetupPlayLevelTable(int validDifficultyCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicViewDataBase.cs#L2473) | 45/143 | 31.47% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`public void In()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L203) | 278/884 | 31.45% |
| [Sekai.Core.Streaming.StageManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs) | [`public void UpdateStageLight(float intensity)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs#L3294) | 11/35 | 31.43% |
| [Sekai.Live2D.ScenarioModelView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModelView.cs) | [`public void SetUp(ScenarioCharacterResourceSet resourceSet, ScenarioModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModelView.cs#L491) | 11/35 | 31.43% |
| [Sekai.Live2D.ScenarioModelView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModelView.cs) | [`public void SetUp(int character2dId, string costumeType, ScenarioModel model)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live2D/ScenarioModelView.cs#L518) | 11/35 | 31.43% |
| [Sekai.MasterPenlightColorModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterPenlightColorModel.cs) | [`private string GetCharacterSmallIconSpriteName()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MasterPenlightColorModel.cs#L60) | 33/105 | 31.43% |
| [Sekai.ScreenLayerEventStorySelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs) | [`protected override void CreateStoryList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerEventStorySelect.cs#L72) | 33/105 | 31.43% |
| [Sekai.CharacterArchive.Mysekai.MysekaiState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/MysekaiState.cs) | [`private UniTask InitializeTalkDataList(int pageCharacterId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/MysekaiState.cs#L1024) | 10/32 | 31.25% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateMainDeckResetButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1713) | 20/64 | 31.25% |
| [Sekai.ScreenLayerMultiLiveMatchingRoom](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs) | [`private void ResetViewState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMultiLiveMatchingRoom.cs#L1709) | 10/32 | 31.25% |
| [Sekai.UIPartsMusicDifficultyPlayLevel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs) | [`public void Setup(MusicDifficulty musicDifficulty, int playLevel, bool isPlus = false, Nullable<float> plusSizeRate)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIPartsMusicDifficultyPlayLevel.cs#L239) | 28/90 | 31.11% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.NewArrivalMusicScoreListSelectView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectView.cs) | [`public override UniTask RefreshAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/NewArrivalMusicScoreListSelectView.cs#L104) | 9/29 | 31.03% |
| [Sekai.EventLiveResult.EventResultScoreBonus](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventLiveResult/EventResultScoreBonus.cs) | [`public void Setup(int eventId, UserDeck deck)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventLiveResult/EventResultScoreBonus.cs#L150) | 71/229 | 31.00% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private void OnFinishUserMultiLiveClearAPI(APICore<UserMultiLiveClearRequest, UserMultiLiveClearResponse> param)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs#L1236) | 310/1000 | 31.00% |
| [Sekai.Mysekai.MultiFixtureActionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MultiFixtureActionLowerState.cs) | [`protected override void OnEnter()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MultiFixtureActionLowerState.cs#L481) | 70/226 | 30.97% |
| [Sekai.CommandAnimator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs) | [`protected void SetupAutoStop()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs#L1519) | 34/110 | 30.91% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateMainDeckSettingButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1753) | 17/55 | 30.91% |
| [Sekai.ArchiveEventStoryCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ArchiveEventStoryCell.cs) | [`private bool CheckUnread()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ArchiveEventStoryCell.cs#L23) | 162/526 | 30.80% |
| [Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailViewData.cs) | [`public SearchDetailViewData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Category/Content/SearchDetailViewData.cs#L6) | 8/26 | 30.77% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void InitializeHFSMForGuest()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L5046) | 8/26 | 30.77% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void SetupForDetail()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L731) | 23/75 | 30.67% |
| [Sekai.CharacterArchive.Voice.VoiceState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs) | [`private void RefreshPage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/VoiceState.cs#L781) | 51/167 | 30.54% |
| [Sekai.ActionSetController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ActionSetController.cs) | [`public IEnumerator LoadActionSetAndCharactersAsync(Action onError, Dictionary<string, CharacterCacheData> characterCacheMap, HashSet<string> destroyMobNames)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ActionSetController.cs#L876) | 7/23 | 30.43% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`private IEnumerator DownloadResourceListProduction(string version, Action<UnityWebRequestClient> onFinished, bool saveAssetBundleInfo = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L1246) | 7/23 | 30.43% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`private IEnumerator ParallelDownload(AssetBundleManager.ParallelDownloadContainer[] dlContainers, int myIndex, AssetBundleManager.DownloadEventHandler onError)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L3934) | 7/23 | 30.43% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`public IEnumerator IsRequireBundleListDownloadInfo(string[] bundleNames, float delay, int intervalCount, Action<bool> callback)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L3202) | 7/23 | 30.43% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`public IEnumerator LoadAssetBundleAsyncCore(string bundleName, Action<AssetBundleResource> onFinished, uint readBufferSize = 65536)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L3446) | 7/23 | 30.43% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`public IEnumerator ChangeModelCore(LiveCharacterModelData modelData, Action onFinished, bool immediateAssetBundle = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L44) | 7/23 | 30.43% |
| [Sekai.ColorFader](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs) | [`private IEnumerator PlayChainFade(Color[] targetColors, float delay, float oneFadeDuration, Action onFinish)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ColorFader.cs#L524) | 7/23 | 30.43% |
| [Sekai.Menu.InventoryStreamingLiveItemView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Menu/InventoryStreamingLiveItemView.cs) | [`private void SetupCellData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Menu/InventoryStreamingLiveItemView.cs#L249) | 14/46 | 30.43% |
| [Sekai.UITextTypingPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UITextTypingPlayer.cs) | [`public IEnumerator PlayCore(string text, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UITextTypingPlayer.cs#L109) | 7/23 | 30.43% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`private static void ShowVirtualLiveRewardsDialog(VirtualLiveRewardData reward, Action finished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L3717) | 34/112 | 30.36% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public Vector3 CalcItemTargetPositionOtherPlayer()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L353) | 26/86 | 30.23% |
| [Sekai.DeckCardView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs) | [`private bool SetupCardImage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckCardView.cs#L536) | 26/86 | 30.23% |
| [Sekai.ScenarioPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioPlayer.cs) | [`private void OnClickBookMark()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScenarioPlayer.cs#L4793) | 44/146 | 30.14% |
| [Sekai.ApplicationLogFile](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLogFile.cs) | [`public IEnumerable<byte[]> ReadDesc()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ApplicationLogFile.cs#L26) | 6/20 | 30.00% |
| [Sekai.AreaMobEmitter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs) | [`public void UpdateParam()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaMobEmitter.cs#L1117) | 66/220 | 30.00% |
| [Sekai.Core.VirtualLive.FinalState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/FinalState.cs) | [`public override void PreLoad(int index, LivePerformanceManager manager)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/FinalState.cs#L180) | 6/20 | 30.00% |
| [Sekai.ScreenLayerMission](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMission.cs) | [`private void CheckData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerMission.cs#L87) | 215/717 | 29.99% |
| [Sekai.AssetBundleNames](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs) | [`public static string GetModel3DMotionBundleName(MasterGameCharacterUnit character, Model3dMotionType motionType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleNames.cs#L3386) | 35/117 | 29.91% |
| [Sekai.Core.Streaming.StreamingExpressionMixerBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingExpressionMixerBehaviour.cs) | [`private void SetupFromBindingObject()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StreamingExpressionMixerBehaviour.cs#L413) | 55/185 | 29.73% |
| [Sekai.MusicMyListSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListSelectContent.cs) | [`protected override void CreateItemDataList(CategoryTabType tabType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicMyListSelectContent.cs#L50) | 11/37 | 29.73% |
| [Sekai.BaseMusicSelectContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BaseMusicSelectContent.cs) | [`protected void SetCellData()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BaseMusicSelectContent.cs#L204) | 21/71 | 29.58% |
| [Sekai.SuperVirtualLive.PlayerManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerManager.cs) | [`public void UpdateManager()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerManager.cs#L3453) | 88/298 | 29.53% |
| [Sekai.AreaObjectStatic](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectStatic.cs) | [`public void Setup(AreaDataController dataController)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectStatic.cs#L202) | 5/17 | 29.41% |
| [Sekai.Mysekai.ImmediatelyTimelineLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ImmediatelyTimelineLowerState.cs) | [`public ImmediatelyTimelineLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext, string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ImmediatelyTimelineLowerState.cs#L6) | 5/17 | 29.41% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`protected override void OnFinishStartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs#L609) | 5/17 | 29.41% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs) | [`private IEnumerator PushUIScreenCore(MenuScreenType screenType, bool isWaitExitAnimation = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs#L4191) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendAdmissionLimit(NoticeGroup.AdmissionType admissionType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs#L1163) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendEmergency(NoticeGroup.EmergencyType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs#L1188) | 5/17 | 29.41% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendStageOpen(NoticeGroup.StageState state)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs#L1222) | 5/17 | 29.41% |
| [Sekai.TitleContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TitleContent.cs) | [`public UniTask Setup()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TitleContent.cs#L519) | 10/34 | 29.41% |
| [Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs) | [`protected virtual void OnFilterOK()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1453) | 95/325 | 29.23% |
| [Sekai.MusicSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs) | [`private void SetupListView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicSelect.cs#L477) | 37/127 | 29.13% |
| [Sekai.StreamingLive.LobbyCutscenePlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyCutscenePlayer.cs) | [`public void Setup(Transform root, GameObject lobby, AudienceAvatar audienceAvatar, GameObject camera)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyCutscenePlayer.cs#L260) | 64/220 | 29.09% |
| [Sekai.Mysekai.AfterEditReactionLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/AfterEditReactionLowerState.cs) | [`private void UpdateLookingAt()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/AfterEditReactionLowerState.cs#L168) | 9/31 | 29.03% |
| [Sekai.Result.UIPartsMusicInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/UIPartsMusicInfo.cs) | [`public void Setup(UIPartsMusicInfo.ViewData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/UIPartsMusicInfo.cs#L39) | 47/163 | 28.83% |
| [Sekai.VirtualLiveUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs) | [`public static List<Tuple<long, long>> GetBeginnerLiveSchedules(MasterVirtualLiveBeginnerSchedule schedule)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/VirtualLiveUtility.cs#L513) | 51/177 | 28.81% |
| [Sekai.Core.Streaming.LightColorOverrideData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorOverrideData.cs) | [`public void DeepCopy(LightColorOverrideData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorOverrideData.cs#L18) | 4/14 | 28.57% |
| [Sekai.OptionSystemSetting](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/OptionSystemSetting.cs) | [`private UniTask DeleteExtraMusicVocalAssetBundle(MusicCacheNumType musicCacheNumType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/OptionSystemSetting.cs#L40) | 12/42 | 28.57% |
| [Sekai.BeginnerMissionDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BeginnerMissionDetailDialog.cs) | [`private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BeginnerMissionDetailDialog.cs#L43) | 15/53 | 28.30% |
| [Sekai.CharacterMissionDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterMissionDetailDialog.cs) | [`private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId, object commonValue)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterMissionDetailDialog.cs#L217) | 15/53 | 28.30% |
| [Sekai.Mysekai.MysekaiPlayerInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MysekaiPlayerInfo.cs) | [`public void Setup(PlayerAvatarPresenter player, PlayerInfoData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MysekaiPlayerInfo.cs#L374) | 177/627 | 28.23% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`private IEnumerator DownloadOne(UnityWebRequestClient www, string bundleName, AssetBundleManager.DownloadEventHandler onError, bool isRetry = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L1210) | 7/25 | 28.00% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`private IEnumerator StartDownload(AssetBundleManager.DownloadEventHandler onProgress, AssetBundleManager.DownloadEventHandler onFinished, AssetBundleManager.DownloadEventHandler onError)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L4298) | 7/25 | 28.00% |
| [Sekai.CharacterArchive.ScreenLayerCharacterArchive](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs) | [`public void ChangeTabView(int index)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L122) | 35/125 | 28.00% |
| [Sekai.Core.Streaming.StageManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs) | [`private void UnloadUnusedAssetsFromStageIntensity(float intensity)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/StageManager.cs#L3114) | 7/25 | 28.00% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs) | [`protected override void OnInitialize()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L670) | 7/25 | 28.00% |
| [Sekai.Core.LiveMonitor](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/LiveMonitor.cs) | [`private Vector4 GetTextureTilingOffset(MusicVideoCameraModel cameraModel, MusicVideoCharacterModel characterModel, Texture texture)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/LiveMonitor.cs#L55) | 27/97 | 27.84% |
| [Sekai.LivePerformance.CharacterMonitorTrack](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs) | [`public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs#L154) | 140/506 | 27.67% |
| [Sekai.RankLive.Matching.MatchingState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs) | [`public void OnExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/MatchingState.cs#L623) | 49/179 | 27.37% |
| [Sekai.CharacterRankExpRewardDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpRewardDialog.cs) | [`protected override void OnClickOK()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterRankExpRewardDialog.cs#L64) | 3/11 | 27.27% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void UsePlayerItem(MasterVirtualItem virtualItem, Vector3 source, Vector3 target)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1647) | 3/11 | 27.27% |
| [Sekai.CustomProfile.CustomProfileSelectHonorSubWindow](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs) | [`public CustomProfileSelectHonorSubWindow()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs#L6) | 9/33 | 27.27% |
| [Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerPreviewStartPreview](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerPreviewStartPreview.cs) | [`private void UpdatePreview(MusicScoreMakerData musicScoreMakerData, long startTicks, long endTicks, int bar, long focusTicks)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/Ingame/Views/MusicScoreMakerPreviewStartPreview.cs#L643) | 48/176 | 27.27% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs) | [`private void RefreshTags()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs#L291) | 3/11 | 27.27% |
| [Sekai.MusicShop.MusicShopSortFilterData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicShop/MusicShopSortFilterData.cs) | [`public void Setup(MusicShopSortFilterData.FilterType type)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicShop/MusicShopSortFilterData.cs#L96) | 3/11 | 27.27% |
| [Sekai.SuperVirtualLive.LobbyRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs) | [`protected override void OnRoomSyncComplete()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyRoomBase.cs#L281) | 3/11 | 27.27% |
| [Sekai.UI.CustomButton](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomButton.cs) | [`public override void OnPointerClick(PointerEventData eventData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomButton.cs#L419) | 23/85 | 27.06% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private void TransitionPrivateRoom()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs#L2512) | 20/74 | 27.03% |
| [Sekai.NormalMissionDetailDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/NormalMissionDetailDialog.cs) | [`private void SetTransitionTypeAreaShop(MenuScreenType type, int areaId, int shopId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/NormalMissionDetailDialog.cs#L508) | 14/52 | 26.92% |
| [Sekai.DeckEditCardSelectDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs) | [`private void InitializeCardList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs#L323) | 97/361 | 26.87% |
| [Sekai.Result.ExpReward](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ExpReward.cs) | [`public UniTask PlayEndAnimation(CancellationToken token)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ExpReward.cs#L105) | 8/30 | 26.67% |
| [Sekai.Result.MultiLivePartyScoreDetail](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLivePartyScoreDetail.cs) | [`public UniTaskVoid PlayEndAnimationAsync(CancellationToken token)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLivePartyScoreDetail.cs#L199) | 8/30 | 26.67% |
| [Sekai.UI.CustomToggle](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomToggle.cs) | [`public override void OnPointerClick(PointerEventData eventData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/CustomToggle.cs#L184) | 16/60 | 26.67% |
| [Sekai.ScreenGachaUniqueContainer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs) | [`public void SetUp(Action<int> onRequestMemorialAnimation)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenGachaUniqueContainer.cs#L639) | 46/174 | 26.44% |
| [Sekai.AssetBundleManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs) | [`private IEnumerator CleanUpOldBundlesCore()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AssetBundleManager.cs#L340) | 5/19 | 26.32% |
| [Sekai.BGMPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BGMPlayer.cs) | [`private IEnumerator BpmEventCoroutine(int channnelIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/BGMPlayer.cs#L34) | 5/19 | 26.32% |
| [Sekai.CharacterArchive.ScreenLayerCharacterArchive](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs) | [`protected override void OnBoot(ScreenLayer.BootArgBase bootArg)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/ScreenLayerCharacterArchive.cs#L409) | 35/133 | 26.32% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private CharacterArchiveVoicePlayDialogViewData CreateVoicePlayDialogViewData(VoicePageOneWordCellViewData viewData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L44) | 10/38 | 26.32% |
| [Sekai.CharacterArchive.Voice.OneWord.OneWordCategoryVoicePageController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs) | [`private IEnumerator Sekai.CharacterArchive.Voice.IVoicePageController.UpdateCells(CharacterArchivePageBase page, int pageIndex)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Voice/OneWord/OneWordCategoryVoicePageController.cs#L457) | 5/19 | 26.32% |
| [Sekai.CheerfulCarnival.MatchingScreenPartyMatching](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs) | [`private IEnumerator AnnounceDecidedMember()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs#L11) | 5/19 | 26.32% |
| [Sekai.CheerfulCarnival.MatchingScreenPartyMatching](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs) | [`private IEnumerator StatusCheck()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenPartyMatching.cs#L607) | 5/19 | 26.32% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private IEnumerator BlinkVsTeamThumbnailCoroutine()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L15) | 5/19 | 26.32% |
| [Sekai.CommandAnimator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs) | [`private IEnumerator AutoStop(float time)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs#L44) | 5/19 | 26.32% |
| [Sekai.CommandAnimator](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs) | [`private IEnumerator AutoStopCurrent()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CommandAnimator.cs#L61) | 5/19 | 26.32% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs) | [`private IEnumerator RecenterCoroutine()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs#L721) | 5/19 | 26.32% |
| [Sekai.CustomProfile.CustomProfileSelectHonorSubWindow](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs) | [`private IEnumerator CreateAssetCacheCoroutine(CustomProfileSelectHonorSubWindow.TabIndex tab)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CustomProfileSelectHonorSubWindow.cs#L38) | 5/19 | 26.32% |
| [Sekai.Mysekai.ContentList.SiteEditCustomFixtureOrnamentRecordList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentRecordList.cs) | [`public SiteEditCustomFixtureOrnamentRecordList()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ContentList/SiteEditCustomFixtureOrnamentRecordList.cs#L6) | 5/19 | 26.32% |
| [Sekai.Mysekai.NPCMultiFixtureRecruitUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCMultiFixtureRecruitUtility.cs) | [`public static bool TryReserveSubCharacter(NPCAvatarPresenter sub, NPCAvatarAITalkData talkData, long planId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCMultiFixtureRecruitUtility.cs#L296) | 15/57 | 26.32% |
| [Sekai.RankLive.Realtime.RankMatchRoomMatchingController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Realtime/RankMatchRoomMatchingController.cs) | [`private void Awake()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Realtime/RankMatchRoomMatchingController.cs#L11) | 5/19 | 26.32% |
| [Sekai.ScreenLayerCharacterRankMission](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankMission.cs) | [`private IEnumerator SetupLive2DAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerCharacterRankMission.cs#L1594) | 5/19 | 26.32% |
| [Sekai.ScreenLayerScenario](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerScenario.cs) | [`private IEnumerator UnloadSoundBundle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerScenario.cs#L2007) | 5/19 | 26.32% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`private IEnumerator NextQuestionAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs#L320) | 5/19 | 26.32% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`private IEnumerator StartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs#L1049) | 5/19 | 26.32% |
| [Sekai.ScreenLayerTutorialUnitQuestion](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs) | [`public void NextQuestion()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerTutorialUnitQuestion.cs#L307) | 5/19 | 26.32% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs) | [`private IEnumerator PushUIScreenCore(MenuScreenType screenType, ScreenLayer.BootArgBase bootArg, bool isWaitExitAnimation = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs#L4174) | 5/19 | 26.32% |
| [Sekai.StreamingLive.NoticeGroup](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs) | [`public void SendAnnounceText(string message, int count, byte place, byte userType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/NoticeGroup.cs#L1175) | 5/19 | 26.32% |
| [Sekai.UI.ReorderableList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/ReorderableList.cs) | [`private IEnumerator DelayCallFunction(Action callback)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UI/ReorderableList.cs#L331) | 5/19 | 26.32% |
| [Sekai.Multiplay.VirtualLiveLobbyPlayerInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Multiplay/VirtualLiveLobbyPlayerInfo.cs) | [`public void Setup(PlayerView player, PlayerInfoData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Multiplay/VirtualLiveLobbyPlayerInfo.cs#L290) | 152/578 | 26.30% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void SetupForDetail(MusicScoreData musicScoreData, Defines.ContentType contentType, Action onToCreatorButtonClicked, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L776) | 22/84 | 26.19% |
| [Sekai.Live.ModelRenderStudioConfig](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/ModelRenderStudioConfig.cs) | [`public ModelRenderStudioConfig()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Live/ModelRenderStudioConfig.cs#L6) | 12/46 | 26.09% |
| [Sekai.APIManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/APIManager.cs) | [`public UniTask WaitAllAPIFinished(float timeout = 10)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/APIManager.cs#L913) | 7/27 | 25.93% |
| [Sekai.AreaObjectCharacter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs) | [`private void AwakeProcess()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectCharacter.cs#L248) | 7/27 | 25.93% |
| [Sekai.GachaMemberContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemberContent.cs) | [`public UniTask Setup(MasterGacha master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaMemberContent.cs#L737) | 7/27 | 25.93% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs) | [`public UniTask WaitEnd(string key)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L1199) | 7/27 | 25.93% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs) | [`public MusicScoreInfoModel()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoModel.cs#L6) | 7/27 | 25.93% |
| [Sekai.MusicScoreMaker.OutGame.Create.Content.BookMarkMusicScoreListSelectForCreateContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs) | [`private void OnFiltered(MusicScoreFilterData filterData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Create/Content/BookMarkMusicScoreListSelectForCreateContent.cs#L120) | 7/27 | 25.93% |
| [Sekai.Result.MultiLiveScoreSummary](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLiveScoreSummary.cs) | [`public UniTask PlayResultSummaryAnimation(CancellationToken token)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/MultiLiveScoreSummary.cs#L63) | 7/27 | 25.93% |
| [Sekai.DeckEditCardSelectDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs) | [`private void OnFilterOK(CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, int[] unCheckedCharacterIds, CardList.FilterMemorial memorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckEditCardSelectDialog.cs#L1368) | 87/337 | 25.82% |
| [Sekai.LinkClickLogService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LinkClickLogService.cs) | [`private UniTaskVoid PostRecommendStoryLinkClickLogInternalAsync(StoryType storyType, int storyId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LinkClickLogService.cs#L59) | 9/35 | 25.71% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs) | [`public UniTask ChangeInDetailModeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs#L42) | 9/35 | 25.71% |
| [Sekai.StoryFavorite.StoryFavoriteService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/StoryFavoriteService.cs) | [`public UniTask DeleteShareStoryFavoriteAsync(int shareNo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/StoryFavoriteService.cs#L24) | 9/35 | 25.71% |
| [Sekai.Result.ScreenLayerMultiLiveResult](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs) | [`private ConfirmCustomRoomMusicScoreCellViewData[] BuildConfirmCellDataList(MultiLivePartyInfo partyInfo)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Result/ScreenLayerMultiLiveResult.cs#L66) | 86/336 | 25.60% |
| [Sekai.Core.Streaming.UniqueEffectBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/UniqueEffectBehaviour.cs) | [`private void ApplyMaterialProperties(float clipTime, float clipDuration, Nullable<AlphaFadeMode> fadeMode)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/UniqueEffectBehaviour.cs#L32) | 52/204 | 25.49% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`private void PublishMusicScoreChangeEvents()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L578) | 13/51 | 25.49% |
| [Sekai.ScreenLayerHome](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs) | [`private void CheckExistNotices()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerHome.cs#L608) | 15/59 | 25.42% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`public MatchingScreenReady()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L6) | 2/8 | 25.00% |
| [Sekai.CustomProfile.CardMemberContentViewBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs) | [`public void Refresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail, bool useMemorial)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/CardMemberContentViewBase.cs#L11) | 2/8 | 25.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public UniTask HandleMusicScoreDeletedAsync(string deletedId, string wordingKey)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L245) | 8/32 | 25.00% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs) | [`public void RefreshMusicScoreIdCopyButton()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfoView.cs#L454) | 4/16 | 25.00% |
| [Sekai.Mysekai.ChangeSiteUpperState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ChangeSiteUpperState.cs) | [`private bool IsPlayerSiteMismatch()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/ChangeSiteUpperState.cs#L37) | 4/16 | 25.00% |
| [Sekai.RankLive.Matching.SearchOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs) | [`public void OnUpdate()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/SearchOpponentState.cs#L168) | 4/16 | 25.00% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void UpdateTotalPowerView()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1883) | 6/24 | 25.00% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void PlayIngameSEOneShot(string cueName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L1755) | 2/8 | 25.00% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void PlayVirtualLiveSEOneShot(string cueName, float startTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2075) | 2/8 | 25.00% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void StopVirtualLiveLoopSE(float fadeOutTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L3030) | 2/8 | 25.00% |
| [Sekai.SuperVirtualLive.PlayerManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerManager.cs) | [`public void UpdateManagerOnStreaming(Vector3 playerAvatarStartPosition)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/PlayerManager.cs#L3634) | 96/384 | 25.00% |
| [Sekai.LinkClickLogService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LinkClickLogService.cs) | [`private UniTask PostMusicLinkClickLogInternalAsync(int musicId, LinkClickLogService.MusicVideoLinkMusicType musicType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LinkClickLogService.cs#L11) | 9/37 | 24.32% |
| [Sekai.StoryFavorite.StoryFavoriteService](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/StoryFavoriteService.cs) | [`public UniTask PostShareStoryFavoriteAsync(int shareNo, string storyType, int storyId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/StoryFavoriteService.cs#L168) | 9/37 | 24.32% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs) | [`public void ApplySelectedDifficulty(MusicDifficulty difficulty)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScorePublishConfirmModel.cs#L91) | 16/66 | 24.24% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void ChangeStageStatusAfterCacheClear(bool isChaceClear)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L415) | 21/87 | 24.14% |
| [Sekai.GachaAppealContentPlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs) | [`public void Create(AssetBundleLoader assetLoader, GachaAssetMeta meta, MasterGacha master, CustomButton memorialButtonPrefab)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaAppealContentPlayer.cs#L16) | 49/203 | 24.14% |
| [Sekai.GachaRateChoiceMemberContent](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaRateChoiceMemberContent.cs) | [`public UniTask Setup(MasterGacha master)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/GachaRateChoiceMemberContent.cs#L729) | 7/29 | 24.14% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs) | [`public UniTask Stop(string key)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L1162) | 7/29 | 24.14% |
| [Sekai.MultiLiveMatchingRoomPlayerCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs) | [`public void SetupCheerfulCarnival(PlayerInfo data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveMatchingRoomPlayerCell.cs#L362) | 28/116 | 24.14% |
| [Sekai.CustomProfile.SelectCardState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs) | [`private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CustomProfile/SelectCardState.cs#L397) | 22/92 | 23.91% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs) | [`private IEnumerator LoadAreaDecorationAsync(int areaId, Action onError)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs#L1627) | 5/21 | 23.81% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs) | [`private IEnumerator LoadMobModel(int areaId, Action onError)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs#L1683) | 5/21 | 23.81% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs) | [`private IEnumerator TransitionTextureZoom(Vector3 uiLocalPosition, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs#L3752) | 5/21 | 23.81% |
| [Sekai.AreaObjectWorldTree](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs) | [`private void UpdateDrawOrderForEditor()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaObjectWorldTree.cs#L577) | 20/84 | 23.81% |
| [Sekai.CharacterArchive.Mysekai.GeneralTalkCategoryMysekaiPageView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageView.cs) | [`public IEnumerator UpdateCellsAsync(IReadOnlyList<GeneralTalkCategoryMysekaiPageCellData> viewDataList, int index, Action<int, int> pageAction)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/Mysekai/GeneralTalkCategoryMysekaiPageView.cs#L173) | 5/21 | 23.81% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`private IEnumerator PlayMotionCore(MasterGameCharacterUnit character, Model3dMotionType motionType, bool resetSpringBone = false, bool forceUpdate = true)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L131) | 5/21 | 23.81% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private IEnumerator MatchingStartAnimation(Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L760) | 5/21 | 23.81% |
| [Sekai.Movie.MovieManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs) | [`public void OnApplicationQuit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Movie/MovieManager.cs#L654) | 5/21 | 23.81% |
| [Sekai.PlayListGroupAreaView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListGroupAreaView.cs) | [`public UniTask PlayReleaseAnimationIfNeeded()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListGroupAreaView.cs#L11) | 5/21 | 23.81% |
| [Sekai.ScreenManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs) | [`private IEnumerator ExitScreen(ScreenLayerState layer, bool executeOnWillExit, bool isForward = true, bool isClearBootDataOnExitCancel = false)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenManager.cs#L1866) | 5/21 | 23.81% |
| [Sekai.SuperVirtualLive.LiveRoomBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs) | [`public override void ClearCallbacks()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LiveRoomBase.cs#L22) | 10/42 | 23.81% |
| [Sekai.SuperVirtualLive.MultiplayControllerBase](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs) | [`public UniTask ExitRoom()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/MultiplayControllerBase.cs#L272) | 5/21 | 23.81% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public void Setup(MusicScoreData musicScoreData, Defines.ContentType contentType, Func<CancellationToken, UniTask> onPreEnterDetailAsync, Func<CancellationToken, UniTask> onPostExitDetailAsync, Action<string, bool> onBookMarkButtonClicked, Action onToCreatorButtonClicked, bool isValidBookmark = true, Action onDecideButtonClicked, Action onDeleteButtonClicked, Action<string> onMusicScoreDeleted, Action<string> onMusicScoreReviewed)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L667) | 28/118 | 23.73% |
| [Sekai.EventUtility](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventUtility.cs) | [`public static bool HasUnreadEpisode(MasterEvent eventData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/EventUtility.cs#L4595) | 16/68 | 23.53% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs) | [`public UniTask ApplyCategoryWithMusicScoreAsync(string musicScoreId, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs#L11) | 8/34 | 23.53% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private void OnEndEditSuccessNameEdit(string str)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L495) | 11/47 | 23.40% |
| [Sekai.CharacterArchive.AchievePage](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/AchievePage.cs) | [`public AchievePage()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterArchive/AchievePage.cs#L6) | 9/39 | 23.08% |
| [Sekai.Core.Streaming.LightColorBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorBehaviour.cs) | [`private float GetEvaluateTimeForCurve(AnimationCurve curve, double clipTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightColorBehaviour.cs#L289) | 9/39 | 23.08% |
| [Sekai.Core.Streaming.LightIntensityBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightIntensityBehaviour.cs) | [`private float GetEvaluateTimeForCurve(AnimationCurve curve, double clipTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightIntensityBehaviour.cs#L111) | 9/39 | 23.08% |
| [Sekai.Core.Streaming.LightRotationBehaviour](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightRotationBehaviour.cs) | [`private float GetEvaluateTimeForCurve(AnimationCurve curve, double clipTime)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/LightRotationBehaviour.cs#L11) | 9/39 | 23.08% |
| [Sekai.Core.Streaming.ResourceAdapter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs) | [`public void UseOtherPlayerItem(MasterVirtualItem virtualItem, Vector3 source)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/Streaming/ResourceAdapter.cs#L1635) | 3/13 | 23.08% |
| [Sekai.Core.VirtualLive.GyroCamera](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs) | [`private Quaternion CalcCameraRotation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Core/VirtualLive/GyroCamera.cs#L51) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs) | [`private void OnEndEditDescriptionError()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs#L69) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs) | [`private void OnEndEditTitleError()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs#L105) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs) | [`private void RefreshDerivativeAllowed()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs#L201) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs) | [`private void RefreshDescription()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs#L212) | 3/13 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Publish.MusicScoreMakerPublishConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs) | [`private void RefreshTitle()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Publish/MusicScoreMakerPublishConfirmDialog.cs#L301) | 3/13 | 23.08% |
| [Sekai.PlayListWorldCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldCell.cs) | [`private UniTask SetActiveAreaGroupAsync(bool isActive, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/PlayListWorldCell.cs#L129) | 9/39 | 23.08% |
| [Sekai.ScreenLayerFreeLiveFinalConfirmation](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs) | [`private void OnFinishedPreLiveAPI(APICoreParam param)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveFinalConfirmation.cs#L1693) | 6/26 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void PauseIngame(long time)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L1471) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void PauseVirtualLive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L1492) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void ResumeIngame(long time)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2544) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void ResumePreparedPlaybackIngame()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2575) | 3/13 | 23.08% |
| [Sekai.SoundManager](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs) | [`public void ResumeVirtualLive()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SoundManager.cs#L2587) | 3/13 | 23.08% |
| [Sekai.StoryReadConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryReadConfirmDialog.cs) | [`private void SetContentSize(bool showsCharacters)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryReadConfirmDialog.cs#L47) | 6/26 | 23.08% |
| [Sekai.UIMovieRenderTexture](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs) | [`public override UniTask<MovieLoadResult> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, MovieBundleBuildData buildData, CancellationToken ct, string movieKey)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/UIMovieRenderTexture.cs#L143) | 18/78 | 23.08% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public UniTask ResumeAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L635) | 7/31 | 22.58% |
| [Sekai.RankLive.Matching.NotFixOpponentState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/NotFixOpponentState.cs) | [`private UniTask RecoverToTopState()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankLive/Matching/NotFixOpponentState.cs#L170) | 7/31 | 22.58% |
| [Sekai.StreamingLive.LobbyCutscenePlayer](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyCutscenePlayer.cs) | [`public UniTask PlayAsync(LobbyCutscenePlayer.CutsceneType cutsceneType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StreamingLive/LobbyCutscenePlayer.cs#L164) | 7/31 | 22.58% |
| [Sekai.DeckListEditController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckListEditController.cs) | [`public void SetupSupportDeck(MasterEvent masterEvent, Action<int> onChangedDeck)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/DeckListEditController.cs#L1927) | 19/85 | 22.35% |
| [Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoViewData.cs) | [`public void Apply(MusicScoreData musicScoreData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/MusicScoreDetailInfoViewData.cs#L12) | 4/18 | 22.22% |
| [Sekai.Mysekai.CommonSomeCharacterCommunicationLowerState](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs) | [`private void TryReserveDroppedMember(NPCAvatarPresenter target, NPCAvatarAITalkData memberTalkData)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/CommonSomeCharacterCommunicationLowerState.cs#L1318) | 12/54 | 22.22% |
| [Sekai.CardList](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs) | [`public UniTask InitializeAsync(CardList.CellData[] data, CardList.FilterUnit unit, CardList.FilterAttribute attribute, CardList.FilterEpisode episode, CardList.FilterAnotherCutIn anotherCutIn, CardRarityFilterType[] rarities, SkillFilterType[] skills, CardList.SortKey key, SortOrderBy sortOrderBy, int[] characterIds, int frameCount, CancellationToken ctx, CardList.FilterCostumeType[] costumes, bool isUseFilterCostume = false, CardList.FilterMemorial memorial = (CardList.FilterMemorial)0)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CardList.cs#L1006) | 13/59 | 22.03% |
| [Sekai.MultiLiveFinalConfirmationPlayerCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveFinalConfirmationPlayerCell.cs) | [`public void Setup(MultiLiveFinalConfirmationPlayerCell.ViewData data)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MultiLiveFinalConfirmationPlayerCell.cs#L230) | 22/100 | 22.00% |
| [Sekai.LivePerformance.CharacterMonitorTrack](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs) | [`public void SetMeshIntensity(float clipIntensity)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/LivePerformance/CharacterMonitorTrack.cs#L643) | 32/146 | 21.92% |
| [Sekai.Mysekai.NPCAvatarPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs) | [`private void HFSMInlineStateEnter(NPCActionStateType stateType)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/NPCAvatarPresenter.cs#L4351) | 53/243 | 21.81% |
| [Sekai.CharacterModelRenderStudio](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs) | [`private IEnumerator PlaySystemVoiceCore(string voiceFileName, Action onFinished)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CharacterModelRenderStudio.cs#L165) | 5/23 | 21.74% |
| [Sekai.CheerfulCarnival.MatchingScreenReady](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs) | [`private void PlayMatchingStartAnimation()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/CheerfulCarnival/MatchingScreenReady.cs#L1405) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfo](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs) | [`public UniTask CloseMusicScoreInfo()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Common/MusicScoreInfo.cs#L149) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Load.Content.SaveDraftMusicScoreListSelectContentForLoad](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Load/Content/SaveDraftMusicScoreListSelectContentForLoad.cs) | [`protected override UniTask OnPostBootAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Load/Content/SaveDraftMusicScoreListSelectContentForLoad.cs#L52) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailView](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs) | [`public UniTask PlayInAnimationAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/ScreenLayerMusicScoreDetailView.cs#L31) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public UniTask PlayInAnimationAsync(bool isFromTop, CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L619) | 5/23 | 21.74% |
| [Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs) | [`public UniTask ShowHeaderAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/Search/Presenter/ScreenLayerMusicScoreMakerSearchPresenter.cs#L732) | 5/23 | 21.74% |
| [Sekai.RankUp.RankUpBond](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankUp/RankUpBond.cs) | [`public UniTask Setup(int characterId1, int characterId2, int beforeRank, int afterRank, int live2DSortingOrder)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/RankUp/RankUpBond.cs#L65) | 5/23 | 21.74% |
| [Sekai.ScreenLayerDeckEdit](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs) | [`private UniTaskVoid SaveDeckWithExit()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerDeckEdit.cs#L1070) | 5/23 | 21.74% |
| [Sekai.ScreenLayerSerialCodeStampRallyPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs) | [`private UniTask PrepareTextureAsync()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRallyPresenter.cs#L143) | 5/23 | 21.74% |
| [Sekai.StoryFavorite.ScreenLayerAddStoryFavorite](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs) | [`private void OnClickCell(StoryFavoriteListCell cell)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/StoryFavorite/ScreenLayerAddStoryFavorite.cs#L717) | 5/23 | 21.74% |
| [Sekai.Mysekai.MysekaiSecretShopResourcePurchaseConfirmDialog](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MysekaiSecretShopResourcePurchaseConfirmDialog.cs) | [`private void CreateThumbnail(ResourceBoxDetail detail)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/MysekaiSecretShopResourcePurchaseConfirmDialog.cs#L20) | 17/79 | 21.52% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs) | [`public UniTask PauseAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs#L181) | 6/28 | 21.43% |
| [Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs) | [`public UniTask SetupCategoryAsync(CancellationToken ct)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/MusicScoreMaker/OutGame/BookMark/ScreenLayerMusicScoreMakerBookMarkPresenter.cs#L267) | 6/28 | 21.43% |
| [Sekai.ScreenLayerSerialCodeStampRallyModel](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRallyModel.cs) | [`public UniTask ExecuteReceiveAPI()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerSerialCodeStampRallyModel.cs#L161) | 6/28 | 21.43% |
| [Sekai.AreaController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs) | [`private void PrepareAreaLoadState(int areaId)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/AreaController.cs#L3074) | 7/33 | 21.21% |
| [Sekai.ScreenLayerFreeLiveMusicSelect](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveMusicSelect.cs) | [`private void SetupCellPhone()`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/ScreenLayerFreeLiveMusicSelect.cs#L1488) | 30/142 | 21.13% |
| [Sekai.Mysekai.Timeline.FixtureTimelineFactory](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Timeline/FixtureTimelineFactory.cs) | [`public static UniTask ImmediateCreateFixtureTimelineForWithoutNPCAsync(string fixtureTimelineAssetBunleName, string fixtureTimelineAssetName, FixtureController fixture, CancellationToken ct, Action onEndCallback)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/Mysekai/Timeline/FixtureTimelineFactory.cs#L71) | 8/38 | 21.05% |
| [Sekai.SuperVirtualLive.LobbyPlayerController](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerController.cs) | [`public LobbyPlayerController(LobbyControllerBase controller)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/SuperVirtualLive/LobbyPlayerController.cs#L6) | 12/58 | 20.69% |
| [Sekai.TicketExchangeCell](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TicketExchangeCell.cs) | [`private void SetupThumbnail(UserResource resource, string thumbnailAssetBundleName)`](https://github.com/middlered/sekay/blob/56aa7ffebd41681a47503989e12dcb4b12b43dc2/Sekai/TicketExchangeCell.cs#L218) | 26/126 | 20.63% |
