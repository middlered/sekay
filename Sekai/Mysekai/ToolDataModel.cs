// Sekai.Mysekai.ToolDataModel
namespace Sekai.Mysekai;

class ToolDataModel
{
    public ToolDataModel(MasterMysekaiTool masterMysekaiTool, int durability, int toolQuantity)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void DecreaseDurability()
    {
        return;
    }

    public void DecreaseToolCount()
    {
        return;
    }

    public void ResetDurability()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public int get_Durability()
    {
        return Result();
    }

    public MasterMysekaiTool get_MasterMysekaiTool()
    {
        return Result();
    }

    public int get_ToolQuantity()
    {
        return Result();
    }

    public MysekaiToolType get_ToolType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void set_Durability(int value)
    {
        return;
    }

    private void set_ToolQuantity(int value)
    {
        return;
    }

}
