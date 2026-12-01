// Sekai.ScreenLayerVirtualLiveShop
namespace Sekai;

class ScreenLayerVirtualLiveShop
{
    public ScreenLayerVirtualLiveShop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.Awake(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void ChangeModel(VirtualLiveShopPageBase page)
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

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B30;
        if (x20 == 0) goto B49;
        if (x21 == 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.LO) goto B49;
        // cmp x9, x8
        if (ArmCondition.NE) goto B49;
        if (w8 == 0) goto B53;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B44;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B49;
        UIParts3DAvatarViewer.ChangeCoordinate(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B49;
        // cmp x9, x8
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B49;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangeConstume);

    B17:
        if (x20 == 0) goto B49;
        if (x8 == 0) goto B23;
        // cmp w12, w11
        if (ArmCondition.LO) goto B49;
        // cmp x10, x9
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B49;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangePenlight);

    B24:
        if (x20 == 0) goto B49;
        if (x8 == 0) goto B52;
        // cmp w12, w11
        if (ArmCondition.LO) goto B49;
        // cmp x10, x9
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B49;
        UIParts3DAvatarViewer.PlayMotion(/* … */);

    B23:
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B49;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B33:
        if (w8 == 0) goto B50;
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);
        return;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B49;
        UIParts3DAvatarViewer.PlayIdle(/* … */);
        return;

    B44:
        if (x0 == 0) goto B49;
        UIParts3DAvatarViewer.ChangeCoordinate(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B49;
        // cmp x9, x8
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B49;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangeAccessory);

    B53:
        // cmp w11, w10
        if (ArmCondition.LO) goto B49;
        // cmp x9, x8
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B49;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangeCoordinate);

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateTab()
    {
        // Generated implementations: 4, 348 bytes total.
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
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B37;
        if (x23 != 0) goto B41;
        goto B38;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B103;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B103;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B103;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B103;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B103;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B132:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B103;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B103;
        if (w8 == 0) goto B45;
        if (x23 != 0) goto B49;
        goto B46;

    B37:
        UnresolvedCall();
        if (x23 != 0) goto B41;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B103;
        if (x21 == 0) goto B103;
        CallIndirect(x9);
        if (x0 != 0) goto B53;
        goto B103;

    B45:
        UnresolvedCall();
        if (x23 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B103;
        if (x21 == 0) goto B103;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B103;
        UnresolvedCall();
        if (x0 == 0) goto B103;

    B53:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B54:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if ((w9 & (1UL << 0)) != 0) goto B133;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B133:
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B64;
        goto B65;

    B134:
        if ((w9 & (1UL << 0)) != 0) goto B65;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B99;
        if ((w9 & (1UL << 0)) != 0) goto B135;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B70;
        goto B71;

    B135:
        if ((w9 & (1UL << 0)) != 0) goto B71;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B100;
        VirtualLiveShopPageBase.InitializeData(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B76;
        goto B77;

    B136:
        if ((w9 & (1UL << 0)) != 0) goto B77;

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B98;
        goto B54;

    B79:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B80:
        ScreenLayerVirtualLiveShop.OnSelectedTab(/* … */);
        if (x0 == 0) goto B103;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B82:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if ((w9 & (1UL << 0)) != 0) goto B137;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B87;
        goto B88;

    B137:
        if ((w9 & (1UL << 0)) != 0) goto B88;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B92;
        goto B93;

    B138:
        if ((w9 & (1UL << 0)) != 0) goto B93;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B97;
        goto B82;

    B95:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B96:
        return;

    B97:
        UnresolvedCall();
        goto B102;

    B98:
        UnresolvedCall();
        goto B102;

    B99:
        UnresolvedCall();
        goto B102;

    B100:
        UnresolvedCall();
        goto B102;

    B101:
        UnresolvedCall();

    B102:

    B103:
        UnresolvedCall();
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B147;
        goto B147;
        goto B147;
        goto B143;
        goto B147;
        goto B143;
        goto B139;
        goto B139;

    B139:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        goto B131;
        goto B147;
        goto B147;
        goto B147;
        goto B143;

    B143:
        // cmp w1, #1
        if (ArmCondition.NE) goto B146;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B96;
        UnresolvedCall();

    B146:
        UnresolvedCall();
        goto B131;

    B147:
        // cmp w1, #1
        if (ArmCondition.NE) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B80;
        UnresolvedCall();

    B125:
        UnresolvedCall();

    B131:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if (x0 == 0) goto B2;
        UIParts3DViewerBase.Initialize(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B2:
        UnresolvedCall();
    }

    private void OnChanged(bool enable, VirtualLiveShopPageBase page)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x19 == 0) goto B4;
        VirtualLiveShopPageBase.GetName(/* … */);
        if (x21 == 0) goto B4;
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayerVirtualLiveShop.ChangeModel);

    B4:
        UnresolvedCall();
    }

    private void OnDecide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        VirtualLiveShopPageBase.Decide(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnExchanged()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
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
        // Async MoveNext: 920 bytes, 56 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToNormalHeader x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        TailCall(Sekai.ScreenLayerVirtualLiveShop.SetupAvatar);
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B27;

    B26:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B28;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B27:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;

    B28:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<ScreenManager.<AddScreenCore>d__139>(/* … */);
        if (x21 == 0) goto B21;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B11:
        if (x0 == 0) goto B21;
        UnresolvedCall();
        ScreenLayerVirtualLiveShop.CreateTab(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B35:
        return;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B19:
        if (x0 == 0) goto B21;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeUseVirtualCoinHeader(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectedTab(ScreenLayerVirtualLiveShop.TabCellData tab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerVirtualLiveShop.SaveReadHistory(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B43;
        ScreenLayerVirtualLiveShop.SetupAvatar(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.NE) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B41;
        VirtualLiveShopPageBase.Hide(/* … */);
        goto B5;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        VirtualLiveShopPageBase.Show(/* … */);
        goto B5;

    B37:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        ScreenLayerVirtualLiveShop.UpdateTabReadHistory(/* … */);
        return;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnShowed(bool enable, VirtualLiveShopPageBase page)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x19 == 0) goto B4;
        VirtualLiveShopPageBase.GetName(/* … */);
        if (x20 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    private void OnTabChangedSkinPage()
    {
        TailCall(Sekai.ScreenLayerVirtualLiveShop.UpdateTabReadHistory);
    }

    public override void OnWillExit()
    {
        ScreenLayerVirtualLiveShop.SaveReadHistory(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SaveReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.NE) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        VirtualLiveShopPageBase.SaveReadHistory(/* … */);
        goto B4;

    B23:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetCommonDisplay(bool enable, VirtualLiveShopPageBase page)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x19 == 0) goto B4;
        VirtualLiveShopPageBase.GetName(/* … */);
        if (x20 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    private void SetupAvatar()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B9;
        if (x22 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UIParts3DAvatarViewer.SetupCurrentAvatar(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B18;
        UIParts3DAvatarViewer.PlayIdle(/* … */);

    B3:
        return;

    B18:
        UnresolvedCall();
    }

    private void UpdateTabReadHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B19;
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B23;
        UI.UIPartsLeftTabListBase.Refresh(/* … */);
        return;

    B18:
        UnresolvedCall();
        goto B22;

    B19:
        UnresolvedCall();
        goto B22;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
