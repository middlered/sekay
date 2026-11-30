// Sekai.DialogSetting
namespace Sekai;

class DialogSetting
{
    public DialogSetting()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Execute()
    {
        if (x0 == 0) goto B6;
        UIPartsDialogTabGroup.Setup(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UIPartsDialogButtonGroup.Setup(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #0
        TailCall(Sekai.DialogSizeFitter.Setup);

    B6:
        UnresolvedCall();
    }

    public void SetButton(int count)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsDialogButtonGroup.Setup);

    B2:
        UnresolvedCall();
    }

    public void SetButtonSize(UIPartsCommonButton.SizeEnum size)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsDialogButtonGroup.SetButtonSize);

    B2:
        UnresolvedCall();
    }

    public void SetSize()
    {
        if (x0 == 0) goto B2;
        // cmp w8, #0
        TailCall(Sekai.DialogSizeFitter.Setup);

    B2:
        UnresolvedCall();
    }

    public void SetSize(DialogSize size)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #0
        TailCall(Sekai.DialogSizeFitter.Setup);

    B2:
        UnresolvedCall();
    }

    public void SetTab(int count)
    {
        if (x0 == 0) goto B4;
        UIPartsDialogTabGroup.Setup(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        // cmp w19, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public DialogSizeFitter get_SizeFitter()
    {
        return Result();
    }

    public CustomIndexToggleGroup get_ToggleGroup()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
