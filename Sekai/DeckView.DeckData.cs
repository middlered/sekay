// Sekai.DeckView.DeckData
namespace Sekai;

class DeckView.DeckData
{
    public DeckData()
    {
        TailCall(System.Object..ctor);
    }

    public DeckData(DeckView.DeckData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B13;

    B6:
        // cmp x23, x8
        if (ArmCondition.GE) goto B14;
        if (x8 == 0) goto B13;
        // cmp x23, x9
        if (ArmCondition.HS) goto B29;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B11:
        // cmp x23, x8
        if (ArmCondition.HS) goto B29;
        UnresolvedCall();
        if (x26 != 0) goto B6;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B13;
        // cmp w9, #1
        if (x20 == 0) goto B27;
        if (ArmCondition.LT) goto B22;

    B18:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;
        if (x8 == 0) goto B13;

    B22:
        // cmp w9, #1
        if (ArmCondition.LT) goto B28;

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B24;
        goto B28;

    B27:
        if (ArmCondition.GE) goto B31;

    B28:
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public DeckData(MVOnlyDeckCharacterLocalData[] characterLocalDatas)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B41;

    B6:
        // cmp x28, x8
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B41;
        if (w8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x28, x8
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B18;
        // cmp x28, x8
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 == 0) goto B41;
        if (x22 != 0) goto B20;
        goto B21;

    B18:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B41;
        if (x0 == 0) goto B21;

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B21:
        // cmp x28, x8
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();
        // cmp x27, #0x50
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B41;
        // cmp w9, #1
        if (x19 == 0) goto B36;
        if (ArmCondition.LT) goto B31;

    B27:
        if (x8 == 0) goto B41;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B27;
        if (x8 == 0) goto B41;

    B31:
        // cmp w9, #1
        if (ArmCondition.LT) goto B37;

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B33;
        goto B37;

    B36:
        if (ArmCondition.GE) goto B40;

    B37:
        return Result();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();
    }

    public DeckData(UserDeck userDeck, int deckIndex)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UserMvDeckData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B85;
        if (x8 == 0) goto B85;
        // cmp w9, w20
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w25 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x23 != 0) goto B20;
        goto B85;

    B11:
        if (x8 == 0) goto B78;
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B13:
        if (w8 == 0) goto B80;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x23 == 0) goto B85;

    B20:
        if (x24 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B22:
        if (w8 == 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w25 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x23 != 0) goto B28;
        goto B85;

    B27:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x23 == 0) goto B85;

    B28:
        if (x24 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B30:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w25 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x23 != 0) goto B36;
        goto B85;

    B35:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x23 == 0) goto B85;

    B36:
        if (x24 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B38:
        // cmp w8, #2
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w25 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x23 != 0) goto B44;
        goto B85;

    B43:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x23 == 0) goto B85;

    B44:
        if (x24 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B46:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w24 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x22 != 0) goto B52;
        goto B85;

    B51:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x22 == 0) goto B85;

    B52:
        if (x23 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B54:
        // cmp w8, #4
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w23 == 0) goto B59;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x21 != 0) goto B60;
        goto B85;

    B59:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x21 == 0) goto B85;

    B60:
        if (x22 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B62:
        // cmp w8, #5
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B85;
        // cmp w9, #1
        if (x20 == 0) goto B76;
        if (ArmCondition.LT) goto B71;

    B67:
        if (x8 == 0) goto B85;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B67;
        if (x8 == 0) goto B85;

    B71:
        // cmp w9, #1
        if (ArmCondition.LT) goto B77;

    B73:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B85;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B73;
        goto B77;

    B76:
        if (ArmCondition.GE) goto B84;

    B77:
        return Result();

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B79:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();

    B84:

    B85:
        UnresolvedCall();
    }

    public DeckData(UserDeck userDeck, int deckIndex, AnotherUserCard[] userCards)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UserMvDeckData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B85;
        if (x8 == 0) goto B85;
        // cmp w9, w10
        if (ArmCondition.HS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B20;
        goto B85;

    B11:
        if (x8 == 0) goto B78;
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B13:
        if (w8 == 0) goto B80;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B20:
        if (x26 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B22:
        if (w8 == 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B28;
        goto B85;

    B27:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B28:
        if (x26 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B30:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B36;
        goto B85;

    B35:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B36:
        if (x26 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B38:
        // cmp w8, #2
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B44;
        goto B85;

    B43:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B44:
        if (x26 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B46:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x24 != 0) goto B52;
        goto B85;

    B51:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x24 == 0) goto B85;

    B52:
        if (x21 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B54:
        // cmp w8, #4
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w23 == 0) goto B59;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x21 != 0) goto B60;
        goto B85;

    B59:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x21 == 0) goto B85;

    B60:
        if (x22 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B62:
        // cmp w8, #5
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B85;
        // cmp w9, #1
        if (x19 == 0) goto B76;
        if (ArmCondition.LT) goto B71;

    B67:
        if (x8 == 0) goto B85;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B67;
        if (x8 == 0) goto B85;

    B71:
        // cmp w9, #1
        if (ArmCondition.LT) goto B77;

    B73:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B85;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B73;
        goto B77;

    B76:
        if (ArmCondition.GE) goto B84;

    B77:
        return Result();

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B79:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();

    B84:

    B85:
        UnresolvedCall();
    }

    public DeckData(UserDeck userDeck, int deckIndex, UserCard[] userCards)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UserMvDeckData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B85;
        if (x8 == 0) goto B85;
        // cmp w9, w10
        if (ArmCondition.HS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B20;
        goto B85;

    B11:
        if (x8 == 0) goto B78;
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B13:
        if (w8 == 0) goto B80;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B20:
        if (x26 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B22:
        if (w8 == 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B28;
        goto B85;

    B27:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B28:
        if (x26 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B30:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B36;
        goto B85;

    B35:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B36:
        if (x26 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B38:
        // cmp w8, #2
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x25 != 0) goto B44;
        goto B85;

    B43:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x25 == 0) goto B85;

    B44:
        if (x26 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B46:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x24 != 0) goto B52;
        goto B85;

    B51:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x24 == 0) goto B85;

    B52:
        if (x21 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B54:
        // cmp w8, #4
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w23 == 0) goto B59;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x21 != 0) goto B60;
        goto B85;

    B59:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x21 == 0) goto B85;

    B60:
        if (x22 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B62:
        // cmp w8, #5
        if (ArmCondition.LS) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B85;
        // cmp w9, #1
        if (x19 == 0) goto B76;
        if (ArmCondition.LT) goto B71;

    B67:
        if (x8 == 0) goto B85;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B67;
        if (x8 == 0) goto B85;

    B71:
        // cmp w9, #1
        if (ArmCondition.LT) goto B77;

    B73:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B85;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B73;
        goto B77;

    B76:
        if (ArmCondition.GE) goto B84;

    B77:
        return Result();

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B79:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();

    B84:

    B85:
        UnresolvedCall();
    }

    public void Add(CardDeckCutOutViewDataBase data, bool isUpdate = true)
    {
        if (x8 == 0) goto B22;

    B2:
        // cmp w22, w9
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B22;
        CardViewDataBase.ExistsCard(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 != 0) goto B2;
        goto B22;

    B7:
        if (x24 == 0) goto B22;
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B10:
        // cmp w22, w8
        if (ArmCondition.HS) goto B24;
        UnresolvedCall();
        if (w20 == 0) goto B23;
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x8 == 0) goto B22;

    B14:
        // cmp x21, x9
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x8 != 0) goto B14;
        goto B22;

    B18:

    B19:
        // cmp x20, x9
        if (ArmCondition.GE) goto B23;
        if (x0 == 0) goto B22;
        CardViewDataBase.SetupUserCardData(/* … */);
        if (x8 != 0) goto B19;

    B22:
        UnresolvedCall();

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CheckAndClearSameCharacterInUserMvDeck()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B18;
        // cmp w9, #6
        if (ArmCondition.LT) goto B17;
        if (x0 == 0) goto B18;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B17;
        if (x21 == 0) goto B18;
        // cmp w8, #5
        if (ArmCondition.LS) goto B19;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B15:
        // cmp w8, #5
        if (ArmCondition.LS) goto B19;
        TailCall(Unresolved);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool ContainsCard(int cardId)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public bool ContainsCardExcept6thMember(int cardId)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static int ConvertDeckIdToDeckIndex(int deckId)
    {
        return Result();
    }

    public static int ConvertDeckIndexToDeckId(int deckIndex)
    {
        return Result();
    }

    public MVOnlyDeckCharacterLocalData[] ConvertMVOnlyDeckCharacterLocalData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B35;
        // cmp w24, w9
        if (ArmCondition.HS) goto B36;
        if (x0 == 0) goto B35;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B35;
        // cmp w24, w9
        if (ArmCondition.HS) goto B36;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B20;
        if (x8 == 0) goto B35;
        // cmp w24, w9
        if (ArmCondition.HS) goto B36;
        if (x9 == 0) goto B35;
        if (x9 == 0) goto B35;
        if (w27 != 0) goto B25;
        goto B21;

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 != 0) goto B31;
        goto B35;

    B20:
        if (x8 == 0) goto B35;

    B21:
        // cmp w24, w9
        if (ArmCondition.HS) goto B36;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B35;
        // cmp w24, w9
        if (ArmCondition.HS) goto B36;
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B35;
        if (x8 == 0) goto B35;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B35;

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B37;
        // cmp w24, w8
        if (ArmCondition.HS) goto B36;
        UnresolvedCall();
        // cmp w25, #0x50
        if (ArmCondition.NE) goto B3;
        return Result();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static DeckView.DeckData CreateEmptyDeckData(int deckIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B12;

    B7:
        // cmp x23, x8
        if (ArmCondition.GE) goto B13;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        // cmp x23, x8
        if (ArmCondition.HS) goto B14;
        UnresolvedCall();
        if (x24 != 0) goto B7;

    B12:
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool EnabledSaveDeck()
    {
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.DeckView.DeckData.IsEnoughMemberDeck);
    }

    public bool EnabledSaveMainDeck()
    {
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.DeckView.DeckData.IsEnoughMemberDeck);
    }

    public int GetAreaItemPower(int mvCardId = 0)
    {
        // Generated implementations: 2, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public int GetCharacterRankBonusPower(int mvCardId = 0)
    {
        // Generated implementations: 2, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public int GetConvertedDeckId()
    {
        return Result();
    }

    public UserDeck GetConvertedUserDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        // cmp w8, #6
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        CallConstructor<UserDeck>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x19 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B24;
        if (x10 == 0) goto B23;
        // tst x9, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        if (x11 == 0) goto B23;
        if (w9 == 0) goto B24;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B24;
        // cmp w9, #2
        if (ArmCondition.LS) goto B24;
        if (x10 == 0) goto B23;
        // cmp w9, #3
        if (ArmCondition.LS) goto B24;
        if (x10 == 0) goto B23;
        // cmp w9, #4
        if (ArmCondition.LS) goto B24;
        if (x8 == 0) goto B23;
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public UserMvDeck GetConvertedUserMvDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp x9, #6
        if (ArmCondition.NE) goto B7;
        // cmp w9, #5
        if (ArmCondition.LS) goto B8;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public int GetFixtureBonusPower(int mvCardId = 0)
    {
        // Generated implementations: 2, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public int GetGateBonusPower(int mvCardId = 0)
    {
        // Generated implementations: 2, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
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

    public MasterCard[] GetMembersInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (x19 == 0) goto B9;
        if (ArmCondition.LT) goto B8;

    B6:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B8:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B9:
        if (ArmCondition.LT) goto B11;

    B11:
        UnresolvedCall();
    }

    public CardDeckCutOutViewDataBase GetSameCharacterMember(CardDeckCutOutViewDataBase data)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        CardViewDataBase.ExistsCard(/* … */);
        if (w8 == 0) goto B8;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public int GetTotalPower(int mvCardId = 0)
    {
        // Generated implementations: 2, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public int GetTotalPowerIncludeBuff(int mvCardId = 0)
    {
        // Generated implementations: 2, 100 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        HonorUtility.GetTotalPowerBuff(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public bool IsEmptyDeck(int maxMember = 6)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w9, w20
        if (ArmCondition.NE) goto B10;

    B5:
        // cmp w20, w9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B9;
        CardViewDataBase.ExistsCard(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B13:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsEnoughMemberDeck()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B34;
        // cmp w9, #6
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B34;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B34;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        if (x0 == 0) goto B34;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B34;
        // cmp x9, #3
        if (ArmCondition.LO) goto B35;
        if (x0 == 0) goto B34;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B34;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B35;
        if (x0 == 0) goto B34;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B33;
        if (x8 == 0) goto B34;
        // cmp x9, #5
        if (ArmCondition.LO) goto B35;
        if (x0 == 0) goto B34;
        TailCall(Sekai.CardViewDataBase.ExistsCard);

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B25:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B29:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);

    B33:
        return Result();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsSameUserDeck(UserDeck userDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        DeckView.DeckData.GetConvertedUserDeck(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        // cmp w8, w9
        return Result();

    B13:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B18:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B24:
        if (w8 == 0) goto B16;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B37;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B31:
        if (w8 == 0) goto B21;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:

    B37:
        CP.LogUtility.LogError(/* … */);

    B38:
        return Result();
    }

    public bool IsSameUserMvDeck(UserMvDeck userMvDeck)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B12;
        // cmp x9, #6
        if (ArmCondition.NE) goto B12;
        // cmp w9, #5
        if (ArmCondition.LS) goto B37;
        if (x8 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<UserMvDeck>(/* … */);
        if (x20 == 0) goto B12;
        // cmp w8, w9
        if (ArmCondition.NE) goto B36;
        // cmp w8, w9
        return Result();

    B12:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B14:
        if (w8 == 0) goto B29;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B26;

    B20:
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B22:
        if (w8 == 0) goto B33;

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B24:
        if (w8 == 0) goto B35;

    B25:

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B35:
        UnresolvedCall();
        goto B25;

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private bool IsSumCard(CardDeckCutOutViewDataBase data, int mvCardId)
    {
        if (w2 == 0) goto B3;
        if (x1 == 0) goto B5;
        // cmp w8, w2
        return Result();

    B3:
        if (x1 == 0) goto B5;
        TailCall(Sekai.CardDeckCutOutViewDataBase.get_IsNot6thMember);

    B5:
        UnresolvedCall();
    }

    private UserMvDeck LoadUserMvDeck(int deckIndex)
    {
        UserMvDeckData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B4;
        // cmp w9, w19
        if (ArmCondition.LS) goto B5;
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public void RefreshMemberInfo()
    {
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x8 == 0) goto B10;

    B2:
        // cmp x21, x9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x8 != 0) goto B2;
        goto B10;

    B6:

    B7:
        // cmp x20, x9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B10;
        CardViewDataBase.SetupUserCardData(/* … */);
        if (x8 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        return;
    }

    public void RemoveCard(CardDeckCutOutViewDataBase data, bool isUpdate = true)
    {
        if (x1 == 0) goto B28;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B29;
        if (x23 == 0) goto B28;
        goto B5;

    B4:
        if (x23 == 0) goto B28;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B29;
        if (x0 == 0) goto B28;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B4;
        if (x23 == 0) goto B28;
        // cmp w21, w8
        if (ArmCondition.HS) goto B30;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B28;
        // cmp w8, w9
        if (ArmCondition.NE) goto B4;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B16:
        // cmp w21, w8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (w20 == 0) goto B29;
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x8 == 0) goto B28;

    B20:
        // cmp x21, x9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x8 != 0) goto B20;
        goto B28;

    B24:

    B25:
        // cmp x20, x9
        if (ArmCondition.GE) goto B29;
        if (x0 == 0) goto B28;
        CardViewDataBase.SetupUserCardData(/* … */);
        if (x8 != 0) goto B25;

    B28:
        UnresolvedCall();

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveCharacter(CardDeckCutOutViewDataBase data, bool isUpdate = true)
    {
        if (x1 == 0) goto B21;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x23 == 0) goto B21;
        goto B6;

    B5:
        if (x23 == 0) goto B21;

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B20;
        if (x0 == 0) goto B21;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B5;
        if (x23 == 0) goto B21;
        // cmp w22, w8
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B21;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B17:
        // cmp w22, w8
        if (ArmCondition.HS) goto B22;
        UnresolvedCall();
        if (w20 == 0) goto B20;
        DeckView.DeckData.UpdateMembersDeckInfo(/* … */);
        TailCall(Sekai.DeckView.DeckData.UpdateData);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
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

    public void ResetSelected()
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    public void SwapMember(int sourceIndex, int targetIndex)
    {
        if (x26 == 0) goto B17;
        // cmp w8, w2
        if (ArmCondition.LS) goto B16;
        // cmp w8, w1
        if (ArmCondition.LS) goto B16;
        if (x23 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B6:
        // cmp w8, w20
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        if (x22 == 0) goto B9;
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
        if (x9 == 0) goto B17;
        if (x8 == 0) goto B17;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateData()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        CardViewDataBase.SetupUserCardData(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void UpdateMembersDeckInfo()
    {
        DeckView.DeckData.GetMembersInfo(/* … */);
        if (x8 == 0) goto B5;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public int get_DeckIndex()
    {
        return Result();
    }

    public bool get_ExistsLeaderCharacter()
    {
        if (x8 == 0) goto B4;
        if (w9 == 0) goto B5;
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public bool get_IsExistMv6thMember()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #5
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_LeaderCardId()
    {
        if (x8 == 0) goto B4;
        if (w9 == 0) goto B5;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public CardDeckCutOutViewDataBase[] get_MemberDatas()
    {
        return Result();
    }

    public int get_Mv6thMemberCardId()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #5
        if (ArmCondition.LS) goto B5;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        return Result();
    }

    public int get_SubLeaderCardId()
    {
        if (x8 == 0) goto B4;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B5;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    public UserDeck get_UserDeck()
    {
        return Result();
    }

    public UserMvDeck get_UserMvDeck()
    {
        return Result();
    }

    public void set_DeckIndex(int value)
    {
        return;
    }

    public void set_MemberDatas(CardDeckCutOutViewDataBase[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Name(string value)
    {
        TailCall(Unresolved);
    }

    public void set_UserDeck(UserDeck value)
    {
        TailCall(Unresolved);
    }

    public void set_UserMvDeck(UserMvDeck value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 10.
}
