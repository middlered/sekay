// Sekai.Mysekai.MysekaiConvertFurnitureSlotView
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureSlotView
{
    public MysekaiConvertFurnitureSlotView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        Mysekai.MysekaiConvertFurnitureSlotCellView.Dispose(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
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

    public void HideAll()
    {
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void PauseAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.normalizedTime;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void PlayAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Animator.Play);

    B10:
        UnresolvedCall();
    }

    public UniTask PlayConvertStartAsync(int slotId)
    {
        // Async MoveNext: 1220 bytes, 71 blocks, 28 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView.PlayConvertStartAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayShortenAsync(int slotId, float currentProgress)
    {
        // Async MoveNext: 1224 bytes, 71 blocks, 28 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView.PlayShortenAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlaySlotReceiveAsync(int slotId, float fromProgress, float toProgress)
    {
        // Async MoveNext: 1224 bytes, 71 blocks, 28 conditional branches.
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView.PlayReceiveAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(MysekaiConvertFurnitureSlotModel[] models, Action<MysekaiConvertFurnitureSlotModel> onSelectedSlot, Action<MysekaiConvertFurnitureSlotModel> onShortenSlot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B5;

    B8:
        if (x22 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B12;

    B29:
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B11:
        // cmp x9, x8
        if (ArmCondition.GE) goto B21;

    B12:
        if (x8 == 0) goto B31;
        // cmp x26, x9
        if (ArmCondition.GE) goto B11;
        if (x23 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B31;
        Mysekai.MysekaiConvertFurnitureSlotCellView.SetupView(/* … */);
        if (x8 == 0) goto B31;
        // cmp x26, x9
        if (ArmCondition.HS) goto B27;
        if (x8 == 0) goto B31;
        if (x0 != 0) goto B29;

    B31:
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B31;
        Mysekai.SystemFixtureIcon.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B31;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B31;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B27:
        UnresolvedCall();
    }

    public void SetupAnimation()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B30;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B13:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.SetupEffect(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B13;

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B32;

    B18:
        UnresolvedCall();
        goto B32;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        if (x19 != 0) goto B11;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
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

    public void ShowAll()
    {
        if (x19 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void ShowUnlockSlotBalloon(Action onTransition)
    {
        // Generated implementations: 2, 136 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B30;
        UI.UIPartsReleaseConditionsBalloon.Setup(/* … */);
        if (x0 == 0) goto B30;
        UI.UIPartsCommonBalloon.Show(/* … */);
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B30;
        // cmp w21, #1
        if (ArmCondition.LT) goto B26;

    B22:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.localPosition;
        // cmp w22, w21
        if (ArmCondition.LT) goto B22;
        if (x0 != 0) goto B27;
        goto B30;

    B26:
        if (x0 == 0) goto B30;

    B27:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B30:
        UnresolvedCall();
    }

    public void UpdateSlotView(int slotId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertFurnitureSlotView.<>c__DisplayClass14_0>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x19 == 0) goto B12;
        if (x8 == 0) goto B5;
        // cmp w9, w8
        if (ArmCondition.NE) goto B11;
        Mysekai.MysekaiConvertFurnitureSlotCellView.RefreshView(/* … */);
        return;

    B11:
        Mysekai.MysekaiConvertFurnitureSlotCellView.SetupView(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

}
