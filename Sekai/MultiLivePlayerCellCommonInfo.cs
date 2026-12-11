// Sekai.MultiLivePlayerCellCommonInfo
namespace Sekai;

class MultiLivePlayerCellCommonInfo
{
    public MultiLivePlayerCellCommonInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    public void Empty(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        MultiLivePlayerCellCommonInfo.DestroyHonors(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
        goto B24;

    B10:
        UnresolvedCall();
        goto B24;

    B11:
        UnresolvedCall();
        goto B24;

    B12:
        UnresolvedCall();
        goto B24;
        goto B18;
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(CP.LogUtility.LogException);

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadCardImage(MultiLivePartyMember data)
    {
        // Async MoveNext: 924 bytes, 45 blocks, 14 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMemberCutOutName x1
        // Async call: Sekai.CardUtility.GetMasterCard x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: UnityEngine.Object.op_Equality x1
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void LoadCardImage(RankLivePlayerInfoPayload data)
    {
        // Async MoveNext: 880 bytes, 46 blocks, 14 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMemberCutOutName x1
        // Async call: Sekai.CardUtility.GetMasterCard x1
        // Async call: Sekai.RankMatchUtility.GetAssetFileName x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: UnityEngine.Object.op_Equality x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void LoadHonors(MultiLivePartyMember data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B39;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B39;

    B12:
        if (x9 == 0) goto B22;
        if (w9 == 0) goto B40;
        if (x22 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B40;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        HonorUtility.Instantiate(/* … */);
        goto B25;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        HonorUtility.InstantiateEmpty(/* … */);

    B25:
        UnresolvedCall();
        if (x8 == 0) goto B39;
        // cmp w9, #2
        if (ArmCondition.LT) goto B35;
        if (x22 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B39;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B40;
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        HonorUtility.Instantiate(/* … */);
        goto B38;

    B35:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        HonorUtility.InstantiateEmpty(/* … */);

    B38:
        TailCall(Unresolved);

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void LoadHonors(PlayerInfo data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B44;
        if (x22 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B13;
        goto B44;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        HonorUtility.InstantiateEmpty(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B44;

    B13:
        if (x8 == 0) goto B44;
        if (x9 == 0) goto B25;
        if (w9 == 0) goto B45;
        if (x22 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (w9 == 0) goto B45;
        if (x8 == 0) goto B44;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        HonorUtility.Instantiate(/* … */);
        goto B28;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        HonorUtility.InstantiateEmpty(/* … */);

    B28:
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        // cmp w9, #2
        if (ArmCondition.LT) goto B40;
        if (x22 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        UnresolvedCall();
        CallConstructor<UserProfileHonor>(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B45;
        if (x8 == 0) goto B44;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        HonorUtility.Instantiate(/* … */);
        goto B43;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        HonorUtility.InstantiateEmpty(/* … */);

    B43:
        TailCall(Unresolved);

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
    }

    private void LoadHonors(UserProfileHonor[] profileHonors, int[] honorMissionProgressList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B35;
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B36;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B35;
        if (w8 == 0) goto B36;
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        HonorUtility.Instantiate(/* … */);
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        HonorUtility.InstantiateEmpty(/* … */);

    B14:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LT) goto B21;
        if (x0 == 0) goto B21;
        if (x20 == 0) goto B35;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B36;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        HonorUtility.Instantiate(/* … */);
        goto B24;

    B21:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        HonorUtility.InstantiateEmpty(/* … */);

    B24:
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.LT) goto B31;
        if (x21 == 0) goto B31;
        if (x20 == 0) goto B35;
        // cmp w8, #2
        if (ArmCondition.LS) goto B36;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        HonorUtility.Instantiate(/* … */);
        goto B34;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        HonorUtility.InstantiateEmpty(/* … */);

    B34:
        TailCall(Unresolved);

    B35:
        UnresolvedCall();

    B36:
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

    public void Setup(MultiLivePartyMember data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        MultiLivePlayerCellCommonInfo.DestroyHonors(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        MultiLivePlayerCellCommonInfo.SetupBlockedUserView(/* … */);
        goto B45;

    B10:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        goto B15;

    B12:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        MultiLivePlayerCellCommonInfo.LoadHonors(/* … */);

    B45:
        MultiLivePlayerCellCommonInfo.LoadCardImage(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B38;

    B17:
        UnresolvedCall();
        goto B38;

    B18:
        UnresolvedCall();
        goto B38;

    B19:
        UnresolvedCall();
        goto B38;

    B20:
        UnresolvedCall();
        goto B38;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TailCall(CP.LogUtility.LogException);

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(PlayerInfo data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        MultiLivePlayerCellCommonInfo.DestroyHonors(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        goto B14;

    B10:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        MultiLivePlayerCellCommonInfo.SetupBlockedUserView(/* … */);
        goto B14;

    B12:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        MultiLivePlayerCellCommonInfo.LoadHonors(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B36;

    B16:
        UnresolvedCall();
        goto B36;

    B17:
        UnresolvedCall();
        goto B36;

    B18:
        UnresolvedCall();
        goto B36;

    B19:
        UnresolvedCall();
        goto B36;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        TailCall(CP.LogUtility.LogException);

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupBlockedUserView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B6;

    B3:
        CallIndirect(x9);
        TailCall(Sekai.MultiLivePlayerCellCommonInfo.SetDefaultHonors);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetupDefaultBaseColor(RankLivePlayerInfoPayload data, UserProfileHonor[] userProfileHonors, int[] honorProgressList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MultiLivePlayerCellCommonInfo.DestroyHonors(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        goto B7;

    B5:
        if (x0 == 0) goto B27;
        CallIndirect(x9);

    B7:
        UnresolvedCall();
        if (x22 == 0) goto B24;
        // cmp w8, #1
        if (x0 == 0) goto B16;
        if (ArmCondition.LT) goto B17;

    B11:
        if (x24 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B11;
        goto B17;

    B16:
        if (ArmCondition.GE) goto B28;

    B17:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        MultiLivePlayerCellCommonInfo.SetupBlockedUserView(/* … */);
        goto B21;

    B19:
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        MultiLivePlayerCellCommonInfo.LoadHonors(/* … */);

    B21:
        MultiLivePlayerCellCommonInfo.LoadCardImage(/* … */);
        return;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        goto B48;

    B23:
        UnresolvedCall();
        goto B48;

    B24:
        UnresolvedCall();
        goto B48;

    B25:
        UnresolvedCall();
        goto B48;

    B26:
        UnresolvedCall();
        goto B48;

    B27:
        UnresolvedCall();
        goto B48;

    B28:
        if (x8 != 0) goto B30;

    B29:
        UnresolvedCall();
        goto B48;

    B30:
        UnresolvedCall();
        goto B48;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        TailCall(CP.LogUtility.LogException);

    B47:
        UnresolvedCall();
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    public CustomRawImage get_CardRawImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B7;

    B6:
        return Result();

    B7:
        // cmp x9, x8
        return Result();

    B8:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
