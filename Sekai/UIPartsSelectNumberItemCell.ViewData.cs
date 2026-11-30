// Sekai.UIPartsSelectNumberItemCell.ViewData
namespace Sekai;

class UIPartsSelectNumberItemCell.ViewData
{
    protected ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public ViewData(int itemId, int itemNum, string itemName, int itemValue, int itemSelectNum, bool showUnderLine = true)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ResetSelectNum()
    {
        return;
    }

    protected void SetData(int itemId, int itemNum, string itemName, int itemValue, int itemSelectNum, bool showUnderLine = true)
    {
        UnresolvedCall();
        return;
    }

    public virtual void SetSliderMaxValueByMaxExp(int maxExp)
    {
        // fcmp s1, s0
        // cmp w9, w8
        // cmp w9, #0
        return;
    }

    public int get_ItemId()
    {
        return Result();
    }

    public string get_ItemName()
    {
        return Result();
    }

    public int get_ItemNum()
    {
        return Result();
    }

    public int get_ItemSelectNum()
    {
        return Result();
    }

    public int get_ItemValue()
    {
        return Result();
    }

    public bool get_ShowUnderLine()
    {
        return Result();
    }

    public int get_SliderMaxValue()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    public void set_ItemId(int value)
    {
        return;
    }

    public void set_ItemName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ItemNum(int value)
    {
        return;
    }

    public void set_ItemSelectNum(int value)
    {
        return;
    }

    public void set_ItemValue(int value)
    {
        return;
    }

    public void set_ShowUnderLine(bool value)
    {
        return;
    }

    public void set_SliderMaxValue(int value)
    {
        return;
    }

    public void set_UserResource(UserResource value)
    {
        TailCall(Unresolved);
    }

}
