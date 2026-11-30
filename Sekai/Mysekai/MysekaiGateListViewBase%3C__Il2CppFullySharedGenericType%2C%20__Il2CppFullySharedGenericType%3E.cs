// Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
namespace Sekai.Mysekai;

class MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
{
    protected MysekaiGateListViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    private void PlayListViewAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateListViewBase.<>c__DisplayClass11_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B9:
        if (x22 != 0) goto B23;
        goto B14;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B23;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B52;
        if (w8 == 0) goto B53;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w8 == 0) goto B50;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (x22 != 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B55;
        if (w8 == 0) goto B56;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B58;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;
        goto B41;

    B40:
        Cysharp.Threading.Tasks.UniTask.Void(/* … */);
        // cmp x24, x8
        if (ArmCondition.GE) goto B48;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiGateListViewBase.<>c__DisplayClass11_1<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B58;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.HS) goto B59;
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();
        goto B40;

    B48:
        return;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
    }

    public void Setup(T[] listCellDataArray)
    {
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B6:
        Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SetupListView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B12:
        UnresolvedCall();
    }

    private void SetupCell(int dataIndex, int itemIndex, GameObject obj)
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        // cmp w9, w19
        if (ArmCondition.LS) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 31)) != 0) goto B9;

    B9:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void SetupEmpty(bool isEmpty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B6:
        UnresolvedCall();
    }

    private void SetupListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B7:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.PlayListViewAnimation);

    B4:
        UnresolvedCall();
    }

}
