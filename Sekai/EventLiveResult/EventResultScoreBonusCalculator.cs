// Sekai.EventLiveResult.EventResultScoreBonusCalculator
namespace Sekai.EventLiveResult;

class EventResultScoreBonusCalculator
{
    public EventResultScoreBonusCalculator(int eventId)
    {
        return Result();
    }

    public Dictionary<int, float> CalcDeckBonusRatesByCardIds(List<MasterCard> masterCards, List<UserCard> userCards, int deckId)
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        MasterDataManager.GetMasterEventCardBonusLimit(/* … */);
        if (x0 == 0) goto B6;
        EventUtility.GetEventBonusCardIds(/* … */);
        if (x23 != 0) goto B8;
        goto B49;

    B6:
        if (x23 == 0) goto B49;
        EventUtility.GetEventBonusCardIds(/* … */);

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultScoreBonusCalculator.<>c__DisplayClass2_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x24 == 0) goto B38;
        if (x22 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (x25 == 0) goto B42;
        EventUtility.GetEventDeckBonusRate(/* … */);
        if (w26 == 0) goto B23;
        EventUtility.GetCardEventBonus(/* … */);

    B23:
        // cmp w27, w28
        if (ArmCondition.NE) goto B25;
        EventUtility.GetLeaderEventBonus(/* … */);

    B25:
        EventUtility.GetMasterRankEventBonus(/* … */);
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x8 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s0, s9
        if (ArmCondition.PL) goto B9;
        if (x8 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B9;

    B33:
        if (x8 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B9;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        return Result();

    B37:
        UnresolvedCall();
        goto B48;

    B38:
        UnresolvedCall();
        goto B48;

    B39:
        UnresolvedCall();
        goto B48;

    B40:
        UnresolvedCall();
        goto B48;

    B41:
        UnresolvedCall();
        goto B48;

    B42:
        UnresolvedCall();
        goto B48;

    B43:
        UnresolvedCall();
        goto B48;

    B44:
        UnresolvedCall();
        goto B48;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public float CalcShuffleUnitBonusRate(IEnumerable<MasterCard> masterCards)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B77;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<EventLiveResult.EventResultScoreBonusCalculator.<>c__DisplayClass4_0>(/* … */);
        if (x22 == 0) goto B57;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        MasterDataManager.GetMasterEventShuffleUnitBonusList(/* … */);
        if (x0 == 0) goto B57;
        if (w8 == 0) goto B57;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B63;
        UnresolvedCall();
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
        goto B16;

    B15:
        if (x22 == 0) goto B58;

    B16:
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x22 == 0) goto B59;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if (x0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B61;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B15;

    B35:
        if (x22 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x21 != 0) goto B64;
        // cmp w23, #7
        if (ArmCondition.EQ) goto B46;
        if (w23 != 0) goto B57;

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B48;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();

    B57:
        return Result();

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B36;
        goto B43;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public float GetHonorBonusRate(int eventId, MasterCard masterCard)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B6;
        if (x22 != 0) goto B27;
        goto B7;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B27;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B25;
        if (x20 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterEventHonorBonus(/* … */);
        if (x0 == 0) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B16;

    B15:

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    public bool TryCalcBonusRateByCard(UserCard card, MasterCard masterCard, bool limitEventCardBonus, bool isLeaderCard, out float bonusRate)
    {
        EventUtility.GetEventDeckBonusRate(/* … */);
        if ((w24 & (1UL << 0)) != 0) goto B2;
        EventUtility.GetCardEventBonus(/* … */);

    B2:
        if (w22 == 0) goto B4;
        EventUtility.GetLeaderEventBonus(/* … */);

    B4:
        EventUtility.GetMasterRankEventBonus(/* … */);
        // fcmp s0, #0.0
        return Result();
    }

}
