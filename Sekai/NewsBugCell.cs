// Sekai.NewsBugCell
namespace Sekai;

class NewsBugCell
{
    public NewsBugCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UniWebView.Show(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UniWebView.Load(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public void Setup(NewsDialog.CellViewData data, CustomWebView webViewInstance, bool isNew = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x22 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.TimestampToDateTime(/* … */);
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x23 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        NewsTag.Setup(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

}
