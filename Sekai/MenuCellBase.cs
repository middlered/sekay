// Sekai.MenuCellBase
namespace Sekai;

class MenuCellBase
{
    protected MenuCellBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnButtonClick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void Setup(MenuSettingData.MenuTransitionType type, MenuSettingData.Setting setting, Action<MenuSettingData.Setting> onMenuTranstion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        UnresolvedCall();
    }

}
