// Sekai.PreciousGachaGiftItem
namespace Sekai;

class PreciousGachaGiftItem
{
    public PreciousGachaGiftItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(MasterResourceBox resourceBox, bool hasSelect, Action onClick)
    {
        // Generated implementations: 3, 636 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        System.String.op_Inequality(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (w9 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B24;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 != 0) goto B15;
        goto B24;

    B13:
        if (x0 == 0) goto B24;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B24;

    B15:
        UIPartsItemThumbnail.set_Interactable(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B24;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B24;
        TailCall(Unresolved);

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public bool get_IsCursor()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public void set_IsCursor(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
