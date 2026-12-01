// Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishDifficultyToggle
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScorePublishDifficultyToggle
{
    public MusicScorePublishDifficultyToggle()
    {
        TailCall(Sekai.UI.CustomToggle..ctor);
    }

    public void ApplyRecommended(bool isRecommended)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetEnabled(bool isEnabled)
    {
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    public void Setup()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsMusicDifficultyLabel.Setup);

    B2:
        UnresolvedCall();
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

}
