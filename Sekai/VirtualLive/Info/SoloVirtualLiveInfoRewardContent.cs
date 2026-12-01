// Sekai.VirtualLive.Info.SoloVirtualLiveInfoRewardContent
namespace Sekai.VirtualLive.Info;

class SoloVirtualLiveInfoRewardContent
{
    static SoloVirtualLiveInfoRewardContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public SoloVirtualLiveInfoRewardContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void DestroyCells()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        if (x19 == 0) goto B36;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B38;
        // cmp w10, w9
        if (ArmCondition.LO) goto B35;
        // cmp x8, x1
        if (ArmCondition.NE) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B25:
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B26:
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x9);

    B33:
        if (x19 != 0) goto B41;
        return;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B26;
        goto B33;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetGameCharacterId(MasterVirtualLive live)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B7;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private List<MasterVirtualLive> GetGroupLives()
    {
        // Generated implementations: 2, 72 bytes total.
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
        if (x0 == 0) goto B16;
        _ = MasterVirtualLive.IsGroupingVirtualLive;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterVirtualLiveMap(/* … */);
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B11;
        if (x1 != 0) goto B15;
        goto B12;

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
        if (x1 != 0) goto B15;

    B12:
        if (w10 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B16:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        VirtualLive.Info.SoloVirtualLiveInfoRewardContent.DestroyCells(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnClickChangeCharacterButton()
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

    B2:
        VirtualLive.Info.SoloVirtualLiveInfoRewardContent.GetGroupLives(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #2
        if (ArmCondition.LT) goto B17;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B9:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B11:
        if (w8 == 0) goto B23;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        return;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B19:
        VirtualLive.Info.SoloVirtualLiveInfoRewardContent.GetGameCharacterId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B25;
        TailCall(Sekai.SoloVirtualLiveRewardCharactorSelectDialog.Setup);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B25:
        UnresolvedCall();
    }

    private void OnClickRewardCell(MasterVirtualLiveTotalCheerPointReward reward, bool isReceived)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B29;

    B4:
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
        if (x0 == 0) goto B29;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B10:
        if (w8 == 0) goto B27;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x3 != 0) goto B23;

    B22:

    B23:
        if (x22 == 0) goto B29;
        TailCall(Sekai.SoloVirtualLiveRewardDetailDialog.Setup);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B29:
        UnresolvedCall();
    }

    private void OnDecideCharacter(MasterVirtualLive live)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B7;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent.RemoveListener);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public UniTask Setup(MasterVirtualLive live)
    {
        // Async MoveNext: 1248 bytes, 84 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.UserDataManager.GetUserVirtualLiveTotalCheerPointReward x1
        // Async call: Sekai.VirtualLive.Info.SoloVirtualLiveInfoRewardContent.SetupCells x1
        // Async call: Sekai.VirtualLive.Info.SoloVirtualLiveInfoRewardContent.SetupCharacterIcon x1
        // Async call: Sekai.VirtualLive.Info.SoloVirtualLiveInfoRewardContent.SetupProgress x1
        // Async call: UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild x1
        // Generated implementations: 2, 1260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupCells(int receivedRewardThreshold, IReadOnlyList<MasterVirtualLiveTotalCheerPointReward> totalCheerPointRewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualLive.Info.SoloVirtualLiveInfoRewardContent.DestroyCells(/* … */);
        if (x19 == 0) goto B27;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (ArmCondition.PL) goto B10;
        goto B26;

    B9:
        CallIndirect(x8);
        if (ArmCondition.MI) goto B26;

    B10:

    B11:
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
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x26 != 0) goto B23;

    B22:

    B23:
        if (x24 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B27;
        // cmp w20, w8
        VirtualLive.Info.Cell.SoloVirtualLiveRewardCell.Setup(/* … */);
        // cmp w22, #0
        if (ArmCondition.GT) goto B11;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    private void SetupCharacterIcon(MasterVirtualLive live)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B24;
        if (x0 == 0) goto B10;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UIPartsCharacterIconConfigurationFactory.CreateVirtualLiveCharacterIcon(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B24;
        UIPartsCharacterIcon.Setup(/* … */);
        goto B17;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B15:
        if (w8 == 0) goto B21;

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B21:
        UnresolvedCall();
        goto B16;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 != 0) goto B12;
        goto B11;

    B24:
        UnresolvedCall();
    }

    private void SetupProgress(int totalCheerPoint, IReadOnlyList<MasterVirtualLiveTotalCheerPointReward> totalCheerPointRewards)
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

    B2:
        if (x21 == 0) goto B88;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.LE) goto B14;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B27;

    B13:
        CallIndirect(x8);
        // cmp w0, #0
        if (ArmCondition.GT) goto B8;

    B14:
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B54;

    B16:
        if (w8 == 0) goto B55;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B88;
        CallIndirect(x9);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B88;
        goto B82;

    B26:

    B27:
        CallIndirect(x8);

    B28:
        if (x22 == 0) goto B84;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x22 == 0) goto B85;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B86;
        // cmp w22, w19
        if (ArmCondition.LE) goto B28;
        if (x24 != 0) goto B48;
        goto B59;

    B47:
        if (x24 == 0) goto B59;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B58;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x23 != 0) goto B89;
        // cmp w26, #5
        if (ArmCondition.EQ) goto B62;
        if (w26 != 0) goto B83;

    B62:
        // cmp w22, #0
        if (ArmCondition.GT) goto B77;
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B76;
        goto B88;

    B75:
        CallIndirect(x8);
        if (x0 == 0) goto B88;

    B76:

    B77:
        // cmp w19, w22
        if (x0 == 0) goto B88;
        CallIndirect(x9);
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B88;

    B82:
        UI.CustomTextMesh.SetText(/* … */);

    B83:
        return;

    B84:
        UnresolvedCall();
        goto B87;

    B85:
        UnresolvedCall();
        goto B87;

    B86:
        UnresolvedCall();

    B87:

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        goto B93;
        goto B93;
        goto B93;
        goto B93;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B48;
        goto B59;

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsInitialized()
    {
        return Result();
    }

    private string get_OverrideCostAssetbundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();
    }

    private void set_IsInitialized(bool value)
    {
        return;
    }

}
