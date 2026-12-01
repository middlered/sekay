// Sekai.CheerfulCarnival.RandomUnitPartyNameLottery
namespace Sekai.CheerfulCarnival;

class RandomUnitPartyNameLottery
{
    public RandomUnitPartyNameLottery(List<int> gameCharacterUnitIds)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public string Combinaiton(int gameCharacterUnitId1, int gameCharacterUnitId2, out int masterDataId1, out int masterDataId2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        // cmp w1, #1
        if (ArmCondition.LT) goto B4;
        CheerfulCarnival.RandomUnitPartyNameLottery.GetPartyUnitNameInMasterOf(/* … */);

    B4:
        // cmp w22, #1
        if (ArmCondition.LT) goto B6;
        CheerfulCarnival.RandomUnitPartyNameLottery.GetPartyUnitNameInMasterOf(/* … */);

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B9;

    B8:
        return Result();

    B9:
        TailCall(System.String.Concat);
    }

    public PartyNameLotteryResult Get(PartyNameLotteryResult current)
    {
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B39;

    B4:
        // cmp w8, w1
        if (ArmCondition.GE) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w24, #0
        if (ArmCondition.LE) goto B27;
        CheerfulCarnival.RandomUnitPartyNameLottery.GetPartyUnitNameInMasterOf(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (w25 == 0) goto B29;
        System.String.Concat(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B33;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B39;
        // cmp w8, #0
        if (ArmCondition.LE) goto B16;
        UnresolvedCall();
        goto B20;

    B16:
        goto B20;

    B17:
        UnityEngine.Random.Range(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        // cmp x21, x8
        if (ArmCondition.HS) goto B40;

    B20:
        // cmp x21, x8
        if (ArmCondition.LT) goto B17;
        _ = UnityEngine.Time.frameCount;
        CP.ArrayUtility.Shuffle<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CheerfulCarnival.RandomUnitPartyNameLottery.Combinaiton(/* … */);
        if (w8 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B33;

    B27:
        System.String.op_Equality(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B33;

    B29:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B30:
        if (x19 == 0) goto B39;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B33;
        // cmp w28, #0xff
        if (ArmCondition.LO) goto B4;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.PutUserUpdatePartyNameRequest>(/* … */);
        if (x19 == 0) goto B39;
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        UnresolvedCall();
        return Result();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    public string GetPartyUnitNameInMasterOf(int gameCharacterUnitId, out int masterDataId)
    {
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
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterCheerfulCarnivalCharacterPartyNames(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        // cmp w8, w21
        if (ArmCondition.NE) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B33;
        UnresolvedCall();
        goto B5;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x20 == 0) goto B35;
        // cmp w1, #0
        if (ArmCondition.LE) goto B30;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        goto B31;

    B30:

    B31:
        return Result();

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
