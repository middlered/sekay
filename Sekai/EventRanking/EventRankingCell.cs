// Sekai.EventRanking.EventRankingCell
namespace Sekai.EventRanking;

class EventRankingCell
{
    public EventRankingCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void DestroyHonors()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        return;

    B25:

    B26:
        CallIndirect(x8);
        TailCall(Unresolved);
    }

    private int[] GetNumber(long rank, int digit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Int64.ToString(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (x19 == 0) goto B11;
        if (ArmCondition.LT) goto B12;

    B6:
        _ = System.String.Chars;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Char.ToString(/* … */);
        System.Int32.Parse(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B13;
        // cmp x21, x8
        if (ArmCondition.LT) goto B6;
        goto B12;

    B11:
        if (ArmCondition.GE) goto B15;

    B12:
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        _ = System.String.Chars;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Char.ToString(/* … */);
        System.Int32.Parse(/* … */);
        UnresolvedCall();
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp x20, x8
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerPlayerProfile.BootArgs>(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B11:
        if (x8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<ScreenLayerOtherProfileBase.BootArgs>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B17:
        UnresolvedCall();
    }

    private void SetDefaultHonors()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        HonorUtility.InstantiateEmpty(/* … */);
        TailCall(Unresolved);
    }

    private void SetHonors(UserProfileHonor[] profileHonors, UserHonorMission[] userHonorMissions)
    {
        // Generated implementations: 1, 408 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w25, w8
        if (ArmCondition.HS) goto B39;
        if (x8 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x23 == 0) goto B38;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B12:
        // cmp w25, w8
        if (ArmCondition.HS) goto B39;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B5;

    B15:
        if (x20 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B20;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        HonorUtility.Instantiate(/* … */);
        goto B23;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        HonorUtility.InstantiateEmpty(/* … */);

    B23:
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B27;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        HonorUtility.Instantiate(/* … */);
        goto B30;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        HonorUtility.InstantiateEmpty(/* … */);

    B30:
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B34;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        HonorUtility.Instantiate(/* … */);
        goto B37;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        HonorUtility.InstantiateEmpty(/* … */);

    B37:
        UnresolvedCall();
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    private void SetRank(long rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmn x8, #3
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int64.ToString(/* … */);
        if (x20 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp x8, #0x3e7
        if (ArmCondition.LE) goto B23;
        // cmp x9, #0xc34
        if (ArmCondition.LS) goto B28;
        // cmp x8, x9
        if (ArmCondition.LS) goto B51;
        if (x0 == 0) goto B40;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x0 == 0) goto B40;
        goto B37;

    B16:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int64.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B40;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B40;
        CallIndirect(x9);
        return;

    B23:
        if (x0 == 0) goto B40;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B40;
        goto B56;

    B28:
        if (x0 == 0) goto B40;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B40;
        goto B37;

    B51:
        if (x0 == 0) goto B40;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x0 == 0) goto B40;

    B37:

    B56:
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    public void SetReferenceTween(UIPartsMasterLevel master)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsCardThumbnail.SetReferenceTween);

    B8:
        UnresolvedCall();
    }

    public void Setup(UserRanking ranking, bool shouldShowOwnFrame)
    {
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

    B2:
        UnresolvedCall();
        EventRanking.EventRankingCell.SetupName(/* … */);
        if (x20 == 0) goto B86;
        System.Int64.ToString(/* … */);
        if (x22 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        EventRanking.EventRankingCell.SetRank(/* … */);
        if (x0 == 0) goto B86;
        UIPartsCardThumbnail.set_Interactable(/* … */);
        if (x24 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x22 == 0) goto B86;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B97;
        if (x0 == 0) goto B103;
        CardMemorialUtility.CanShowOtherUserMemorialEffect(/* … */);
        if (x22 != 0) goto B104;
        goto B86;

    B10:
        if (x8 == 0) goto B99;
        if ((w8 & (1UL << 0)) == 0) goto B100;

    B12:
        if (w8 == 0) goto B101;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        CP.LogUtility.LogError(/* … */);

    B97:
        EventRanking.EventRankingCell.DestroyHonors(/* … */);
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B18;

    B8:
        EventRanking.EventRankingCell.SetDefaultHonors(/* … */);
        if (w21 != 0) goto B90;
        goto B29;

    B99:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B100:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B101:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B103:
        if (x22 == 0) goto B86;

    B104:
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        EventRanking.EventRankingCell.DestroyHonors(/* … */);
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 != 0) goto B8;

    B18:
        if (x1 == 0) goto B21;
        EventRanking.EventRankingCell.SetHonors(/* … */);
        if (w21 == 0) goto B29;

    B90:
        goto B30;

    B21:
        if (x8 == 0) goto B78;
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B23:
        if (w8 == 0) goto B80;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        CP.LogUtility.LogError(/* … */);
        if (w21 != 0) goto B90;

    B29:

    B30:
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B40;
        if (w1 == 0) goto B40;
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x0 == 0) goto B86;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B45;
        goto B86;

    B40:
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;

    B45:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 == 0) goto B63;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterRankMatchTier(/* … */);
        RankMatchUtility.GetMasterRankMatchClass(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B86;
        MasterDataManager.GetMasterRankMatchSeason(/* … */);
        if (x0 == 0) goto B86;
        RankLive.UIPartsRankLiveTierIcon.Refresh(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        if (w0 == 0) goto B56;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B86;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        goto B62;

    B56:
        if (x21 == 0) goto B86;
        if (x0 == 0) goto B86;
        UIPartsRankLiveClass.SetData(/* … */);
        if (x0 == 0) goto B86;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;

    B62:
        UnityEngine.GameObject.SetActive(/* … */);

    B63:
        if (w8 == 0) goto B66;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;

    B65:
        return;

    B66:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;

    B67:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;
        goto B77;

    B71:
        if (x8 == 0) goto B86;
        if (w9 == 0) goto B87;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x0 == 0) goto B86;
        PlayerFrameListCell.Setup(/* … */);
        if (x0 == 0) goto B86;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B86;

    B77:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B79:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
    }

    private void SetupName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        goto B9;

    B7:
        if (x8 == 0) goto B12;

    B9:
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B12:
        UnresolvedCall();
    }

    public void SetupTween()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardThumbnail.SetupTween);

    B5:
        UnresolvedCall();
    }

    private static bool ShouldShowOtherUserMemorialEffect(UserRanking ranking)
    {
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B3;
        TailCall(Sekai.CardMemorialUtility.CanShowOtherUserMemorialEffect);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

}
