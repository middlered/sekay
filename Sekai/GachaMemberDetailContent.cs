// Sekai.GachaMemberDetailContent
namespace Sekai;

class GachaMemberDetailContent
{
    public GachaMemberDetailContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask OnSelect(MasterGachaDetail detail)
    {
        // Async MoveNext: 1268 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 2, 1280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 2004 bytes, 126 blocks, 48 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate<object> x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Generated implementations: 2, 2016 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Unload()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B16;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        TailCall(System.Array.Clear);

    B14:

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void set_ScrollRectVerticalNormalizedPosition(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition);

    B5:
        UnresolvedCall();
    }

    public void set_ScrollbarValue(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Scrollbar.set_value);

    B5:
        UnresolvedCall();
    }

}
