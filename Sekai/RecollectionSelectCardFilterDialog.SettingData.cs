// Sekai.RecollectionSelectCardFilterDialog.SettingData
namespace Sekai;

class RecollectionSelectCardFilterDialog.SettingData
{
    public SettingData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public RecollectionSelectCardFilterDialog.SettingData Copy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<RecollectionSelectCardFilterDialog.SettingData>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsFiltered()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B22;
        if (w8 != 0) goto B22;
        if (w8 != 0) goto B22;
        if (x21 == 0) goto B23;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.NE) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x21 == 0) goto B23;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.NE) goto B22;

    B16:
        if (x21 == 0) goto B23;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.NE) goto B22;
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    public int[] get_UnCheckedCharacterIds()
    {
        return Result();
    }

    public void set_UnCheckedCharacterIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
