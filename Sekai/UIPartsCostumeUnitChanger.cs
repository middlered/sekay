// Sekai.UIPartsCostumeUnitChanger
namespace Sekai;

class UIPartsCostumeUnitChanger
{
    public UIPartsCostumeUnitChanger()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnClickChangerButton()
    {
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B4;
        // cmp w10, w11
        if (ArmCondition.HS) goto B6;
        CallIndirect(x8);

    B4:
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void OnClickUnit(string unit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    public void Setup(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CP.LogUtility.LogException(/* … */);
        return;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<UnitType> get_OnChangeUnitType()
    {
        return Result();
    }

    public void set_OnChangeUnitType(Action<UnitType> value)
    {
        TailCall(Unresolved);
    }

}
