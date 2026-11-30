// Sekai.MenuSettingData.Setting
namespace Sekai;

class MenuSettingData.Setting
{
    public Setting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public MenuSettingData.Setting.Argument get_ArgumentData()
    {
        return Result();
    }

    public MenuSettingData.CellSizeType get_CellType()
    {
        return Result();
    }

    public string get_IconSpriteName()
    {
        return Result();
    }

    public bool get_IsBadge()
    {
        return Result();
    }

    public string get_Name()
    {
        return Result();
    }

    public MenuSettingData.MenuTransitionType get_Type()
    {
        return Result();
    }

    public void set_ArgumentData(MenuSettingData.Setting.Argument value)
    {
        TailCall(Unresolved);
    }

    public void set_CellType(MenuSettingData.CellSizeType value)
    {
        return;
    }

    public void set_IconSpriteName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsBadge(bool value)
    {
        return;
    }

    public void set_Name(string value)
    {
        TailCall(Unresolved);
    }

    public void set_Type(MenuSettingData.MenuTransitionType value)
    {
        return;
    }

}
