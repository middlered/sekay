// Sekai.ApiData.MasterMysekaiGameCharacterUnitGroup
namespace Sekai.ApiData;

class MasterMysekaiGameCharacterUnitGroup
{
    public MasterMysekaiGameCharacterUnitGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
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

    public int[] get_None0GameCharacterUnitIds()
    {
        // Generated implementations: 1, 12 bytes total.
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
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

}
