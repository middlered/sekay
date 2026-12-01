// Sekai.RoomIDCopyCompleteSubWindowDialog
namespace Sekai;

class RoomIDCopyCompleteSubWindowDialog
{
    public RoomIDCopyCompleteSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public static RoomIDCopyCompleteSubWindowDialog Create(Action onClose)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    public void Setup(string id)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

}
