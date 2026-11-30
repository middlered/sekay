// Sekai.GeneralPurposeWebViewDialog
namespace Sekai;

class GeneralPurposeWebViewDialog
{
    public GeneralPurposeWebViewDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UniWebView.MessageReceivedDelegate>(/* … */);
        if (x20 == 0) goto B6;
        UniWebView.remove_OnMessageReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.KeyCodeReceivedDelegate>(/* … */);
        if (x20 == 0) goto B7;
        UniWebView.remove_OnKeyCodeReceived(/* … */);
        if (x0 == 0) goto B8;
        UniWebView.Hide(/* … */);
        DialogBase.Close(/* … */);
        return;

    B6:
        UnresolvedCall();
        goto B16;

    B7:
        UnresolvedCall();
        goto B16;

    B8:
        UnresolvedCall();
        goto B16;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        TailCall(Sekai.DialogBase.Close);

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnAndroidKeyCodeReceived(int keyCode)
    {
        // cmp w1, #4
        if (ArmCondition.NE) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        TailCall(Sekai.GeneralPurposeWebViewDialog.Setup);
    }

    private void OnKeyCodeReceived(UniWebView uniWebView, int keyCode)
    {
        return;
    }

    private void OnWebViewReceivedMessage(UniWebView uniWebView, UniWebViewMessage message)
    {
        return;
    }

    public void Prepare(string url)
    {
        TailCall(Unresolved);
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

    B2:
        if (x0 == 0) goto B12;
        UniWebView.set_ReferenceRectTransform(/* … */);
        if (x0 == 0) goto B12;
        UniWebView.SetShowToolbar(/* … */);
        if (x0 == 0) goto B12;
        UniWebView.SetBouncesEnabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B12;
        UniWebView.SetHeaderField(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.MessageReceivedDelegate>(/* … */);
        if (x20 == 0) goto B12;
        UniWebView.add_OnMessageReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.KeyCodeReceivedDelegate>(/* … */);
        if (x20 == 0) goto B12;
        UniWebView.add_OnKeyCodeReceived(/* … */);
        if (x0 == 0) goto B12;
        UniWebView.Show(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UniWebView.Load);

    B12:
        UnresolvedCall();
    }

}
