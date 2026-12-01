// Sekai.Mysekai.MysekaiPhotoAlbumView
namespace Sekai.Mysekai;

class MysekaiPhotoAlbumView
{
    static MysekaiPhotoAlbumView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public MysekaiPhotoAlbumView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangePage(int page)
    {
        // cmp w20, w1
        if (ArmCondition.EQ) goto B10;
        if (x8 == 0) goto B11;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        Mysekai.MysekaiPhotoAlbumView.RefreshPhotoAlbumView(/* … */);
        Mysekai.MysekaiPhotoAlbumView.RefreshPageChangeButton(/* … */);
        Mysekai.MysekaiPhotoAlbumView.RefreshPageChanger(/* … */);
        // cmp w20, w21
        if (ArmCondition.GE) goto B6;
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        goto B15;

    B6:
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.AssetManager.Dispose);

    B5:
        UnresolvedCall();
    }

    private void DisposeAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
    }

    private UIPartsPhotoAlbumThumbnail.ViewData[] GetCurrentPagePhotoAlbumThumbnailViewDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 31)) != 0) goto B11;
        if (x21 == 0) goto B20;
        // cmp w8, w9
        if (ArmCondition.GE) goto B11;
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiPhotoAlbumUtility.SortChunkedPhotoAlbumThumbnailViewDataList(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // cmp w9, w10
        if (ArmCondition.HS) goto B21;
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B11:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B13:
        if (w8 == 0) goto B18;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B19:
        UnresolvedCall();
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void HidePageChanger()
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

    private void OnFlick(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = PointerGestureData.IsFlickLeft;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.ChangePage);

    B6:
        _ = PointerGestureData.IsFlickRight;
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.ChangePage);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnNextPage()
    {
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.ChangePage);
    }

    private void OnPrevPage()
    {
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.ChangePage);
    }

    private void OnSelectedPhotoAlbumThumbnail(int photoSeq)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    private void OnSortOrderChanged(SortOrderBy sortOrder)
    {
        Mysekai.MysekaiPhotoAlbumView.RefreshPhotoAlbumView(/* … */);
        Mysekai.MysekaiPhotoAlbumView.RefreshPageChangeButton(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshPageChanger);
    }

    public void OnSwitchPageChanger()
    {
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshShowsPageChanger);
    }

    public UniTask PlayAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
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

    private void Refresh()
    {
        Mysekai.MysekaiPhotoAlbumView.RefreshPhotoAlbumView(/* … */);
        Mysekai.MysekaiPhotoAlbumView.RefreshPageChangeButton(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshPageChanger);
    }

    private void RefreshPageChangeButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B15;
        // cmp w8, w22
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B15;
        // cmp w9, w8
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w9, w8
        TailCall(Sekai.UI.CustomButton.SetActive);

    B15:
        UnresolvedCall();
    }

    private void RefreshPageChanger()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UI.UIPartsSelectCost.Refresh(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B6:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshPhotoAlbumView()
    {
        Mysekai.MysekaiPhotoAlbumView.GetCurrentPagePhotoAlbumThumbnailViewDataList(/* … */);
        if (x19 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPageView.RefreshPhotoAlbumThumbnailList);

    B5:
        UnresolvedCall();
    }

    public void RefreshSelectedPhoto(int photoSeq)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B67;
        goto B56;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;

    B67:
        if (x9 == 0) goto B68;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B68:
        UnresolvedCall();
        goto B69;

    B15:

    B69:
        CallIndirect(x9);

    B17:
        if (x21 == 0) goto B52;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B54;
        // cmp w8, w20
        UIPartsPhotoAlbumThumbnail.ViewData.SetSelected(/* … */);
        goto B17;

    B34:
        if (x21 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x20 != 0) goto B57;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B45;
        if (w23 != 0) goto B51;

    B45:
        if (x8 == 0) goto B56;
        if (x19 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;

    B49:
        if (x0 == 0) goto B56;
        UIPartsPhotoAlbumThumbnail.RefreshSelected(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B49;

    B51:
        return;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshSettingPhoto(int photoSeq)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B67;
        goto B56;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;

    B67:
        if (x9 == 0) goto B68;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B68:
        UnresolvedCall();
        goto B69;

    B15:

    B69:
        CallIndirect(x9);

    B17:
        if (x21 == 0) goto B52;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B54;
        // cmp w8, w20
        UIPartsPhotoAlbumThumbnail.ViewData.SetSetting(/* … */);
        goto B17;

    B34:
        if (x21 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x20 != 0) goto B57;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B45;
        if (w23 != 0) goto B51;

    B45:
        if (x8 == 0) goto B56;
        if (x19 == 0) goto B56;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;

    B49:
        if (x0 == 0) goto B56;
        UIPartsPhotoAlbumThumbnail.RefreshSetting(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B49;

    B51:
        return;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshShowsPageChanger()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B9:
        UnresolvedCall();
    }

    public UniTask SetupAsync(Action<int> onSelectedPhoto, CancellationToken ct)
    {
        // Async MoveNext: 2960 bytes, 188 blocks, 74 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumFlipAnimation.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPageView.Hide x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPageView.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.CreateChunkedPhotoAlbumThumbnailViewDataList x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.LoadPhotoAlbumAssetBundle x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshPageChangeButton x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshPageChanger x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshPhotoAlbumView x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.SetupPageButton x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumView.SetupPageChanger x1
        // Async call: Sekai.UIPartsSortOrder.Setup x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 2972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupFrameTitleAsync(CancellationToken ct)
    {
        // Async MoveNext: 1240 bytes, 59 blocks, 20 conditional branches.
        // Async call: Sekai.AssetBundleLoader.LoadResourceAsync<object> x1
        // Async call: System.ArgumentNullException..ctor x2
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1252 bytes total.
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

    private void SetupPageButton()
    {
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
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshPageChangeButton);

    B7:
        UnresolvedCall();
    }

    private void SetupPageChanger()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsSelectCost.Setup(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumView.RefreshPageChanger);

    B8:
        UnresolvedCall();
    }

    public void ShowPageChanger()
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

    private void UpdateCurrentPageIndex(int index)
    {
        if (x8 == 0) goto B5;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        return;

    B5:
        UnresolvedCall();
    }

    private int get_CurrentPage()
    {
        return Result();
    }

    private bool get_HasMultiPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w8, w19
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool get_IsValidPageIndex()
    {
        if ((w8 & (1UL << 31)) != 0) goto B7;
        if (x9 == 0) goto B8;
        // cmp w8, w9
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private int get_TotalPageCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
