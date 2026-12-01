// Sekai.SortDirectionButton
namespace Sekai;

class SortDirectionButton
{
    public SortDirectionButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void OnChangeOrder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private void UpdateIcon()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public SortDirectionButton.OrderType get_CurrentOrder()
    {
        return Result();
    }

    public bool get_IsIntractable()
    {
        return Result();
    }

    public void set_CurrentOrder(SortDirectionButton.OrderType value)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.SortDirectionButton.OnChangeOrder);
    }

    public void set_IsIntractable(bool value)
    {
        return;
    }

}
