// Sekai.RankLive.CommonView
namespace Sekai.RankLive;

class CommonView
{
    public CommonView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask HideAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private static List<TierPointIconView> NewClassPointPoolViews(int currentCount, int maxCount, TierPointIconView prefab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        if (x22 == 0) goto B17;
        // cmp w8, w20
        if (ArmCondition.GE) goto B15;

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        RankLive.TierPointIconView.Deactivate(/* … */);
        UnresolvedCall();
        // cmp w8, w20
        if (ArmCondition.LT) goto B10;

    B15:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public void Refresh(UserRankMatchSeason userSeason, MasterRankMatchSeason masterSeason, MasterRankMatchTier masterTier, MasterRankMatchGrade masterGrade, List<MasterRankMatchClass> masterClasses, bool bestRank, RankMatchUtility.SeasonJoinStatusType joinStatusType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w25, #2
        // cmp w25, #1
        RankLive.CommonView.SetActiveView(/* … */);
        RankLive.CommonView.UpdateRankNameView(/* … */);
        // cmp w25, #2
        if (ArmCondition.NE) goto B5;
        RankLive.CommonView.UpdateRankInfo(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.RankLive.RankIconView.Refresh);

    B5:
        // cmp w25, #1
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        RankMatchUtility.GetRemainRequiredMatchingCountFinishPlacement(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);

    B10:
        if (x0 == 0) goto B12;
        RankLive.RankIconView.RefreshNotFixed(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void RefreshForNotJoined(MasterRankMatchSeason masterSeason)
    {
        RankLive.CommonView.SetActiveView(/* … */);
        RankLive.CommonView.UpdateRankNameView(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.RankLive.RankIconView.RefreshNotFixed);

    B2:
        UnresolvedCall();
    }

    private void SetActiveView(bool isJoined, bool isBestRank, bool isPlacement)
    {
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public UniTask ShowAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private void UpdateRankInfo(UserRankMatchSeason userSeason, MasterRankMatchTier masterTier, MasterRankMatchGrade masterGrade, List<MasterRankMatchClass> masterClasses, bool bestRank, RankMatchUtility.SeasonJoinStatusType joinStatusType)
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B41;
        UnresolvedCall();
        // cmp w25, #1
        if (ArmCondition.EQ) goto B72;
        if (w24 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        goto B43;

    B10:
        if (x24 == 0) goto B41;
        if (x8 == 0) goto B41;
        RankLive.CommonView.NewClassPointPoolViews(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x9 == 0) goto B41;
        if (x8 == 0) goto B41;

    B15:
        // cmp w24, w8
        if (ArmCondition.LT) goto B21;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B15;
        goto B41;

    B21:
        if (x0 == 0) goto B41;
        if (x20 == 0) goto B42;
        goto B37;

    B24:
        RankLive.TierPointIconView.Deactivate(/* … */);
        if (x0 != 0) goto B37;
        goto B41;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);

    B33:
        // cmp w8, w24
        if (ArmCondition.LE) goto B39;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        RankLive.TierPointIconView.Activate(/* … */);
        if (x0 == 0) goto B41;

    B37:
        // cmp w24, w8
        if (ArmCondition.LT) goto B26;
        goto B43;

    B39:
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B24;

    B41:
        UnresolvedCall();

    B42:
        // cmp w8, #1
        if (ArmCondition.GE) goto B75;

    B43:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B41;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        AssetBundleNames.GetRankLiveGradeIconName(/* … */);
        if (x23 == 0) goto B41;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x22 == 0) goto B41;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (x25 == 0) goto B52;
        if (x1 != 0) goto B53;

    B52:

    B53:
        if (x22 == 0) goto B41;
        UI.CustomTextMesh.SetText(/* … */);
        if (x20 == 0) goto B41;
        RankMatchUtility.GetUserRankMatchSeasonBonusPoint(/* … */);
        if (x8 == 0) goto B41;
        RankMatchUtility.GetMasterRankMatchTierBonusPoint(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B41;
        if (x0 == 0) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B59:
        if (w8 == 0) goto B73;
        UnresolvedCall();
        if (x21 == 0) goto B62;
        goto B63;

    B62:

    B63:
        UnresolvedCall();
        if (x0 == 0) goto B65;
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B65:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B73;
        UnresolvedCall();
        if (x22 == 0) goto B41;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x21 == 0) goto B70;
        if (x0 != 0) goto B71;
        goto B41;

    B70:
        if (x0 == 0) goto B41;

    B71:
        CallIndirect(x9);

    B72:
        return;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();

    B75:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B41;
        if (x0 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
    }

    private void UpdateRankNameView()
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B6;

    B4:
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;

    B6:
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

}
