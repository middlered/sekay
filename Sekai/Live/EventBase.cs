// Sekai.Live.EventBase
namespace Sekai.Live;

class EventBase
{
    public EventBase(MusicScoreInfo info)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void ResetEvent()
    {
        return;
    }

    public virtual void Update(MusicScoreInfo currentFrameInfo, Action<EventBase> resultCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B5;

    B4:
        return;

    B5:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public MusicScoreInfo get_MusicScoreInfo()
    {
        return Result();
    }

    public float get_OffsetJudgeTime()
    {
        return Result();
    }

    public EventState get_State()
    {
        return Result();
    }

    protected void set_MusicScoreInfo(MusicScoreInfo value)
    {
        return;
    }

    protected void set_OffsetJudgeTime(float value)
    {
        return;
    }

    protected void set_State(EventState value)
    {
        return;
    }

}
