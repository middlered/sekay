// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCellData
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectListCellData
{
    public MysekaiConvertFurnitureItemSelectListCellData(IMysekaiConvertItemModel mysekaiConvertItemModel, bool isSelected, Action<IMysekaiConvertItemModel> onSelected)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public bool get_EnoughConsumedResources()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return Result();

    B9:
        TailJumpIndirect(x2);
    }

    public bool get_HasConvertibleCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public bool get_IsReleased()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public IMysekaiConvertItemModel get_MysekaiConvertItemModel()
    {
        return Result();
    }

    public Action<IMysekaiConvertItemModel> get_OnSelected()
    {
        return Result();
    }

    public int get_RequiredConvertFixtureLevel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

}
