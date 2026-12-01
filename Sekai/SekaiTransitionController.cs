// Sekai.SekaiTransitionController
namespace Sekai;

class SekaiTransitionController
{
    public SekaiTransitionController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void FadeIn(float duration, Action onFinished)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.ColorFader.Play);

    B7:
        UnresolvedCall();
    }

    public void FadeInSimple(float duration, Action onFinished)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(Sekai.ColorFader.Play);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void FadeOut(float duration, bool enablePlayMark, Action onFinished)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B21;
        ColorFader.Set(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B21;
        ColorFader.Play(/* … */);
        if (w9 == 0) goto B24;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B9:
        if (x0 != 0) goto B13;
        goto B21;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B12:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B13:
        SekaiAreaTransitionPlayMark.Setup(/* … */);
        if (w20 == 0) goto B16;
        if (x0 == 0) goto B21;
        goto B18;

    B16:
        if (x0 == 0) goto B21;

    B18:
        SekaiAreaTransitionPlayMark.Play(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.ParticleSystem.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B21:
        UnresolvedCall();
    }

    public void FadeOutSimple(float duration, Action onFinished)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B10;
        ColorFader.Set(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ColorFader.Play(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.ParticleSystem.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B10:
        UnresolvedCall();
    }

    private void OnPlayMarkFinished()
    {
        TailCall(Unresolved);
    }

}
