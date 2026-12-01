// Sekai.MusicVideoFilterDialog
namespace Sekai;

class MusicVideoFilterDialog
{
    public MusicVideoFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public MusicSelectMVFilterType[] GetUnCheckedMVTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) == 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public void Setup(MusicSelectMVFilterType[] unCheckedFilterMVTypes)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        if (x8 == 0) goto B9;

    B5:
        // cmp w9, w10
        if (ArmCondition.GE) goto B10;
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B9;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
