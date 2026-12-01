// Sekai.NotationDialog
namespace Sekai;

class NotationDialog
{
    public NotationDialog()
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
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B9;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B9;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        UniWebView.Hide(/* … */);
        DialogBase.Close(/* … */);
        return;

    B2:
        UnresolvedCall();
        goto B8;
        goto B4;

    B4:
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B7;
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);

    B7:
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        TailCall(Sekai.NotationDialog.Setup);
    }

    private void OnKeyCodeReceived(UniWebView uniWebView, int keyCode)
    {
        return;
    }

    private void OnSelectedTab(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UniWebView.Show(/* … */);
        // cmp w20, #2
        if (ArmCondition.NE) goto B5;
        goto B10;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = EnvironmentConfig.SekaiWebDomain;
        if (x8 == 0) goto B14;
        // cmp w9, w20
        if (ArmCondition.LS) goto B15;
        System.String.Concat(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = System.DateTime.Now;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B14;
        UniWebView.Load(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnWebViewReceivedMessage(UniWebView uniWebView, UniWebViewMessage message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.String.Equals);

    B4:
        UnresolvedCall();
    }

    public void SetStartTabIndex(int startTabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return;
    }

    private void Setup()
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
        if (x0 == 0) goto B18;
        UniWebView.set_ReferenceRectTransform(/* … */);
        if (x0 == 0) goto B18;
        UniWebView.SetShowToolbar(/* … */);
        if (x0 == 0) goto B18;
        UniWebView.SetBouncesEnabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        UniWebView.SetHeaderField(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.MessageReceivedDelegate>(/* … */);
        if (x20 == 0) goto B18;
        UniWebView.add_OnMessageReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.KeyCodeReceivedDelegate>(/* … */);
        if (x20 == 0) goto B18;
        UniWebView.add_OnKeyCodeReceived(/* … */);
        if (x0 == 0) goto B18;
        UniWebView.Hide(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        TailCall(Sekai.UI.CustomIndexToggleGroup.InitializeSelectIndex);

    B18:
        UnresolvedCall();
    }

}
