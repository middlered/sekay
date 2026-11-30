// Sekai.CharaTicketItemFilterDialog.SettingData
namespace Sekai;

class CharaTicketItemFilterDialog.SettingData
{
    public SettingData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public CharaTicketItemFilterDialog.SettingData Copy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_IsFiltered()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        if (w8 == 0) goto B6;
        return Result();

    B6:
        if (w8 == 0) goto B8;
        return Result();

    B8:
        if (w8 == 0) goto B10;
        return Result();

    B10:
        if (x19 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, w9
        return Result();

    B15:
        UnresolvedCall();
    }

}
