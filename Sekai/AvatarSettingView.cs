// Sekai.AvatarSettingView
namespace Sekai;

class AvatarSettingView
{
    public AvatarSettingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeModel(VirtualLiveSettingPageBase page)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        // cmp w8, #1
        if (ArmCondition.GT) goto B61;
        if (w8 == 0) goto B73;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B55;
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        if (x21 == 0) goto B17;
        VirtualLiveSettingSkinPage.IsOnlyDefault(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (w8 == 0) goto B79;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B50;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B55;
        UIParts3DAvatarViewer.ChangeCoordinate(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        if (x0 == 0) goto B55;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangeConstume);

    B61:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        if (x20 == 0) goto B55;
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B55;
        UIParts3DAvatarViewer.PlayMotion(/* … */);

    B17:
        return;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B55;
        if (x0 == 0) goto B70;
        UnresolvedCall();
        if (x0 == 0) goto B57;

    B70:
        if (w8 == 0) goto B56;
        UnresolvedCall();
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        CP.LogUtility.LogError(/* … */);
        return;

    B73:
        if (x20 == 0) goto B55;
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangeSkinColor);

    B31:
        if (x20 == 0) goto B55;
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangePenlight);

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B55;
        UIParts3DAvatarViewer.PlayIdle(/* … */);
        return;

    B50:
        if (x0 == 0) goto B55;
        UIParts3DAvatarViewer.ChangeCoordinate(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        if (x0 == 0) goto B55;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangeAccessory);

    B79:
        // cmp w11, w10
        if (ArmCondition.LO) goto B55;
        // cmp x9, x8
        if (ArmCondition.NE) goto B55;
        if (x0 == 0) goto B55;
        TailCall(Sekai.UIParts3DAvatarViewer.ChangeCoordinate);

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();

    B57:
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

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B113;
        // cmp w9, w10
        if (ArmCondition.HS) goto B114;
        UnresolvedCall();
        if (w8 == 0) goto B50;
        if (x23 != 0) goto B54;
        goto B51;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B113;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B113;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B113;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B113;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B113;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B113;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B143;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B143:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        goto B15;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B113;
        UnresolvedCall();
        if (x0 == 0) goto B115;
        if (w8 == 0) goto B114;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B115;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B114;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B115;
        // cmp w8, #2
        if (ArmCondition.LS) goto B114;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B115;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B113;
        if (w9 == 0) goto B114;
        UnresolvedCall();
        if (x8 == 0) goto B113;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B113;
        UnresolvedCall();
        if (w8 == 0) goto B56;
        if (x23 != 0) goto B60;
        goto B57;

    B50:
        UnresolvedCall();
        if (x23 != 0) goto B54;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B61;
        goto B113;

    B56:
        UnresolvedCall();
        if (x23 != 0) goto B60;

    B57:
        if (w9 != 0) goto B59;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B113;

    B61:
        if (x21 == 0) goto B113;
        CallIndirect(x9);
        if (x0 == 0) goto B113;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B64:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if ((w9 & (1UL << 0)) != 0) goto B144;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B69;
        goto B70;

    B144:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B145;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B74;
        goto B75;

    B145:
        if ((w9 & (1UL << 0)) != 0) goto B75;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B146;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B80;
        goto B81;

    B146:
        if ((w9 & (1UL << 0)) != 0) goto B81;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B110;
        CallIndirect(x9);
        if ((w9 & (1UL << 0)) != 0) goto B147;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B86;
        goto B87;

    B147:
        if ((w9 & (1UL << 0)) != 0) goto B87;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B108;
        goto B64;

    B89:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B90:
        AvatarSettingView.OnSelectedTab(/* … */);
        if (x0 == 0) goto B113;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B92:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;
        if ((w9 & (1UL << 0)) != 0) goto B148;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B97;
        goto B98;

    B148:
        if ((w9 & (1UL << 0)) != 0) goto B98;

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B149;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B102;
        goto B103;

    B149:
        if ((w9 & (1UL << 0)) != 0) goto B103;

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B107;
        goto B92;

    B105:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B106:
        return;

    B107:
        UnresolvedCall();
        goto B112;

    B108:
        UnresolvedCall();
        goto B112;

    B109:
        UnresolvedCall();
        goto B112;

    B110:
        UnresolvedCall();
        goto B112;

    B111:
        UnresolvedCall();

    B112:

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
        goto B150;
        goto B150;
        goto B150;
        goto B158;
        goto B158;
        goto B158;
        goto B154;
        goto B158;
        goto B154;
        goto B150;
        goto B150;

    B150:
        // cmp w1, #1
        if (ArmCondition.NE) goto B153;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B153:
        UnresolvedCall();
        goto B142;
        goto B158;
        goto B158;
        goto B158;
        goto B154;

    B154:
        // cmp w1, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B106;
        UnresolvedCall();

    B157:
        UnresolvedCall();
        goto B142;

    B158:
        // cmp w1, #1
        if (ArmCondition.NE) goto B136;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B90;
        UnresolvedCall();

    B136:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask DestroyAvatarViewer()
    {
        // Async MoveNext: 952 bytes, 57 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 964 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Initialize(Model3DViewerType viewerType, Action onChangeUserAvatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B5;
        UIParts3DViewerBase.Initialize(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        AvatarSettingView.CreateTab(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnChanged(bool enable, VirtualLiveSettingPageBase page)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x19 == 0) goto B4;
        CallIndirect(x9);
        if (x21 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.AvatarSettingView.ChangeModel);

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
        CallIndirect(x9);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnSelectedTab(AvatarSettingView.TabCellData tab)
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
        if (x20 == 0) goto B43;
        AvatarSettingView.SetupAvatar(/* … */);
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
        CallIndirect(x9);
        goto B5;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        CallIndirect(x9);
        goto B5;

    B37:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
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
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B38;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSetting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B11;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B11:
        UnresolvedCall();
    }

    private void OnShowed(bool enable, VirtualLiveSettingPageBase page)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x19 == 0) goto B4;
        CallIndirect(x9);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

    public void SetAvatarModelLayer(int layer)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCameraCullingMask(LayerMask layer)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIParts3DViewerBase.SetCameraCullingMask);

    B5:
        UnresolvedCall();
    }

    private void SetCommonDisplay(bool enable, VirtualLiveSettingPageBase page)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x19 == 0) goto B4;
        CallIndirect(x9);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B4:
        UnresolvedCall();
    }

    public void SetupAvatar()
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

}
