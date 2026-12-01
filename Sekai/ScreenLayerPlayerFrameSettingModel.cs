// Sekai.ScreenLayerPlayerFrameSettingModel
namespace Sekai;

class ScreenLayerPlayerFrameSettingModel
{
    public ScreenLayerPlayerFrameSettingModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        Multiplay.MultiLiveUtility.CreateMyBasicInfo(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UserInformationModel.UserName;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UserInformationModel.UserId;
        System.Int64.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerPlayerFrameSettingModel.UpdatePlayerFrameModel(/* … */);
        ScreenLayerPlayerFrameSettingModel.GetSettingPlayerFrameModel(/* … */);
        if (x0 == 0) goto B8;
        _ = PlayerFrameModel.PlayerFrameId;
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool CanEditFrameColor(int playerFrameId)
    {
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.PlayerFrameModel.get_CanEditColor);

    B2:
        UnresolvedCall();
    }

    private List<PlayerFramePartsLayoutItem> GetDisplayPartsLayout(int playerFrameId)
    {
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        PlayerFrameUtility.CreateDisplayModel(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.PlayerFrameModel.get_PartsLayout);

    B2:
        UnresolvedCall();
    }

    public PlayerFrameModel GetPlayerFrameModel(int playerFrameId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        ScreenLayerPlayerFrameSettingModel.HasPlayerFrame(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public PlayerFrameModel GetSettingPlayerFrameModel()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerPlayerFrameSettingModel.HasPlayerFrame(/* … */);
        if (w0 == 0) goto B17;
        if (w8 == 0) goto B15;
        if (x20 != 0) goto B16;
        goto B8;

    B17:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public bool HasPlayerFrame()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x20 == 0) goto B7;

    B3:
        if (x19 == 0) goto B10;

    B4:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public bool IsColorUnset(int playerFrameId)
    {
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        if (x0 == 0) goto B4;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B3;
        _ = PlayerFrameModel.IsColorSettingCompleted;

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool IsCombinationFrame(int playerFrameId)
    {
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.PlayerFrameModel.get_IsCombination);

    B2:
        UnresolvedCall();
    }

    public void SetPlayerFrame(Action onFinish)
    {
        // Generated implementations: 1, 292 bytes total.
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
        if (x19 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        if (x0 == 0) goto B12;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B19;
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        if (x0 == 0) goto B12;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B19;
        _ = PlayerFrameModel.IsColorSettingCompleted;
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B19:
        UnresolvedCall();
        CallConstructor<ApiData.UserPlayerFrameChangeAttachedRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<ApiData.UserPlayerFrameAttach>(/* … */);
        if (x23 == 0) goto B12;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B12;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UserInformationModel.UserId;
        UnresolvedCall();
        CallConstructor<Api.PostUserPlayerFrameChangeAttachedApi>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B21:
        return;

    B22:
        if (x8 == 0) goto B21;
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

    public void ShowTutorialSlideDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    public void UpdatePlayerCellFrameId(int playerFrameId)
    {
        if (x19 == 0) goto B9;
        ScreenLayerPlayerFrameSettingModel.GetPlayerFrameModel(/* … */);
        PlayerFrameUtility.CreateDisplayModel(/* … */);
        if (x0 == 0) goto B9;
        _ = PlayerFrameModel.PartsLayout;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void UpdatePlayerFrameModel()
    {
        // Generated implementations: 1, 240 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        UserDataManager.GetUserPlayerFrames(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        UserDataManager.GetUserPlayerFrame(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        return;

    B33:
        // cmp x20, #0
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (x20 == 0) goto B17;
        if (ArmCondition.LT) goto B36;
        goto B12;

    B29:
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.GE) goto B15;

    B12:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x23 == 0) goto B26;
        _ = PlayerFrameModel.IsSetting;
        if ((w0 & (1UL << 0)) == 0) goto B29;
        // cmp x28, x8
        if (ArmCondition.LT) goto B12;

    B15:
        if (x22 != 0) goto B22;
        goto B36;

    B17:
        if (ArmCondition.LT) goto B36;

    B19:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x22 == 0) goto B26;
        _ = PlayerFrameModel.IsSetting;
        if (w0 == 0) goto B26;
        // cmp x24, x8
        if (ArmCondition.LT) goto B19;

    B22:
        if (x0 == 0) goto B26;
        UnresolvedCall();

    B36:
        if (w8 == 0) goto B40;
        if (x21 == 0) goto B41;

    B38:
        if (x20 != 0) goto B44;
        goto B26;

    B40:
        UnresolvedCall();
        if (x21 != 0) goto B38;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B26;

    B44:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x0 == 0) goto B26;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B26:
        UnresolvedCall();
    }

    public void UpdateSettingPlayerFrameId(int playerFrameId)
    {
        return;
    }

    public List<PlayerFrameModel> get_PlayerFrameModels()
    {
        return Result();
    }

    public int get_SettingPlayerFrameId()
    {
        return Result();
    }

    private void set_PlayerFrameModels(List<PlayerFrameModel> value)
    {
        TailCall(Unresolved);
    }

    private void set_SettingPlayerFrameId(int value)
    {
        return;
    }

}
