// Sekai.SoloLiveScoreSummarySEPlayer
namespace Sekai;

class SoloLiveScoreSummarySEPlayer
{
    public SoloLiveScoreSummarySEPlayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(bool isLiveClear)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp w20, #0
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void PlayResultSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

}
