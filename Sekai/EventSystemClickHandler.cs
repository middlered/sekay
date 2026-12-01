// Sekai.EventSystemClickHandler
namespace Sekai;

class EventSystemClickHandler
{
    public EventSystemClickHandler()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w1 & (1UL << 0)) != 0) goto B2;
        _ = UnityEngine.Time.realtimeSinceStartup;

    B2:
        return;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B13;

    B3:
        return;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B12;

    B6:
        TailCall(UnityEngine.Events.UnityEvent.Invoke);

    B7:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.GT) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    public UnityEvent get_OnClickEvent()
    {
        return Result();
    }

}
