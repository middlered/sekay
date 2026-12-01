// Sekai.Core.Live.BaseSkillEffect
namespace Sekai.Core.Live;

class BaseSkillEffect
{
    public BaseSkillEffect()
    {
        TailCall(System.Object..ctor);
    }

    public virtual void Activate()
    {
        return;
    }

    public virtual float CalculateAdditiveScore(INote note, LiveScore score)
    {
        return Result();
    }

    public virtual ValueTuple<NoteResult, NoteResultDescription> CalculateJudgementResult(ValueTuple<NoteResult, NoteResultDescription> result)
    {
        return Result();
    }

    public virtual float CalculateRawScoreFactor(INote note, LiveScore score)
    {
        CallIndirect(x9);
        // fcmp s1, #0.0
        return Result();
    }

    public virtual float CalculateScoreFactor(INote note, LiveScore score)
    {
        return Result();
    }

    public virtual float GetRawScoreFactor(LiveScore score)
    {
        CallIndirect(x9);
        // fcmp s1, #0.0
        return Result();
    }

    public virtual float GetScoreFactor(LiveScore score)
    {
        return Result();
    }

    public bool get_IsEncore()
    {
        return Result();
    }

    public virtual bool get_IsInstant()
    {
        return Result();
    }

    public int get_Level()
    {
        return Result();
    }

    public float get_LifeTime()
    {
        return Result();
    }

    public int get_Order()
    {
        return Result();
    }

    public float get_ScoreFactorWeight()
    {
        return Result();
    }

    public int get_ScoreGroupIndex()
    {
        return Result();
    }

    public virtual SkillType get_Type()
    {
        return Result();
    }

    public void set_IsEncore(bool value)
    {
        return;
    }

    protected void set_Level(int value)
    {
        return;
    }

    protected void set_LifeTime(float value)
    {
        return;
    }

    protected void set_Order(int value)
    {
        return;
    }

    protected void set_ScoreFactorWeight(float value)
    {
        return;
    }

    public void set_ScoreGroupIndex(int value)
    {
        return;
    }

}
