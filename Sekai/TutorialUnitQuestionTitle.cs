// Sekai.TutorialUnitQuestionTitle
namespace Sekai;

class TutorialUnitQuestionTitle
{
    public TutorialUnitQuestionTitle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide(float duration)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(Sekai.ColorFader.Play);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        ColorFader.FindFadeTarget(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public void Play(string titleText, Action onFinished)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B12;

    B6:
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B12;
        ColorFader.Play(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B12:
        UnresolvedCall();
    }

    private IEnumerator PlayCore()
    {
        // Generated implementations: 6, 664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
