// Sekai.ApiData.MasterMysekaiCharacterTalkActionPoint
namespace Sekai.ApiData;

class MasterMysekaiCharacterTalkActionPoint
{
    public MasterMysekaiCharacterTalkActionPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public Dictionary<int, int> GetGameCharacterUnitIdActionPointDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B5:
        if (w8 == 0) goto B8;
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B11:
        if (w8 == 0) goto B14;
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        if (w8 == 0) goto B17;
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B7;
        // cmp w9, #2
        if (ArmCondition.LS) goto B7;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B7;
        // cmp w9, #4
        if (ArmCondition.LS) goto B7;
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}
