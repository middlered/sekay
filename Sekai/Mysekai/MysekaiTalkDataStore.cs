// Sekai.Mysekai.MysekaiTalkDataStore
namespace Sekai.Mysekai;

class MysekaiTalkDataStore
{
    public MysekaiTalkDataStore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public void MarkTalkAsRead(int talkId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetTalkList(ICollection<MysekaiTalkData> talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiTalkDataStore.UpdateTalkList);

    B4:
        UnresolvedCall();
    }

    public void SetTalkList(ICollection<UserMysekaiCharacterTalkWithReadHistory> talkData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ApiData.StaticUserMysekaiCharacterTalkWithReadHistory.ToMysekaiTalkData(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiTalkDataStore.UpdateTalkList);

    B4:
        UnresolvedCall();
    }

    public void UpdateForTutorialTalkList()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMysekaiTutorialFixtureCharacterTalks(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B12;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ApiData.StaticUserMysekaiCharacterTalkWithReadHistory.ToMysekaiTalkData(/* … */);
        if (x20 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiTalkDataStore.UpdateTalkList);

    B11:
        UnresolvedCall();
    }

    public void UpdateReadData(int talkId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateTalkList(ICollection<MysekaiTalkData> talkList)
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
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B37;

    B8:
        return;

    B9:
        CallIndirect(x8);
        if (w0 == 0) goto B8;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B8;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        System.Int64.ToString(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x22 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B36;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        return;

    B36:
        UnresolvedCall();
    }

    public void UpdateTalkList(ICollection<UserMysekaiCharacterTalkWithReadHistory> unReadHistories, ICollection<UserMysekaiCharacterTalkWithReadHistory> addTalkIds, ICollection<int> deleteTalkIds)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        if (x1 != 0) goto B130;
        if (w9 != 0) goto B129;
        UnresolvedCall();

    B129:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B130:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x22 == 0) goto B101;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B92;
        goto B20;

    B19:
        if (x22 == 0) goto B92;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x22 == 0) goto B94;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B93;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B19;
        ApiData.StaticUserMysekaiCharacterTalkWithReadHistory.ToMysekaiTalkData(/* … */);
        if (x19 == 0) goto B98;
        UnresolvedCall();
        goto B19;

    B38:
        if (x23 == 0) goto B46;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x22 != 0) goto B102;
        // cmp w25, #3
        if (ArmCondition.EQ) goto B49;
        if (w25 != 0) goto B91;

    B49:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B89;
        if (x20 == 0) goto B101;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        if (x0 == 0) goto B95;
        goto B60;

    B59:
        if (x20 == 0) goto B95;

    B60:
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B78;
        if (x20 == 0) goto B97;
        if (x9 == 0) goto B72;

    B70:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B70;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);
        if (x0 == 0) goto B96;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B59;
        ApiData.StaticUserMysekaiCharacterTalkWithReadHistory.ToMysekaiTalkData(/* … */);
        if (x19 == 0) goto B99;
        UnresolvedCall();
        goto B59;

    B78:
        if (x21 == 0) goto B86;

    B79:
        if (x9 == 0) goto B83;

    B81:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B81;

    B83:
        UnresolvedCall();
        goto B85;

    B84:

    B85:
        CallIndirect(x8);

    B86:
        if (x20 != 0) goto B103;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B89;
        if (w22 != 0) goto B91;

    B89:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B101;
        Mysekai.MysekaiTalkDataStore.UpdateTalkList(/* … */);

    B91:
        return;

    B92:
        UnresolvedCall();
        goto B100;

    B93:
        UnresolvedCall();
        goto B100;

    B94:
        UnresolvedCall();
        goto B100;

    B95:
        UnresolvedCall();
        goto B100;

    B96:
        UnresolvedCall();
        goto B100;

    B97:
        UnresolvedCall();
        goto B100;

    B98:
        UnresolvedCall();
        goto B100;

    B99:
        UnresolvedCall();

    B100:

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
        goto B116;
        goto B131;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B131;
        goto B116;

    B116:
        // cmp w1, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B79;
        goto B86;

    B120:
        UnresolvedCall();
        goto B127;
        goto B131;

    B131:
        // cmp w1, #1
        if (ArmCondition.NE) goto B133;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B39;
        goto B46;

    B133:
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IReadOnlyList<MysekaiTalkData> get_TalkList()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 3.
}
