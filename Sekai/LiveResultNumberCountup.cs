// Sekai.LiveResultNumberCountup
namespace Sekai;

class LiveResultNumberCountup
{
    public LiveResultNumberCountup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public IEnumerator Countup(int start, int end, float sec, Action onFinished)
    {
        // Generated implementations: 6, 432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator DelayPlayNumberTween(float duration)
    {
        // Generated implementations: 6, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnFinishedCountup()
    {
        return;
    }

    public void Play(int num, bool skip, int beforeNum = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B13;
        if (x1 == 0) goto B5;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B35;
        FillNumber.SetNumber(/* … */);
        if (x1 == 0) goto B8;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B10:
        if (w8 == 0) goto B28;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B34;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B17:
        if (w20 != 0) goto B22;
        goto B34;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B20:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (w20 == 0) goto B34;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B26:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (w8 != 0) goto B11;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B29:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        TailCall(UnityEngine.Transform.set_localScale);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    private void PlayNumberTween()
    {
        return;
    }

    public void Setup(float duration, string seName = "SE_COUNTUP")
    {
        TailCall(Sekai.LiveResultNumberCountup.Setup);
    }

    public void Setup(string seName = "SE_COUNTUP")
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        FillNumber.Setup(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B5:
        if (w8 == 0) goto B14;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B7:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localScale);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w8 != 0) goto B6;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public float get_CountupSec()
    {
        return Result();
    }

    public float get_NumberTweenDelay()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_NumberTweenDuration()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_PlayDuration()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_CountupSec(float value)
    {
        return;
    }

}
