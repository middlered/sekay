// Sekai.StoryUtility
namespace Sekai;

class StoryUtility
{
    public static void ChangeStorySelectScreen(MasterUnitStoryChapter unitStoryChapter, MasterUnitStoryEpisodeGroup unitStoryEpisodeGroup)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<ScreenLayerStorySelect.BootData>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.GetLayerComponent<object>);

    B9:
        UnresolvedCall();
    }

    public static bool CheckUnreadUnitStory()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        UserDataManager.CheckUnreadUnitStory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterUnitStoryMap(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B6;
        goto B33;

    B6:
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B35;
        // cmp x24, x8
        if (ArmCondition.GE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B36;
        // cmp x24, x9
        if (ArmCondition.HS) goto B38;
        StoryUtility.HasNewEpisodeIn(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        return Result();

    B34:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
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
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetKeyStoryLabelName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.HI) goto B5;
        TailJumpIndirect(x10);
        return Result();

    B5:
        return Result();
        return Result();
        return Result();
        return Result();
        return Result();
    }

    public static bool HasNewEpisodeIn(MasterUnitStoryChapter chapter)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;

    B6:
        // cmp x27, x9
        if (ArmCondition.GE) goto B10;
        StoryUtility.IsNew(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x8 != 0) goto B6;

    B9:
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B9;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B32;
        _ = UserEpisodeStatus.Status;
        // cmp w0, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterUnitStoryEpisode(/* … */);
        if (x0 == 0) goto B34;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        MasterUnitStoryChapter.GetUnitStoryEpisodeGroupId(/* … */);
        if (x22 == 0) goto B38;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B35;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B29:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B31;

    B30:

    B31:
        return Result();

    B32:
        UnresolvedCall();
        goto B39;

    B33:
        UnresolvedCall();
        goto B39;

    B34:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B59;
        goto B31;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsLimitedTimeReleaseEpisode(IMasterStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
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
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B18:
        UnresolvedCall();
    }

    public static bool IsLimitedTimeReleaseEpisode(MasterUnitStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B5:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B6:
        UnresolvedCall();
    }

    public static bool IsNew(MasterUnitStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        ReleaseConditionUtility.IsClear(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x19 != 0) goto B11;
        goto B29;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B29;
        if (w8 == 0) goto B22;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B11:
        if (x20 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B29;
        _ = UserEpisodeStatus.Status;
        // cmp w0, #3
        if (ArmCondition.NE) goto B17;

    B16:
        return Result();

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B25;

    B20:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        goto B28;

    B22:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B23:
        return Result();

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B25:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B26:
        if (x0 == 0) goto B29;
        _ = UserEpisodeStatus.Status;
        if (w0 == 0) goto B16;

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

}
