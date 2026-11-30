// Sekai.Mysekai.SlideNoticeDriver<__Il2CppFullySharedGenericType, object>
namespace Sekai.Mysekai;

class SlideNoticeDriver<__Il2CppFullySharedGenericType, object>
{
    public SlideNoticeDriver(int index, int maxQueueCount, T cell, RectTransform rectTransform, SlideNoticeDefine.ActionType actionType)
    {
        if (w9 != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp w23, #1
        if (ArmCondition.EQ) goto B6;
        if (w23 != 0) goto B9;
        if (x22 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;
        goto B8;

    B6:
        if (x22 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        return;

    B2:
        UnresolvedCall();
    }

    public void Enqueue(V viewData, Action onEnd, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if (x23 != 0) goto B9;
        goto B14;

    B8:
        UnresolvedCall();
        if (x23 == 0) goto B14;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B15;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        return;

    B16:
        CallIndirect(x8);
        if (w0 != 0) goto B14;
        goto B15;

    B18:
        UnresolvedCall();
    }

    private UniTask Play(V viewData, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayQueue(Action onEnd, CancellationToken ct)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(V viewData)
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public int get_DataQueueCount()
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public Queue<V> get_Datas()
    {
        UnresolvedCall();
        return Result();
    }

    public bool get_IsPlaying()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B11;
        if (x19 == 0) goto B12;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B14;

    B11:
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B12:
        return Result();

    B13:

    B14:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();
    }

}
