// Sekai.MusicPlayRecordData
namespace Sekai;

class MusicPlayRecordData
{
    public MusicPlayRecordData()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private MusicClearStatus ConvertClearStatus(UserMusicResult userMusicResult)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return Result();

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public MusicClearStatus GetClearStatus(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public int GetHighScore(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsClear(string playType, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B14:
        return Result();

    B9:
        UnresolvedCall();
    }

    public void Setup(string playType, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterMusicAll(/* … */);
        MusicPlayRecordData.SetupAchievement(/* … */);
        TailCall(Sekai.MusicPlayRecordData.SetupClearStatus);

    B4:
        UnresolvedCall();
    }

    private void SetupAchievement(MasterMusicAll musicAll)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B25;
        if (x0 == 0) goto B25;
        UserDataManager.GetMusicAchievementsOf(/* … */);
        if (x22 == 0) goto B25;
        // cmp w8, #1
        if (x0 == 0) goto B19;
        if (ArmCondition.LT) goto B26;
        goto B30;

    B28:

    B29:
        // cmp w24, w8
        if (ArmCondition.GE) goto B26;

    B30:
        if (x28 == 0) goto B25;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B15;

    B14:
        if (ArmCondition.EQ) goto B29;

    B15:
        if (x10 == 0) goto B25;
        // cmp w11, w12
        if (ArmCondition.NE) goto B14;
        // cmp w11, w10
        if (ArmCondition.NE) goto B14;
        goto B28;

    B19:
        if (ArmCondition.LT) goto B26;
        goto B22;

    B21:
        // cmp w19, w8
        if (ArmCondition.GE) goto B26;

    B22:
        if (x24 == 0) goto B25;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        System.String.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B25:
        UnresolvedCall();

    B26:
        return;
    }

    private void SetupClearStatus(MasterMusicAll musicAll)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B120;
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

    B120:
        UnresolvedCall();
        CallConstructor<MusicPlayRecordData.<>c__DisplayClass26_0>(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B102;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UserDataManager.GetUserMusicResults(/* … */);
        if (x0 == 0) goto B102;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B20;

    B105:
        if (x9 == 0) goto B106;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B108;
        if (ArmCondition.NE) goto B16;

    B106:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B77;

    B19:
        CallIndirect(x8);
        if (x0 != 0) goto B105;

    B20:
        UnresolvedCall();

    B108:
        CallIndirect(x9);
        if (x0 == 0) goto B77;

    B23:

    B24:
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
        if ((w0 & (1UL << 0)) == 0) goto B93;
        if (x23 == 0) goto B79;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B52;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();

    B54:
        if (x24 == 0) goto B67;
        if ((w8 & (1UL << 0)) == 0) goto B111;
        goto B62;

    B111:
        if ((w8 & (1UL << 0)) == 0) goto B59;
        goto B62;

    B59:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B61:
        System.String.op_Equality(/* … */);
        // cmp w0, #0

    B62:
        // cmp w23, w8
        MusicPlayRecordData.UpdateClearStatus(/* … */);
        MusicPlayRecordData.UpdateHighScore(/* … */);
        goto B46;

    B63:

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B78;
        if (x23 != 0) goto B24;
        goto B77;

    B67:
        UnresolvedCall();
        goto B113;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B114;
        UnresolvedCall();
        UnresolvedCall();
        goto B64;

    B77:
        UnresolvedCall();
        goto B113;

    B78:
        UnresolvedCall();
        goto B113;

    B79:
        UnresolvedCall();
        goto B113;

    B80:
        UnresolvedCall();

    B113:

    B114:
        UnresolvedCall();
        goto B86;
        goto B90;
        goto B90;
        goto B90;
        goto B115;

    B115:

    B86:
        goto B116;
        goto B90;
        goto B90;
        goto B90;

    B90:

    B116:
        // cmp w19, #1
        if (ArmCondition.NE) goto B119;
        UnresolvedCall();
        UnresolvedCall();

    B93:
        if (x19 == 0) goto B101;
        if (x9 == 0) goto B98;

    B96:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B99;
        if (ArmCondition.NE) goto B96;

    B98:
        UnresolvedCall();
        goto B100;

    B99:

    B100:
        CallIndirect(x8);

    B101:
        if (x0 != 0) goto B118;

    B102:
        return;

    B118:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateClearStatus(UserMusicResult result, MusicClearStatus clearStatus)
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
        if (x22 == 0) goto B19;
        _ = UserMusicResult.MusicDifficulty;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x23 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w19
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B11:
        return;

    B12:
        if (x23 == 0) goto B19;

    B14:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B21:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B19;
        // cmp w19, #1
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B15:
        if (x0 == 0) goto B19;
        // cmp w19, #1
        goto B14;

    B19:
        UnresolvedCall();
    }

    private void UpdateHighScore(UserMusicResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = UserMusicResult.MusicDifficulty;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, w9
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B8:
        return;

    B9:
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_AchievedScoreS()
    {
        return Result();
    }

    private Dictionary<int, MusicClearStatus> get_ClearDataList()
    {
        return Result();
    }

    private int get_MusicId()
    {
        return Result();
    }

    private string get_PlayType()
    {
        return Result();
    }

    private Dictionary<int, bool> get_PlayTypeClearDataList()
    {
        return Result();
    }

    private Dictionary<int, int> get_ScoreDataList()
    {
        return Result();
    }

    private void set_AchievedScoreS(bool value)
    {
        return;
    }

    private void set_ClearDataList(Dictionary<int, MusicClearStatus> value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicId(int value)
    {
        return;
    }

    private void set_PlayType(string value)
    {
        TailCall(Unresolved);
    }

    private void set_PlayTypeClearDataList(Dictionary<int, bool> value)
    {
        TailCall(Unresolved);
    }

    private void set_ScoreDataList(Dictionary<int, int> value)
    {
        TailCall(Unresolved);
    }

}
