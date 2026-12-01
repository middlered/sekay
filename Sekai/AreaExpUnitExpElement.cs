// Sekai.AreaExpUnitExpElement
namespace Sekai;

class AreaExpUnitExpElement
{
    public AreaExpUnitExpElement()
    {
        TailCall(Sekai.AreaExpElementBase..ctor);
    }

    private IEnumerator AddExpAnimation(Vector2 targetPosition, Action onFinished)
    {
        // Generated implementations: 6, 700 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayAddExpAnimation(Vector2 targetPosition, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void Setup(int characterId, int exp, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UIPartsCharacterIcon.Setup(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B20;
        AreaExpElementBase.SetupExp(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B18;
        goto B12;

    B20:
        AreaExpElementBase.CloseExpForce(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;

    B18:
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B12;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void Show()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B4:
        UnresolvedCall();
    }

}
