// Sekai.MusicScoreMaker.Ingame.Views.SelectedObjectEditUIView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class SelectedObjectEditUIView
{
    public SelectedObjectEditUIView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustPositionToFitScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B38;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B38;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x0 == 0) goto B39;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        MusicScoreMaker.Ingame.Views.SelectedObjectEditUIView.CheckPositionFitsInScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;
        if (x0 == 0) goto B39;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B40;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (x8 == 0) goto B39;
        // cmp w9, #2
        if (ArmCondition.LS) goto B40;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (x0 == 0) goto B39;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s9, s2
        if (ArmCondition.LE) goto B24;
        // fcmp s8, #0.0
        if (ArmCondition.NE) goto B26;
        goto B38;

    B24:
        // fcmp s8, s0
        if (ArmCondition.PL) goto B38;
        // fcmp s8, #0.0
        if (ArmCondition.EQ) goto B38;

    B26:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B29;
        // cmp x9, x8
        goto B30;

    B29:

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;
        if (x0 == 0) goto B39;
        UnityEngine.Transform.TransformVector(/* … */);
        if (x20 == 0) goto B39;
        UnityEngine.Transform.InverseTransformVector(/* … */);
        if (x20 == 0) goto B39;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B39;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B4:
        if (w8 == 0) goto B14;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B6:
        if (w8 == 0) goto B17;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B8:
        if (w9 == 0) goto B20;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B23;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x20 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B15:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerDownEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnDragEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerUpEvent>(/* … */);
        if (x20 == 0) goto B24;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.AddListener(/* … */);
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B18:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerDownEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnDragEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerUpEvent>(/* … */);
        if (x20 == 0) goto B24;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.AddListener(/* … */);
        if (w9 != 0) goto B9;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B21:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnClickEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerDownEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnDragEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerUpEvent>(/* … */);
        if (x20 == 0) goto B24;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.AddListener(/* … */);

    B23:
        MusicScoreMaker.Ingame.Views.SelectedObjectEditUIView.SetupEventDispatcher(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private bool CheckPositionFitsInScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x0 == 0) goto B19;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x8 == 0) goto B19;
        if (w9 == 0) goto B20;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (x8 == 0) goto B19;
        // cmp w9, #2
        if (ArmCondition.LS) goto B20;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s9, s0
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public static bool IsExpandInputDragging()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B5:
        if (w8 == 0) goto B15;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedObjectEditUIView.RemoveEventDispatcher);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);
        if (w8 != 0) goto B6;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B16:
        if (x0 == 0) goto B18;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.SelectedObjectEditUIView.RemoveEventDispatcher);

    B18:
        UnresolvedCall();
    }

    private void OnLeftExpandInputDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void OnLeftExpandInputPointerDown(PointerEventData eventData)
    {
        if (x1 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void OnLeftExpandInputPointerUp(PointerEventData eventData, bool isLongPress, bool isDragging)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w9 & (1UL << 0)) == 0) goto B5;

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent>(/* … */);
        if (x23 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent>(/* … */);
        if (x23 == 0) goto B8;

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private void OnMoveInputClick(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B15;

    B14:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B15:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x20 == 0) goto B11;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnMoveInputDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w9, #1
        if (ArmCondition.EQ) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x21 == 0) goto B12;
        goto B10;

    B6:
        // cmn w9, #1
        if (ArmCondition.EQ) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnEventPreviewDragEvent>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x21 == 0) goto B12;

    B10:
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnMoveInputPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B21;

    B20:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B21:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreMakerData(/* … */);
        if (x0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.GE) goto B10;

    B8:
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return;

    B11:
        if (x8 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.LT) goto B14;
        goto B17;

    B14:
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return;
    }

    private void OnMoveInputPointerUp(PointerEventData eventData, bool isLongPress, bool isDragging)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w9, #1
        if (ArmCondition.EQ) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent>(/* … */);
        if (x24 == 0) goto B12;
        UnresolvedCall();
        if (x23 == 0) goto B12;
        goto B10;

    B6:
        // cmn w9, #1
        if (ArmCondition.EQ) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnEventPreviewPointerUpEvent>(/* … */);
        if (x24 == 0) goto B12;
        UnresolvedCall();
        if (x23 == 0) goto B12;

    B10:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnRightExpandInputDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnExpandInputDragEvent>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void OnRightExpandInputPointerDown(PointerEventData eventData)
    {
        if (x1 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void OnRightExpandInputPointerUp(PointerEventData eventData, bool isLongPress, bool isDragging)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w9 & (1UL << 0)) == 0) goto B5;

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent>(/* … */);
        if (x23 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnExpandInputPointerUpEvent>(/* … */);
        if (x23 == 0) goto B8;

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private void RemoveEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B4:
        UnresolvedCall();
    }

    public void SetSelectedTargetOperation(SelectedTargetOperation operation)
    {
        TailCall(Unresolved);
    }

    private void SetupEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B4:
        UnresolvedCall();
    }

    private void Show(ShowSelectedObjectEditUIViewEvent eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B33;

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        goto B50;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B25;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B17:
        if (x0 == 0) goto B59;
        _ = UnityEngine.Transform.parent;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B59;
        UnityEngine.Transform.TransformPoint(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B51;
        // cmp x9, x8
        goto B52;

    B25:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B59;

    B26:

    B27:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B59;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Views.DispatcherEventBaseButton.SetActive(/* … */);
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Views.DispatcherEventBaseButton.SetActive(/* … */);
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Views.DispatcherEventBaseButton.SetActive(/* … */);
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Views.DispatcherEventBaseButton.SetActive(/* … */);
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Views.DispatcherEventBaseButton.SetActive(/* … */);
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Views.DispatcherEventBaseButton.SetActive(/* … */);
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.SetActive(/* … */);
        if (x0 == 0) goto B59;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B49;
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B47;
        goto B49;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B49;

    B47:
        if (x0 == 0) goto B59;
        _ = UnityEngine.RectTransform.anchoredPosition;

    B49:
        MusicScoreMaker.Ingame.Views.SelectedObjectEditUIView.AdjustPositionToFitScreen(/* … */);

    B50:
        return;

    B51:

    B52:
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;
        if (x21 == 0) goto B59;
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (x21 != 0) goto B27;
        goto B59;

    B58:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 != 0) goto B26;

    B59:
        UnresolvedCall();
    }

}
