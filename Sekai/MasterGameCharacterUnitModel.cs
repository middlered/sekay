// Sekai.MasterGameCharacterUnitModel
namespace Sekai;

class MasterGameCharacterUnitModel
{
    public MasterGameCharacterUnitModel(MasterGameCharacterUnit master)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = MasterGameCharacterUnit.UnitType;
        if (x0 == 0) goto B8;
        _ = MasterGameCharacterUnit.SkinColor;
        if (x0 == 0) goto B8;
        _ = MasterGameCharacterUnit.SkinShadowColor1;
        if (x0 == 0) goto B8;
        _ = MasterGameCharacterUnit.SkinShadowColor2;
        if (x0 == 0) goto B8;
        _ = MasterGameCharacterUnit.Color;

    B36:
        return Result();

    B8:
        UnresolvedCall();
    }

    public MasterGameCharacterUnitModel(int masterGameCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        CallConstructor<MasterGameCharacterUnitModel>(/* … */);
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public Color get_ColorCode()
    {
        return Result();
    }

    public int get_GameCharacterId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Color get_SkinColor()
    {
        return Result();
    }

    public string get_SkinColorCode()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Color get_SkinShadowColor1()
    {
        return Result();
    }

    public Color get_SkinShadowColor2()
    {
        return Result();
    }

    public UnitType get_Unit()
    {
        return Result();
    }

}
