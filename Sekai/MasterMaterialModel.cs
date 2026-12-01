// Sekai.MasterMaterialModel
namespace Sekai;

class MasterMaterialModel
{
    public MasterMaterialModel(MasterMaterial master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        MasterMaterialModel.ConvertMaterialType(/* … */);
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
        TailCall(CP.LogUtility.LogError);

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

    public MasterMaterialModel(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterMaterial(/* … */);
        TailCall(Sekai.MasterMaterialModel..ctor);

    B4:
        UnresolvedCall();
    }

    private MaterialType ConvertMaterialType()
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

    public static string GetGachaCeilTicketMaterialIconSpriteName(int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0x30
        if (ArmCondition.EQ) goto B13;
        // cmp w19, #0x2f
        if (ArmCondition.EQ) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B6:
        if (w8 == 0) goto B16;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public static string GetIconName(int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public bool IsPassChangeTextTime(long checkTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        // cmp x20, #1
        if (ArmCondition.LT) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.TimeUtility.IsPassedTime);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_CanUse()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public long get_ChangeFlavorTextAt()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_FlavorText()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_FlavorText2()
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

    public MaterialType get_MaterialType()
    {
        return Result();
    }

    public string get_Name()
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

}
