// Sekai.ScreenLayerSerialCodeStampRallyView
namespace Sekai;

class ScreenLayerSerialCodeStampRallyView
{
    public ScreenLayerSerialCodeStampRallyView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateSerialCodeThumbnails()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerSerialCodeStampRallyView.CreateThumbnails(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerSerialCodeStampRallyView.InitializeConnectionLines);
    }

    private IReadOnlyList<SerialCodeStampRallyStampThumbnail> CreateThumbnails(SerialCodeStampRallyStampThumbnailData[] stampFrameDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (x21 == 0) goto B10;
        if (ArmCondition.LT) goto B11;

    B6:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B14;
        SerialCodeStampRallyStampThumbnail.Initialize(/* … */);
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B6;
        goto B11;

    B10:
        if (ArmCondition.GE) goto B12;

    B11:
        return Result();

    B12:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        SerialCodeStampRallyStampThumbnail.Initialize(/* … */);
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (ArmCondition.PL) goto B10;
        goto B20;

    B9:
        CallIndirect(x8);
        if (ArmCondition.MI) goto B20;

    B10:

    B11:
        if (x22 == 0) goto B36;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B36;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B36;

    B19:
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Destroy(/* … */);
        // cmp w21, #0
        if (ArmCondition.GT) goto B11;

    B20:
        UnresolvedCall();

    B21:
        if (x21 == 0) goto B36;
        // cmp w20, #1
        if (ArmCondition.MI) goto B27;

    B24:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CP.GameObjectUtility.Destroy(/* … */);
        // cmp w20, #0
        if (ArmCondition.GT) goto B24;
        if (x21 == 0) goto B36;

    B27:
        UnresolvedCall();
        if (w0 == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B30;
        System.Array.Clear(/* … */);

    B30:
        if (w8 == 0) goto B34;

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B35;

    B32:
        return;

    B33:
        if (w8 != 0) goto B31;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B35:
        UnityEngine.Resources.UnloadAsset(/* … */);
        UnresolvedCall();
        return;

    B36:
        UnresolvedCall();
    }

    private IReadOnlyList<SerialCodeStampRallyStampThumbnail.ConnectionLineType> GetConnectionLineTypes(int thumbnailIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (w20 == 0) goto B13;
        if (w9 != 0) goto B13;
        if (x19 == 0) goto B22;
        UnresolvedCall();
        // cmp w21, w20
        goto B14;

    B13:
        // cmp w21, w20
        // cmp w9, #9
        // ccmp w21, w20, #4, eq
        if (ArmCondition.NE) goto B18;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        if (x19 == 0) goto B22;
        goto B20;

    B18:
        if (x19 == 0) goto B22;

    B20:
        UnresolvedCall();

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void HideCloseButton()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    private void InitializeConnectionLines()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B40;

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B11;
        goto B21;

    B10:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B21;

    B11:
        ScreenLayerSerialCodeStampRallyView.GetConnectionLineTypes(/* … */);
        if (x22 == 0) goto B40;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B40;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B19:
        SerialCodeStampRallyStampThumbnail.SetConnectionLineImage(/* … */);
        if (x21 != 0) goto B4;
        goto B40;

    B21:
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B29;
        goto B40;

    B28:
        CallIndirect(x8);
        if (x20 == 0) goto B40;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        // cmp w8, w9
        // cmp w21, #1
        if (ArmCondition.LT) goto B39;

    B36:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B40;
        UnresolvedCall();
        if (ArmCondition.NE) goto B36;

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    public UniTask PlaySerialCodeReceiveAnimation(int startIndex, int playCount, CancellationToken cancellationToken)
    {
        // Async MoveNext: 3628 bytes, 239 blocks, 101 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.SerialCodeStampRallyStampThumbnail.PlayPressAnimation x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x3
        // Generated implementations: 4, 3660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetTexture(Texture backgroundEffectTexture, Texture stampRallySheetTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B12;
        goto B11;

    B8:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B15;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B15:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    public void Setup(SerialCodeStampRallyStampThumbnailData[] stampFrameDataList, Action onTapScreen)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.GridLayoutGroup.set_constraint(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.GridLayoutGroup.set_constraintCount(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void ShowCloseButton()
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    public void ShowReceivedEffect(int showCount)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        if (x20 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

}
