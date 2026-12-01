// Sekai.NewsDialog
namespace Sekai;

class NewsDialog
{
    public NewsDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        DialogBase.Awake(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UniWebView.Stop(/* … */);
        if (x0 == 0) goto B7;
        UniWebView.RemoveUrlScheme(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);

    B7:
        UnresolvedCall();
    }

    private void CreateListData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B94;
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

    B94:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B48;

    B96:
        // cmp w24, w9
        if (ArmCondition.GE) goto B48;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B49;
        if (x20 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w28
        if (ArmCondition.HS) goto B13;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B24;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B22;
        // cmp w0, w8
        if (ArmCondition.NE) goto B31;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B30;

    B13:
        // cmp w0, w8
        if (ArmCondition.HI) goto B18;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B26;
        // cmp w0, w8
        if (ArmCondition.NE) goto B31;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B30;

    B18:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B28;
        // cmp w0, w8
        if (ArmCondition.NE) goto B31;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B30;

    B22:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B30;

    B24:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B30;

    B26:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        goto B30;

    B28:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B30:

    B31:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = EnvironmentConfig.SekaiWebDomain;
        System.String.Concat(/* … */);
        UnresolvedCall();

    B37:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        NewsUtility.HasQueryString(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B45;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        UnresolvedCall();
        System.String.Format(/* … */);

    B45:
        System.String.Concat(/* … */);
        UnresolvedCall();

    B46:
        if (x0 == 0) goto B51;
        UnresolvedCall();
        if (x8 != 0) goto B96;

    B48:
        return;

    B49:
        UnresolvedCall();
        goto B102;

    B50:
        UnresolvedCall();
        goto B102;

    B51:
        UnresolvedCall();
        goto B102;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        CP.LogUtility.LogException(/* … */);
        goto B48;

    B101:
        UnresolvedCall();

    B91:
        UnresolvedCall();
        UnresolvedCall();

    B102:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Initialize()
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        ReadHistoryData.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (w8 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B47;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B10:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B46;

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;

    B16:

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        UIPartsDialogTabGroup.Setup(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        NewsDialog.SetViewType(/* … */);
        if (w8 == 0) goto B35;
        NewsDialog.OnTabSelectedIndexChanged(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        NewsDialog.OnCheckStartedWebPage(/* … */);
        goto B27;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B47;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B39:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (x19 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B42:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:

    B46:
        CP.LogUtility.LogError(/* … */);
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeScreenView(NewsDialog.Page type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B71;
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

    B71:
        NewsDialog.CreateListData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w20, #3
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B74;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B9:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B42;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B46;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:

    B18:

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if (x20 == 0) goto B45;
        if (x0 == 0) goto B43;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B18;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        System.String.op_Equality(/* … */);
        goto B17;

    B32:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x0 == 0) goto B48;
        UIPartsDialogTabGroup.ShowBadge(/* … */);
        if (x0 == 0) goto B48;
        UIPartsDialogTabGroup.ShowBadge(/* … */);
        if (x0 == 0) goto B48;
        UIPartsDialogTabGroup.ShowBadge(/* … */);
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x19 == 0) goto B48;
        UI.ListView.SetContentPosition(/* … */);
        return;

    B42:
        UnresolvedCall();
        goto B47;

    B43:
        UnresolvedCall();
        goto B47;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();
        goto B78;
        goto B78;
        goto B78;
        goto B81;
        goto B81;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B81;
        goto B81;
        goto B78;
        goto B81;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        goto B69;

    B80:
        UnresolvedCall();
        goto B70;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;

    B69:
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsForceOpenedNews()
    {
        // cmp w8, #0
        return Result();
    }

    private void OnCheckStartedWebPage(NewsDialog.CellViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.NE) goto B18;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B18;
        if (x0 == 0) goto B22;
        UniWebView.Show(/* … */);
        if (x0 == 0) goto B22;
        UniWebView.Load(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        TimeUtility.TimestampToDateTime(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x21 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        NewsTag.Setup(/* … */);

    B18:
        return;

    B19:
        if (x0 == 0) goto B22;
        UniWebView.Show(/* … */);
        if (x0 == 0) goto B22;
        TailCall(UniWebView.Load);

    B22:
        UnresolvedCall();
    }

    private void OnClickCell(NewsDialog.CellViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x9 == 0) goto B13;
        if (x0 == 0) goto B13;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        TimeUtility.TimestampToDateTime(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x21 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        NewsTag.Setup(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void OnClickFinishedWebPage()
    {
        if (x0 == 0) goto B6;
        UniWebView.Hide(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UI.ListView.GetContentPosition(/* … */);
        NewsDialog.InitializeScreenView(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B6:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        NewsDialog.UpdateReadedNewsIds(/* … */);
        TailCall(Sekai.Common1ButtonDialog.OnClickOK);
    }

    protected override void OnFinishCloseAnimationCallback()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;

    B3:
        NewsDialogAsyncCacheWritter.Write(/* … */);
        TailCall(Sekai.DialogBase.OnFinishCloseAnimationCallback);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        NewsDialog.UpdateReadedNewsIds(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.OnFinishOpenAnimation(/* … */);
        if (x0 == 0) goto B12;
        UniWebView.set_ReferenceRectTransform(/* … */);
        if (x0 == 0) goto B12;
        UniWebView.SetShowToolbar(/* … */);
        if (x0 == 0) goto B12;
        UniWebView.SetBouncesEnabled(/* … */);
        if (x0 == 0) goto B12;
        UniWebView.AddUrlScheme(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.MessageReceivedDelegate>(/* … */);
        if (x20 == 0) goto B12;
        UniWebView.add_OnMessageReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.KeyCodeReceivedDelegate>(/* … */);
        if (x20 == 0) goto B12;
        UniWebView.add_OnKeyCodeReceived(/* … */);
        if (w8 == 0) goto B10;
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(UniWebView.Hide);

    B12:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        return;
    }

    private void OnKeyCodeReceived(UniWebView webView, int keyCode)
    {
        return;
    }

    private void OnSetupCell(ListViewItem item, int index)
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
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        if (x22 == 0) goto B30;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        if (w8 != 0) goto B17;
        if (x21 == 0) goto B26;
        // cmp w11, w10
        if (ArmCondition.HS) goto B25;
        goto B26;

    B31:
        if (x21 == 0) goto B22;
        // cmp w11, w10
        if (ArmCondition.HS) goto B21;
        goto B22;

    B12:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B30;
        // cmp w11, w10
        if (ArmCondition.LO) goto B30;
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        NewsContentsCell.Setup(/* … */);

    B17:
        return;

    B21:
        // cmp x9, x8

    B22:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B30;
        NewsBugCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        goto B29;

    B25:
        // cmp x9, x8

    B26:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B30;
        NewsCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);

    B29:
        UnresolvedCall();
        return;

    B30:
        UnresolvedCall();
    }

    public void OnTabSelectedIndexChanged(int index)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B17;
        NewsDialog.UpdateReadedNewsIds(/* … */);

    B17:
        // cmp w1, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B19;
        if (w1 != 0) goto B22;
        if (x0 == 0) goto B16;
        goto B12;

    B19:
        if (x0 == 0) goto B16;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        goto B15;

    B20:
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        goto B15;

    B22:
        if (x0 == 0) goto B16;

    B15:
        UI.ListView.Clear(/* … */);
        TailCall(Sekai.NewsDialog.InitializeScreenView);

    B16:
        UnresolvedCall();
    }

    private void OnWebViewReceivedMessage(UniWebView webView, UniWebViewMessage message)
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

    B2:
        if (x0 == 0) goto B29;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B29;
        CallIndirect(x8);
        CallIndirect(x9);

    B9:
        return;

    B10:
        if (x0 == 0) goto B29;
        System.String.Equals(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Application.OpenURL(/* … */);
        return;

    B17:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B19:
        if (w8 == 0) goto B27;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B29:
        UnresolvedCall();
    }

    public void SetPlayStoryButton(Action<ValueTuple<int, int>> callback)
    {
        TailCall(Unresolved);
    }

    private void SetViewType(NewsDialog.View view)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B6;
        if (w1 != 0) goto B9;
        if (x0 == 0) goto B10;
        UniWebView.Hide(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(UserNews[] allData, NewsDialog.WindowType windowType = (NewsDialog.WindowType)0)
    {
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        NewsDialog.Initialize(/* … */);
        TailCall(Sekai.NewsDialog.OnTabSelectedIndexChanged);

    B3:
        TailCall(Sekai.NewsDialog.Initialize);

    B4:
        UnresolvedCall();
    }

    public void Setup(UserNews[] allData, int startNewsId, NewsDialog.WindowType windowType = (NewsDialog.WindowType)0)
    {
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        NewsDialog.Initialize(/* … */);
        TailCall(Sekai.NewsDialog.OnTabSelectedIndexChanged);

    B3:
        TailCall(Sekai.NewsDialog.Initialize);

    B4:
        UnresolvedCall();
    }

    private void SetupCommon(NewsDialog.WindowType windowType)
    {
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        NewsDialog.Initialize(/* … */);
        TailCall(Sekai.NewsDialog.OnTabSelectedIndexChanged);

    B7:
        TailCall(Sekai.NewsDialog.Initialize);

    B4:
        UnresolvedCall();
    }

    private void UpdateReadedNewsIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B22;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B24;

    B20:
        UnresolvedCall();
        goto B24;

    B21:
        UnresolvedCall();
        goto B24;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
