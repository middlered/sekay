// Sekai.AreaJewelElement
namespace Sekai;

class AreaJewelElement
{
    public AreaJewelElement()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private IEnumerator AddJewelAnimation(Vector2 targetPosition, Action onFinished)
    {
        // Generated implementations: 6, 724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private float GetContentWidth()
    {
        return Result();
    }

    public void PlayAddJewelAnimation(Vector2 targetPosition, Action onFinished)
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.AreaExpElementBase.CloseExp);

    B4:
        UnresolvedCall();
    }

    private IEnumerator PlayCore(Action onFinished)
    {
        // Generated implementations: 7, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(int num, Vector3 startPosition, RectTransform targetRectTransform, MonoBehaviour executor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w21, #1
        if (ArmCondition.LT) goto B25;
        AreaExpElementBase.SetupExp(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B21;
        goto B18;

    B25:
        AreaExpElementBase.CloseExpForce(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;

    B21:
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void Show(Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
        UnresolvedCall();
    }

}
