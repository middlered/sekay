// Sekai.StoryFavorite.StoryFavoriteContentView
namespace Sekai.StoryFavorite;

class StoryFavoriteContentView
{
    public StoryFavoriteContentView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.GeneralContentViewBase..ctor);
    }

    private void ChangeScreenAddStoryFavorite(StoryFavoriteListCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<StoryFavorite.ScreenLayerAddStoryFavorite.BootData>(/* … */);
        if (x19 == 0) goto B9;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B9:
        UnresolvedCall();
    }

    private UniTaskVoid ChangeStoryScreen(StoryFavoriteListCell cell)
    {
        // Async MoveNext: 680 bytes, 50 blocks, 16 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.EventUtility.CheckEventDownloadAndChangeScreen x1
        // Async call: Sekai.MasterDataManager.GetMasterUnitStory x1
        // Async call: Sekai.ScreenLayerStorySelect.BootData..ctor x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Generated implementations: 2, 692 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void CreateEventListData()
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

    B2:
        if (x21 == 0) goto B45;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = ClientConfig.UserProfile.StoryFavoriteMax;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x26 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B13;

    B46:
        UnresolvedCall();

    B12:
        // cmp w27, w8
        if (ArmCondition.GE) goto B27;

    B13:
        if (x21 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterEventStory(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        // cmp w8, w9
        if (ArmCondition.HS) goto B26;
        UnresolvedCall();

    B21:
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        // cmp w8, w9
        if (ArmCondition.LO) goto B46;

    B26:
        UnresolvedCall();

    B27:
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        if (x20 == 0) goto B45;
        goto B33;

    B32:
        // cmp x23, x19
        if (ArmCondition.EQ) goto B38;

    B33:
        // cmp x19, x8
        if (ArmCondition.HS) goto B26;
        if (x8 != 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B49;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B49:
        // cmp x19, x8
        if (ArmCondition.HS) goto B26;
        UnresolvedCall();
        goto B32;

    B38:
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UI.ListView.Clear(/* … */);
        if (x0 == 0) goto B45;
        UI.ListView.SetContentFirstIndex(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UI.ListView.CreateViewItem(/* … */);
        return;

    B45:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateStoryFavoriteIntroductionDialog(StoryFavoriteListCell cell)
    {
        // Generated implementations: 2, 740 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        StoryFavoriteIntroductionDialog.Create(/* … */);
        if (x8 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<StoryFavorite.FriendStoryFavoriteComment>(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B26;
        if (x23 == 0) goto B26;
        UnresolvedCall();
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B26;
        if (x28 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (x8 == 0) goto B14;

    B12:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B15;

    B13:
        if (x8 != 0) goto B12;

    B14:

    B15:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 == 0) goto B19;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B26;
        goto B22;

    B19:
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B26;

    B22:
        UnresolvedCall();
        CallConstructor<StoryFavoriteIntroductionDialog.ViewData>(/* … */);
        if (x8 == 0) goto B26;
        if (x22 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B26;
        StoryFavoriteIntroductionDialog.Setup(/* … */);
        return;

    B26:
        UnresolvedCall();
    }

    private void CreateStoryOutLineDialogDialog(StoryFavoriteListCell cell)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        StoryOutLineDialog.Create(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w22, #1
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B44;
        if (x22 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (x8 == 0) goto B21;

    B12:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B50;

    B13:
        if (x8 == 0) goto B44;
        if (x22 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if (x8 == 0) goto B52;

    B19:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B53;

    B20:
        if (x8 != 0) goto B12;

    B21:

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B51:
        if (x8 != 0) goto B19;

    B52:

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B44;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B44;
        goto B40;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B44;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B44;

    B40:
        UnresolvedCall();
        CallConstructor<StoryOutLineDialog.ViewData>(/* … */);
        if (x8 == 0) goto B44;
        if (x21 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B44;
        StoryOutLineDialog.Setup(/* … */);
        return;

    B44:
        UnresolvedCall();
    }

    private void LoadCheckedEventStoryIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickCell(StoryFavoriteListCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (x19 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x9 != 0) goto B18;
        if (x8 == 0) goto B14;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        TailCall(Sekai.StoryFavorite.StoryFavoriteContentView.CreateStoryFavoriteIntroductionDialog);

    B13:
        TailCall(Sekai.StoryFavorite.StoryFavoriteContentView.ChangeScreenAddStoryFavorite);

    B14:
        return;

    B22:
        TailCall(Sekai.StoryFavorite.StoryFavoriteContentView.CreateStoryOutLineDialogDialog);

    B16:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B27;
        StoryFavorite.StoryFavoriteListCell.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B24;

    B29:
        if (x0 == 0) goto B27;

    B30:
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B27;
        if (x9 != 0) goto B17;
        if (x8 == 0) goto B26;

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        StoryFavorite.StoryFavoriteListCell.SetOnClickAction(/* … */);
        if (x0 == 0) goto B27;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();

    B23:
        return;

    B24:
        // cmp x8, #0
        if (x0 != 0) goto B30;
        goto B27;

    B26:
        StoryFavorite.StoryFavoriteListCell.SetOnClickAction(/* … */);
        if (x0 != 0) goto B18;

    B27:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x19 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public override void Release()
    {
        return;
    }

    public void SetEnableButton(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B10;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetEnableVerticalScroll(bool vertical)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        StoryFavorite.StoryFavoriteContentView.SetupInternal(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        StoryFavorite.StoryFavoriteContentView.SetupInternal(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetupInternal(UserStoryFavorite[] userStoryFavorites)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        StoryFavorite.StoryFavoriteContentView.LoadCheckedEventStoryIds(/* … */);
        TailCall(Sekai.StoryFavorite.StoryFavoriteContentView.CreateEventListData);

    B5:
        UnresolvedCall();
    }

    public override bool get_Rotatable()
    {
        return Result();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

}
