// Sekai.TitleMaintenanceDialog
namespace Sekai;

class TitleMaintenanceDialog
{
    public TitleMaintenanceDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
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
        TailCall(Sekai.TitleMaintenanceDialog.Setup);
    }

    private void OnWebViewReceivedMessage(UniWebView webView, UniWebViewMessage message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Application.OpenURL(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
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

    B2:
        if (x0 == 0) goto B13;
        UniWebView.set_ReferenceRectTransform(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.SetShowToolbar(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.MessageReceivedDelegate>(/* … */);
        if (x20 == 0) goto B13;
        UniWebView.add_OnMessageReceived(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.Hide(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.Show(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = EnvironmentConfig.SekaiWebDomain;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Now;
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.Load(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

}
