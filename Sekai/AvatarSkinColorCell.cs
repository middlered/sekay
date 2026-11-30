// Sekai.AvatarSkinColorCell
namespace Sekai;

class AvatarSkinColorCell
{
    public AvatarSkinColorCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(AvatarSkinColorCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B12:
        UnresolvedCall();
    }

    public AvatarSkinColorCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsSettingUp()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public Action<AvatarSkinColorCell> get_OnClick()
    {
        return Result();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_IsSettingUp(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_OnClick(Action<AvatarSkinColorCell> value)
    {
        TailCall(Unresolved);
    }

}
