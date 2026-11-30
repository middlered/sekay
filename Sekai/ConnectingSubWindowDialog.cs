// Sekai.ConnectingSubWindowDialog
namespace Sekai;

class ConnectingSubWindowDialog
{
    public ConnectingSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public static ConnectingSubWindowDialog Create(string messageBody = "", Action onClose)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Setup(Action onClickCancel)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        // cmp x20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Setup(Action onClickCancel, int totalPower)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

}
