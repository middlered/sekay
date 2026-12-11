// Sekai.UITextTypingPlayer
namespace Sekai;

class UITextTypingPlayer
{
    public UITextTypingPlayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AttachTarget()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void Awake()
    {
        UITextTypingPlayer.AttachTarget(/* … */);
        return;
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void Play(MonoBehaviour executor, string text, Action onFinished)
    {
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
        UnresolvedCall();
    }

    public void Play(string text, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B8:
        UnresolvedCall();
    }

    public IEnumerator PlayCore(string text, Action onFinished)
    {
        // Generated implementations: 6, 856 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UITextTypingPlayer.State get_CurrentState()
    {
        return Result();
    }

    public CustomTextMesh get_CustomText()
    {
        return Result();
    }

    public float get_Interval()
    {
        return Result();
    }

    public float get_StartDelay()
    {
        return Result();
    }

    public int get_WordStepCount()
    {
        return Result();
    }

    private void set_CurrentState(UITextTypingPlayer.State value)
    {
        return;
    }

    public void set_Interval(float value)
    {
        return;
    }

    public void set_StartDelay(float value)
    {
        return;
    }

    public void set_WordStepCount(int value)
    {
        return;
    }

}
