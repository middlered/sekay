// Sekai.LiveSettingData
namespace Sekai;

class LiveSettingData
{
    public LiveSettingData()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static float CalculateNoteShowRate(float optionValue)
    {
        return Result();
    }

    public float GetGuideAlpha()
    {
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public static string GetLiveModeTextKey(LiveSettingData.LiveModeType mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #4
        if (ArmCondition.HI) goto B4;
        return Result();

    B4:
        return Result();
    }

    public float GetNoteAlpha()
    {
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B2:
        return Result();
    }

    public static LiveSettingData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B9;

    B7:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;

    B8:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B8;

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static void SaveToStorage(LiveSettingData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (w8 == 0) goto B10;
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;

    B9:
        TailCall(Sekai.SUS.Converter.InvalidateLiveSettingCache);

    B10:
        UnresolvedCall();
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;

    B11:
        UnresolvedCall();
        TailCall(Sekai.SUS.Converter.InvalidateLiveSettingCache);
    }

    public void SetNoteShowRate(float optionValue)
    {
        return;
    }

    public float get_Brightness()
    {
        return Result();
    }

    public bool get_CustomRoomIsDisplayPlayerInfo()
    {
        return Result();
    }

    public int get_CustomRoomScoreSettingIndex()
    {
        return Result();
    }

    public int[] get_CustomRoomSelectedDifficulties()
    {
        return Result();
    }

    public int get_CustomRoomSelectedMusicType()
    {
        return Result();
    }

    public Nullable<int> get_CustomRoomTotalPowerLowerLimit()
    {
        return Result();
    }

    public Nullable<int> get_CustomRoomTotalPowerUpperLimit()
    {
        return Result();
    }

    public int get_FeverEffectTypeIndex()
    {
        return Result();
    }

    public float get_GuideAlpha()
    {
        return Result();
    }

    public bool get_HiddenSkillAndPraise()
    {
        return Result();
    }

    public bool get_IsFastLateFlick()
    {
        return Result();
    }

    public bool get_IsMirror()
    {
        return Result();
    }

    public float get_LaneTransparent()
    {
        return Result();
    }

    public LiveSettingData.LiveModeType get_LiveMode()
    {
        return Result();
    }

    public float get_NoteAlpha()
    {
        return Result();
    }

    public int get_NoteEffect()
    {
        return Result();
    }

    public int get_NoteSeIndex()
    {
        return Result();
    }

    public float get_NoteShowRate()
    {
        return Result();
    }

    public int get_NoteSkinIndex()
    {
        return Result();
    }

    public float get_NoteSpeed()
    {
        return Result();
    }

    public MVQualityType get_QualityType()
    {
        return Result();
    }

    public int get_ScoreSelectType()
    {
        return Result();
    }

    public bool get_ShowsRoomId()
    {
        return Result();
    }

    public float get_TimingAdjustData()
    {
        return Result();
    }

    public Nullable<int> get_TotalPowerLowerLimit()
    {
        return Result();
    }

    public Nullable<int> get_TotalPowerUpperLimit()
    {
        return Result();
    }

    public bool get_Use120FPS()
    {
        return Result();
    }

    public bool get_UseAllPerfectEffect()
    {
        return Result();
    }

    public bool get_UseCutIn()
    {
        return Result();
    }

    public bool get_UseSimultaneousPushingLine()
    {
        return Result();
    }

    public Nullable<bool> get_UseVSync()
    {
        return Result();
    }

    public bool get_UseVibration()
    {
        return Result();
    }

    public float get__noteShowRate()
    {
        return Result();
    }

    public void set_Brightness(float value)
    {
        return;
    }

    public void set_CustomRoomIsDisplayPlayerInfo(bool value)
    {
        return;
    }

    public void set_CustomRoomScoreSettingIndex(int value)
    {
        return;
    }

    public void set_CustomRoomSelectedDifficulties(int[] value)
    {
        TailCall(Unresolved);
    }

    public void set_CustomRoomSelectedMusicType(int value)
    {
        return;
    }

    public void set_CustomRoomTotalPowerLowerLimit(Nullable<int> value)
    {
        return;
    }

    public void set_CustomRoomTotalPowerUpperLimit(Nullable<int> value)
    {
        return;
    }

    public void set_FeverEffectTypeIndex(int value)
    {
        return;
    }

    public void set_GuideAlpha(float value)
    {
        return;
    }

    public void set_HiddenSkillAndPraise(bool value)
    {
        return;
    }

    public void set_IsFastLateFlick(bool value)
    {
        return;
    }

    public void set_IsMirror(bool value)
    {
        return;
    }

    public void set_LaneTransparent(float value)
    {
        return;
    }

    public void set_LiveMode(LiveSettingData.LiveModeType value)
    {
        return;
    }

    public void set_NoteAlpha(float value)
    {
        return;
    }

    public void set_NoteEffect(int value)
    {
        return;
    }

    public void set_NoteSeIndex(int value)
    {
        return;
    }

    public void set_NoteShowRate(float value)
    {
        return;
    }

    public void set_NoteSkinIndex(int value)
    {
        return;
    }

    public void set_NoteSpeed(float value)
    {
        return;
    }

    public void set_QualityType(MVQualityType value)
    {
        return;
    }

    public void set_ScoreSelectType(int value)
    {
        return;
    }

    public void set_ShowsRoomId(bool value)
    {
        return;
    }

    public void set_TimingAdjustData(float value)
    {
        return;
    }

    public void set_TotalPowerLowerLimit(Nullable<int> value)
    {
        return;
    }

    public void set_TotalPowerUpperLimit(Nullable<int> value)
    {
        return;
    }

    public void set_Use120FPS(bool value)
    {
        return;
    }

    public void set_UseAllPerfectEffect(bool value)
    {
        return;
    }

    public void set_UseCutIn(bool value)
    {
        return;
    }

    public void set_UseSimultaneousPushingLine(bool value)
    {
        return;
    }

    public void set_UseVSync(Nullable<bool> value)
    {
        return;
    }

    public void set_UseVibration(bool value)
    {
        return;
    }

    public void set__noteShowRate(float value)
    {
        return;
    }

}
