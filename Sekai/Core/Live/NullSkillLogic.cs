// Sekai.Core.Live.NullSkillLogic
namespace Sekai.Core.Live;

class NullSkillLogic
{
    public NullSkillLogic()
    {
        TailCall(Sekai.Core.Live.SkillLogic..ctor);
    }

    protected override void ActivateSkill(BaseSkillEffect skillEffect, float time, int skillGroupId)
    {
        return;
    }

    protected override void ActivateSkillData(EventBase eventInfo, LiveScore score)
    {
        return;
    }

    public override float AddScore(INote note, LiveScore score)
    {
        return Result();
    }

    public override void ExcuteEvent(EventBase eventInfo, LiveScore score)
    {
        return;
    }

    public override float ScoreFactor(INote note, LiveScore score)
    {
        return Result();
    }

    public override void Setup(LiveBootDataBase bootData, LiveViewBase[] liveViews, EventBase[] eventArray)
    {
        return;
    }

    public override void Update(MusicScoreInfo currentFrameInfo)
    {
        return;
    }

    public override ValueTuple<NoteResult, NoteResultDescription> UpdateResult(ValueTuple<NoteResult, NoteResultDescription> result)
    {
        return Result();
    }

}
