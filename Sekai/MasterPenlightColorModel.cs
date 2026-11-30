// Sekai.MasterPenlightColorModel
namespace Sekai;

class MasterPenlightColorModel
{
    public MasterPenlightColorModel(MasterPenlightColor master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.Create(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B7:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);

    B8:
        MasterPenlightColorModel.GetCharacterSmallIconSpriteName(/* … */);
        UnresolvedCall();
        MasterPenlightColorModel.GetPenlightIconSpriteName(/* … */);
        UnresolvedCall();

    B9:
        return Result();
    }

    public static MasterPenlightColorModel CreateDummyModel(int id, string colorCode, UnitType unitType = (UnitType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterPenlightColor>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private string GetCharacterSmallIconSpriteName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B5;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B16;
        _ = MasterPenlightColor.UnitType;
        // cmp w8, #5
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();

    B16:
        UnresolvedCall();
    }

    private string GetPenlightIconSpriteName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B5;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        // cmp w8, #4
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();

    B14:
        UnresolvedCall();
    }

    public string get_AssetbundleName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
    }

    public string get_Description()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsExist()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsOff()
    {
        if (x8 == 0) goto B2;
        // cmn w8, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_PenlightIconName()
    {
        return Result();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_SmallIconName()
    {
        return Result();
    }

    public string get_Unit()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private string get_colorCode()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
