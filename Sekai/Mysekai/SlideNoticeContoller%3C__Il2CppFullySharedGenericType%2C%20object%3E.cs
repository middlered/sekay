// Sekai.Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>
namespace Sekai.Mysekai;

class SlideNoticeContoller<__Il2CppFullySharedGenericType, object>
{
    public SlideNoticeContoller()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B2:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        goto B2;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B18;

    B12:
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B12;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Enqueue(V viewData, Action onEnd)
    {
        Mysekai.SlideNoticeContoller<__Il2CppFullySharedGenericType, object>.IsPlaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x23 == 0) goto B7;
        Mysekai.SlideNoticeDriver<__Il2CppFullySharedGenericType, object>.Enqueue(/* … */);
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void Initialize(int parallelCount, int maxQueueCount, GameObject cellPrefab, Transform objectRoot, SlideNoticeDefine.ActionType actionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if (x26 == 0) goto B6;
        // cmp x9, x8
        // cmp x9, x8
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B13;
        // cmp w22, #1
        if (ArmCondition.GE) goto B14;
        goto B41;

    B13:
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B41;

    B14:
        if (x24 == 0) goto B43;
        goto B17;

    B16:
        CP.LogUtility.LogError(/* … */);
        // cmp w8, w21
        if (ArmCondition.GE) goto B41;

    B17:
        _ = UnityEngine.Object.name;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B43;
        // cmp x9, x8
        if (ArmCondition.NE) goto B43;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B38;
        goto B39;

    B27:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B29:
        if (w8 == 0) goto B36;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B16;
        UnresolvedCall();
        goto B16;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B38:
        UnresolvedCall();

    B39:
        CallConstructor<Mysekai.SlideNoticeDriver<__Il2CppFullySharedGenericType, object>>(/* … */);
        if (x22 == 0) goto B43;
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.LT) goto B17;

    B41:
        // cmp x9, x8
        if (ArmCondition.NE) goto B44;
        return;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public bool IsPlaying()
    {
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B2:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = Mysekai.SlideNoticeDriver<__Il2CppFullySharedGenericType, object>.IsPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B2;

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B18;

    B11:
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B11;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshDriver(int index, V viewData)
    {
        if (x0 == 0) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.SlideNoticeDriver<__Il2CppFullySharedGenericType, object>.Setup(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public int get_EnqueueViewDataCount()
    {
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B3:
        if ((w9 & (1UL << 0)) == 0) goto B9;

    B4:
        if (x21 != 0) goto B20;
        goto B10;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B12:
        if ((w9 & (1UL << 0)) == 0) goto B23;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

}
