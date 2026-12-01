// Sekai.UnitIconsInfo
namespace Sekai;

class UnitIconsInfo
{
    public UnitIconsInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public string GetSpriteName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x10 == 0) goto B10;
        // cmp w11, w19
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void SetSprite(UnitType unitType, CustomImage customImage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x10 == 0) goto B11;
        // cmp w11, w20
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B8:
        if (x19 == 0) goto B11;

    B9:
        AtlasImage.set_SpriteName(/* … */);
        TailCall(Sekai.UI.CustomImage.SetActive);

    B10:
        if (x19 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

}
