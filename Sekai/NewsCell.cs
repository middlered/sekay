// Sekai.NewsCell
namespace Sekai;

class NewsCell
{
    public NewsCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void OnClickCell()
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
        if (x8 == 0) goto B21;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B29;
        System.Int64.ToString(/* … */);
        if (x19 == 0) goto B30;
        System.String.Replace(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Application.OpenURL(/* … */);
        goto B20;

    B16:
        System.String.op_Equality(/* … */);
        if (x0 == 0) goto B23;
        UniWebView.Show(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B25;
        UniWebView.Load(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B53;

    B22:
        UnresolvedCall();
        goto B53;

    B23:
        UnresolvedCall();
        goto B53;

    B24:
        UnresolvedCall();
        goto B53;

    B25:
        UnresolvedCall();
        goto B53;

    B26:
        UnresolvedCall();
        goto B53;

    B27:
        UnresolvedCall();
        goto B53;

    B28:
        UnresolvedCall();
        goto B53;

    B29:
        UnresolvedCall();
        goto B53;

    B30:
        UnresolvedCall();
        goto B53;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        TailCall(CP.LogUtility.LogException);

    B52:
        UnresolvedCall();
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(NewsDialog.CellViewData data, CustomWebView webViewInstance, bool isNew = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x22 == 0) goto B25;
        System.String.IsNullOrEmpty(/* … */);
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        if ((w23 & (1UL << 0)) == 0) goto B10;
        if (x0 == 0) goto B25;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B25;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B25;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B25;
        goto B15;

    B10:
        if (x0 == 0) goto B25;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B25;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B25;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B25;

    B15:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TimeUtility.TimestampToDateTime(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x24 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B25;
        NewsTag.Setup(/* … */);
        if (x0 == 0) goto B25;
        UI.UIRawImageDownloader.SetTargetGraphicEnable(/* … */);
        if ((w23 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B25;
        UI.UIRawImageDownloader.Load(/* … */);

    B23:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
    }

}
