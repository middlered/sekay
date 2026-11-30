// Sekai.ChallengeLiveFinalConfirmDeckView.DeckData
namespace Sekai;

class ChallengeLiveFinalConfirmDeckView.DeckData
{
    public DeckData(UserChallengeLiveSoloDeck deck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #4
        if (ArmCondition.LS) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public DeckData(int characterId, DeckView.DeckData deck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B7:
        if (x8 == 0) goto B19;
        // cmp x24, x9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B19;
        // cmp x24, x9
        if (ArmCondition.HS) goto B20;
        if (x8 == 0) goto B19;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B15:
        if (x25 == 0) goto B19;
        // cmp x24, x9
        if (ArmCondition.HS) goto B20;
        // cmp w9, w8
        if (ArmCondition.LT) goto B7;

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public UserChallengeLiveSoloDeck GetConvertedUserDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserChallengeLiveSoloDeck>(/* … */);
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (w9 == 0) goto B15;
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        if (x8 == 0) goto B14;
        // cmp w9, #2
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B15;
        if (x8 == 0) goto B14;
        // cmp w9, #4
        if (ArmCondition.LS) goto B15;
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public bool IsLeaderEdit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public bool IsSameUserDeck(UserChallengeLiveSoloDeck userDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        ChallengeLiveFinalConfirmDeckView.DeckData.GetConvertedUserDeck(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, w9
        if (ArmCondition.NE) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B8:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B13:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B19:
        if (w8 == 0) goto B11;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        goto B48;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        // cmp w25, #0
        UnresolvedCall();
        // cmp w8, #0
        // cmp w24, w21
        if (ArmCondition.NE) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B42:
        if (w8 == 0) goto B16;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:

    B48:
        CP.LogUtility.LogError(/* … */);

    B49:

    B50:
        return Result();

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        // cmp w25, #0
        UnresolvedCall();
        // cmp w8, #0
        // cmp w24, w21
        if (ArmCondition.NE) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        goto B72;

    B71:

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        // cmp w25, #0
        UnresolvedCall();
        // cmp w8, #0
        // cmp w24, w21
        if (ArmCondition.NE) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        goto B83;

    B82:

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        goto B88;

    B87:

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();

    B94:
        // cmp w25, #0
        UnresolvedCall();
        // cmp w8, #0
        // cmp w24, w21
        if (ArmCondition.NE) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, w20
        goto B50;
    }

    public DeckView.DeckData ToDeckViewData()
    {
        // Generated implementations: 2, 280 bytes total.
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
        CallConstructor<DeckView.DeckData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        if (x23 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x23 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x23 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (w8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x23 == 0) goto B29;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x20 != 0) goto B25;
        goto B29;

    B24:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x20 == 0) goto B29;

    B25:
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B18;

    B26:
        if (x20 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();
        return Result();

    B29:
        UnresolvedCall();
    }

}
