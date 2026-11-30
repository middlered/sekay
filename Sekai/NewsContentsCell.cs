// Sekai.NewsContentsCell
namespace Sekai;

class NewsContentsCell
{
    public NewsContentsCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(UnityEngine.Application.OpenURL);

    B5:
        UnresolvedCall();
        TailCall(UnityEngine.Application.OpenURL);

    B6:
        UnresolvedCall();
    }

    public void Setup(NewsDialog.CellViewData data, bool isNew = false)
    {
        UnresolvedCall();
        if (x21 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.UIRawImageDownloader.Load(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
