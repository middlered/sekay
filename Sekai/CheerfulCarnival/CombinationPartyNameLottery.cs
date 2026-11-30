// Sekai.CheerfulCarnival.CombinationPartyNameLottery
namespace Sekai.CheerfulCarnival;

class CombinationPartyNameLottery
{
    public CombinationPartyNameLottery(List<MasterCheerfulCarnivalPartyName> values)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public PartyNameLotteryResult Get(PartyNameLotteryResult current)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (x20 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w21
        if (ArmCondition.NE) goto B12;

    B7:
        // cmp w8, #1
        if (ArmCondition.LE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w21
        if (ArmCondition.EQ) goto B7;
        goto B12;

    B10:
        goto B16;

    B11:

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PutUserUpdatePartyNameRequest>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;

    B16:
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
    }

}
