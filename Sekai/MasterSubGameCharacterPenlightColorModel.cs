// Sekai.MasterSubGameCharacterPenlightColorModel
namespace Sekai;

class MasterSubGameCharacterPenlightColorModel
{
    public MasterSubGameCharacterPenlightColorModel(MasterSubGameCharacterPenlightColor master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        MasterSubGameCharacterPenlightColorModel.GetCharacterSmallIconSpriteName(/* … */);
        UnresolvedCall();
        MasterSubGameCharacterPenlightColorModel.GetPenlightIconSpriteName(/* … */);
        UnresolvedCall();

    B6:
        return Result();
    }

    public static MasterSubGameCharacterPenlightColorModel CreateDummyModel(int id, string colorCode, VirtualLivePenlightSelector.SubGameCharacterCellType cellType = (VirtualLivePenlightSelector.SubGameCharacterCellType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<ApiData.MasterSubGameCharacterPenlightColor>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private string GetCharacterSmallIconSpriteName(MasterSubGameCharacterPenlightColor data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (w8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B7:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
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
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B8:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B20;
        TailCall(System.String.Concat);

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B15:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string get_AssetbundleName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public VirtualLivePenlightSelector.SubGameCharacterCellType get_CellType()
    {
        return Result();
    }

    public int get_Character2dId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_GroupId()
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

    public Color get_PenlightColor()
    {
        return Result();
    }

    public string get_PenlightColorDisplayPositionType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_PenlightColorDisplayPositionTypeId()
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

    public Color get_UIColor()
    {
        return Result();
    }

    public string get_penlightColorCode()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_uiColorCode()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
