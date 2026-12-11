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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<MasterPenlightColor>(/* … */);
        if (x20 == 0) goto B4;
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
        if ((w0 & (1UL << 0)) == 0) goto B46;

    B45:
        return Result();

    B46:
        if (x0 == 0) goto B16;
        _ = MasterPenlightColor.UnitType;
        // cmp w0, #3
        if (ArmCondition.GT) goto B52;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B56;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B58;
        // cmp w0, #3
        if (ArmCondition.NE) goto B45;
        return Result();

    B52:
        // cmp w0, #4
        if (ArmCondition.EQ) goto B57;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B59;
        // cmp w0, #6
        if (ArmCondition.NE) goto B45;
        return Result();

    B56:
        return Result();

    B57:
        return Result();

    B58:
        return Result();

    B59:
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
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B6:
        return Result();

    B15:
        // cmp w8, #3
        if (ArmCondition.LE) goto B19;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #5
        if (ArmCondition.NE) goto B6;
        return Result();

    B19:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public string get_AssetbundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
    }

    public string get_Description()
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

    public bool get_IsExist()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsOff()
    {
        if (x8 == 0) goto B5;
        // cmn w8, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_PenlightIconName()
    {
        return Result();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_SmallIconName()
    {
        return Result();
    }

    public string get_Unit()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private string get_colorCode()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
