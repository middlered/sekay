// Sekai.MusicPlayHistory.MusicPlayHistoryService
namespace Sekai.MusicPlayHistory;

class MusicPlayHistoryService
{
    public MusicPlayHistoryService()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.MusicPlayHistory.MusicPlayHistoryService.Load);
    }

    private void AddMusicIdsWithExclusion(IReadOnlyList<int> source, List<int> destination, HashSet<int> excludedMusicIds, int maxCount)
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
        if (x22 == 0) goto B46;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B41;
        goto B12;

    B11:
        if (x22 == 0) goto B41;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x22 == 0) goto B42;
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
        if (x21 == 0) goto B43;
        // cmp w8, w19
        if (ArmCondition.GE) goto B31;
        if (x20 == 0) goto B44;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B11;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B11;

    B31:
        if (x20 == 0) goto B39;

    B32:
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

    B39:
        if (x19 != 0) goto B47;
        return;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B32;
        goto B39;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AddPlayHistory(int musicId, MusicDifficulty difficulty, bool autoSave = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w23, #0
        if (ArmCondition.LE) goto B15;
        Extensions.MusicDifficultyExtensions.IsValid(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.DateTimeOffset.UtcNow;
        System.DateTimeOffset.ToUnixTimeSeconds(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #0x65
        if (ArmCondition.LT) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveRange(/* … */);

    B12:
        if ((w20 & (1UL << 0)) == 0) goto B14;
        MusicPlayHistory.MusicPlayHistoryService.Save(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B17:
        UnresolvedCall();
        goto B32;

    B18:
        UnresolvedCall();
        goto B32;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogException(/* … */);
        return;

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AddPlayHistory(int musicId, string difficulty, bool autoSave = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        MusicPlayHistory.MusicPlayHistoryService.AddPlayHistory(/* … */);
        return;

    B4:
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B15;
        goto B9;
        goto B9;
        goto B9;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogException(/* … */);
        return;

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ClearHistory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        TailCall(Sekai.MusicPlayHistory.MusicPlayHistoryService.Save);

    B7:
        TailCall(Sekai.MusicPlayHistory.MusicPlayHistoryService.Save);

    B8:
        UnresolvedCall();
    }

    public MusicPlayHistoryData CreateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ValueTuple<IReadOnlyList<int>, IReadOnlyList<int>> GetFilteredMusicIds(int recentPlayedCount, int totalPlayedCount, int recentPlayedLotteryCount, int totalPlayedLotteryCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (ArmCondition.LE) goto B7;
        // cmp w19, #0
        if (ArmCondition.LE) goto B8;
        // cmp w22, #0
        if (ArmCondition.LE) goto B9;
        // cmp w21, #0
        if (ArmCondition.LE) goto B10;
        MusicPlayHistory.MusicPlayHistoryService.GetRecentPlayedMusicIds(/* … */);
        MusicPlayHistory.MusicPlayHistoryService.GetMostPlayedMusicIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MusicPlayHistory.MusicPlayHistoryService.AddMusicIdsWithExclusion(/* … */);
        MusicPlayHistory.MusicPlayHistoryService.AddMusicIdsWithExclusion(/* … */);
        MusicPlayHistory.MusicPlayHistoryService.AddMusicIdsWithExclusion(/* … */);
        MusicPlayHistory.MusicPlayHistoryService.AddMusicIdsWithExclusion(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public MusicDifficulty GetMostPlayedDifficulty()
    {
        // Generated implementations: 2, 108 bytes total.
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

    B2:
        if (x19 == 0) goto B26;
        if (w8 == 0) goto B43;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x20 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B27;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        return Result();

    B26:
        UnresolvedCall();
        goto B45;

    B27:
        UnresolvedCall();
        goto B45;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogException(/* … */);

    B43:
        return Result();

    B44:
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IReadOnlyList<int> GetMostPlayedMusicIds(int count)
    {
        // Generated implementations: 5, 604 bytes total.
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

    B2:
        // cmp w19, #0
        if (ArmCondition.LE) goto B32;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x20 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x20 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B55;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B54:
        UnresolvedCall();
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IReadOnlyList<int> GetRecentPlayedMusicIds(int count)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0
        if (ArmCondition.LE) goto B11;
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B26;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicPlayHistory.MusicPlayHistoryData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B16;
        if (ArmCondition.LE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveRange(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B28;

    B15:
        UnresolvedCall();
        goto B28;

    B16:
        UnresolvedCall();
        goto B28;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        if (x19 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Save()
    {
        MusicPlayHistory.MusicPlayHistoryService.CreateData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

}
