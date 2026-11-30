// Sekai.EventLiveResult.EventResultCountup
namespace Sekai.EventLiveResult;

class EventResultCountup
{
    public EventResultCountup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnFinishedCountup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.StopSE);

    B4:
        UnresolvedCall();
    }

    public void Play(int num, bool skip, float countupSec, int beforeNum = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopAllCoroutines(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.StopSE);

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PlaySE(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        UI.NumberViewBase.Countup(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void UpdateNumber(int num)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public NumberViewBase get_NumberViewBase()
    {
        return Result();
    }

}
