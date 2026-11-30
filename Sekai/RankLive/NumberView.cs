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
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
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

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B37;

    B5:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        CallIndirect(x9);
        if (w21 == 0) goto B28;
        if (w22 != 0) goto B28;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B28;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        goto B27;

    B18:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B28;

    B22:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x23 == 0) goto B38;

    B27:
        CallIndirect(x9);

    B28:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B38;
        AtlasImage.set_SpriteName(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x19 == 0) goto B38;
        // cmp w26, w8
        if (ArmCondition.HS) goto B39;
        if (x0 == 0) goto B38;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        goto B4;

    B37:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

}
