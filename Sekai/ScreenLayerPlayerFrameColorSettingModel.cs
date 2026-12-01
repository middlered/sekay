// Sekai.ScreenLayerPlayerFrameColorSettingModel
namespace Sekai;

class ScreenLayerPlayerFrameColorSettingModel
{
    public ScreenLayerPlayerFrameColorSettingModel(int playerFrameId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UserDataManager.GetUserPlayerFrame(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B13;
        CallConstructor<PlayerFrameModel>(/* … */);
        goto B14;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;

    B13:
        CallConstructor<PlayerFrameModel>(/* … */);

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = PlayerFrameModel.PartsCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterPlayerFrame(/* … */);
        if (x0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterPlayerFramePartsByGroupId(/* … */);
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScreenLayerPlayerFrameColorSettingModel.InitializeWithMainUnitColors(/* … */);
        return Result();

    B20:
        UnresolvedCall();
    }

    public List<PlayerFramePartsLayoutItem> BuildPartsLayoutForApi()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        if (x20 == 0) goto B8;

    B5:
        UnresolvedCall();
        CallConstructor<ApiData.PlayerFramePartsLayoutItem>(/* … */);
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<ApiData.PlayerFramePartsLayoutItem>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    public int GetCurrentPartColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void InitializeWithMainUnitColors()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PlayerFrameUtility.CreateMainUnitPartsLayout(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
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
        if (x21 == 0) goto B28;
        _ = ApiData.PlayerFramePartsLayoutItem.Position;
        if (x20 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B33;
        _ = PlayerFrameModel.PartsLayout;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B30;
        _ = ApiData.PlayerFramePartsLayoutItem.Position;
        if (x20 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B17;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B32;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B51;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTaskVoid SavePartsLayoutAsync(Action onSuccess, CancellationToken ct)
    {
        // Async MoveNext: 1376 bytes, 78 blocks, 30 conditional branches.
        // Async call: Sekai.ApiData.UserPlayerFrameEditPartsLayoutRequest..ctor x1
        // Async call: Sekai.ScreenLayerPlayerFrameColorSettingModel.BuildPartsLayoutForApi x1
        // Async call: Sekai.Service.PostUserPlayerFramePartsLayoutService..ctor x1
        // Async call: Sekai.Service.PostUserPlayerFramePartsLayoutService.ExecuteAsync x1
        // Generated implementations: 2, 1388 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void SelectColor(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SelectPart(PlayerFramePartPosition position)
    {
        return;
    }

    public MasterPlayerFramePart[] get_AvailableColors()
    {
        return Result();
    }

    public PlayerFramePartPosition get_CurrentPart()
    {
        return Result();
    }

    public PlayerFrameModel get_FrameModel()
    {
        return Result();
    }

    public bool get_IsErrorColorSet()
    {
        return Result();
    }

    public bool get_IsSaving()
    {
        return Result();
    }

    public bool get_IsSuccessColorSet()
    {
        return Result();
    }

    public int get_PartsCount()
    {
        return Result();
    }

    public int get_PlayerFrameId()
    {
        return Result();
    }

    public Dictionary<PlayerFramePartPosition, int> get_SelectedColors()
    {
        return Result();
    }

    private void set_CurrentPart(PlayerFramePartPosition value)
    {
        return;
    }

    private void set_IsErrorColorSet(bool value)
    {
        return;
    }

    private void set_IsSaving(bool value)
    {
        return;
    }

    private void set_IsSuccessColorSet(bool value)
    {
        return;
    }

}
