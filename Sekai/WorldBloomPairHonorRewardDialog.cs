// Sekai.WorldBloomPairHonorRewardDialog
namespace Sekai;

class WorldBloomPairHonorRewardDialog
{
    public WorldBloomPairHonorRewardDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private static List<UserResource> CollectRewardResources(int resourceBoxId)
    {
        // Generated implementations: 1, 104 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B8;
        MasterResourceBox.IsExistDetails(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    private void OnClickCell(List<UserResource> resources)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        TailCall(Sekai.CommonRewardVerticalListDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int index)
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
        UIPartsWorldBloomPairRewardCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private static int ResolveGameCharacterUnitId(MasterGameCharacterUnitGroup pair, int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        // cmp w0, w20
        return Result();

    B5:
        UnresolvedCall();
    }

    private void SelectTab(int tabIndex)
    {
        // Generated implementations: 2, 132 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if ((w21 & (1UL << 31)) != 0) goto B10;
        if (x0 == 0) goto B36;
        // cmp w8, w21
        if (ArmCondition.LE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        WorldBloomPairUtility.FindPair(/* … */);
        if (x21 == 0) goto B12;
        WorldBloomPairUtility.GetLeftCharacterId(/* … */);
        // cmp w0, w8
        WorldBloomPairHonorRewardDialog.SetupHeading(/* … */);
        WorldBloomPairHonorRewardDialog.SetupChapterPoint(/* … */);
        WorldBloomPairHonorRewardDialog.SetupChapterPoint(/* … */);
        WorldBloomPairUtility.GetPairEventPoint(/* … */);
        if (x20 == 0) goto B36;
        WorldBloomPairUtility.CollectPairPointRewards(/* … */);
        if (w8 == 0) goto B21;
        if (x22 != 0) goto B25;
        goto B22;

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B14:
        if (w8 == 0) goto B34;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UI.ListView.CreateViewItem(/* … */);
        goto B31;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x19 == 0) goto B36;
        UI.ListView.SetContentPosition(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B36:
        UnresolvedCall();
    }

    public void Setup(int eventId, int selfCharacterId)
    {
        // Generated implementations: 3, 64 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        WorldBloomChapterUtility.CollectWorldBloomMaster(/* … */);
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        WorldBloomPairHonorRewardDialog.SetupTabs(/* … */);
        TailCall(Sekai.WorldBloomPairHonorRewardDialog.SelectTab);

    B18:
        UnresolvedCall();
    }

    private void SetupChapterPoint(CustomImage labelImage, CustomTextMesh labelText, CustomTextMesh pointText, int gameCharacterId)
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
        MasterDataManager.GetMasterWorldBloomByEventIdAndCharacterId(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetCharacterColor(/* … */);
        if (x23 == 0) goto B20;
        CallIndirect(x9);
        UnresolvedCall();
        if (x24 == 0) goto B9;
        UnresolvedCall();
        if (x23 != 0) goto B10;
        goto B20;

    B9:
        UnresolvedCall();
        if (x23 == 0) goto B20;

    B10:
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B12:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x22 == 0) goto B20;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        WorldBloomPairUtility.GetChapterEventPoint(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B20;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B17:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x19 == 0) goto B20;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupHeading(MasterGameCharacterUnitGroup pair)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterWorldBloomByEventIdAndCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterWorldBloomByEventIdAndCharacterId(/* … */);
        if (x21 == 0) goto B7;
        if (x0 == 0) goto B8;

    B6:
        goto B9;

    B7:
        if (x0 != 0) goto B6;

    B8:

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B20;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B12:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x21 == 0) goto B20;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B20;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B17:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        if (x21 == 0) goto B20;
        UI.CustomTextMesh.SetWordingText(/* … */);
        WorldBloomPairHonorRewardDialog.SetupSdIcon(/* … */);
        WorldBloomPairHonorRewardDialog.SetupSdIcon(/* … */);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void SetupSdIcon(CustomImage icon, MasterGameCharacterUnitGroup pair, int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B20;

    B6:
        if (x0 == 0) goto B20;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        // cmp w0, w21
        CharacterUtility.ConvertGameCharacterUnitToCharacter2D(/* … */);
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x21 == 0) goto B20;
        _ = Character2DModel.Exist;
        if ((w0 & (1UL << 0)) == 0) goto B16;
        UnresolvedCall();
        CallConstructor<SDGameCharacterIconConfiguration>(/* … */);
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 != 0) goto B19;
        goto B20;

    B16:
        if (x19 == 0) goto B20;
        TailCall(Sekai.UI.CustomImage.Hide);

    B18:
        CallIndirect(x8);
        if (x19 == 0) goto B20;

    B19:
        AtlasImage.set_SpriteName(/* … */);
        TailCall(Sekai.UI.CustomImage.Show);

    B20:
        UnresolvedCall();
    }

    private void SetupTabs()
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

    B2:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B35;
        if (x21 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x22 == 0) goto B35;
        // cmp w9, w8
        if (ArmCondition.LE) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B10:
        if (w8 == 0) goto B33;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B19;

    B18:
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B25;

    B19:
        if (x8 == 0) goto B35;
        // cmp w23, w8
        if (ArmCondition.GE) goto B18;
        UI.CustomIndexToggleGroup.EnableToggle(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B35;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CharacterUtility.GetCharacterFullName(/* … */);
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.LT) goto B19;

    B25:
        if (x8 == 0) goto B35;
        if (w8 == 0) goto B28;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UIPartsDialogTabGroup.Setup(/* … */);
        goto B30;

    B28:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B35:
        UnresolvedCall();
    }

}
