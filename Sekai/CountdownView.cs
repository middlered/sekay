// Sekai.CountdownView
namespace Sekai;

class CountdownView
{
    public CountdownView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerator Countdown()
    {
        // Generated implementations: 6, 536 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void Reset()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.childCount;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B13;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        // cmp w21, w8
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        // cmp w21, w9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 != 0) goto B5;

    B13:
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void StartCountdown()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B2:
        if (x8 == 0) goto B7;

    B4:
        // cmp x21, x9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void StopCountdown()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B2:
        if (x8 == 0) goto B7;

    B4:
        // cmp x20, x9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

}
