// Sekai.UI.PageCarousel
namespace Sekai.UI;

class PageCarousel
{
    public PageCarousel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeCell(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B14;
        // cmp w8, w19
        if (ArmCondition.LE) goto B3;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.localPosition;
        if (x21 == 0) goto B14;
        UnityEngine.Transform.set_localPosition(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void Clear()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Destroy(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B24;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B24;
        UnityEngine.Transform.SetParent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 == 0) goto B24;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x20 == 0) goto B24;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B23;
        TailCall(System.Array.Clear);

    B22:

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private void Create(int itemCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (ArmCondition.LT) goto B10;

    B4:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnityEngine.GameObject.SetActive(/* … */);
        if (ArmCondition.NE) goto B4;

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    public void Setup(PageChanger pageChanger)
    {
        UnresolvedCall();
        UI.PageCarousel.Clear(/* … */);
        if (x20 == 0) goto B2;
        TailCall(Sekai.UI.PageCarousel.Create);

    B2:
        UnresolvedCall();
    }

    public void Setup(int itemCount, int defaultIndex)
    {
        UnresolvedCall();
        UI.PageCarousel.Clear(/* … */);
        UI.PageCarousel.Create(/* … */);
        TailCall(Sekai.UI.PageCarousel.ChangeCell);
    }

}
