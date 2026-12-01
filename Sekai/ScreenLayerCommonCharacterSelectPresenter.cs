// Sekai.ScreenLayerCommonCharacterSelectPresenter
namespace Sekai;

class ScreenLayerCommonCharacterSelectPresenter
{
    public ScreenLayerCommonCharacterSelectPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if (x19 == 0) goto B2;
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void OnClickBackButton()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickCharacterCell(CharacterSelectCellBase clickCell)
    {
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerCommonCharacterSelectView view, ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B16;

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        goto B8;

    B16:
        UnresolvedCall();
        CallConstructor<ScreenLayerCommonCharacterSelectModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    public CharacterSelectCellBase get_MSizeCharacterSelectCellPrefab()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CharacterSelectCellBase get_SSizeCharacterSelectCellPrefab()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
