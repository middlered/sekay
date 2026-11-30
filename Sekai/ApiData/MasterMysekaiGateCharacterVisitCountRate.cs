// Sekai.ApiData.MasterMysekaiGateCharacterVisitCountRate
namespace Sekai.ApiData;

class MasterMysekaiGateCharacterVisitCountRate
{
    public MasterMysekaiGateCharacterVisitCountRate()
    {
        TailCall(System.Object..ctor);
    }

    public Dictionary<int, float> get_CharacterVisitCountRateDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_VisitCharacterCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #2
        if (ArmCondition.LS) goto B14;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #4
        if (ArmCondition.LS) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B10:
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B12;
        if (ArmCondition.NE) goto B10;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

}
