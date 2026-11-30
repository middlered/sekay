// Sekai.MenuDialogCell
namespace Sekai;

class MenuDialogCell
{
    public MenuDialogCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnButtonClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void Setup(MenuSettingData.Setting setting, Action<MenuSettingData.Setting> onMenuTransition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

}
