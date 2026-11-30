// Sekai.PutUserGachaSelectedItemSpecifySpinCountAPI
namespace Sekai;

class PutUserGachaSelectedItemSpecifySpinCountAPI
{
    public PutUserGachaSelectedItemSpecifySpinCountAPI(UserGachaRequest request, int selectedItemId, int executeCount, bool isPaidJewelFirst)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override string GetRequestURL()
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
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B6:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B14:
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B17:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B20:
        // cmp w8, #4
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

}
