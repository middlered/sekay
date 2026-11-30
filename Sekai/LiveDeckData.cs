// Sekai.LiveDeckData
namespace Sekai;

class LiveDeckData
{
    public LiveDeckData()
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public LiveDeckData(MultiLivePartyMember member)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B66;
        UnresolvedCall();
        if (x0 == 0) goto B67;
        if (w9 == 0) goto B68;
        if (x8 == 0) goto B69;
        // cmp w10, #1
        if (ArmCondition.LT) goto B15;
        // cmp x11, x9
        // cmp x11, #7
        if (ArmCondition.LS) goto B9;
        // cmp x12, #0x20
        if (ArmCondition.HS) goto B10;

    B9:
        goto B12;

    B10:

    B11:
        if (ArmCondition.NE) goto B11;

    B12:

    B13:
        if (x9 == 0) goto B53;
        if (x10 != 0) goto B13;

    B15:
        System.Int64.TryParse(/* … */);
        UnresolvedCall();
        CallConstructor<UserDeck>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        if (w25 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        if (x23 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        if (w8 == 0) goto B60;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        if (w9 == 0) goto B58;
        if (x21 == 0) goto B59;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w10, #1
        if (x9 == 0) goto B56;
        if (w10 == 0) goto B61;
        if (x9 == 0) goto B48;
        // cmp w8, #2
        if (ArmCondition.GE) goto B31;
        goto B49;

    B29:
        goto B49;

    B30:
        // cmp w8, #2
        if (ArmCondition.LT) goto B49;

    B31:
        goto B34;

    B32:

    B33:
        // cmp x9, w8, sxtw
        if (ArmCondition.GE) goto B49;

    B34:
        if (w24 == 0) goto B33;
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        if (x21 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        // cmp x28, x8
        if (ArmCondition.HS) goto B60;
        UnresolvedCall();
        if (x8 == 0) goto B57;
        // cmp x28, x9
        if (ArmCondition.HS) goto B58;
        if (x23 == 0) goto B59;
        // cmp x27, #0
        if (x8 == 0) goto B62;
        // cmp w27, w9
        if (ArmCondition.HS) goto B65;
        if (x8 == 0) goto B63;
        // cmp w27, w9
        if (ArmCondition.HS) goto B64;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w10, #1
        if (x9 == 0) goto B56;
        // cmp x28, x10
        if (ArmCondition.HS) goto B61;
        if (x9 != 0) goto B32;

    B48:
        UnresolvedCall();
        goto B101;

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        HonorUtility.GetTotalPowerBuff(/* … */);

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B101;

    B54:
        UnresolvedCall();
        goto B101;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        goto B101;

    B56:
        UnresolvedCall();
        goto B101;

    B57:
        UnresolvedCall();
        goto B101;

    B58:
        UnresolvedCall();
        goto B101;

    B59:
        UnresolvedCall();
        goto B101;

    B60:
        UnresolvedCall();
        goto B101;

    B61:
        UnresolvedCall();
        goto B101;

    B62:
        UnresolvedCall();
        goto B101;

    B63:
        UnresolvedCall();
        goto B101;

    B64:
        UnresolvedCall();
        goto B101;

    B65:
        UnresolvedCall();
        goto B101;

    B66:
        UnresolvedCall();
        goto B101;

    B67:
        UnresolvedCall();
        goto B101;

    B68:
        UnresolvedCall();
        goto B101;

    B69:
        UnresolvedCall();
        goto B101;

    B70:
        UnresolvedCall();
        goto B101;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;

    B95:
        // cmp w1, #1
        if (ArmCondition.NE) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B99;
        UnresolvedCall();

    B99:
        CP.LogUtility.LogException(/* … */);
        goto B52;

    B100:
        UnresolvedCall();
        UnresolvedCall();

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();
        UnresolvedCall();
    }

    public LiveDeckData(int deckId, bool is6MemberMv = false)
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
        if (x20 == 0) goto B72;
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        if (x8 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B76;
        if (x26 == 0) goto B77;
        UnresolvedCall();
        if (x8 == 0) goto B78;
        UnresolvedCall();
        if (x8 == 0) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B80;
        UnresolvedCall();
        if (x8 == 0) goto B81;
        UnresolvedCall();
        if (x21 == 0) goto B82;
        UnresolvedCall();
        if ((w25 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B29;
        UserMvDeckData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B19;

    B18:

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (w19 == 0) goto B29;
        if (x0 == 0) goto B83;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B84;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B57;
        goto B33;

    B31:
        // cmp w26, w8

    B32:
        if (x0 == 0) goto B57;

    B33:
        // cmp w1, w8
        if (ArmCondition.GE) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x8 == 0) goto B59;
        if (x27 != 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        if (x20 == 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        // cmp w28, w8
        if (ArmCondition.HS) goto B70;
        UnresolvedCall();
        if (x8 == 0) goto B66;
        // cmp w1, w9
        if (ArmCondition.HS) goto B71;
        if (x20 == 0) goto B61;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w26, w8
        if (x8 == 0) goto B65;
        // cmp w1, w9
        if (ArmCondition.HS) goto B69;
        if (x9 == 0) goto B58;
        if (x0 == 0) goto B68;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 != 0) goto B31;
        UnresolvedCall();
        goto B141;

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        DeckUtility.GetTotalPowerByDeckId(/* … */);

    B56:
        return Result();

    B57:
        UnresolvedCall();
        goto B141;

    B58:
        UnresolvedCall();
        goto B141;

    B59:
        UnresolvedCall();
        goto B141;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        goto B141;

    B61:
        UnresolvedCall();
        goto B141;

    B62:
        UnresolvedCall();
        goto B141;

    B63:
        UnresolvedCall();
        goto B141;

    B64:
        UnresolvedCall();
        goto B141;

    B65:
        UnresolvedCall();
        goto B141;

    B66:
        UnresolvedCall();
        goto B141;

    B67:
        UnresolvedCall();
        goto B141;

    B68:
        UnresolvedCall();
        goto B141;

    B69:
        UnresolvedCall();
        goto B141;

    B70:
        UnresolvedCall();
        goto B141;

    B71:
        UnresolvedCall();
        goto B141;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        goto B141;

    B74:
        UnresolvedCall();
        goto B141;

    B75:
        UnresolvedCall();
        goto B141;

    B76:
        UnresolvedCall();
        goto B141;

    B77:
        UnresolvedCall();
        goto B141;

    B78:
        UnresolvedCall();
        goto B141;

    B79:
        UnresolvedCall();
        goto B141;

    B80:
        UnresolvedCall();
        goto B141;

    B81:
        UnresolvedCall();
        goto B141;

    B82:
        UnresolvedCall();
        goto B141;

    B83:
        UnresolvedCall();
        goto B141;

    B84:
        UnresolvedCall();
        goto B141;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;
        goto B135;

    B135:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B140;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B139;
        UnresolvedCall();

    B139:
        CP.LogUtility.LogException(/* … */);
        goto B56;

    B140:
        UnresolvedCall();
        UnresolvedCall();

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
    }

    public LiveDeckData(int[] deckCardIds)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        // cmp x10, x8
        // cmp x10, #8
        // ccmp x11, #0x1f, #0, hs
        if (ArmCondition.HI) goto B7;
        goto B9;

    B7:

    B8:
        if (ArmCondition.NE) goto B8;

    B9:

    B10:
        if (x8 == 0) goto B42;
        if (x9 != 0) goto B10;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<UserDeck>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B19;
        if (x23 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x23 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B26;

    B25:
        // cmp x26, w8, sxtw
        if (ArmCondition.GE) goto B39;

    B26:
        if (w9 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x26, x8
        if (ArmCondition.HS) goto B51;
        if (x0 == 0) goto B45;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        if (x27 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        // cmp x26, x8
        if (ArmCondition.HS) goto B46;
        UnresolvedCall();
        if (x8 == 0) goto B53;
        // cmp x26, x9
        if (ArmCondition.HS) goto B44;
        if (x0 == 0) goto B43;
        CardViewDataBase.SetupUserCardData(/* … */);
        if (x8 == 0) goto B47;
        // cmp x26, x9
        if (ArmCondition.HS) goto B52;
        if (x8 == 0) goto B49;
        // cmp x26, #0
        // cmp x26, #1
        goto B25;

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        HonorUtility.GetTotalPowerBuff(/* … */);
        return Result();

    B42:
        UnresolvedCall();
        goto B94;

    B43:
        UnresolvedCall();
        goto B94;

    B44:
        UnresolvedCall();
        goto B94;

    B45:
        UnresolvedCall();
        goto B94;

    B46:
        UnresolvedCall();
        goto B94;

    B47:
        UnresolvedCall();
        goto B94;

    B48:
        UnresolvedCall();
        goto B94;

    B49:
        UnresolvedCall();
        goto B94;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        goto B94;

    B51:
        UnresolvedCall();
        goto B94;

    B52:
        UnresolvedCall();
        goto B94;

    B53:
        UnresolvedCall();
        goto B94;

    B54:
        UnresolvedCall();
        goto B94;

    B55:
        UnresolvedCall();
        goto B94;

    B56:
        UnresolvedCall();
        goto B94;

    B57:
        UnresolvedCall();
        goto B94;

    B58:
        UnresolvedCall();
        goto B94;

    B59:
        UnresolvedCall();
        goto B94;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        TailCall(CP.LogUtility.LogException);

    B93:
        UnresolvedCall();
        UnresolvedCall();

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AttachFormationInfo(int[] formationIndexes)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B22;
        if (x20 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B7:
        if (x11 == 0) goto B22;
        if (ArmCondition.NE) goto B7;
        goto B14;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;

    B12:
        if (x11 == 0) goto B22;
        // cmp w9, w8
        if (ArmCondition.NE) goto B12;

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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B22;
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
    }

    public LiveDeckMember[] get_FormationMembers()
    {
        return Result();
    }

    public LiveDeckMember[] get_Members()
    {
        return Result();
    }

    public int get_TotalPowerIncludeBuff()
    {
        return Result();
    }

    public LiveDeckData.UserData get_UserInfo()
    {
        return Result();
    }

    public void set_FormationMembers(LiveDeckMember[] value)
    {
        TailCall(Unresolved);
    }

    public void set_TotalPowerIncludeBuff(int value)
    {
        return;
    }

    public void set_UserInfo(LiveDeckData.UserData value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 4.
}
