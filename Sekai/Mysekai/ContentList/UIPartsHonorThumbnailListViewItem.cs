// Sekai.Mysekai.ContentList.UIPartsHonorThumbnailListViewItem
namespace Sekai.Mysekai.ContentList;

class UIPartsHonorThumbnailListViewItem
{
    public UIPartsHonorThumbnailListViewItem()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, Action<UserResource> onClick)
    {
        if (x0 == 0) goto B15;
        UIPartsHonorImage.KillIfLoading(/* … */);
        if (x0 == 0) goto B15;
        UIPartsBondsHonorImage.KillIfLoading(/* … */);
        if (x0 == 0) goto B15;
        RankLive.UIPartsRankLiveHonorImage.KillIfLoading(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B15;
        _ = UserResource.ResourceType;
        // cmp w0, #0x20
        if (ArmCondition.EQ) goto B13;
        // cmp w0, #0x10
        if (ArmCondition.NE) goto B14;
        TailCall(Sekai.Mysekai.ContentList.UIPartsHonorThumbnailListViewItem.SetupHonor);

    B13:
        TailCall(Sekai.Mysekai.ContentList.UIPartsHonorThumbnailListViewItem.SetupBondsHonor);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupBondsHonor(UserResource userResource, Action<UserResource> onClick)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B17;
        BondsUtility.FindMasterBondsHonorWords(/* … */);
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B18;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x0 == 0) goto B17;
        UIPartsBondsHonorImage.Refresh(/* … */);
        if (x0 == 0) goto B17;
        UIPartsBondsHonorImage.SetScale(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B17;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void SetupHonor(UserResource userResource, Action<UserResource> onClick)
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B24;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        RankMatchUtility.GetMasterRankMatchTier(/* … */);
        if (x0 == 0) goto B24;
        RankLive.UIPartsRankLiveHonorImage.Refresh(/* … */);
        if (x0 == 0) goto B24;
        RankLive.UIPartsRankLiveHonorImage.SetScale(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        HonorUtility.TryFindUserHonorMissionProgress(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UIPartsHonorImage.Refresh(/* … */);
        if (x0 == 0) goto B24;
        UIPartsHonorImage.SetScale(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B24;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B24:
        UnresolvedCall();
    }

}
