// Sekai.MasterIngameJudgeFrame
namespace Sekai;

class MasterIngameJudgeFrame
{
    public MasterIngameJudgeFrame()
    {
        TailCall(System.Object..ctor);
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = System.Globalization.CultureInfo.CurrentCulture;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = System.Globalization.CultureInfo.CurrentCulture;
        if (x0 == 0) goto B8;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        System.Globalization.TextInfo.ToTitleCase(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public float get_BadAfterJudgeTime()
    {
        return Result();
    }

    public float get_BadBeforeJudgeTime()
    {
        return Result();
    }

    public float get_GoodAfterJudgeTime()
    {
        return Result();
    }

    public float get_GoodBeforeJudgeTime()
    {
        return Result();
    }

    public float get_GreatAfterJudgeTime()
    {
        return Result();
    }

    public float get_GreatBeforeJudgeTime()
    {
        return Result();
    }

    public JudgeFrameType get_NoteType()
    {
        return Result();
    }

    public float get_PerfectAfterJudgeTime()
    {
        return Result();
    }

    public float get_PerfectBeforeJudgeTime()
    {
        return Result();
    }

    private void set_BadAfterJudgeTime(float value)
    {
        return;
    }

    private void set_BadBeforeJudgeTime(float value)
    {
        return;
    }

    private void set_GoodAfterJudgeTime(float value)
    {
        return;
    }

    private void set_GoodBeforeJudgeTime(float value)
    {
        return;
    }

    private void set_GreatAfterJudgeTime(float value)
    {
        return;
    }

    private void set_GreatBeforeJudgeTime(float value)
    {
        return;
    }

    private void set_NoteType(JudgeFrameType value)
    {
        return;
    }

    private void set_PerfectAfterJudgeTime(float value)
    {
        return;
    }

    private void set_PerfectBeforeJudgeTime(float value)
    {
        return;
    }

}
