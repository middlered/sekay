// Sekai.BaseMusicSelectLayer
namespace Sekai;

class BaseMusicSelectLayer
{
    protected BaseMusicSelectLayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool CheckChangedDefaultMusic()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w19, w0
        return Result();

    B2:
        UnresolvedCall();
    }

    public void ExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B13:
        if (x20 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B6:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        TailCall(Unresolved);
    }

    public virtual void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        if (x20 != 0) goto B6;
        goto B14;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        if (x20 == 0) goto B14;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B22;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B21:
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B14;
        UnresolvedCall();
        BaseMusicSelectLayer.ShowBackgroundJacket(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B10;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    protected virtual void InitializeLastSelectConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    protected virtual void InitializeTab()
    {
        // Generated implementations: 4, 132 bytes total.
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
        if (x0 == 0) goto B4;
        System.Array.Clear(/* … */);

    B4:
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B11;

    B8:
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B22;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UIPartsTabList.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindIndex<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectOffset.top;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UI.ListView.SetContentPosition(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void OnApplyOption()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        _ = ApplicationLocalSettings.DefaultMusicType;
        // cmp w20, w0
        if (ArmCondition.NE) goto B3;
        return;

    B3:
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    protected void OnBGMCallBack(MusicItemData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B9;
        _ = MasterMusicVocalModel.AssetBundleName;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x19 == 0) goto B9;
        TailCall(Sekai.OutGameBGMController.LoadAndPlayAsync);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected void OnJacketCallback(MusicItemData data)
    {
        return;
    }

    protected virtual void OnSelectCellTabList(UIPartsTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        // cmp w10, w8
        if (ArmCondition.LO) goto B12;
        // cmp x9, x1
        if (ArmCondition.NE) goto B12;
        // cmp w10, w8
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        Extensions.IntExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w9
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    protected virtual void Setup()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        _ = ApplicationLocalSettings.DefaultMusicType;
        return;

    B2:
        UnresolvedCall();
    }

    private void ShowBackgroundJacket()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.AddScreen(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenLayerMusicSelectBackground.ChangeDifficulty);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

}
