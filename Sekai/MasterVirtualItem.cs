// Sekai.MasterVirtualItem
namespace Sekai;

class MasterVirtualItem
{
    public MasterVirtualItem()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        CP.TextUtility.Intern(/* … */);
        TailCall(CP.TextUtility.Intern);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public EffectExpressionType get_EffectExpressionType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public bool get_IsCharacterUniqueItem()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #0
        return Result();
    }

    public bool get_IsOtherItem()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #0
        return Result();
    }

    public UnitType get_UnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public VirtualItemCategory get_VirtualItemCategory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public VirtualItemLabelType get_VirtualItemLabelType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
