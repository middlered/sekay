// Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager
namespace Sekai.MusicScoreMaker.Ingame.Utilities;

class MusicScoreMakerSettingsManager
{
    static MusicScoreMakerSettingsManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.LoadSettingData);
    }

    public static long CalcStartMusicTimeMs(FreeLiveBootData data, long fillerSec)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;
        goto B42;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x20 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (w8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B16:
        if (w8 == 0) goto B36;

    B17:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        // cmp x0, #1
        if (ArmCondition.LT) goto B37;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(/* … */);
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 == 0) goto B39;
        if (x8 != 0) goto B40;
        goto B42;

    B25:
        if (w8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B27:
        if (w8 == 0) goto B32;

    B28:
        if (x8 != 0) goto B33;
        goto B42;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B32:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B33:
        goto B41;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B36:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        // cmp x0, #1
        if (ArmCondition.GE) goto B18;

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B39:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B40:

    B41:
        return Result();

    B42:
        UnresolvedCall();
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.LoadSettingData);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.LoadSettingData);
    }

    public static long GetFocusTicksMs(MusicScoreInfo[] musicScoreInfoArray)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        // cmp x0, #1
        if (ArmCondition.LT) goto B8;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(/* … */);
        // fcmp s0, s1
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        // cmp x0, #1
        if (ArmCondition.GE) goto B3;

    B8:
        return Result();
    }

    private static void LoadSettingData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnresolvedCall();
        if (x9 == 0) goto B10;
        return;

    B8:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerSettingData>(/* … */);
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        goto B6;

    B10:
        UnresolvedCall();
    }

    public static void ResetSettingData()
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Delete<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.LoadSettingData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ScoreDisplayScaleChangedEvent>(/* … */);
        if (x20 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ToolWindowChildScaleChangedEvent>(/* … */);
        if (x20 == 0) goto B10;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B10:
        UnresolvedCall();
    }

    public static void SaveSettingData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        if (x9 == 0) goto B15;
        // cmp w10, w11
        if (ArmCondition.NE) goto B9;
        return;

    B9:
        if (w10 != 0) goto B11;
        UnresolvedCall();
        if (x9 == 0) goto B15;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.EnableInvalidPlacementCheckChangedEvent>(/* … */);
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        if (x19 == 0) goto B15;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B15:
        UnresolvedCall();
    }

    public static void SetTestPlayLiveModeType(LiveSettingData.LiveModeType liveModeType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool TryGetTestPlayLiveModeType(out LiveSettingData.LiveModeType liveModeType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_AreaSelectPartialOverlap()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_AutoPlayEnabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_AutoSaveEnabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int get_AutoSaveInterval()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_DrawSmallerTickToBack()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_EnableInvalidPlacementCheck()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_EnableSwipeScroll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int get_LayoutPatternCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static int get_MaxClipboardCacheCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_NoteEdgeWidth()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_NoteYScaleEndThreshold()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_NoteYScaleMin()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_NoteYScaleStartThreshold()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_PlayMusicSEEnabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_ScoreDisplayScaleHorizontal()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_ScoreDisplayScaleVertical()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int get_SelectedLayoutPatternIndexLandscape()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int get_SelectedLayoutPatternIndexPortrait()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_SetStartMusicTimeMsEnabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_ShowBarLines()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_ShowBeatLines()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_ShowFocusTicksRate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static bool get_ShowQuantizeLines()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int get_TestPlayStartOffsetMs()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_TicksPerScrollStep()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_ToolWindowChildScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int get_UndoStackLimit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_ZoomTimelineScaleMax()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_ZoomTimelineScaleMin()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static float get_ZoomTimelineStep()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_AreaSelectPartialOverlap(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_AutoPlayEnabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_AutoSaveEnabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_AutoSaveInterval(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_DrawSmallerTickToBack(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_EnableInvalidPlacementCheck(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_EnableSwipeScroll(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_LayoutPatternCount(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_MaxClipboardCacheCount(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_NoteEdgeWidth(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        // fcmp s8, s0
        // fcmp s8, s1
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_NoteYScaleEndThreshold(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        // fcmp s8, s0
        // fcmp s8, s1
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_NoteYScaleMin(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        // fcmp s8, s0
        // fcmp s8, s1
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_NoteYScaleStartThreshold(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        // fcmp s8, s0
        // fcmp s8, s1
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_PlayMusicSEEnabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ScoreDisplayScaleHorizontal(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        // fcmp s0, s8
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ScoreDisplayScaleChangedEvent>(/* … */);
        if (x20 == 0) goto B13;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B13:
        UnresolvedCall();
    }

    public static void set_ScoreDisplayScaleVertical(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        // fcmp s0, s8
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ScoreDisplayScaleChangedEvent>(/* … */);
        if (x20 == 0) goto B13;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.UpdateMusicScoreEvent>(/* … */);
        if (x20 == 0) goto B13;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B13:
        UnresolvedCall();
    }

    public static void set_SelectedLayoutPatternIndexLandscape(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_SelectedLayoutPatternIndexPortrait(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_SetStartMusicTimeMsEnabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ShowBarLines(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ShowBeatLines(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ShowFocusTicksRate(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ShowQuantizeLines(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_TestPlayStartOffsetMs(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_TicksPerScrollStep(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ToolWindowChildScale(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B6:
        // fcmp s0, s8
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.ToolWindowChildScaleChangedEvent>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B12:
        UnresolvedCall();
    }

    public static void set_UndoStackLimit(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ZoomTimelineScaleMax(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ZoomTimelineScaleMin(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void set_ZoomTimelineStep(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
