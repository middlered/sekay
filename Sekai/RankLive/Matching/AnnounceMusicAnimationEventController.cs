// Sekai.RankLive.Matching.AnnounceMusicAnimationEventController
namespace Sekai.RankLive.Matching;

class AnnounceMusicAnimationEventController
{
    public AnnounceMusicAnimationEventController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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

    public void ShowMusicInformation()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

}
