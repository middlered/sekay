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
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B54:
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
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B55:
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
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetKeyStoryLabelName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w19, #3
        if (ArmCondition.LE) goto B15;
        // cmp w19, #4
        if (ArmCondition.EQ) goto B18;
        // cmp w19, #5
        if (ArmCondition.EQ) goto B19;
        // cmp w19, #6
        if (ArmCondition.NE) goto B22;
        goto B21;

    B15:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w19, #3
        if (ArmCondition.NE) goto B22;
        goto B21;

    B18:
        goto B21;

    B19:
        goto B21;

    B20:

    B21:

    B22:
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
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B61:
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
        if (x19 == 0) goto B16;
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
        goto B38;

    B14:

    B38:
        CallIndirect(x8);
        if (w8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B40:
        if (w8 == 0) goto B48;

    B41:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B44;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        return Result();

    B44:
        // cmp x21, x20
        if (ArmCondition.GE) goto B50;
        return Result();

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B48:
        UnresolvedCall();
        goto B41;

    B49:
        // cmp x8, x21
        return Result();

    B50:
        // cmp x8, x21
        return Result();

    B16:
        UnresolvedCall();
    }

    public static bool IsLimitedTimeReleaseEpisode(MasterUnitStoryEpisode episode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B25:
        if (w8 == 0) goto B33;

    B26:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B29;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        return Result();

    B29:
        // cmp x19, x20
        if (ArmCondition.GE) goto B35;
        return Result();

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B33:
        UnresolvedCall();
        goto B26;

    B34:
        // cmp x8, x19
        return Result();

    B35:
        // cmp x8, x19
        return Result();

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
        if ((w0 & (1UL << 0)) != 0) goto B8;
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (x19 == 0) goto B29;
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
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x0 == 0) goto B29;
        _ = UserEpisodeStatus.Status;
        if (w0 == 0) goto B16;

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

}
