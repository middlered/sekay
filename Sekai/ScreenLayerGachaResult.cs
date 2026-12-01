// Sekai.ScreenLayerGachaResult
namespace Sekai;

class ScreenLayerGachaResult
{
    public ScreenLayerGachaResult()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateCharacterBonusDialog()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B50;

    B4:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;

    B6:
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (x8 == 0) goto B50;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B50;
        // cmp w8, #1
        if (x21 == 0) goto B16;
        if (ArmCondition.LT) goto B22;
        goto B13;

    B12:
        // cmp w24, w8
        if (ArmCondition.GE) goto B21;

    B13:
        if (x28 == 0) goto B50;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B12;

    B16:
        if (ArmCondition.LT) goto B50;

    B18:
        if (x8 == 0) goto B50;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        // cmp w24, w8
        if (ArmCondition.LT) goto B18;

    B21:
        if (x21 == 0) goto B50;

    B22:
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;
        if (x20 == 0) goto B50;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B26:
        if (x8 == 0) goto B50;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x24 != 0) goto B33;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B50;
        GachaAllEmissionBonusDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B45;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B36:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B38:
        if (w8 == 0) goto B48;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.LogError(/* … */);

    B44:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B50;

    B45:
        TailCall(Sekai.ChainDialogPlayer.Play);

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B50:
        UnresolvedCall();
    }

    private List<UserResource> CreateCostumeRewardResources(ResourceBoxDetail[] boxDetails)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B7;

    B5:
        if (x8 != 0) goto B24;
        goto B43;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B43;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B43;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B43;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B25;
        if (x8 != 0) goto B24;
        goto B43;

    B17:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B19:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #2
        if (ArmCondition.NE) goto B25;
        if (x24 != 0) goto B24;
        goto B43;

    B23:
        if (x23 == 0) goto B43;

    B24:
        UnresolvedCall();

    B25:
        // cmp w28, w8
        if (ArmCondition.LT) goto B7;

    B26:
        if (x24 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B30:
        if (x23 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B34:
        if (x0 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B42:
        return Result();

    B43:
        UnresolvedCall();
    }

    private void CreateGachaRewardResourceDialog(MasterGachaExtra masterGachaExtra, List<UserResource> cardExtras, List<UserResource> gifts, ChainDialogPlayer chainDialogPlayer)
    {
        // Generated implementations: 1, 104 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B45;
        _ = UserResource.ResourceType;
        // cmp w0, #0xc
        if (ArmCondition.EQ) goto B18;
        // cmp w0, #0x1c
        if (ArmCondition.EQ) goto B16;
        // cmp w0, #0x27
        if (ArmCondition.NE) goto B20;
        if (x22 == 0) goto B49;
        UnresolvedCall();
        goto B4;

    B16:
        if (x23 == 0) goto B47;
        UnresolvedCall();
        goto B4;

    B18:
        if (x24 == 0) goto B46;
        UnresolvedCall();
        goto B4;

    B20:
        if (x26 == 0) goto B48;
        UnresolvedCall();
        goto B4;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (x25 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<MasterGachaExtraModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B51;
        _ = MasterGachaExtraModel.ResourceBoxId;
        if (x25 == 0) goto B51;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B39;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B39;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGiftRewardDialog(/* … */);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        if (x1 != 0) goto B69;
        if (w9 != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B69:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B51;
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        goto B39;

    B37:
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);

    B38:
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGiftRewardDialog(/* … */);

    B39:
        return;

    B40:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        ScreenLayerGachaResult.CreateCostumeRewardResources(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        ScreenLayerGachaResult.CreateGetRewardDialog(/* … */);
        goto B38;

    B70:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnityEngine.Debug.LogError(/* … */);
        goto B39;

    B45:
        UnresolvedCall();
        goto B50;

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x27 == 0) goto B23;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateGetItemDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B31;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B31;

    B6:
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B19;
        goto B10;

    B9:
        if (x8 == 0) goto B31;

    B10:
        if (x9 == 0) goto B31;
        // cmp w23, w10
        if (ArmCondition.GE) goto B29;
        if (x9 == 0) goto B31;
        if (x21 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CostumeUtility.SortCostumeReward(/* … */);
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B31;
        CommonRewardSubWindowDialog.Setup(/* … */);
        goto B9;

    B19:
        if (x8 == 0) goto B31;
        goto B32;

    B21:
        if (x8 == 0) goto B31;

    B32:
        // cmp w9, w11
        if (ArmCondition.GE) goto B29;
        if (x12 == 0) goto B31;
        if (x12 == 0) goto B21;
        if (x13 == 0) goto B21;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CostumeUtility.SortCostumeReward(/* … */);
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B31;
        TailCall(Sekai.ChainDialogPlayer.Play);

    B31:
        UnresolvedCall();
    }

    private void CreateGetRewardDialog(List<UserResource> resources, ChainDialogPlayer chainDialogPlayer, GachaExtraResourceDisplayType displayType = (GachaExtraResourceDisplayType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        if (w8 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UIUtility.ShowRewardDialog(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void CreateGiftRewardDialog(List<UserResource> gifts, ChainDialogPlayer chainDialogPlayer)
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

    B2:
        if (x19 == 0) goto B20;
        if (w8 == 0) goto B19;
        // cmp w8, #5
        if (ArmCondition.LE) goto B9;
        if (x20 == 0) goto B20;
        ChainDialogPlayer.Chain1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B19;

    B9:
        if (x20 == 0) goto B20;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B19;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B14:
        if (x20 == 0) goto B20;
        TailCall(Sekai.CommonRewardVerticalListDialog.Setup);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B20;
        TailCall(Sekai.CommonRewardSubWindowDialog.Setup);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private List<UserResource> CreateGifts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B13;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B14;
        _ = MasterGacha.Type;
        // cmp w0, #3
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private void CreatePrizeItem()
    {
        // Async MoveNext: 1356 bytes, 74 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ChainDialogPlayer.ChainSubWindowDialog<object> x1
        // Async call: Sekai.ChainDialogPlayer.Play x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.GachaPrizeRewardSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.CreateChainDialogPlayer x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ExecuteInsertNoti()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B8:
        UnresolvedCall();
    }

    private List<UserResource> GetCardExtraReward()
    {
        // Generated implementations: 4, 1064 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<ScreenLayerGachaResult.<>c__DisplayClass46_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterResourceBoxes(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        return Result();

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private void InitializeDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B117;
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
        UnresolvedCall();

    B117:
        if (x8 != 0) goto B118;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B118:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B49;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);

    B10:
        if (x8 == 0) goto B49;
        goto B120;

    B119:
        ScreenLayerGachaResult.SetupCardCharacterBonus(/* … */);
        if (x8 == 0) goto B49;

    B120:
        if (x8 == 0) goto B49;
        // cmp w24, w9
        if (ArmCondition.GE) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B49;
        _ = MasterCard.IsOnlyAfterTraining;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x0 == 0) goto B49;
        // cmp w8, w24
        if (ArmCondition.LE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B49;
        // cmp w11, w10
        if (ArmCondition.LO) goto B49;
        // cmp x9, x8
        if (ArmCondition.NE) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B49;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        UIPartsCardThumbnail.SetupNewDisplay(/* … */);
        _ = UserGachaSpinObtainPrize.IsGachaBonusFixPrize;
        UIPartsCardThumbnailXL.set_VisibleGachaBonus(/* … */);
        if (x8 != 0) goto B119;
        goto B49;

    B26:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (w8 == 0) goto B39;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B40;

    B29:
        UnresolvedCall();
        CP.JsonSerializer.ToJson(/* … */);
        if (x26 == 0) goto B49;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B115;

    B32:
        if (w8 == 0) goto B114;
        UnresolvedCall();
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B120;
        goto B49;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B29;

    B40:
        if (x27 == 0) goto B49;
        CallIndirect(x9);
        if (x0 == 0) goto B49;
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        UIPartsCardThumbnail.SetupNewDisplay(/* … */);
        _ = UserGachaSpinObtainPrize.IsGachaBonusFixPrize;
        UIPartsCardThumbnailXL.set_VisibleGachaBonus(/* … */);
        if (x8 == 0) goto B49;
        ScreenLayerGachaResult.SetupCardCharacterBonus(/* … */);
        if (x0 == 0) goto B49;
        UnresolvedCall();
        if (x8 != 0) goto B120;
        goto B49;

    B44:
        UnityEngine.GameObject.SetActive(/* … */);

    B45:
        if (x0 == 0) goto B49;
        // cmp w24, w8
        if (ArmCondition.GE) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B44;

    B49:
        UnresolvedCall();

    B50:
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B134;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B135;
        goto B138;

    B134:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B138;

    B135:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);

    B138:
        GachaUtility.TryGetPriorityPaidJewelGachaBehavior(/* … */);
        // cmp w0, #0
        if (x20 == 0) goto B49;
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #0x3e8
        if (ArmCondition.NE) goto B139;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B140;

    B139:
        _ = MasterGachaBehavior.CostResourceType;
        if (x24 == 0) goto B49;
        UI.ResourceIconLoader.Load(/* … */);

    B140:
        System.Nullable<__Il2CppFullySharedGenericStructType>.ToString(/* … */);
        if (x24 == 0) goto B49;
        CallIndirect(x9);
        GachaUtility.GetMasterGachaFrom(/* … */);
        GachaUtility.TryGetRemainSpinCount(/* … */);
        if (w0 == 0) goto B141;
        GachaUtility.GetLowerCostThen(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B76;
        if (x0 == 0) goto B49;

    B63:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B77;
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B77;
        // cmp w8, w9
        if (ArmCondition.GE) goto B77;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x0 != 0) goto B63;
        goto B49;

    B141:
        // cmp w8, #2
        if (ArmCondition.GT) goto B145;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B72;
        // cmp w8, #2
        if (ArmCondition.NE) goto B84;
        if (x24 == 0) goto B49;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B110;

    B72:
        GachaUtility.CanExecute(/* … */);

    B73:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        goto B113;

    B76:
        goto B100;

    B145:
        // cmp w8, #4
        if (ArmCondition.EQ) goto B110;
        // cmp w8, #3
        if (ArmCondition.NE) goto B84;
        GachaUtility.IsDailyFreeSpinGacha(/* … */);
        if (w0 != 0) goto B110;
        if (x0 == 0) goto B108;
        _ = UserColorfulPass.HasColorfulPass;
        if (w0 == 0) goto B108;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterColorfulPass(/* … */);
        GachaUtility.CanExecute(/* … */);
        goto B73;

    B77:
        // cmp w8, w9
        if (ArmCondition.NE) goto B149;
        if ((w9 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B149:
        if ((w9 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B96;
        goto B97;

    B84:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        goto B113;

    B150:
        if ((w9 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        goto B152;

    B151:
        if ((w9 & (1UL << 0)) != 0) goto B97;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();

    B152:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B49;
        CallIndirect(x9);

    B100:
        GachaUtility.TryGetRemainExecuteCount(/* … */);
        if (w8 == 0) goto B104;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        goto B107;

    B104:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;

    B107:
        // cmp w8, #0
        goto B113;

    B108:
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B110;
        GachaUtility.CanExecute(/* … */);
        goto B73;

    B110:
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;

    B113:
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerGachaResult.SetupCeilItem(/* … */);
        ScreenLayerGachaResult.SetupExchangeHeader(/* … */);
        ScreenLayerGachaResult.SetupGiftReviewButton(/* … */);
        ScreenLayerGachaResult.SetActiveButtons(/* … */);
        ScreenLayerGachaResult.SetEnableButtons(/* … */);
        return;

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnAllEmissionBonusDialogClosed()
    {
        ScreenLayerGachaResult.ExecuteInsertNoti(/* … */);
        TailCall(Sekai.ScreenLayerGachaResult.CreateGetItemDialog);
    }

    private void OnBackUIScreenOverride(bool isWaitExitAnimation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B9:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnCallBackResponcePutUserGachaAPI(APICore<UserGachaRequest, UserGachaResponse> param)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B22;
        if (x1 == 0) goto B11;

    B21:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B15;
        goto B18;

    B9:
        return;

    B22:
        UnresolvedCall();
        if (x1 != 0) goto B21;

    B11:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B18;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGacha(/* … */);
        GachaUtility.CheckReSpinGachaBehavior(/* … */);
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.GachaUtility.TransitionSpinAnimation);

    B19:
        UnresolvedCall();
    }

    public void OnClickOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnClickOKUseCurrencyDialog(bool isPaidFirstUse, MasterGachaBehavior gachaBehavior)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B16;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B8:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B20;
        goto B21;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;

    B20:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B11:
        if (x0 == 0) goto B21;
        GachaHeaderExtension.StopGachaBonusAnimation(/* … */);
        if (x0 == 0) goto B21;
        GachaHeaderExtension.StopGachaBonusItemDoubleGaugeAnimation(/* … */);
        if (x0 == 0) goto B21;
        GachaHeaderExtension.StopGachaBonusItemSingleGaugeAnimation(/* … */);
        if (x0 == 0) goto B21;
        GachaHeaderExtension.StopGachaBonusItemSingleShortGaugeAnimation(/* … */);

    B16:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.GachaUtility.ExecuteSpinAPI);

    B21:
        UnresolvedCall();
    }

    private void OnClickReviewRewardButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        GachaPrizeRewardSubWindowDialog.Setup(/* … */);
        TailCall(Sekai.GachaPrizeRewardSubWindowDialog.Review);

    B9:
        UnresolvedCall();
    }

    private void OnClickSkipAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UIPartsCardThumbnailXL.SkipToLoopAnimation(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (w9 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B19:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0xc
        if (ArmCondition.NE) goto B9;
        return;

    B9:
        TailCall(Sekai.ScreenLayerGachaResult.Unload);

    B10:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        ScreenLayerGachaResult.OnFinishStartAnimationProcess(/* … */);
        TailCall(Sekai.ScreenLayerGachaResult.SetEnableButtons);

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    private void OnFinishStartAnimationProcess(bool deferNotiIfNeeded = false)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        ScreenLayerHeader.ShowScreen(/* … */);
        ScreenLayerGachaResult.SetActiveButtons(/* … */);
        if (x8 == 0) goto B14;
        if (w20 == 0) goto B32;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (w8 == 0) goto B33;

    B30:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B14;

    B32:
        ScreenLayerGachaResult.ExecuteInsertNoti(/* … */);
        if (w8 != 0) goto B30;

    B33:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B8:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x73
        if (ArmCondition.NE) goto B35;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        ApplicationLocalSettings.GetRecollectionGachaSelectedCardId(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B35;
        TailCall(Sekai.ScreenLayerGachaResult.OnReSpin);

    B35:
        return;

    B14:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        ScreenLayerHeader.UpdateExtensionHeader(/* … */);
        ScreenLayerGachaResult.InitializeDisplay(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.WhiteIn(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.EnableBlur);

    B10:
        UnresolvedCall();
    }

    private void OnInitializeGachaHeader(HeaderExtensionBase extention)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w11, w9
        if (ArmCondition.HS) goto B9;
        // cmp w11, w9
        if (ArmCondition.LO) goto B10;

    B5:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B11;
        goto B13;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B11;
        goto B13;

    B9:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.GachaHeaderExtension.Setup);

    B13:
        UnresolvedCall();
    }

    private void OnPrizeItemFinish()
    {
        ScreenLayerGachaResult.OnFinishStartAnimationProcess(/* … */);
        TailCall(Sekai.ScreenLayerGachaResult.CreateCharacterBonusDialog);
    }

    public void OnReSpin()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterGacha(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.GachaUtility.ShowUseCurrencyDialog);

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B10:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private UniTaskVoid PlayCharacterBonusAnimationsAsync()
    {
        // Async MoveNext: 1848 bytes, 119 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerGachaResult.CreatePrizeItem x1
        // Async call: Sekai.UIPartsCardThumbnailXL.PlayAnimation x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1860 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void SetActiveButtons(bool active, bool fade = true)
    {
        // Generated implementations: 3, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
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

    B16:
        UnresolvedCall();
        CallConstructor<ScreenLayerGachaResult.<>c__DisplayClass31_0>(/* … */);
        if (x19 == 0) goto B14;
        // cmp w22, #0
        if (w21 == 0) goto B12;
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B17;

    B7:
        DG.Tweening.DOTween.To(/* … */);
        // cmp x24, x8
        if (ArmCondition.GE) goto B13;

    B17:
        UnresolvedCall();
        CallConstructor<ScreenLayerGachaResult.<>c__DisplayClass31_1>(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B15;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void SetData(ScreenLayerGachaResult.DataShip data)
    {
        UnresolvedCall();
        return;
    }

    private void SetEnableButtons(bool enable)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<ScreenLayerGachaResult.<>c__DisplayClass32_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void SetupCardCharacterBonus(UIPartsCardThumbnailXL thumbnail, int cardId, bool newFlg)
    {
        // Generated implementations: 3, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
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
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<ScreenLayerGachaResult.<>c__DisplayClass27_0>(/* … */);
        if (x23 == 0) goto B31;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B7:
        if (w21 == 0) goto B10;
        if (x19 == 0) goto B31;
        TailCall(Sekai.UIPartsCardThumbnailXL.HideCharacterBonus);

    B10:
        if (x8 == 0) goto B31;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B15:
        if (x19 == 0) goto B31;
        UIPartsCardThumbnailXL.HideCharacterBonus(/* … */);

    B17:
        return;

    B33:
        UnresolvedCall();
        CallConstructor<ScreenLayerGachaResult.<>c__DisplayClass27_1>(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x1 != 0) goto B26;
        if (w10 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B31;
        _ = UserResource.ResourceType;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B31;
        // cmp w8, #1
        UIPartsCardThumbnailXL.SetupCharacterBonus(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        goto B17;

    B31:
        UnresolvedCall();
    }

    private void SetupCeilItem(MasterGacha masterGacha)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x8 == 0) goto B41;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x20 == 0) goto B41;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B41;
        if (w8 == 0) goto B45;
        if (x1 != 0) goto B47;
        goto B32;

    B18:
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B24:
        if (w8 == 0) goto B39;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogError(/* … */);

    B30:
        return;

    B45:
        UnresolvedCall();
        if (x1 != 0) goto B47;

    B32:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B41;
        CallIndirect(x9);
        return;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B41:
        UnresolvedCall();
    }

    private void SetupExchangeHeader(MasterGacha masterGacha, MasterGachaBehavior viewBehavior)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterGachaModel>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B48;
        ScreenLayerHeader.InitializeExtension(/* … */);
        if (x0 == 0) goto B48;
        ScreenLayerHeader.HideScreen(/* … */);

    B10:
        if (x19 == 0) goto B48;
        if (x22 == 0) goto B48;
        _ = MasterGacha.ExistsGachaBonus;
        if (w8 == 0) goto B17;
        // cmp w23, #1
        if (ArmCondition.EQ) goto B17;
        if (x0 == 0) goto B48;
        GachaHeaderExtension.ShowGachaBonus(/* … */);
        if (x0 == 0) goto B48;
        GachaHeaderExtension.ExecuteGachaBonusUpAnimation(/* … */);
        goto B51;

    B17:
        if (x0 == 0) goto B48;
        GachaHeaderExtension.HideGachaBonus(/* … */);

    B51:
        _ = MasterGacha.ExistsItemReceivableGachaBonus;
        // cmp w23, #1
        if ((w22 & (1UL << 0)) != 0) goto B25;
        if (x21 == 0) goto B48;
        MasterGachaModel.GetGachaBonusLastPoint(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B25;
        if (x0 == 0) goto B48;
        GachaHeaderExtension.ShowGachaBonusItemDoubleGaugeAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B48;
        GachaHeaderExtension.ExecuteGachaBonusItemDoubleGaugeUpAnimation(/* … */);
        goto B28;

    B25:
        if (x0 == 0) goto B48;
        GachaHeaderExtension.HideGachaBonusItemDoubleGaugeAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B27;
        if (x0 != 0) goto B34;
        goto B48;

    B27:
        if (x21 == 0) goto B48;

    B28:
        MasterGachaModel.GetGachaBonusLastPoint(/* … */);
        // fcmp s0, s1
        if (ArmCondition.HI) goto B33;
        if (x8 == 0) goto B48;
        // cmp w8, #3
        if (ArmCondition.GE) goto B37;

    B33:
        if (x0 == 0) goto B48;

    B34:
        GachaHeaderExtension.HideGachaBonusItemSingleGaugeAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B43;
        if (x21 != 0) goto B40;
        goto B48;

    B37:
        if (x0 == 0) goto B48;
        GachaHeaderExtension.ShowGachaBonusItemSingleGaugeAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B48;
        GachaHeaderExtension.ExecuteGachaBonusItemSingleGaugeUpAnimation(/* … */);

    B40:
        MasterGachaModel.GetGachaBonusLastPoint(/* … */);
        // fcmp s0, s1
        if (ArmCondition.HI) goto B43;
        if (x8 == 0) goto B48;
        // cmp w8, #2
        if (ArmCondition.LE) goto B45;

    B43:
        if (x0 == 0) goto B48;
        GachaHeaderExtension.HideGachaBonusItemSingleShortGaugeAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B45:
        if (x0 == 0) goto B48;
        GachaHeaderExtension.ShowGachaBonusItemSingleShortGaugeAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B48;
        TailCall(Sekai.GachaHeaderExtension.ExecuteGachaBonusItemSingleShortGaugeUpAnimation);

    B48:
        UnresolvedCall();
    }

    private void SetupGiftReviewButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B8:
        UnresolvedCall();
    }

    private void ShowGachaBonusRewardDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.CreateChainDialogPlayer(/* … */);
        if (x8 == 0) goto B14;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B14;
        ChainDialogPlayer.ChainSubWindowDialog<object>(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        CommonRewardSubWindowDialog.Setup(/* … */);

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.ChainDialogPlayer.Play);

    B14:
        UnresolvedCall();
    }

    private void ShowGachaExtraRewardDialog()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerGachaResult.GetCardExtraReward(/* … */);
        ScreenLayerGachaResult.CreateGifts(/* … */);
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterGachaExtra(/* … */);
        if (x0 != 0) goto B12;

    B7:
        if (x20 == 0) goto B18;
        if (w8 != 0) goto B11;
        if (x21 == 0) goto B18;
        if (w8 == 0) goto B17;

    B11:

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.CreateChainDialogPlayer(/* … */);
        ScreenLayerGachaResult.CreateGachaRewardResourceDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B18;
        TailCall(Sekai.ChainDialogPlayer.Play);

    B17:
        TailCall(Sekai.ScreenLayerGachaResult.SetEnableButtons);

    B18:
        UnresolvedCall();
    }

    private void ToCrystalShop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
