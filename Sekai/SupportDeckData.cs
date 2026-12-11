// Sekai.SupportDeckData
namespace Sekai;

class SupportDeckData
{
    public SupportDeckData(SupportDeckData data)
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B12;

    B28:
        // cmp x27, x8
        if (ArmCondition.GE) goto B32;
        if (x8 == 0) goto B12;
        // cmp x27, x9
        if (ArmCondition.HS) goto B25;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B31:
        // cmp x27, x8
        if (ArmCondition.HS) goto B25;
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B12:
        UnresolvedCall();

    B32:
        if (w8 == 0) goto B35;
        if (x1 != 0) goto B37;
        goto B16;

    B35:
        UnresolvedCall();
        if (x1 != 0) goto B37;

    B16:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        if (x0 == 0) goto B12;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B22;

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public SupportDeckData(int deckIndex, int characterID, int eventId, UserWorldBloomSupportDeck userWorldBloomSupportDeck)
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
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B36;
        ApiData.UserWorldBloomSupportDeckExtensions.CollectMemberCardIds(/* … */);
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B6:
        if (w24 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x28 != 0) goto B10;
        goto B33;

    B9:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x28 == 0) goto B33;

    B10:
        if (x23 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B12:
        // cmp x22, x8
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B6;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B23:
        if (x0 == 0) goto B33;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B23;

    B25:
        return Result();

    B36:
        if (x23 == 0) goto B33;

    B28:
        // cmp x21, x8
        if (ArmCondition.GE) goto B14;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B31:
        // cmp x21, x8
        if (ArmCondition.HS) goto B34;
        UnresolvedCall();
        if (x23 != 0) goto B28;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool ContainsCard(int cardId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<SupportDeckData.<>c__DisplayClass27_0>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public UserWorldBloomSupportDeck GetConvertedUserWorldBloomSupportDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B73;
        // cmp w8, #0x1e
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        CallConstructor<ApiData.UserWorldBloomSupportDeck>(/* … */);
        if (x20 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #2
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #4
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #6
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #7
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #8
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #9
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0xa
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0xb
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0xc
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0xd
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0xe
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0xf
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x10
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x11
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x12
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x13
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x14
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x15
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x16
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x17
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x18
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x19
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x1a
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x1b
        if (ArmCondition.EQ) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x1c
        if (ArmCondition.LS) goto B49;
        if (x10 == 0) goto B48;
        // cmp w9, #0x1d
        if (ArmCondition.EQ) goto B49;
        if (x8 == 0) goto B48;
        return Result();

    B73:
        return Result();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
    }

    public int GetExistCardCount()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.Count<__Il2CppFullySharedGenericType>);
    }

    public CardDeckCutOutViewDataBase GetMemberData(int index)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public ValueTuple<decimal, decimal> GetSupportDeckBonus()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B77;

    B73:
        if (x1 == 0) goto B11;

    B74:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B78;

    B75:
        if (x9 == 0) goto B76;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B79;
        if (ArmCondition.NE) goto B6;

    B76:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B53;

    B17:

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x25 == 0) goto B52;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B51;
        WorldBloomChapterUtility.GetSupportDeckBonus(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        System.Decimal.op_Addition(/* … */);
        System.Decimal.op_Addition(/* … */);
        if (x25 != 0) goto B18;

    B36:
        UnresolvedCall();
        goto B55;

    B37:
        if (x25 == 0) goto B45;

    B38:
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B9:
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
        if (w8 != 0) goto B73;

    B77:
        UnresolvedCall();
        if (x1 != 0) goto B74;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B75;

    B78:
        UnresolvedCall();

    B79:
        CallIndirect(x9);
        if (x0 != 0) goto B17;

    B53:
        goto B36;

    B43:

    B44:
        CallIndirect(x8);

    B45:
        if (x24 != 0) goto B54;
        // cmp w19, #5
        if (ArmCondition.EQ) goto B48;
        if (w19 != 0) goto B49;

    B48:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B49:
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;
        return Result();

    B51:
        UnresolvedCall();
        goto B55;

    B52:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B38;
        goto B45;

    B82:
        UnresolvedCall();
        goto B57;
        if (w1 == 0) goto B57;
        UnresolvedCall();
    }

    public bool IsEmptyDeck()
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

    B2:
        if (x20 == 0) goto B23;
        // cmp w8, #0x1e
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B18;
        if (x19 != 0) goto B22;
        goto B19;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B10:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if (x19 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        TailCall(ImprovedLinq.All<__Il2CppFullySharedGenericType>);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsSameUserWorldBloomSupportDeck(UserWorldBloomSupportDeck source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        SupportDeckData.GetConvertedUserWorldBloomSupportDeck(/* … */);
        if (x0 == 0) goto B31;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        if (ArmCondition.NE) goto B51;
        // cmp w8, w9
        return Result();

    B26:
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B31:
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B37:
        if (w8 == 0) goto B29;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        goto B50;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B44:
        if (w8 == 0) goto B34;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:

    B50:
        CP.LogUtility.LogError(/* … */);

    B51:
        return Result();
    }

    public void RemoveCard(int cardId)
    {
        if (x10 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x11 == 0) goto B8;
        // cmp w11, w1
        if (ArmCondition.EQ) goto B7;
        // cmp w9, w8
        if (ArmCondition.NE) goto B3;

    B6:
        return;

    B7:
        TailCall(Sekai.SupportDeckData.ResetDeckData);

    B8:
        UnresolvedCall();
    }

    public void RemoveCardIfContains(int cardId)
    {
        SupportDeckData.ContainsCard(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x10 == 0) goto B9;
        // cmp w10, w20
        if (ArmCondition.EQ) goto B8;
        // cmp x9, x1
        if (ArmCondition.NE) goto B4;

    B7:
        return;

    B8:
        TailCall(Sekai.SupportDeckData.ResetDeckData);

    B9:
        UnresolvedCall();
    }

    public void ResetDeckData(int memberIndex)
    {
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x21 == 0) goto B5;
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w19
        if (ArmCondition.LS) goto B6;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResetDeckDataAll()
    {
        if (x22 == 0) goto B7;

    B2:
        // cmp x20, x8
        if (ArmCondition.GE) goto B8;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        // cmp x20, x8
        if (ArmCondition.HS) goto B9;
        UnresolvedCall();
        if (x22 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetMember(CardDeckCutOutViewDataBase cardDeckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<SupportDeckData.<>c__DisplayClass17_0>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x22 == 0) goto B17;
        // cmp w9, w10
        if (ArmCondition.HS) goto B18;
        if (x9 == 0) goto B17;
        // cmp w9, w8
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B17;
        SupportDeckData.SwapMember(/* … */);

    B11:
        return;

    B12:
        if (x20 == 0) goto B17;
        if (x19 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        // cmp w21, w8
        if (ArmCondition.HS) goto B18;
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetMember(UserCard[] userCards)
    {
        if (x8 == 0) goto B14;
        if (x1 == 0) goto B12;
        goto B16;

    B15:
        if (x8 == 0) goto B14;

    B16:
        // cmp x9, x10
        if (ArmCondition.GE) goto B13;
        // cmp x9, x10
        if (ArmCondition.GE) goto B13;
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B14;
        CardViewDataBase.UpdateUserCard(/* … */);
        goto B15;

    B8:
        if (x0 == 0) goto B14;
        SupportDeckData.ResetDeckData(/* … */);
        goto B15;

    B12:
        // cmp w8, #0
        if (ArmCondition.GT) goto B14;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SwapMember(int sourceIndex, int targetIndex)
    {
        if (x28 == 0) goto B17;
        // cmp w8, w2
        if (ArmCondition.LS) goto B16;
        // cmp w8, w1
        if (ArmCondition.LS) goto B16;
        if (x24 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B21:
        // cmp w8, w20
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B9:
        // cmp w8, w19
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        // cmp w9, w20
        if (ArmCondition.LS) goto B16;
        // cmp w9, w19
        if (ArmCondition.LS) goto B16;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateMembers()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CardViewDataBase.SetupUserCardData(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public int get_CharacterID()
    {
        return Result();
    }

    public int get_DeckIndex()
    {
        return Result();
    }

    public int get_EventID()
    {
        return Result();
    }

    public CardDeckCutOutViewDataBase[] get_MemberDatas()
    {
        return Result();
    }

    public void set_CharacterID(int value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 3.
}
