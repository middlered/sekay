// Sekai.UI.LiveMissionView
namespace Sekai.UI;

class LiveMissionView
{
    public LiveMissionView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AdRewardButtonSetup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AdRewardManager.GetDailyCount(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        // cmp w20, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void CreateMissionList()
    {
        // Generated implementations: 2, 68 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B117;
        MasterDataManager.GetMasterLiveMissionPeriodNow(/* … */);
        if (x0 == 0) goto B117;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B117;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetCrystalShopThumbnailAssetBundleName(/* … */);
        if (x0 == 0) goto B117;
        UI.UITextureLoader.Load(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B117;
        if (x0 == 0) goto B117;
        MasterDataManager.GetMasterLiveMissionsFromPeriodId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B117;
        UserDataManager.GetLiveMission(/* … */);
        UnresolvedCall();
        CallConstructor<UserLiveMissionModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x23 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B117;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if ((w9 & (1UL << 0)) != 0) goto B140;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B140:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B112;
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
        if (x0 == 0) goto B51;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x23 == 0) goto B67;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<MasterLiveMissionModel>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B66;
        if (x0 == 0) goto B68;
        UserDataManager.GetMissionStatus(/* … */);
        UnresolvedCall();
        CallConstructor<LiveMissionViewData>(/* … */);
        if (x22 == 0) goto B65;
        UnresolvedCall();
        if (x23 != 0) goto B33;

    B51:
        UnresolvedCall();
        goto B116;

    B52:
        if (x23 == 0) goto B60;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);

    B60:
        if (x0 != 0) goto B113;
        // cmp w24, #7
        if (ArmCondition.EQ) goto B63;
        if (w24 != 0) goto B84;

    B63:
        UnresolvedCall();
        CallConstructor<LiveMissionViewDataMap>(/* … */);
        if (x0 == 0) goto B115;
        UnresolvedCall();
        goto B19;

    B65:
        UnresolvedCall();
        goto B116;

    B66:
        UnresolvedCall();
        goto B116;

    B67:
        UnresolvedCall();
        goto B116;

    B68:
        UnresolvedCall();
        goto B116;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w24, #1
        if (ArmCondition.NE) goto B118;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B53;
        goto B60;

    B83:

    B84:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B137;

    B85:
        // cmp w8, #8
        if (ArmCondition.NE) goto B111;
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B117;
        _ = LiveMissionViewDataMap.ViewDataList;
        if (x0 == 0) goto B117;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B89:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B141;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B94;
        goto B95;

    B141:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B114;
        goto B89;

    B97:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B98:
        UnresolvedCall();
        if (x21 == 0) goto B102;
        if (w8 == 0) goto B103;
        if (x22 != 0) goto B107;
        goto B104;

    B102:
        goto B108;

    B103:
        UnresolvedCall();
        if (x22 != 0) goto B107;

    B104:
        if (w9 != 0) goto B106;
        UnresolvedCall();

    B106:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B107:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B108:
        if (x0 == 0) goto B117;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B117;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UI.LiveMissionView.SetupReleaseConditionsBalloon(/* … */);

    B111:
        return;

    B112:
        UnresolvedCall();
        goto B116;

    B113:
        UnresolvedCall();
        goto B116;

    B114:
        UnresolvedCall();
        goto B116;

    B115:
        UnresolvedCall();

    B116:

    B117:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        goto B135;
        goto B134;
        goto B127;
        goto B134;
        goto B134;
        goto B127;
        goto B134;
        goto B134;
        goto B134;

    B127:
        // cmp w1, #1
        if (ArmCondition.NE) goto B131;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B98;
        goto B137;

    B131:
        UnresolvedCall();
        goto B139;
        goto B134;
        goto B134;

    B134:

    B135:
        // cmp w24, #1
        if (ArmCondition.NE) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B85;

    B137:
        UnresolvedCall();

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int CreateMissionRewardList(ref List<MasterResourceBox> receiveItemList, LiveMissionViewData liveMission)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = MasterLiveMissionModel.Rewards;
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B7;

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.MasterLiveMissionModel.get_Id);

    B13:
        UnresolvedCall();
    }

    public void DisableComingSoonText()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public List<int> GetReceivableMissionAll(ref List<MasterResourceBox> receiveItemList)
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

    B2:
        if (x20 == 0) goto B79;
        UnresolvedCall();
        if (w0 == 0) goto B73;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        _ = LiveMissionViewDataMap.NormalViewData;
        if (x0 == 0) goto B79;
        if (x0 == 0) goto B13;
        _ = UserLiveMissionModel.IsPurchasedPremiumPass;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        _ = LiveMissionViewDataMap.NormalViewData;
        if (x0 == 0) goto B79;
        if (x0 == 0) goto B19;
        _ = UserLiveMissionModel.IsPurchasedMysekaiPass;
        goto B20;

    B19:

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if ((w9 & (1UL << 0)) != 0) goto B94;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B94:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B76;
        _ = LiveMissionViewDataMap.ViewDataList;
        if (x0 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B96;

    B95:
        if ((w9 & (1UL << 0)) != 0) goto B96;

    B36:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B55;
        _ = LiveMissionViewData.CanReceiveReward;
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (w8 != 0) goto B97;
        UI.LiveMissionView.CreateMissionRewardList(/* … */);
        if (x20 == 0) goto B56;
        UnresolvedCall();

    B97:
        if ((w24 & (1UL << 0)) != 0) goto B98;
        // cmp w8, #1
        if (ArmCondition.NE) goto B98;
        UI.LiveMissionView.CreateMissionRewardList(/* … */);
        if (x20 == 0) goto B57;
        UnresolvedCall();

    B98:
        if ((w25 & (1UL << 0)) != 0) goto B31;
        // cmp w8, #2
        if (ArmCondition.NE) goto B31;
        UI.LiveMissionView.CreateMissionRewardList(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();
        goto B31;

    B50:

    B99:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B75;
        // cmp w26, #6
        if (ArmCondition.EQ) goto B22;
        if (w26 == 0) goto B22;
        goto B70;

    B55:
        UnresolvedCall();
        goto B78;

    B56:
        UnresolvedCall();
        goto B78;

    B57:
        UnresolvedCall();
        goto B78;

    B58:
        UnresolvedCall();
        goto B78;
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
        // cmp w21, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        goto B99;

    B70:

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B80;
        return Result();

    B73:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B75:
        UnresolvedCall();
        goto B78;

    B76:
        UnresolvedCall();
        goto B78;

    B77:
        UnresolvedCall();

    B78:

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        goto B101;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:

    B101:
        // cmp w21, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        goto B71;

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(Action<LiveMissionViewData> onClickCell, UnityAction onClickLiveMissionPass, UnityAction onClickColorfulPass, UnityAction onClickAdReward)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UI.LiveMissionView.AdRewardButtonSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B7;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B7:
        UnresolvedCall();
    }

    private void OnClickCell(LiveMissionViewData viewData)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        LiveMissionCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B5:
        UnresolvedCall();
    }

    public void SetActive(bool value)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetContentFirstIndex()
    {
        // Generated implementations: 3, 132 bytes total.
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
        if (x0 == 0) goto B47;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B47;
        _ = LiveMissionViewDataMap.NormalViewData;
        if (x0 == 0) goto B48;
        if (x21 == 0) goto B47;
        if (w8 == 0) goto B9;
        if (x22 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = UserLiveMissionModel.IsPurchasedPremiumPass;
        if (w0 == 0) goto B22;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x23 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        _ = UserLiveMissionModel.IsPurchasedMysekaiPass;
        if (w0 != 0) goto B23;

    B21:
        goto B30;

    B22:
        _ = UserLiveMissionModel.IsPurchasedMysekaiPass;
        if (w0 == 0) goto B21;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x23 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B48;
        if (w8 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B49;
        // cmp w8, #2
        if (ArmCondition.LS) goto B49;
        if (ArmCondition.LT) goto B52;
        // cmp x10, #8
        if (ArmCondition.HS) goto B37;
        goto B40;

    B37:

    B38:
        if (ArmCondition.NE) goto B38;
        // cmp x10, x11
        if (ArmCondition.EQ) goto B52;

    B40:

    B41:
        // cmp w10, w20
        if (ArmCondition.NE) goto B41;

    B52:
        if (x19 == 0) goto B48;
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x20 == 0) goto B48;
        UI.ListView.SetLoopListView(/* … */);
        UI.ListView.StartSnap(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
    }

    public void SetupMissionScreen()
    {
        // Generated implementations: 2, 16 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B99;
        MasterDataManager.GetMasterLiveMissionPeriodNow(/* … */);
        if (x0 == 0) goto B91;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B99;
        UserDataManager.GetLiveMission(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B99;
        MasterDataManager.GetMasterLiveMissionsFromPeriodId(/* … */);
        if (x20 == 0) goto B8;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B99;
        // cmp w8, #1
        if (x22 == 0) goto B16;
        if (ArmCondition.LT) goto B17;
        goto B13;

    B109:
        // cmp w25, w8
        if (ArmCondition.GE) goto B17;

    B13:
        if (x28 == 0) goto B99;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        goto B109;

    B16:
        if (ArmCondition.GE) goto B98;

    B17:
        if (w8 == 0) goto B111;
        if (x1 != 0) goto B113;
        goto B21;

    B111:
        UnresolvedCall();
        if (x1 != 0) goto B113;

    B21:
        if (w9 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B113:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B116;
        if (x1 == 0) goto B29;

    B115:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B117;
        goto B99;

    B116:
        UnresolvedCall();
        if (x1 != 0) goto B115;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B99;

    B117:
        if (x9 == 0) goto B118;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B118:
        UnresolvedCall();
        goto B119;

    B37:

    B119:
        CallIndirect(x9);

    B39:
        if (x22 == 0) goto B92;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x22 == 0) goto B93;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B39;
        if (x23 != 0) goto B58;
        goto B65;

    B57:
        if (x23 == 0) goto B65;

    B58:
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);

    B65:
        if (x22 != 0) goto B97;
        // cmp w24, #0xb
        if (ArmCondition.EQ) goto B68;
        if (w24 != 0) goto B91;

    B68:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x23 == 0) goto B99;
        if (x0 == 0) goto B77;
        UnresolvedCall();
        if (x0 == 0) goto B96;

    B77:
        if (w8 == 0) goto B95;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B80;
        UnresolvedCall();
        if (x0 == 0) goto B96;

    B80:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B95;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B83;
        UnresolvedCall();
        if (x0 == 0) goto B96;

    B83:
        // cmp w8, #2
        if (ArmCondition.LS) goto B95;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B96;

    B86:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B95;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B99;
        CallIndirect(x9);
        if (x0 == 0) goto B99;
        CallIndirect(x9);
        // cmp w20, w21
        // cmp w20, #0
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B99;
        CallIndirect(x9);

    B91:
        return;

    B92:
        UnresolvedCall();
        goto B94;

    B93:
        UnresolvedCall();

    B94:

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        UnresolvedCall();

    B97:
        UnresolvedCall();

    B98:

    B99:
        UnresolvedCall();
        goto B102;
        goto B102;
        goto B102;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B58;
        goto B65;

    B106:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupReleaseConditionsBalloon(UserLiveMissionModel userMission)
    {
        // Generated implementations: 4, 648 bytes total.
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
        if (x20 == 0) goto B48;
        _ = UserLiveMissionModel.IsPurchasedPremiumPass;
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x0 == 0) goto B48;
        UI.UIPartsCommonBalloon.Hide(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        goto B36;

    B52:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterBillingShopItemsByType(/* … */);
        if (w8 == 0) goto B11;
        if (x22 != 0) goto B54;
        goto B12;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B54;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B54:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w21, #0
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B20;
        if (x22 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x22 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B48;
        UI.UIPartsReleaseConditionsBalloon.Setup(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B56:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterBillingShopItemsByType(/* … */);
        if (w9 == 0) goto B59;
        if (x1 == 0) goto B60;

    B29:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B35;
        goto B36;

    B59:
        UnresolvedCall();
        if (x1 != 0) goto B29;

    B60:
        if (w10 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B36;

    B35:
        _ = UserLiveMissionModel.IsPurchasedMysekaiPass;
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B36:
        if (x0 == 0) goto B48;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x21 != 0) goto B46;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B48;
        TailCall(Sekai.UI.UIPartsReleaseConditionsBalloon.Setup);

    B48:
        UnresolvedCall();
    }

    private void ShowConfirmLivePointDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ShowOutOfPeriod()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UI.UIPartsCommonBalloon.Hide(/* … */);
        if (x0 == 0) goto B13;
        UI.UIPartsCommonBalloon.Hide(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public bool get_HasMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UserLiveMissionModel get_userLiveMissionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        _ = LiveMissionViewDataMap.NormalViewData;
        if (x0 == 0) goto B6;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

}
