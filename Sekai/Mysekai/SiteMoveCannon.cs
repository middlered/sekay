// Sekai.Mysekai.SiteMoveCannon
namespace Sekai.Mysekai;

class SiteMoveCannon
{
    public SiteMoveCannon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B4:
        UnresolvedCall();
    }

    private void Initialize()
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B4:
        UnresolvedCall();
    }

    public void PlayAnimation(SiteMoveCannon.CannonAnimation animation)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B15;
        if (w20 != 0) goto B19;
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.Animator.Play);

    B15:
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void PlayEffect()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.ParticleSystem.Play);

    B2:
        UnresolvedCall();
    }

}
