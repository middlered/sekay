// Sekai.RankLive.Matching.FixOpponentSoundController
namespace Sekai.RankLive.Matching;

class FixOpponentSoundController
{
    public FixOpponentSoundController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeBgm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B4;
        TailCall(Sekai.OutGameController.PlayBgm);

    B4:
        UnresolvedCall();
    }

    public void PlaySeOneShot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySE);

    B4:
        UnresolvedCall();
    }

}
