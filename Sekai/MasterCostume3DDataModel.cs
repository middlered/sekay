// Sekai.MasterCostume3DDataModel
namespace Sekai;

class MasterCostume3DDataModel
{
    public MasterCostume3DDataModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3D>(/* … */);
        TailCall(Unresolved);
    }

    public MasterCostume3DDataModel(MasterCostume3D masterCostume3D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B24;
        // cmp w8, #0x3e9
        if (ArmCondition.GE) goto B18;
        // cmp w10, #0x63
        // ccmp w9, #1, #4, ls
        if (ArmCondition.EQ) goto B19;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B24;
        goto B19;

    B10:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B12:
        if (w8 == 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:

    B19:
        MasterCostume3DDataModel.ConvertRarityType(/* … */);
        MasterCostume3DDataModel.ConvertCostume3dType(/* … */);
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B24:
        UnresolvedCall();
    }

    public MasterCostume3DDataModel(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterCostume3D(/* … */);
        TailCall(Sekai.MasterCostume3DDataModel..ctor);

    B4:
        UnresolvedCall();
    }

    private MasterCostume3DDataModel.CostumeType ConvertCostume3dType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B6;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B20;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    private int ConvertGroupId()
    {
        if (x9 == 0) goto B7;
        // cmp w0, #0x3e9
        if (ArmCondition.GE) goto B6;
        // cmp w10, #0x63
        // ccmp w9, #1, #4, ls
        if (ArmCondition.EQ) goto B5;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B7;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private int ConvertGroupIdDigit()
    {
        if (x8 == 0) goto B3;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    private MasterCostume3DDataModel.Rarity ConvertRarityType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (w8 == 0) goto B6;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B20;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public ArchiveDisplayType get_ArchiveDisplayType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B7;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public long get_ArchivePublishedAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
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

    public int get_ColorId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_ColorName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_Costume3dGroupId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterCostume3DDataModel.Rarity get_Costume3dRarity()
    {
        return Result();
    }

    public MasterCostume3DDataModel.CostumeType get_Costume3dType()
    {
        return Result();
    }

    public CostumePartType get_CostumePartType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Designer()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_ExistsDesigner()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B7;
        System.String.Equals(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_GroupId()
    {
        return Result();
    }

    public int get_GroupIdDigit()
    {
        return Result();
    }

    private bool get_HaveAccessoryDefaultGroup()
    {
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        // cmp w8, #0x64
        return Result();

    B8:
        UnresolvedCall();
    }

    public string get_HowToObtain()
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

    public bool get_IsUnset()
    {
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #0x65
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public string get_Name()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public long get_PublishedAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_GroupId(int value)
    {
        return;
    }

    private void set_GroupIdDigit(int value)
    {
        return;
    }

}
