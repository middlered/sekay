// Sekai.ScreenLayerPlayerFrameColorSettingView
namespace Sekai;

class ScreenLayerPlayerFrameColorSettingView
{
    public ScreenLayerPlayerFrameColorSettingView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private PlayerInfo CreatePreviewPlayerInfo(ScreenLayerPlayerFrameColorSettingModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        ScreenLayerPlayerFrameColorSettingModel.BuildPartsLayoutForApi(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UserInformationModel.UserName;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UserInformationModel.UserId;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B8;
        MultiLiveMatchingRoomPlayerCell.DetachMoviePlayer(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MultiLivePlayerCellBase.Dispose);

    B8:
        UnresolvedCall();
    }

    private PlayerFrameSelectedPartsView GetSelectedPartsView(int partsCount)
    {
        // cmp w1, #6
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void OnPartsSelected(int index)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void PlayMemorialMovie()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B24;
        _ = CriMoviePlayer.IsActive;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B24;
        CriMoviePlayer.Activate(/* … */);

    B8:
        CardMemorialImageCoverMoviePlayer.IsCurrentPlayer(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);

    B10:
        if (x19 == 0) goto B24;
        _ = MultiLiveMatchingRoomPlayerCell.MoviePlayerData;
        TailCall(Sekai.MultiLiveMatchingRoomPlayerCell.PlayMemorialMovie);

    B12:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B14:
        if (w8 == 0) goto B22;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(CP.LogUtility.LogError);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B24:
        UnresolvedCall();
    }

    public void RefreshColorPalette()
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B4:
        UnresolvedCall();
    }

    public void RefreshPartsTab(int selectedIndex)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsTabGroup.SetSelectedIndex);

    B2:
        UnresolvedCall();
    }

    public void RefreshPreviewFrame(ScreenLayerPlayerFrameColorSettingModel model)
    {
        if (x1 == 0) goto B3;
        ScreenLayerPlayerFrameColorSettingModel.BuildPartsLayoutForApi(/* … */);
        if (x19 == 0) goto B3;
        TailCall(Sekai.MultiLivePlayerCellBase.RefreshPlayerFrame);

    B3:
        UnresolvedCall();
    }

    public void RefreshSelectedPartFrame(PlayerFramePartPosition position)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.PlayerFrameSelectedPartsView.RefreshSelectedPart);

    B8:
        UnresolvedCall();
    }

    public void Setup(Action<PlayerFramePartPosition> onPartSelected, Action<int> onColorSelected, Action onConfirm, Action onListPreview, ScreenLayerPlayerFrameColorSettingModel model)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        ScreenLayerPlayerFrameColorSettingView.SetupPartsTabGroup(/* … */);
        ScreenLayerPlayerFrameColorSettingView.SetupColorPalette(/* … */);
        ScreenLayerPlayerFrameColorSettingView.SetupPreview(/* … */);
        ScreenLayerPlayerFrameColorSettingView.SetupSelectedPartsView(/* … */);
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.PlayerFrameSelectedPartsView.RefreshSelectedPart);

    B12:
        UnresolvedCall();
    }

    private void SetupColorPalette(ScreenLayerPlayerFrameColorSettingModel model)
    {
        // Generated implementations: 1, 300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B8:
        UnresolvedCall();
    }

    private void SetupPartsTabGroup(ScreenLayerPlayerFrameColorSettingModel model)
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

    B2:
        if (x19 == 0) goto B19;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B5:
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B19;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B8:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.GetFormat(/* … */);
        if (x24 == 0) goto B19;
        UnresolvedCall();
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        // cmp x20, x8
        if (ArmCondition.HS) goto B20;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B5;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UI.UIPartsTabGroup.SetupReuseOrCreate(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupPreview(ScreenLayerPlayerFrameColorSettingModel model)
    {
        ScreenLayerPlayerFrameColorSettingView.CreatePreviewPlayerInfo(/* … */);
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.Empty(/* … */);
        if (x0 == 0) goto B5;
        MultiLiveMatchingRoomPlayerCell.Setup(/* … */);
        if (x0 == 0) goto B5;
        MultiLivePlayerCellBase.HideSelectDifficulty(/* … */);
        if (x0 == 0) goto B5;
        MultiLivePlayerCellBase.HideReady(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetupSelectedPartsView(ScreenLayerPlayerFrameColorSettingModel model)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B19;
        PlayerFrameSelectedPartsView.Hide(/* … */);

    B8:
        if (x20 == 0) goto B19;
        // cmp w8, #6
        if (ArmCondition.NE) goto B11;
        goto B12;

    B11:

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B19;
        PlayerFrameSelectedPartsView.Setup(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.PlayerFrameSelectedPartsView.Show);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private bool ShouldPlayMemorialMovie(string userId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B9;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.MultiLiveMatchingRoomPlayerCell.get_ShouldPlayMemorialAnimation);

    B12:
        UnresolvedCall();
    }

    public void StartMemorialMovie()
    {
        if (x8 == 0) goto B4;
        ScreenLayerPlayerFrameColorSettingView.ShouldPlayMemorialMovie(/* … */);
        if (w0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerPlayerFrameColorSettingView.PlayMemorialMovie);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public UniTask StopMemorialAnimationAsync()
    {
        // Async MoveNext: 1288 bytes, 78 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.IsCurrentPlayer x1
        // Async call: Sekai.MultiLiveMatchingRoomPlayerCell.StopMoviePlayerAsync x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
