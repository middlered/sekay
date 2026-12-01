// Sekai.ScreenLayerMysekaiDeliveryInformationView
namespace Sekai;

class ScreenLayerMysekaiDeliveryInformationView
{
    public ScreenLayerMysekaiDeliveryInformationView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearThumbnailRoot(Transform root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B42;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        if (x19 == 0) goto B37;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x19 == 0) goto B38;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B40;
        // cmp w10, w9
        if (ArmCondition.LO) goto B36;
        // cmp x8, x1
        if (ArmCondition.NE) goto B36;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B39;
        UIPartsThumbnail.Unload(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B55:
        if (x9 == 0) goto B56;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B56:
        UnresolvedCall();
        goto B57;

    B32:

    B57:
        CallIndirect(x9);

    B34:
        if (x19 != 0) goto B43;
        return;

    B36:
        UnresolvedCall();
        goto B41;

    B37:
        UnresolvedCall();
        goto B41;

    B38:
        UnresolvedCall();
        goto B41;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B55;
        goto B34;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x21 == 0) goto B12;
        AssetManager.DisposeImmediate(/* … */);
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B8:
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationView.ClearThumbnailRoot);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B10:
        if (x0 == 0) goto B12;
        Mysekai.MysekaiBlueprint3DPreview.Dispose(/* … */);
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationView.ClearThumbnailRoot);

    B12:
        UnresolvedCall();
    }

    public void HideSwitchButtons()
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(Action onClickInfoButton, Action onClickRewardInfoButton)
    {
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetupRewardCell(MasterBirthdayPartyDeliveryTotalReward masterTotalReward, int currentTotalPoint)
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
        UnresolvedCall();
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (x23 == 0) goto B29;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B6:
        if (w8 == 0) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        if (x22 == 0) goto B29;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        Utility.ResourceBoxUtility.GetResources(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B29;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x20 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B28;

    B18:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B29;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B23:
        if (w8 == 0) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B29;
        CallIndirect(x9);

    B28:
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupSwitchButtons(MasterBirthdayParty first, MasterBirthdayParty second, Action onClickRightButton, Action onClickLeftButton)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B28;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x23 == 0) goto B28;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w25, #1
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B28;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w27, #1
        WordingManager.Get(/* … */);
        if (x27 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        if (x26 == 0) goto B28;
        CallIndirect(x9);
        // cmp w28, w8
        if (ArmCondition.LT) goto B19;

    B21:
        if (x25 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B24:
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        if (x23 == 0) goto B28;
        CallIndirect(x9);
        // cmp w26, w8
        if (ArmCondition.LT) goto B24;

    B26:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x19 == 0) goto B28;
        TailJumpIndirect(x2);

    B28:
        UnresolvedCall();
    }

    private void Update3DPreview(MasterBirthdayPartyMysekaiFixture fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiBlueprintByFixtureId(/* … */);
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B8;
        Mysekai.MysekaiBlueprint3DPreview.SetupAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void UpdateCraftFixtures(MasterBirthdayPartyMysekaiFixture[] fixtures)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        ScreenLayerMysekaiDeliveryInformationView.ClearThumbnailRoot(/* … */);
        if (x19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x24 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        Mysekai.UIPartsFixtureThumbnail.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.UIPartsFixtureThumbnail.RegisterOnLongPress(/* … */);
        UIPartsItemThumbnail.set_Interactable(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B6;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void UpdateReward(MasterBirthdayPartyDeliveryTotalReward[] rewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UserDataManager.GetUserBirthdayParty(/* … */);
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B9:
        if (x1 == 0) goto B18;
        // cmp w2, w10
        if (ArmCondition.LT) goto B17;
        if (ArmCondition.NE) goto B9;

    B12:
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B18;
        goto B15;

    B14:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B15:
        ScreenLayerMysekaiDeliveryInformationView.SetupRewardCell(/* … */);

    B16:
        return;

    B17:
        TailCall(Sekai.ScreenLayerMysekaiDeliveryInformationView.SetupRewardCell);

    B18:
        UnresolvedCall();
    }

    private UniTask UpdateScreen()
    {
        // Async MoveNext: 1940 bytes, 107 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.UI.Image.set_sprite x6
        // Generated implementations: 2, 1952 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateSwitchButtons(bool isLeft)
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    private void UpdateTimeDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B41;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.TimestampToDateTime(/* … */);
        if (x8 == 0) goto B41;
        TimeUtility.TimestampToDateTime(/* … */);
        if (x8 == 0) goto B41;
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.DateTime.AddMinutes(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B13:
        if (w8 == 0) goto B27;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        System.String.Format(/* … */);
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);

    B20:
        if (x25 == 0) goto B41;
        CallIndirect(x9);
        if (w8 == 0) goto B29;
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;

    B23:
        if (x24 != 0) goto B33;
        goto B41;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B29:
        UnresolvedCall();
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B41;

    B33:
        CallIndirect(x9);
        if (w8 == 0) goto B37;
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B35:
        if (x19 == 0) goto B41;

    B36:
        CallIndirect(x9);
        return;

    B37:
        UnresolvedCall();
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 != 0) goto B36;

    B41:
        UnresolvedCall();
    }

    public void UpdateView(MasterBirthdayParty masterBirthdayPartyList, MasterBirthdayPartyMysekaiFixture[] fixtures, MasterBirthdayPartyDeliveryTotalReward[] rewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        ScreenLayerMysekaiDeliveryInformationView.UpdateTimeDisplay(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        ScreenLayerMysekaiDeliveryInformationView.Update3DPreview(/* … */);
        ScreenLayerMysekaiDeliveryInformationView.UpdateCraftFixtures(/* … */);
        ScreenLayerMysekaiDeliveryInformationView.UpdateReward(/* … */);
        return;
    }

}
