// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopView
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class BackNumberTopView
{
    public BackNumberTopView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase..ctor);
    }

    public override void Dispose()
    {
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewBase.Dispose(/* … */);
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B2;
        _ = UnityEngine.Component.transform;
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B2:
        UnresolvedCall();
    }

    private void OnFlick(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B16;
        if (ArmCondition.PL) goto B10;
        goto B15;

    B7:
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (ArmCondition.MI) goto B15;

    B10:
        if (x10 == 0) goto B16;
        if (x10 == 0) goto B16;
        // cmp w9, w10
        if (ArmCondition.GE) goto B15;
        CallIndirect(x9);
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override UniTask PlayListInAnimationAsync()
    {
        // Async MoveNext: 1048 bytes, 58 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumerableAsyncExtensions.Select<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override UniTask PlayListOutAnimationAsync()
    {
        // Async MoveNext: 1048 bytes, 58 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumerableAsyncExtensions.Select<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Refresh()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopView.RefreshCellGroup(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopView.RefreshPageChange(/* … */);
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopView.RefreshMessage);

    B4:
        UnresolvedCall();
    }

    public void RefreshCellGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopViewData.GetCellDataArrayCurrentPage(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B12:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopCell.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B12;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void RefreshMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopViewData.GetMessage(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B6:
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B9:
        UnresolvedCall();
    }

    private void RefreshPageChange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w8, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        // cmp w9, w8
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w8, w9
        TailCall(Sekai.UI.CustomButton.SetActive);

    B15:
        UnresolvedCall();
    }

    public void Setup(BackNumberTopViewData viewData, Action<int> onTabIndexChanged, Action<int> onShowListButtonClicked, Action onSearchSubmitButtonClicked)
    {
        UnresolvedCall();
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.UIPartsTabGroup.SetupReuseOrCreate(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopView.SetupBgImage(/* … */);
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        Mysekai.MysekaiHousingCompetition.BackNumber.PageHeaderViewData.LoadIconTexture(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopView.SetupPageChange(/* … */);
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private void SetupBgImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B7;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    private void SetupPageChange()
    {
        // Generated implementations: 2, 272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    private void SetupTabGroup(Action<int> onTabIndexChanged)
    {
        if (x0 == 0) goto B4;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UIPartsTabGroup.SetupReuseOrCreate);

    B4:
        UnresolvedCall();
    }

    private bool TryChangePage(int pageIndex)
    {
        if (x8 == 0) goto B8;
        if ((w1 & (1UL << 31)) != 0) goto B6;
        if (x9 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w9, w1
        if (ArmCondition.LE) goto B6;
        // cmp w9, w1
        if (ArmCondition.NE) goto B7;

    B6:
        return Result();

    B7:
        CallIndirect(x9);
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool TryNextPage()
    {
        if (x8 == 0) goto B7;
        if (ArmCondition.MI) goto B6;
        if (x10 == 0) goto B7;
        if (x10 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.GE) goto B6;
        CallIndirect(x9);
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool TryPrevPage()
    {
        if (x8 == 0) goto B7;
        if (ArmCondition.MI) goto B6;
        if (x10 == 0) goto B7;
        if (x10 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.GE) goto B6;
        CallIndirect(x9);
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

}
