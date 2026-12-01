// Sekai.CaptchaWebviewDialog
namespace Sekai;

class CaptchaWebviewDialog
{
    public CaptchaWebviewDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        CaptchaWebviewDialog.HideWebViewSafely(/* … */);
        TailCall(Sekai.DialogBase.Close);
    }

    private void Finish(CaptchaResult result, string token)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        CaptchaWebviewDialog.UnsubscribeWebViewEvents(/* … */);
        CallIndirect(x9);
        UnresolvedCall();
        if (x22 == 0) goto B3;

    B2:
        CallIndirect(x8);

    B3:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (x22 != 0) goto B2;
        goto B3;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideWebViewSafely()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UniWebView.Hide(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
        goto B17;
        goto B11;

    B11:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogException);

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Initialize()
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
        if (x0 == 0) goto B21;
        UniWebView.set_ReferenceRectTransform(/* … */);
        if (x0 == 0) goto B21;
        UniWebView.SetShowToolbar(/* … */);
        if (x0 == 0) goto B21;
        UniWebView.SetBouncesEnabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B21;
        UniWebView.SetHeaderField(/* … */);

    B9:
        if (x0 == 0) goto B21;
        UniWebView.AddUrlScheme(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.MessageReceivedDelegate>(/* … */);
        if (x20 == 0) goto B21;
        UniWebView.add_OnMessageReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.PageFinishedDelegate>(/* … */);
        if (x20 == 0) goto B21;
        UniWebView.add_OnPageFinished(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.LoadingErrorReceivedDelegate>(/* … */);
        if (x20 == 0) goto B21;
        UniWebView.add_OnLoadingErrorReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.KeyCodeReceivedDelegate>(/* … */);
        if (x20 == 0) goto B21;
        UniWebView.add_OnKeyCodeReceived(/* … */);
        if (x0 == 0) goto B21;
        UniWebView.Hide(/* … */);
        if (x0 == 0) goto B21;
        UniWebView.SetCacheMode(/* … */);
        if (x0 == 0) goto B21;
        UniWebView.Show(/* … */);
        _ = UnityEngine.Time.unscaledTime;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        System.String.Concat(/* … */);
        _ = UnityEngine.Time.unscaledTime;
        if (x0 == 0) goto B21;
        TailCall(UniWebView.Load);

    B21:
        UnresolvedCall();
    }

    private void NotifyFinished(CaptchaResult result, string token)
    {
        UnresolvedCall();
        if (x21 == 0) goto B2;
        CallIndirect(x8);

    B2:
        return;
    }

    private void OnApplicationPause(bool paused)
    {
        if (w1 == 0) goto B3;
        _ = UnityEngine.Time.unscaledTime;

    B2:
        return;

    B3:
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        _ = UnityEngine.Time.unscaledTime;
        return;
    }

    protected override void OnClickOK()
    {
        TailCall(Sekai.CaptchaWebviewDialog.Finish);
    }

    private void OnDestroy()
    {
        CaptchaWebviewDialog.UnsubscribeWebViewEvents(/* … */);
        CaptchaWebviewDialog.HideWebViewSafely(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        if (x19 == 0) goto B3;
        CallIndirect(x8);

    B3:
        return;
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        CaptchaWebviewDialog.Initialize(/* … */);

    B2:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.LogUtility.LogException(/* … */);
        TailCall(Sekai.CaptchaWebviewDialog.Finish);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnKeyCodeReceived(UniWebView webView, int keyCode)
    {
        return;
    }

    private void OnWebViewLoadingErrorReceived(UniWebView webView, int errorCode, string errorMessage, UniWebViewNativeResultPayload payload)
    {
        TailCall(Sekai.CaptchaWebviewDialog.Finish);
    }

    private void OnWebViewPageFinished(UniWebView webView, int statusCode, string url)
    {
        // cmp w2, #0x1ad
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.CaptchaWebviewDialog.Finish);

    B2:
        // cmp w2, #0x190
        if (ArmCondition.GE) goto B4;
        return;

    B4:
        TailCall(Sekai.CaptchaWebviewDialog.Finish);
    }

    private void OnWebViewReceivedMessage(UniWebView webView, UniWebViewMessage message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);

    B6:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B8;
        goto B9;

    B8:

    B9:
        CaptchaWebviewDialog.Finish(/* … */);

    B10:
        return;
    }

    public void Setup(Action<CaptchaResult, string> onFinished)
    {
        TailCall(Unresolved);
    }

    private void UnsubscribeWebViewEvents()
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
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<UniWebView.MessageReceivedDelegate>(/* … */);
        if (x20 == 0) goto B11;
        UniWebView.remove_OnMessageReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.PageFinishedDelegate>(/* … */);
        if (x20 == 0) goto B11;
        UniWebView.remove_OnPageFinished(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.LoadingErrorReceivedDelegate>(/* … */);
        if (x20 == 0) goto B11;
        UniWebView.remove_OnLoadingErrorReceived(/* … */);
        UnresolvedCall();
        CallConstructor<UniWebView.KeyCodeReceivedDelegate>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UniWebView.remove_OnKeyCodeReceived);

    B11:
        UnresolvedCall();
    }

    protected override void Update()
    {
        DialogBase.Update(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = UnityEngine.Time.unscaledTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B4;

    B3:
        return;

    B4:
        TailCall(Sekai.CaptchaWebviewDialog.Finish);
    }

}
