// Sekai.Core.Live.TutorialScoreLogic
namespace Sekai.Core.Live;

class TutorialScoreLogic
{
    public TutorialScoreLogic(LiveBundleBuildData data)
    {
        TailCall(Sekai.Core.Live.ScoreLogic..ctor);
    }

    public override void Damage(INote noteInfo)
    {
        return;
    }

}
