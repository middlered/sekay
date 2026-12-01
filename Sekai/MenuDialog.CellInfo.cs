// Sekai.MenuDialog.CellInfo
namespace Sekai;

class MenuDialog.CellInfo
{
    public CellInfo()
    {
        TailCall(System.Object..ctor);
    }

    public void Setup(MenuSettingData.Setting setting, Action<MenuSettingData.Setting> onMenuTransition)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MenuDialogCell.Setup);

    B5:
        UnresolvedCall();
    }

    public MenuSettingData.MenuTransitionType get_TransitionType()
    {
        return Result();
    }

}
