// Sekai.AvatarPenlightCell
namespace Sekai;

class AvatarPenlightCell
{
    public AvatarPenlightCell()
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

    public void Setup(AvatarPenlightCell.ViewData data, TweenRotation masterBadgeTween)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B13;
        UIPartsThumbnail.SetSizeDelta(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B13:
        UnresolvedCall();
    }

    public AvatarPenlightCell.ViewData get_Data()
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

    public Action<AvatarPenlightCell> get_OnClick()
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

    public void set_OnClick(Action<AvatarPenlightCell> value)
    {
        TailCall(Unresolved);
    }

}
