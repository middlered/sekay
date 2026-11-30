// Sekai.ScreenLayerWorldmap
namespace Sekai;

class ScreenLayerWorldmap
{
    public ScreenLayerWorldmap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void ChangeWorld(bool skipAnimation = false)
    {
        // Generated implementations: 2, 268 bytes total.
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

    B2:
        if (x0 == 0) goto B108;
        _ = WorldMapPlayListBG.IsDuringTransition;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x8 == 0) goto B108;
        if (x0 == 0) goto B108;
        AreaController.RefreshMemoryEffect(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B108;
        ScreenManager.DisableTapScreen(/* … */);
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B56;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B68;
        WorldMapPlayListBG.Hidden(/* … */);
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B63;
        WorldMapSwitchButton.Transition(/* … */);
        ScreenLayerWorldmap.UpdateReallityCollaboAreas(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B26:
        if (x0 == 0) goto B72;
        PlayListWorldsController.DeactivateAllGroupArea(/* … */);
        goto B39;

    B28:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B70;
        WorldMapPlayListBG.Show(/* … */);
        if (x0 == 0) goto B71;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B64;
        WorldMapSwitchButton.Transition(/* … */);
        ScreenLayerWorldmap.UpdateReallityCollaboAreas(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x0 == 0) goto B64;
        UnityEngine.GameObject.SetActive(/* … */);

    B39:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B59;
        MasterDataManager.GetMasterAreaPlaylistByAreaId(/* … */);
        if (x0 == 0) goto B49;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B62;
        OutGameController.PlayAreaBGM(/* … */);
        goto B53;

    B49:
        _ = ClientConfig.Area.WorldMapBgmAreaId;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x0 == 0) goto B65;
        OutGameController.PlayAreaBGM(/* … */);

    B53:
        TailCall(Sekai.ScreenLayerWorldmap.UpdateModeSettings);

    B54:
        UnresolvedCall();
        goto B110;

    B55:
        UnresolvedCall();
        goto B110;

    B56:
        UnresolvedCall();
        goto B110;

    B57:
        UnresolvedCall();
        goto B110;

    B58:
        UnresolvedCall();
        goto B110;

    B59:
        UnresolvedCall();
        goto B110;

    B60:
        UnresolvedCall();
        goto B110;

    B61:
        UnresolvedCall();
        goto B110;

    B62:
        UnresolvedCall();
        goto B110;

    B63:
        UnresolvedCall();
        goto B110;

    B64:
        UnresolvedCall();
        goto B110;

    B65:
        UnresolvedCall();
        goto B110;

    B66:
        UnresolvedCall();
        goto B110;

    B67:
        UnresolvedCall();
        goto B110;

    B68:
        UnresolvedCall();
        goto B110;

    B69:
        UnresolvedCall();
        goto B110;

    B70:
        UnresolvedCall();
        goto B110;

    B71:
        UnresolvedCall();
        goto B110;

    B72:
        UnresolvedCall();
        goto B110;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B108;
        ScreenManager.EnableTapScreen(/* … */);
        goto B53;

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        UnresolvedCall();

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
    }

    private Dictionary<int, WorldMapArea> CreateAreas(Dictionary<int, MasterArea> areaMap)
    {
        // Generated implementations: 1, 76 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B44;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B44;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        if (x23 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B15:
        if (x22 == 0) goto B36;
        if (x0 == 0) goto B35;
        WorldMapAreaDataContoller.GetAreaContainer(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x23 == 0) goto B37;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B40;
        AreaController.GetUserArea(/* … */);
        if (x24 == 0) goto B41;
        WorldMapArea.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B5;

    B30:
        ScreenLayerWorldmap.CreateRealityCollaboArea(/* … */);
        goto B5;

    B31:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
        goto B43;

    B34:
        UnresolvedCall();
        goto B43;

    B35:
        UnresolvedCall();
        goto B43;

    B36:
        UnresolvedCall();
        goto B43;

    B37:
        UnresolvedCall();
        goto B43;

    B38:
        UnresolvedCall();
        goto B43;

    B39:
        UnresolvedCall();
        goto B43;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateRealityCollaboArea(int index, MasterAreaModel areaModel)
    {
        // Generated implementations: 1, 60 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (x20 == 0) goto B25;
        _ = MasterAreaModel.Id;
        UnresolvedCall();
        System.String.Format(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B25;
        _ = MasterAreaModel.Id;
        if (x26 == 0) goto B25;
        AreaController.GetUserArea(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterAreaModel.ReleaseConditionId;
        if (x27 == 0) goto B25;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        CallConstructor<PlayListWorldCell.Data>(/* … */);
        if (x0 == 0) goto B25;
        PlayListWorldCell.Setup(/* … */);
        if (x0 == 0) goto B25;
        PlayListWorldCell.SetupAreaName(/* … */);
        _ = MasterAreaModel.Id;
        if (x25 == 0) goto B25;
        AreaController.GetUserArea(/* … */);
        if (x22 == 0) goto B25;
        WorldMapArea.SetupLimitedArea(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        PlayListWorldCell.SetHereIconRealityCollaboWorld(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        return;

    B25:
        UnresolvedCall();
    }

    private void DeactiveRealityCollaboAreaHereIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        PlayListWorldCell.ChangeActiveHereIcon(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DisableTapOnPieceOfMemoryEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        PlayListWorldsController.DisableTap(/* … */);
        if (x0 == 0) goto B14;
        WorldMapAreaDataContoller.DisableContainer(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        AreaDataController.DeactiveIconObjects(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        AreaDataController.SetEnableTapEvent(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenManager.DisableTapScreen);

    B14:
        UnresolvedCall();
    }

    private void EnableTapOnPieceOfMemoryEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        WorldMapAreaDataContoller.EnableContainer(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        AreaDataController.ActiveIconObjects(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        AreaDataController.SetEnableTapEvent(/* … */);
        if (x0 == 0) goto B14;
        PlayListWorldsController.EnableTap(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B14:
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

    private void LoadSpecialSeason()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B15;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetWorldMapRealWorldOverlayObjectName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B39;

    B17:
        UnresolvedCall();
        goto B39;

    B18:
        UnresolvedCall();
        goto B39;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(CP.LogUtility.LogException);

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void MoveToSekaiArea(PlayListWorldCell cell)
    {
        if (x1 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = MasterAreaModel.Id;
        TailCall(Sekai.ScreenLayerWorldmap.MoveToSekaiArea);

    B4:
        UnresolvedCall();
    }

    private void MoveToSekaiArea(PlayListWorldCell cell, int toMoveAreaId)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B91;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        MasterDataManager.GetMasterArea(/* … */);
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        // cmp w8, w23
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B91;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B11:
        if (x22 == 0) goto B91;
        _ = MasterAreaModel.IsLimitedArea;
        if (w0 == 0) goto B15;
        _ = MasterAreaModel.StartAt;
        _ = MasterAreaModel.EndAt;
        if (w8 == 0) goto B32;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B15:
        if (x0 == 0) goto B91;
        ScreenLayerArea.Play(/* … */);
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        _ = MasterAreaModel.IsOutOfRing;
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B91;
        _ = MasterAreaModel.Id;
        if (x20 == 0) goto B91;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B91;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B91;
        goto B47;

    B25:
        _ = MasterAreaModel.IsLimitedArea;
        if (w0 == 0) goto B41;
        if (x8 == 0) goto B91;
        _ = MasterAreaModel.Id;
        if (x20 == 0) goto B91;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B91;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B91;
        goto B47;

    B32:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B86;
        if (x21 == 0) goto B87;

    B39:
        if (x19 != 0) goto B90;
        goto B91;

    B41:
        if (x8 == 0) goto B91;
        if (x20 == 0) goto B91;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B91;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.position;
        if (x24 == 0) goto B91;

    B47:
        AreaController.ChangeArea(/* … */);
        if (x8 == 0) goto B91;
        if (x25 == 0) goto B91;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B51;
        // cmp x9, x1
        if (ArmCondition.NE) goto B92;

    B51:
        UnresolvedCall();
        if (x0 == 0) goto B91;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B91;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerWorldmap.DeactiveRealityCollaboAreaHereIcon(/* … */);
        if (x0 == 0) goto B91;
        PlayListWorldsController.ChangeActiveHereIcon(/* … */);
        if (x0 == 0) goto B91;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B66;
        // cmp x9, x8
        _ = MasterAreaModel.IsOutOfRing;
        if (w0 == 0) goto B67;

    B57:
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.localPosition;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        DG.Tweening.DOTween.Sequence(/* … */);
        if (x8 == 0) goto B91;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B69;

    B66:
        _ = MasterAreaModel.IsOutOfRing;
        if (w0 != 0) goto B57;

    B67:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        goto B82;

    B68:

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B81;
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x23 != 0) goto B78;
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);

    B81:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B82:
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        _ = MasterAreaModel.Id;
        if (x19 == 0) goto B91;
        PlayListWorldsController.Transition(/* … */);
        return;

    B86:
        UnresolvedCall();
        if (x21 != 0) goto B39;

    B87:
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B91;

    B90:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();
    }

    private bool NeedsUnlockWishTreeArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UserDataManager.GetUserOneTimeBehavior(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterOneTimeBehavior(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MasterOneTimeBehavior.get_IsReleased);

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    private UniTask NoticeUnlockWishTreeAreaAsync()
    {
        // Async MoveNext: 2556 bytes, 144 blocks, 59 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AreaReleasedWithThumbnailDialog.Show x1
        // Async call: Sekai.MasterDataManager.GetMasterAreas x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.Service.OneTimeBehaviourService..ctor x1
        // Async call: Sekai.Service.OneTimeBehaviourService.ExecuteAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 2596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;

    B6:
        if (x20 == 0) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B31;

    B8:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        if (x20 != 0) goto B14;
        goto B30;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        if (x20 == 0) goto B30;

    B14:
        ColorFader.Set(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B27;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B21:
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        ScrollCameraBase.set_EnabledInputEvent(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        AreaController.StopBalloon(/* … */);

    B27:
        ScreenLayer.ScreenBootDone(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        TailCall(UnityEngine.GameObject.SetActive);

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private void OnClickArea(WorldMapArea area)
    {
        // Generated implementations: 2, 336 bytes total.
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

    B2:
        if (x20 == 0) goto B82;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B16;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B7:
        if (x0 == 0) goto B82;
        _ = WorldMapAreaContainer.IsLock;
        if (w0 == 0) goto B16;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B82;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.Name;
        if (x8 == 0) goto B82;
        if (x19 == 0) goto B82;
        TailCall(Sekai.ReleaseConditionsDialog.Setup);

    B16:
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.Id;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B25;
        AreaUtility.IsLimitedArea(/* … */);
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.StartAt;
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.EndAt;
        if (w8 == 0) goto B69;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;

    B25:
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.Id;
        // cmp w21, w0
        if (ArmCondition.NE) goto B33;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B82;
        ScreenManager.BackUIScreen(/* … */);
        goto B67;

    B33:
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B41;

    B35:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B82;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B82;
        goto B49;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B35;

    B41:
        ScreenLayerWorldmap.DeactiveRealityCollaboAreaHereIcon(/* … */);
        ScreenLayerWorldmap.SetupMoveEffect(/* … */);
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B82;

    B49:
        UnityEngine.Transform.InverseTransformPoint(/* … */);
        if (x0 == 0) goto B82;
        ScreenLayerArea.Play(/* … */);
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.Id;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B82;
        AreaController.ChangeArea(/* … */);
        if (x8 == 0) goto B82;
        if (x23 == 0) goto B82;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B57;
        // cmp x9, x1
        if (ArmCondition.NE) goto B83;

    B57:
        UnresolvedCall();
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.AdditionalAreaType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B60;
        goto B62;

    B60:
        if (x0 == 0) goto B82;
        _ = MasterAreaModel.IsCollaborationRealityWorld;

    B62:
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        PlayListWorldsController.ChangeActiveHereIcon(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B82;
        SoundManager.PlaySEOneShot(/* … */);

    B67:
        if (x0 == 0) goto B82;
        TailCall(Sekai.PlayListWorldsController.DeactivateAllGroupArea);

    B69:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B70:
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B78;
        if (x21 == 0) goto B79;

    B76:
        if (x19 == 0) goto B82;

    B77:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B78:
        UnresolvedCall();
        if (x21 != 0) goto B76;

    B79:
        if (w9 != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B77;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
    }

    public void OnClickChangeWorld()
    {
        TailCall(Sekai.ScreenLayerWorldmap.ChangeWorld);
    }

    private void OnClickGroupArea(PlayListWorldCell cell, int areaId)
    {
        TailCall(Sekai.ScreenLayerWorldmap.MoveToSekaiArea);
    }

    private void OnClickMap(PointerEventData e)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.PlayListWorldsController.ClickWorld);

    B2:
        UnresolvedCall();
    }

    private void OnClickWorldCell(PlayListWorldCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void OnClickWorldMap(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B9;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Debug.Log(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private UniTaskVoid OnDecideTransitionPieceOfMemory(AreaTimeType targetAreaTimeType, CancellationToken cancellationToken)
    {
        // Async MoveNext: 3852 bytes, 244 blocks, 99 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.AreaDataController.ActiveIconObjects x1
        // Async call: Sekai.AreaDataController.SetEnableTapEvent x1
        // Async call: Sekai.AreaTransitioner.FadeIn x1
        // Async call: Sekai.AreaTransitioner.FadeOut x1
        // Async call: Sekai.PieceOfMemoryButton.StartTouchAnimation x1
        // Async call: Sekai.PlayListWorldsController.EnableTap x1
        // Async call: Sekai.ScreenLayerWorldmap.OnUpdateAreaTimeType x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WorldMapAreaDataContoller.EnableContainer x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 3904 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void OnDragWorld(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        InputManager.EnableTouchControl(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.PlayListWorldsController.Drag);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void OnDragWorldEnd(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        InputManager.ReleaseTouchControl(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.PlayListWorldsController.DragEnd);

    B5:
        UnresolvedCall();
    }

    public void OnDragWorldStart(PointerEventData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        InputManager.EnableTouchControl(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        InputManager.RegisterTouchControl(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.PlayListWorldsController.DragStart);

    B8:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B18;
        ScreenLayerArea.Play(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B18;
        ColorFader.Play(/* … */);

    B12:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        ScrollCameraBase.set_EnabledInputEvent(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        TailCall(Sekai.AreaController.RefreshMemoryEffect);

    B18:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.WorldMapPlayListBG.Destroy);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnFinishAreaChangeFadeOut()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x22 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B13;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ScreenLayerArea.Stop);

    B4:
        UnresolvedCall();
    }

    private void OnInToMemory()
    {
        TailCall(Sekai.ScreenLayerWorldmap.ShowToMemoryConfirmDialog);
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 4, 336 bytes total.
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
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B158;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B158;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B158;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerWorldmap.ResetStayPosition(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B158;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B158;
        MasterDataManager.GetMasterAreaMap(/* … */);
        if (x20 == 0) goto B158;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x27 == 0) goto B158;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B16;
        if (x23 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x23 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x23 != 0) goto B26;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B158;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B31;
        if (x26 == 0) goto B32;

    B29:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B35;

    B30:
        // cmp w8, #1
        goto B36;

    B31:
        UnresolvedCall();
        if (x26 != 0) goto B29;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B30;

    B35:

    B36:
        if (x21 == 0) goto B158;
        PieceOfMemoryButton.Initialize(/* … */);
        if (w8 == 0) goto B40;
        if (x22 != 0) goto B44;
        goto B41;

    B40:
        UnresolvedCall();
        if (x22 != 0) goto B44;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B51;
        if (x0 == 0) goto B158;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x21 == 0) goto B158;
        // cmp x8, x1
        if (ArmCondition.NE) goto B159;
        goto B57;

    B51:
        if (x0 == 0) goto B158;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        if (x21 == 0) goto B158;
        // cmp x8, x1
        if (ArmCondition.NE) goto B159;

    B57:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B158;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x21 == 0) goto B158;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 == 0) goto B65;
        SpecialSeasonUtility.GetCurrentSpecialSeasonType(/* … */);
        // cmp w0, w8
        if (ArmCondition.NE) goto B66;

    B63:
        if (x0 != 0) goto B67;
        goto B158;

    B65:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeasonType(/* … */);
        // cmp w0, w8
        if (ArmCondition.EQ) goto B63;

    B66:
        ScreenLayerWorldmap.ResourceCleanup(/* … */);
        if (x0 == 0) goto B158;

    B67:
        _ = UnityEngine.SpriteRenderer.sprite;
        if (w8 == 0) goto B70;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B71;
        goto B77;

    B70:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B77;

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        AssetBundleNames.GetWorldMapAssetBundleLabel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetWorldMapBackgroundName(/* … */);
        if (x21 == 0) goto B158;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B158;
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B158;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B77:
        ScreenLayerWorldmap.LoadSpecialSeason(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B80;
        if (x0 == 0) goto B158;
        ScreenLayerArea.IsSpiritArea(/* … */);
        // cmp w0, #0
        UnresolvedCall();

    B80:
        if (w8 == 0) goto B84;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B85;

    B82:
        if (x0 != 0) goto B86;
        goto B158;

    B84:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B82;

    B85:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B158;

    B86:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B158;
        _ = ScreenManager.RenderCamera;
        if (x22 == 0) goto B158;
        WorldMapPlayListBG.Initialize(/* … */);
        if (w8 == 0) goto B95;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B96;

    B92:
        if (w8 == 0) goto B101;

    B93:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B102;
        goto B158;

    B95:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B92;

    B96:
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        AssetBundleNames.GetWorldMapAssetBundleLabel(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetWorldMapContentName(/* … */);
        if (x22 == 0) goto B158;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B158;
        UnresolvedCall();
        CallIndirect(x8);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B93;

    B101:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B158;

    B102:
        _ = ScreenManager.RenderCamera;
        UnresolvedCall();
        if (x8 == 0) goto B105;
        ScreenLayerWorldmap.UpdateAreas(/* … */);
        if (x8 != 0) goto B106;
        goto B158;

    B105:
        ScreenLayerWorldmap.CreateAreas(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B158;

    B106:
        if (x8 == 0) goto B158;
        if (x0 == 0) goto B158;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B114;
        if (x0 == 0) goto B158;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        ScreenLayerWorldmap.SetCurrentStay(/* … */);
        if (x20 == 0) goto B158;
        if (x0 == 0) goto B158;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B117;
        goto B123;

    B114:
        if (x0 == 0) goto B158;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B158;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B123;

    B117:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B124;

    B118:
        if (x22 == 0) goto B158;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Transform.localPosition;
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        if (x20 == 0) goto B158;
        goto B128;

    B123:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B118;

    B124:
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        if (x20 == 0) goto B158;

    B128:
        WorldMapCamera.Setup(/* … */);
        if (x8 == 0) goto B158;
        if (x0 == 0) goto B158;
        WorldMapCamera.AddWorldMapContentGestures(/* … */);
        if (x0 == 0) goto B158;
        ColorFader.Rebuild(/* … */);
        if (w8 != 0) goto B133;
        UnresolvedCall();

    B133:
        if (x20 == 0) goto B158;
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B158;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B158;
        if (x8 == 0) goto B158;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B158;
        PlayListWorldsController.Setup(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B140;
        ScreenLayerWorldmap.ChangeWorld(/* … */);
        goto B149;

    B140:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B149;
        if ((w8 & (1UL << 0)) == 0) goto B145;
        if (w8 == 0) goto B146;

    B143:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B147;
        goto B149;

    B145:
        UnresolvedCall();
        if (w8 != 0) goto B143;

    B146:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B149;

    B147:
        if (x0 == 0) goto B158;
        UnityEngine.GameObject.SetActive(/* … */);

    B149:
        ScreenLayerWorldmap.UpdateModeSettings(/* … */);
        if (x0 == 0) goto B158;
        WorldMapSwitchButton.Setup(/* … */);
        if (w8 != 0) goto B152;
        UnresolvedCall();

    B152:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B158;
        ScreenManager.HideBackground(/* … */);
        if (x8 == 0) goto B158;
        if (x0 == 0) goto B158;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B158;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B158;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        return;

    B158:
        UnresolvedCall();

    B159:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(Sekai.ColorFader.Play);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnSelectedWorldCell(PlayListWorldCell cell)
    {
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = MasterAreaModel.Id;
        TailCall(Sekai.ScreenLayerWorldmap.MoveToSekaiArea);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnToCurrentTime()
    {
        TailCall(Sekai.ScreenLayerWorldmap.ShowToCurrentTimeConfirmDialog);
    }

    public void OnUpdateAreaTimeType(AreaTimeType areaTimeType)
    {
        // Generated implementations: 3, 264 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B56;
        if (x22 == 0) goto B56;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        MasterDataManager.GetMasterAreas(/* … */);
        if (w8 == 0) goto B12;
        if (x24 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x24 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x24 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B56;
        PlayListWorldsController.Setup(/* … */);
        if (x0 == 0) goto B56;
        PlayListWorldsController.SetupAreaName(/* … */);
        if (x0 == 0) goto B56;
        PlayListWorldsController.SelectByIndexAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B56;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B56;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B32:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B59;
        if (x21 == 0) goto B60;
        if (x9 == 0) goto B57;
        if (x0 == 0) goto B58;
        AreaController.GetUserArea(/* … */);
        WorldMapArea.UpdateStatus(/* … */);
        goto B32;

    B43:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        ScreenLayerWorldmap.UpdateReallityCollaboAreas(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        MemoryEffectController.UpdateEffect(/* … */);
        if (x0 == 0) goto B56;
        WorldMapSwitchButton.RefreshCollaborationViewInfo(/* … */);
        if (w8 == 0) goto B52;
        if (x22 == 0) goto B53;

    B50:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B56;

    B51:
        // cmp w19, #1
        PieceOfMemoryButton.UpdateCollaboBalloonActive(/* … */);
        return;

    B52:
        UnresolvedCall();
        if (x22 != 0) goto B50;

    B53:
        if (w9 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B51;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:
        goto B65;
        goto B65;
        goto B68;
        goto B65;

    B65:
        goto B69;
        goto B68;
        goto B68;

    B68:

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B44;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void ResetStayPosition()
    {
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B13;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.Transform.set_localPosition);

    B13:
        UnresolvedCall();
    }

    private void ResourceCleanup()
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
        if (x0 == 0) goto B53;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B7:
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (x20 == 0) goto B53;
        AssetManager.DisposeImmediate(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B12:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B14:
        if (x0 != 0) goto B21;

    B15:
        if (w8 == 0) goto B36;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B44;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B19:
        if (x0 == 0) goto B53;
        WorldMapPlayListBG.UnloadResource(/* … */);
        if (x0 == 0) goto B15;

    B21:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B24;

    B23:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B24:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B23;
        UnresolvedCall();
        goto B23;

    B33:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;

    B37:
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.DestroyImmediate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (x21 == 0) goto B53;
        AssetManager.DisposeImmediate(/* … */);
        UnresolvedCall();

    B44:
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B48;
        goto B51;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B51;

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnresolvedCall();

    B51:
        return;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SaveAreaTimeType()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    private UniTask SelectWorld(PlayListWorldCell cell)
    {
        // Async MoveNext: 2780 bytes, 249 blocks, 89 conditional branches.
        // Async call: Sekai.AreaUtility.IsExistAvailableGroupArea x2
        // Async call: Sekai.MasterAreaModel.get_GroupId x2
        // Async call: Sekai.MasterAreaModel.get_Id x1
        // Async call: Sekai.MasterAreaModel.get_Name x1
        // Async call: Sekai.PlayListWorldCell.Data.get_IsAreaReleased x2
        // Async call: Sekai.PlayListWorldCell.Data.get_IsOnRing x1
        // Async call: Sekai.PlayListWorldCell.Data.get_IsOutOfRing x1
        // Async call: Sekai.PlayListWorldsController.DeactivateAllGroupArea x3
        // Async call: Sekai.PlayListWorldsController.SelectByIndexAsync x3
        // Async call: Sekai.ReleaseConditionsDialog.Setup x1
        // Async call: Sekai.ScreenLayerWorldmap.MoveToSekaiArea x2
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 2792 bytes total.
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

    private void SetActivateMapHereIcon(bool active)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetActiveRealworldOverlay(bool isActive)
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
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void SetAreaType(string targetAreaType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        ScreenLayerWorldmap.ChangeWorld(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B14;

    B9:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        TailCall(Sekai.ScreenLayerWorldmap.ChangeWorld);

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B14:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    private void SetCurrentStay(WorldMapArea area)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = MasterAreaModel.areaType;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B26;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B10;

    B7:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B26;
        UnityEngine.Transform.set_localPosition(/* … */);
        TailCall(Sekai.ScreenLayerWorldmap.DeactiveRealityCollaboAreaHereIcon);

    B26:
        UnresolvedCall();
    }

    private void SetSiblingIndexUnderBackGroundLayer()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B2:
        UnresolvedCall();
    }

    private void SetupMoveEffect(WorldMapArea targetArea)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x20 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x20 == 0) goto B23;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B23:
        UnresolvedCall();
    }

    private bool ShouldShowRealityCollaboArea(MasterAreaModel areaModel, long currentTime)
    {
        if (x1 == 0) goto B6;
        MasterAreaModel.IsWithinTime(/* … */);
        if (w0 == 0) goto B4;
        if (w8 == 0) goto B5;

    B4:
        return Result();

    B5:
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.PieceOfMemoryButton.SetIdleAnimation);

    B4:
        UnresolvedCall();
    }

    public void ShowAreaCover(int sortingOrder, string sortingLayerName = "Worldmap")
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.set_layer(/* … */);

    B9:
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.Renderer.set_sortingLayerName(/* … */);
        UnityEngine.Renderer.set_sortingOrder(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void ShowPlayListWorlds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerWorldmap.NeedsUnlockWishTreeArea(/* … */);
        if (w0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        AreaController.RefreshAreaResponseData(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        PlayListWorldsController.Setup(/* … */);

    B11:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        PlayListWorldsController.HideWorlds(/* … */);
        if (x0 == 0) goto B16;
        PlayListWorldsController.ShowWorlds(/* … */);
        if (x0 == 0) goto B16;
        PlayListWorldsController.InitializeWorld(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void ShowToCurrentTimeConfirmDialog()
    {
        // Generated implementations: 1, 232 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void ShowToMemoryConfirmDialog()
    {
        // Generated implementations: 1, 236 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask TransitionAreaImmediatelyAsync(int areaId, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1564 bytes, 92 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AreaController.ChangeArea x1
        // Async call: Sekai.MasterDataManager.GetMasterArea x1
        // Async call: Sekai.ScreenLayerArea.Play x1
        // Async call: Sekai.ScreenLayerArea.Stop x1
        // Async call: Sekai.ScreenLayerWorldmap.<>c__DisplayClass95_0..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Debug.LogError x1
        // Generated implementations: 4, 1596 bytes total.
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

    private void Update()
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

    B2:
        // cmp w8, #4
        if (ArmCondition.NE) goto B28;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B28;
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B29;
        WorldMapArea.SwitchBalloon(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B30;
        PlayListWorldCell.SwitchBalloon(/* … */);
        goto B18;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B36;
        goto B41;
        goto B36;
        goto B41;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B27;
        goto B43;

    B40:
        UnresolvedCall();
        goto B45;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateAreas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x9 == 0) goto B23;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B22;
        AreaController.GetUserArea(/* … */);
        WorldMapArea.UpdateStatus(/* … */);
        goto B5;

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        ScreenLayerWorldmap.UpdateReallityCollaboAreas(/* … */);
        return;

    B21:
        UnresolvedCall();
        goto B25;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateModeSettings(ScreenLayerWorldmap.ControllMode mode)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B5;
        if (w1 != 0) goto B8;
        if (x0 == 0) goto B9;
        ScrollCameraBase.set_EnabledScroll(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScrollCameraBase.set_EnabledInputEvent);

    B5:
        if (x0 == 0) goto B9;
        ScrollCameraBase.set_EnabledScroll(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScrollCameraBase.set_EnabledInputEvent);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateReallityCollaboAreas()
    {
        // Generated implementations: 2, 164 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B89;
        MasterDataManager.GetMasterAreaMap(/* … */);
        if (x0 == 0) goto B89;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B89;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        if (x21 == 0) goto B62;
        UnresolvedCall();
        if (x0 == 0) goto B63;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        ScreenLayerWorldmap.CreateRealityCollaboArea(/* … */);
        goto B6;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B65;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B64;
        MasterAreaModel.IsWithinTime(/* … */);
        if (w0 == 0) goto B34;
        if (w8 == 0) goto B59;

    B34:

    B35:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B23;
        if (x8 == 0) goto B74;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B75;
        _ = MasterAreaModel.Id;
        if (x23 == 0) goto B69;
        MasterDataManager.GetMasterAreaPlaylistByAreaId(/* … */);
        if (x9 == 0) goto B72;
        if (x8 == 0) goto B76;
        if (x24 == 0) goto B70;
        _ = MasterAreaModel.Id;
        if (x25 == 0) goto B73;
        AreaController.GetUserArea(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B77;
        _ = MasterAreaModel.ReleaseConditionId;
        if (x26 == 0) goto B78;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        CallConstructor<PlayListWorldCell.Data>(/* … */);
        PlayListWorldCell.Setup(/* … */);
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B79;
        if (x9 == 0) goto B81;
        if (x0 == 0) goto B83;
        _ = MasterAreaModel.Id;
        // cmp w22, w0
        PlayListWorldCell.ChangeActiveHereIcon(/* … */);
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B82;
        AreaUtility.IsValidPeriod(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B23;

    B59:
        // cmp w8, #0
        goto B35;

    B60:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();
        goto B88;

    B63:
        UnresolvedCall();
        goto B88;

    B64:
        UnresolvedCall();
        goto B88;

    B65:
        UnresolvedCall();
        goto B88;

    B66:
        UnresolvedCall();
        goto B88;

    B67:
        UnresolvedCall();
        goto B88;

    B68:
        UnresolvedCall();
        goto B88;

    B69:
        UnresolvedCall();
        goto B88;

    B70:
        UnresolvedCall();
        goto B88;

    B71:
        UnresolvedCall();
        goto B88;

    B72:
        UnresolvedCall();
        goto B88;

    B73:
        UnresolvedCall();
        goto B88;

    B74:
        UnresolvedCall();
        goto B88;

    B75:
        UnresolvedCall();
        goto B88;

    B76:
        UnresolvedCall();
        goto B88;

    B77:
        UnresolvedCall();
        goto B88;

    B78:
        UnresolvedCall();
        goto B88;

    B79:
        UnresolvedCall();
        goto B88;

    B80:
        UnresolvedCall();
        goto B88;

    B81:
        UnresolvedCall();
        goto B88;

    B82:
        UnresolvedCall();
        goto B88;

    B83:
        UnresolvedCall();
        goto B88;

    B84:
        UnresolvedCall();
        goto B88;

    B85:
        UnresolvedCall();
        goto B88;

    B86:
        UnresolvedCall();
        goto B88;

    B87:
        UnresolvedCall();

    B88:

    B89:
        UnresolvedCall();
        goto B146;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B146;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B146;
        goto B146;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B146;
        goto B146;
        goto B146;
        goto B146;
        goto B140;
        goto B146;

    B140:
        // cmp w1, #1
        if (ArmCondition.NE) goto B143;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B61;
        UnresolvedCall();

    B143:
        UnresolvedCall();
        goto B150;
        goto B146;
        goto B146;

    B146:
        // cmp w1, #1
        if (ArmCondition.NE) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B149:
        UnresolvedCall();

    B150:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string get_CurrentAreaType()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}
