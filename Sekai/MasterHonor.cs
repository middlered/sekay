// Sekai.MasterHonor
namespace Sekai;

class MasterHonor
{
    static MasterHonor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public MasterHonor()
    {
        TailCall(System.Object..ctor);
    }

    public int GetBonus(int level)
    {
        if (x9 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B4:
        if (x12 == 0) goto B14;
        // cmp w12, #1
        if (ArmCondition.GE) goto B9;
        if (ArmCondition.NE) goto B4;

    B16:
        return Result();

    B17:
        if (ArmCondition.EQ) goto B16;

    B9:
        if (x10 == 0) goto B14;
        // cmp w11, w1
        if (ArmCondition.NE) goto B17;
        return Result();

    B14:
        UnresolvedCall();
    }

    public string GetLevelDescription(int level)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsLiveMasterHonor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B12;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        goto B4;
    }

    public void OnAfterDeserialize()
    {
        if (x8 == 0) goto B5;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B5:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public bool get_ExistsBonus()
    {
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        if (ArmCondition.LT) goto B7;

    B4:
        if (x10 == 0) goto B8;
        // cmp w10, #0
        // ccmp w9, #0, #4, le
        if (ArmCondition.NE) goto B4;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_ExistsLevels()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #1
        return Result();

    B2:
        return Result();
    }

    public HonorMissionType get_HonorMissionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public static IReadOnlyList<HonorMissionType> get_LiveMasterHonorMissionTypes()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public Nullable<HonorRarity> get_Rarity()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B4:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

}
