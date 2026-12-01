// Sekai.MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker.BootArg
namespace Sekai.MusicScoreMaker.Ingame.Presenters;

class ScreenLayerMusicScoreMaker.BootArg
{
    public BootArg()
    {
        TailCall(Sekai.ScreenLayer.BootArgBase..ctor);
    }

    public float get_CurrentMusicScoreScale()
    {
        return Result();
    }

    public Action<Action, Action> get_FinishTransitionCallback()
    {
        return Result();
    }

    public long get_FocusTicks()
    {
        return Result();
    }

    public MenuScreenType get_FromScreenType()
    {
        return Result();
    }

    public string get_FullComboDataHash()
    {
        return Result();
    }

    public bool get_IsAllNotesIncludedInTestPlay()
    {
        return Result();
    }

    public bool get_IsFromFullComboCheck()
    {
        return Result();
    }

    public bool get_IsReturnFromTestPlay()
    {
        return Result();
    }

    public string get_LastAutoSavedDataHash()
    {
        return Result();
    }

    public string get_LastSavedDataHash()
    {
        return Result();
    }

    public UserCustomMusicScoreDraft get_LastSavedDraft()
    {
        return Result();
    }

    public int get_LastSavedDraftSlotNo()
    {
        return Result();
    }

    public string get_MusicScoreDataHashAtTestPlay()
    {
        return Result();
    }

    public int get_QuantizeDivision()
    {
        return Result();
    }

    public bool get_ShouldProceedToPublish()
    {
        return Result();
    }

    public void set_CurrentMusicScoreScale(float value)
    {
        return;
    }

    public void set_FinishTransitionCallback(Action<Action, Action> value)
    {
        TailCall(Unresolved);
    }

    public void set_FocusTicks(long value)
    {
        return;
    }

    public void set_FromScreenType(MenuScreenType value)
    {
        return;
    }

    public void set_FullComboDataHash(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsAllNotesIncludedInTestPlay(bool value)
    {
        return;
    }

    public void set_IsFromFullComboCheck(bool value)
    {
        return;
    }

    public void set_IsReturnFromTestPlay(bool value)
    {
        return;
    }

    public void set_LastAutoSavedDataHash(string value)
    {
        TailCall(Unresolved);
    }

    public void set_LastSavedDataHash(string value)
    {
        TailCall(Unresolved);
    }

    public void set_LastSavedDraft(UserCustomMusicScoreDraft value)
    {
        TailCall(Unresolved);
    }

    public void set_LastSavedDraftSlotNo(int value)
    {
        return;
    }

    public void set_MusicScoreDataHashAtTestPlay(string value)
    {
        TailCall(Unresolved);
    }

    public void set_QuantizeDivision(int value)
    {
        return;
    }

    public void set_ShouldProceedToPublish(bool value)
    {
        return;
    }

}
