// Sekai.RankLive.NumberView
namespace Sekai.RankLive;

class NumberView
{
    public NumberView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetColor(Color color, bool needOverrideDefaultColor = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w20 != 0) goto B15;

    B2:
        if (x0 == 0) goto B16;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w20 == 0) goto B2;

    B15:
        if (x0 != 0) goto B3;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        return;

    B5:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.RankLive.NumberView.Setup);
    }

    public void UpdateNumber(int number, Vector2[] manualTextureSizes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;
        goto B5;

    B40:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B37;

    B5:
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        CallIndirect(x9);
        if (w21 == 0) goto B28;
        if (w22 != 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B43;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B28;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        CallIndirect(x9);
        goto B28;

    B22:
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x23 == 0) goto B50;
        CallIndirect(x9);
        goto B28;

    B43:
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);

    B28:
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B50;
        AtlasImage.set_SpriteName(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x19 == 0) goto B50;
        // cmp w28, w8
        if (ArmCondition.HS) goto B38;
        if (x0 != 0) goto B40;

    B50:
        UnresolvedCall();

    B37:
        return;

    B38:
        UnresolvedCall();
    }

}
