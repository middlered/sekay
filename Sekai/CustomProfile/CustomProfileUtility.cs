// Sekai.CustomProfile.CustomProfileUtility
namespace Sekai.CustomProfile;

class CustomProfileUtility
{
    static CustomProfileUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.RefreshParams);
    }

    public static void AddScreenSelectTemplate(ProfileTemplateLayoutData templateData, Action<ProfileCardData> onSelect)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CustomProfile.SelectProfileTemplateWindowDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private static UniTask AddUserProfileBondsHonors(List<ValueTuple<ProfileContentViewBase, ObjectData>> buildContents, GetAnotherProfileResponse anotherProfileResponse, List<BondsHonorData> bondsHonors, bool ignoreHideContent, CancellationTokenSource cancelToken)
    {
        // Async MoveNext: 2560 bytes, 189 blocks, 69 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateHonorContent x1
        // Async call: Sekai.CustomProfile.GenerateHonorData..ctor x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.HonorUtility.TryFindUserHonorMissionProgress x1
        // Async call: Sekai.MasterDataManager.GetMasterHonor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x7
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x3
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 2572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static Task AddUserProfileHonors(List<ValueTuple<ProfileContentViewBase, ObjectData>> buildContents, GetAnotherProfileResponse anotherProfileResponse, ProfileCardData profileCardData, bool ignoreHideContent, CancellationTokenSource cancelToken)
    {
        // Async MoveNext: 2512 bytes, 143 blocks, 55 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateHonorContent x1
        // Async call: Sekai.CustomProfile.GenerateHonorData..ctor x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.HonorUtility.TryFindUserHonorMissionProgress x1
        // Async call: Sekai.MasterDataManager.GetMasterHonor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        _ = System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Task;
        return Result();
    }

    public static void ApplyBuildConentInCardView(ref ProfileCardView view, List<ValueTuple<ProfileContentViewBase, ObjectData>> buildData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B7;

    B54:
        UnresolvedCall();

    B55:
        CallIndirect(x8);
        // cmp w21, w8
        if (ArmCondition.GE) goto B52;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B53;
        CustomProfile.ProfileCardView.AddContent(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileCardView.RectTransform;
        if (x22 == 0) goto B53;
        UnityEngine.Transform.SetParent(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CustomProfile.Float3.ToVector3(/* … */);
        if (x22 == 0) goto B53;
        UnityEngine.Transform.set_localPosition(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CustomProfile.Float3.ToVector3(/* … */);
        if (x22 == 0) goto B53;
        UnityEngine.Transform.set_localScale(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        CustomProfile.Float4.ToQuaternion(/* … */);
        if (x22 == 0) goto B53;
        UnityEngine.Transform.set_rotation(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x22 == 0) goto B53;
        CustomProfile.ProfileContentViewBase.set_Visible(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (x22 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Transform.localPosition;
        if (x22 == 0) goto B53;
        if (x9 == 0) goto B57;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B57:
        UnresolvedCall();
        goto B58;

    B35:

    B58:
        CallIndirect(x8);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Transform.localScale;
        if (x9 == 0) goto B60;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B60:
        UnresolvedCall();
        goto B61;

    B43:

    B61:
        CallIndirect(x8);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Transform.rotation;
        if (x9 == 0) goto B54;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;
        goto B54;

    B51:
        goto B55;

    B52:
        return;

    B53:
        UnresolvedCall();
    }

    private static GenerateCardMemberData BuildCardMemberData(UserCard userCard, CardData cardData, bool canPlayMemorialAnimation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateCardMemberData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static UniTask<List<ValueTuple<ProfileContentViewBase, ObjectData>>> BuildCardObjectsAsync(GetAnotherProfileResponse profileData, ProfileCardData profileCardData, DynamicAtlasStudio atlasStudio, List<DynamicAtlasStudio.RendererInfo> refereceDynamicContents, Action<List<DynamicAtlasStudio.RendererInfo>> onCreatedDynamicContent, bool ignoreHideContent, CancellationTokenSource cancelToken, bool showCreatedDynamicContent = true)
    {
        // Async MoveNext: 15484 bytes, 1114 blocks, 399 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x6
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x7
        // Async call: Sekai.CardMemorialUtility.CanShowOtherUserMemorialEffect x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.AddUserProfileBondsHonors x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.AddUserProfileHonors x2
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildCardMemberData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildIconItemContentViewInternal x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildIconOtherContentViewInternal x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildImageContentViewInternal x4
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildMemberIconContentViewInternal x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllCollectionMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllGeneralBackgroundMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllGeneralMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllOtherMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllStandMemberImageData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllStoryBackgroundMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateCollectionContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateGeneralContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateOtherUserCardMemberContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateShapeContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateStampContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateTextContent x1
        // Async call: Sekai.CustomProfile.GenerateCollectionData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateGeneralData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateShapeData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateStampData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateTextData..ctor x1
        // Async call: Sekai.CustomProfile.ProfileCardData.get_ContentCount x1
        // Async call: Sekai.UserCard..ctor x1
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x3
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x2
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x23
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x9
        // Async call: System.Threading.CancellationTokenSource.get_Token x6
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x6
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<List<ValueTuple<ProfileContentViewBase, ObjectData>>> BuildCardObjectsAsync(GetUserProfileResponse profileData, ProfileCardData profileCardData, DynamicAtlasStudio atlasStudio, Action<List<DynamicAtlasStudio.RendererInfo>> onCreatedDynamicContent, bool ignoreHideContent, CancellationTokenSource cancelToken, bool showCreatedDynamicContent = true)
    {
        // Async MoveNext: 748 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildCardObjectsAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<List<ValueTuple<ProfileContentViewBase, ObjectData>>> BuildCardObjectsAsync(GetUserProfileResponse profileData, ProfileCardData profileCardData, DynamicAtlasStudio atlasStudio, List<DynamicAtlasStudio.RendererInfo> refereceDynamicContents, Action<List<DynamicAtlasStudio.RendererInfo>> onCreatedDynamicContent, bool ignoreHideContent, CancellationTokenSource cancelToken, bool showCreatedDynamicContent = true)
    {
        // Async MoveNext: 19740 bytes, 1457 blocks, 526 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x8
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x7
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildCardMemberData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildIconItemContentViewInternal x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildIconOtherContentViewInternal x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildImageContentViewInternal x4
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildMemberIconContentViewInternal x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllCollectionMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllGeneralBackgroundMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllGeneralMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllOtherMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllStandMemberImageData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetAllStoryBackgroundMasterData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateCardMemberContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateCollectionContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateGeneralContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateHonorContent x2
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateShapeContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateStampContent x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateTextContent x1
        // Async call: Sekai.CustomProfile.GenerateCollectionData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateGeneralData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateHonorData..ctor x2
        // Async call: Sekai.CustomProfile.GenerateShapeData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateStampData..ctor x1
        // Async call: Sekai.CustomProfile.GenerateTextData..ctor x1
        // Async call: Sekai.CustomProfile.ProfileCardData.get_ContentCount x1
        // Async call: Sekai.HonorUtility.TryFindUserHonorMissionProgress x2
        // Async call: Sekai.MasterDataManager.GetMasterHonor x2
        // Async call: Sekai.UserDataManager.GetHonorMissionMap x2
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x5
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x2
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x36
        // Async call: System.Comparison<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x15
        // Async call: System.Threading.CancellationTokenSource.get_Token x8
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x8
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static string BuildCardThumbnailAccessUrl(string imagePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (w8 == 0) goto B11;
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 == 0) goto B12;

    B10:
        TailCall(System.IO.Path.Combine);

    B11:
        UnresolvedCall();
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 != 0) goto B10;

    B12:
        UnresolvedCall();
        goto B10;

    B8:
        UnresolvedCall();
    }

    private static UniTask BuildIconItemContentViewInternal(List<ValueTuple<ProfileContentViewBase, ObjectData>> list, List<ImageData> images, bool ignoreHideContent, CancellationTokenSource cancelToken)
    {
        // Async MoveNext: 2848 bytes, 178 blocks, 70 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildIconViewName x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateImageContent x1
        // Async call: Sekai.CustomProfile.GenerateImageData..ctor x1
        // Async call: Sekai.MasterDataManager.get_CustomProfileMaterialResources x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 2860 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask BuildIconOtherContentViewInternal(List<ValueTuple<ProfileContentViewBase, ObjectData>> list, List<IconShapeData> iconOthers, bool ignoreHideContent, CancellationTokenSource cancelToken)
    {
        // Async MoveNext: 1584 bytes, 101 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateIconShapeContent x1
        // Async call: Sekai.CustomProfile.GenerateIconShapeData..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static string BuildIconViewName(ContentType type, string baseName, string featureName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (x19 == 0) goto B9;

    B2:
        // cmp w21, #0xe
        if (ArmCondition.EQ) goto B10;

    B3:
        // cmp w21, #0xd
        if (ArmCondition.EQ) goto B14;
        // cmp w21, #0xc
        if (ArmCondition.NE) goto B18;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        goto B17;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B2;

    B9:
        // cmp w21, #0xe
        if (ArmCondition.NE) goto B3;

    B10:
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        WordingManager.Get(/* … */);
        TailCall(System.String.Format);

    B18:
        return Result();

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        TailCall(System.String.Format);
    }

    private static UniTask BuildImageContentViewInternal(List<ValueTuple<ProfileContentViewBase, ObjectData>> list, ContentType type, List<ImageData> images, List<MasterResource> resources, bool ignoreHideContent, CancellationTokenSource cancelToken)
    {
        // Async MoveNext: 2588 bytes, 170 blocks, 65 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateImageContent x1
        // Async call: Sekai.CustomProfile.GenerateImageData..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x7
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 2600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask BuildMemberIconContentViewInternal(List<ValueTuple<ProfileContentViewBase, ObjectData>> list, List<ImageData> images, bool ignoreHideContent, CancellationTokenSource cancelToken)
    {
        // Async MoveNext: 2848 bytes, 178 blocks, 70 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.BuildIconViewName x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.InstantiateImageContent x1
        // Async call: Sekai.CustomProfile.GenerateImageData..ctor x1
        // Async call: Sekai.MasterDataManager.get_CustomProfileCharacterIconResources x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 2860 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static Vector3 CalcDeltaConvertibleScaleValueFrom(Vector2 currentVector, Vector2 prevVector)
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w9 == 0) goto B22;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B20:
        if (w8 != 0) goto B9;
        goto B24;

    B21:
        UnresolvedCall();
        if (w9 != 0) goto B19;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B26;
        goto B16;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:

    B16:
        _ = UnityEngine.Screen.dpi;
        return Result();
    }

    public static float CalcDeltaRotationValueFrom(Vector2 currentVector, Vector2 prevVector)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B26:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s1, s0
        if (ArmCondition.MI) goto B15;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        // fcmp s1, #0.0
        // fcmp s2, #0.0
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s2
        return Result();

    B16:
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B9;
    }

    public static Vector3 CalcDeltaScaleValueFrom(Vector2 currentVector, Vector2 prevVector)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w9 == 0) goto B18;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B19;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B7:
        UnresolvedCall();

    B16:
        _ = UnityEngine.Screen.dpi;
        return Result();

    B17:
        UnresolvedCall();
        if (w9 != 0) goto B14;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B16;
    }

    public static UniTask<bool> ChangeProfileNameAPI(int profileId, string name)
    {
        // Async MoveNext: 952 bytes, 46 blocks, 13 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCardOrdersFrom x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SaveProfileAPI x1
        // Async call: Sekai.NGWordChecker.CheckNGWords x1
        // Async call: Sekai.NGWordChecker.ShowNGWordSubWindow x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 1044 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static Vector3 ClampScale(ProfileContentViewBase content, Vector3 scale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B38;
        _ = CustomProfile.ProfileContentViewBase.IgnoreInverseScale;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B38;
        _ = UnityEngine.RectTransform.rect;
        if (w8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B41:
        if (w9 == 0) goto B51;

    B42:
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B43:
        if (w8 == 0) goto B52;

    B14:
        // fcmp s1, s0
        // fcmp s12, s8
        if (ArmCondition.PL) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B54;

    B18:
        if (w8 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B20:
        if (w8 == 0) goto B30;

    B21:
        // fcmp s12, s0
        if (ArmCondition.LE) goto B31;

    B46:
        if ((w8 & (1UL << 0)) == 0) goto B55;
        if (w8 == 0) goto B56;

    B48:
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B26:
        if (w8 == 0) goto B37;

    B27:
        goto B54;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B50:
        UnresolvedCall();
        if (w9 != 0) goto B42;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B52:
        UnresolvedCall();
        goto B14;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B30:
        UnresolvedCall();
        // fcmp s12, s0
        if (ArmCondition.GT) goto B46;

    B31:

    B54:
        _ = CustomProfile.ProfileContentViewBase.IsInversed;
        // cmp w0, #0
        return Result();

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B37:
        UnresolvedCall();
        goto B27;

    B38:
        UnresolvedCall();
    }

    public static Vector3 ClampShapeScale(ProfileContentViewBase content, Vector3 scale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        _ = CustomProfile.ProfileContentViewBase.IgnoreInverseScale;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.RectTransform.rect;
        if (w8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        goto B16;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B11:
        UnresolvedCall();
        if (w8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        if (w8 == 0) goto B17;

    B14:
        // fcmp s0, s1
        // fcmp s0, s1
        _ = CustomProfile.ProfileContentViewBase.IsInversed;
        // cmp w0, #0
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        goto B14;

    B18:
        UnresolvedCall();
    }

    public static void CleanThumbnailCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        _ = UnityEngine.Application.temporaryCachePath;
        System.String.Concat(/* … */);
        System.IO.Directory.Exists(/* … */);
        if (w0 == 0) goto B13;
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        _ = UnityEngine.Application.temporaryCachePath;
        System.String.Concat(/* … */);
        TailCall(System.IO.Directory.Delete);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;

    B13:
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        goto B8;
    }

    public static CustomProfileSelectorSubWindowBase CreateSelectorSubWindow(ContentCategoryType type, Dictionary<ResourceType, List<UserCustomProfileResource>> userResourcesTable, ProfileCardView profileCardView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B74;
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

    B74:
        // cmp w21, #5
        if (ArmCondition.LE) goto B63;
        // cmp w21, #7
        if (ArmCondition.LE) goto B67;
        // cmp w21, #8
        if (ArmCondition.EQ) goto B24;
        // cmp w21, #9
        if (ArmCondition.EQ) goto B32;
        // cmp w21, #0xa
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B63:
        // cmp w21, #2
        if (ArmCondition.GT) goto B69;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B16;
        // cmp w21, #2
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B69:
        // cmp w21, #3
        if (ArmCondition.EQ) goto B20;
        // cmp w21, #4
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B67:
        // cmp w21, #6
        if (ArmCondition.EQ) goto B28;
        // cmp w21, #7
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;
        goto B36;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B60;

    B36:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);

    B37:
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B48;

    B39:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B41:
        if (w8 == 0) goto B58;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);
        goto B55;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B39;

    B48:
        if (x20 == 0) goto B60;
        _ = CustomProfile.ProfileCardView.ContentCount;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CustomProfile.ProfileCardView.ContentCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B83;
        if (x21 == 0) goto B61;

    B52:
        CustomProfile.ProfileCardView.GetContentOf(/* … */);
        UnresolvedCall();
        _ = CustomProfile.ProfileCardView.ContentCount;
        // cmp w23, w0
        if (ArmCondition.LT) goto B52;

    B83:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileSubWindowData>(/* … */);
        if (x22 == 0) goto B60;
        CallIndirect(x9);

    B55:
        return Result();

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B60:
        UnresolvedCall();

    B61:
        CustomProfile.ProfileCardView.GetContentOf(/* … */);
        UnresolvedCall();
    }

    public static Texture2D DecodeCardTexture(string base64RawData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        CP.Base64Utility.Decode(/* … */);
        UnityEngine.ImageConversion.LoadImage(/* … */);
        return Result();
    }

    public static UniTask<bool> DeleteCardAPI(int profileId, int cardId)
    {
        // Async MoveNext: 2100 bytes, 111 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.OpenConnectionErrorDialog x1
        // Async call: Sekai.CustomProfile.DeleteUserProfileCardAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 5, 2272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void DeleteThumbnailCache(string imagePath)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = UnityEngine.Application.temporaryCachePath;
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        System.IO.File.Exists(/* … */);
        if (w0 == 0) goto B11;
        TailCall(System.IO.File.Delete);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B11:
        return;
    }

    public static string EncodeCardTexture(Texture2D texture)
    {
        UnityEngine.ImageConversion.EncodeToJPG(/* … */);
        TailCall(CP.Base64Utility.Encode);
    }

    public static UserMusicResult[] ExcludeLimitedTimeMusic(UserMusicResult[] result)
    {
        // Generated implementations: 2, 292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass183_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetAllMasterLimitedTimeMusics(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public static bool ExistDiffCardData(ProfileCardData source, ProfileCardData target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B41;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        // cmp w8, #2
        if (ArmCondition.LT) goto B32;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;

    B32:
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardData>(/* … */);
        if (x22 == 0) goto B45;
        _ = System.Text.Encoding.UTF8;
        CP.JsonSerializer.ToJson(/* … */);
        if (x21 == 0) goto B45;
        CallIndirect(x9);
        CP.JsonSerializer.ToJson(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B45;
        if (x0 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B43;
        if (ArmCondition.LT) goto B44;

    B46:
        // cmp w11, w12
        // ccmp w9, #0, #4, eq
        if (ArmCondition.NE) goto B46;
        goto B42;

    B41:

    B42:
        return Result();

    B43:
        return Result();

    B44:
        return Result();

    B45:
        UnresolvedCall();
    }

    public static bool ExistProfileOf(int profileId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass98_0>(/* … */);
        if (x20 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllCollectionMasterData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        goto B14;

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllGeneralBackgroundMasterData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        goto B14;

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllGeneralMasterData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        goto B14;

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static List<UserCustomProfileResource> GetAllHasResourceUserData(ResourceType type, int profileId)
    {
        // Generated implementations: 3, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B46;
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

    B46:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass146_0>(/* … */);
        if (x21 == 0) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass146_1>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B37;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileResource>(/* … */);
        if (x24 == 0) goto B37;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B15;

    B38:
        if (x22 == 0) goto B37;
        if (x8 == 0) goto B34;
        goto B21;

    B40:
        if (x22 == 0) goto B37;

    B21:
        // cmp w8, w9
        if (ArmCondition.GE) goto B33;
        if (x22 != 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;

    B27:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        // cmp w23, w8
        if (ArmCondition.LT) goto B27;
        goto B40;

    B32:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B33:
        return Result();

    B34:
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        if (x8 != 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllOtherMasterData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        goto B14;

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static List<SelectableMemberCard> GetAllSelectableUserCards()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.GetSelectableUserCards);
    }

    public static List<MasterResource> GetAllShapeMasterData()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B7:
        if (w8 == 0) goto B29;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B31;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B34:
        UnresolvedCall();
        CallConstructor<CustomProfile.MasterResource>(/* … */);
        if (x21 == 0) goto B32;
        // cmp w23, w8
        if (ArmCondition.HS) goto B31;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.HS) goto B31;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LE) goto B34;

    B26:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllStampMasterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllStandMemberImageData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        goto B14;

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllStandMemberImageData(List<int> filterCharacterIds)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CustomProfile.CustomProfileUtility.GetAllStandMemberImageData(/* … */);
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetAllStandMemberImageData(/* … */);
        if (x0 == 0) goto B20;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (x19 == 0) goto B19;
        if (x21 == 0) goto B14;
        goto B11;

    B10:
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B10;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B18;
        // cmp w22, w8
        if (ArmCondition.LT) goto B14;

    B17:
        return Result();

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B20:
        UnresolvedCall();
    }

    public static List<MasterResource> GetAllStoryBackgroundMasterData()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        goto B14;

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    public static IEnumerator GetCacheOrDownloadProfileThumbnailTexture(string imagePath, Action<Texture2D> callback)
    {
        // Generated implementations: 7, 2724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<GetCacheOrDownloadProfileThumbnailTexture>d__178>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public static ProfileCardData GetCardData(int profileId, int cardId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass94_0>(/* … */);
        if (x21 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardData>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static ProfileCardGroup GetCardGroupData(int profileId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass96_0>(/* … */);
        if (x20 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B12;

    B9:
        if (x19 != 0) goto B15;
        goto B25;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B25;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if (x20 == 0) goto B24;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B18;

    B20:
        if (x22 == 0) goto B22;
        goto B23;

    B22:

    B23:
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardGroup>(/* … */);
        return Result();

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    public static ProfileCardGroup GetCardGroupData(string profileName, UserCustomProfileCard[] targetProfileCards)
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

    B2:
        if (x21 == 0) goto B22;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B6:
        if (x20 != 0) goto B13;
        goto B22;

    B8:
        goto B19;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        if (x21 == 0) goto B20;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B16;

    B18:
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileCardGroup>(/* … */);

    B19:
        return Result();

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B22:
        UnresolvedCall();
    }

    public static List<UserCustomProfileCardOrder> GetCardOrdersFrom(int profileId)
    {
        // Generated implementations: 2, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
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

    B26:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass95_0>(/* … */);
        if (x20 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        if (x19 == 0) goto B21;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileCardOrder>(/* … */);
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B9;

    B12:
        if (w8 == 0) goto B16;
        if (x20 == 0) goto B17;

    B14:
        if (x19 != 0) goto B20;
        goto B24;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B24;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        return Result();

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileCardOrder>(/* … */);

    B24:
        UnresolvedCall();
    }

    public static GetUserProfileResponse GetClientUserProfileData()
    {
        // Generated implementations: 1, 24 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<GetUserProfileResponse>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UserData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x20 == 0) goto B53;
        UnresolvedCall();
        if (x19 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        UserDataManager.GetChallengeLiveSoloResults(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x21 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B53;
        goto B54;

    B46:
        if (x8 == 0) goto B53;

    B54:
        // cmp w25, w9
        if (ArmCondition.GE) goto B48;
        if (x21 == 0) goto B53;
        _ = UserProfileHonor.Type;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B42;
        // cmp w0, #1
        if (ArmCondition.NE) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B53;
        goto B58;

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B53;

    B58:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        goto B46;

    B48:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        UnresolvedCall();

    B52:
        return Result();

    B53:
        UnresolvedCall();
    }

    public static Color GetColorFromColorId(int colorId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        CustomProfile.CustomProfileUtility.GetMasterColorFromColorId(/* … */);
        if (x0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(Sekai.ColorUtility.Create);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetMasterColorFromColorId(/* … */);
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        TailCall(Sekai.ColorUtility.Create);
    }

    public static string GetFont(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterDataManager.CustomProfileFont;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterDataManager.CustomProfileFont;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static string[] GetFont()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileFont;
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B15;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B20;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x19 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B27;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetFontName(int id)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        CustomProfile.CustomProfileUtility.GetFontName(/* … */);
        if (x0 == 0) goto B7;

    B3:
        // cmp w8, w19
        if (ArmCondition.LS) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetFontName(/* … */);
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public static string[] GetFontName()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = MasterDataManager.CustomProfileFont;
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B15;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B20;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x19 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B27;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterTextColor GetMasterColorFromColorCode(string colorCode)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass171_0>(/* … */);
        if (x20 == 0) goto B10;
        // cmp w8, #8
        if (ArmCondition.LT) goto B14;
        System.String.Remove(/* … */);
        if (x0 == 0) goto B10;

    B14:
        System.String.ToLower(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = MasterDataManager.CustomProfileTextColors;
        if (x0 == 0) goto B10;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MasterTextColor GetMasterColorFromColorId(int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = MasterDataManager.CustomProfileTextColors;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = MasterDataManager.CustomProfileTextColors;
        if (x0 == 0) goto B12;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B13;

    B11:
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static int GetOmikujiCountOf(int omikujiGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        goto B5;

    B20:

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;

    B5:
        if (x8 == 0) goto B22;
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w22, w9
        if (ArmCondition.HS) goto B18;
        if (x8 == 0) goto B22;
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w22, w9
        if (ArmCondition.HS) goto B18;
        if (x8 != 0) goto B20;

    B22:
        UnresolvedCall();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static string GetProfileName(int profileId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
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

    B13:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass99_0>(/* … */);
        if (x19 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B11;
        System.Text.StringBuilder.AppendFormat(/* … */);
        CallIndirect(x9);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static List<SelectableMemberCard> GetSelectableUserCards(CardRarityFilterType[] filterRarities, List<int> filterCharacterIds, CustomProfileUtility.SortType sortType, SortOrderBy order, CardList.FilterIllustVariant[] filterIllustVariants)
    {
        // Generated implementations: 3, 500 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B62;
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

    B62:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass129_0>(/* … */);
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CardList.NormalizeFilterIllustVariants(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B70;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass129_1>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B53;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x27 == 0) goto B53;
        if (w26 == 0) goto B71;
        // cmp w26, #1
        if (ArmCondition.NE) goto B12;
        goto B27;

    B70:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B100;

    B71:

    B27:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);

    B12:
        // cmp w25, #1
        if (ArmCondition.NE) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Reverse(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterCardMemorializationMap(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B100;
        goto B76;

    B74:
        UnresolvedCall();

    B75:
        // cmp w26, w8
        if (ArmCondition.GE) goto B99;

    B76:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 == 0) goto B79;
        CardUtility.GetMasterCard(/* … */);
        if (x21 != 0) goto B80;
        goto B39;

    B79:
        UnresolvedCall();
        CardUtility.GetMasterCard(/* … */);
        if (x21 == 0) goto B39;

    B80:
        if (x27 == 0) goto B53;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B75;

    B39:
        if (x20 == 0) goto B84;
        if (x27 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        goto B44;

    B84:
        if (x27 == 0) goto B53;

    B44:
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B47;
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<CustomProfile.SelectableMemberCard>(/* … */);
        if (x22 == 0) goto B53;
        UnresolvedCall();

    B47:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        _ = UserCard.DoneSpecialTraining;
        if (w0 == 0) goto B91;
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<CustomProfile.SelectableMemberCard>(/* … */);
        if (x22 == 0) goto B53;
        UnresolvedCall();

    B91:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        if (w8 == 0) goto B95;
        CustomProfile.CustomProfileUtility.IsMemorialized(/* … */);
        if (w0 == 0) goto B75;
        goto B96;

    B95:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.IsMemorialized(/* … */);
        if (w0 == 0) goto B75;

    B96:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<CustomProfile.SelectableMemberCard>(/* … */);
        if (x22 != 0) goto B74;
        goto B53;

    B99:

    B100:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        _ = MasterDataManager.CustomProfileMemberResourceExcludeCards;
        if (x19 == 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B53;
        if (x22 == 0) goto B24;
        goto B21;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (x8 == 0) goto B53;

    B21:
        // cmp w9, w8
        if (ArmCondition.GE) goto B25;
        if (x20 != 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B20;

    B24:
        // cmp w8, #1
        if (ArmCondition.GE) goto B51;

    B25:
        return Result();

    B51:
        if (x8 != 0) goto B53;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    public static List<HonorUtility.ViewData> GetSelectableUserHonor()
    {
        // Generated implementations: 4, 400 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B6:
        if (x19 == 0) goto B33;

    B7:
        UnresolvedCall();

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B73;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B73;

    B13:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass174_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<HonorUtility.ViewData>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B32;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        goto B7;

    B25:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B27;

    B26:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return Result();

    B28:
        UnresolvedCall();
        goto B43;

    B29:
        UnresolvedCall();
        goto B43;

    B30:
        UnresolvedCall();
        goto B43;

    B31:
        UnresolvedCall();
        goto B43;

    B32:
        UnresolvedCall();
        goto B43;

    B33:
        UnresolvedCall();
        goto B43;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B43:
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterResource GetShapeMasterData(int id)
    {
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B2:
        CustomProfile.CustomProfileUtility.GetAllShapeMasterData(/* … */);
        if (x0 == 0) goto B18;

    B3:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;
        goto B14;

    B13:

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B17:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetAllShapeMasterData(/* … */);
        if (x0 != 0) goto B3;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B24;
        goto B15;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterCustomProfileUserInterfaceIconResource GetUserInterfaceIconMasterData(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = MasterDataManager.CustomProfileUserInterfaceIconResources;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        if (x20 == 0) goto B16;
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        goto B15;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B22;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B23;

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Dictionary<int, UserCustomProfileResource> GetValidateRemainCollectionResources(List<UserCustomProfileResource> collectionResources, List<CollectionData> collections)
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
        if (x21 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B6;

    B39:
        CP.LogUtility.LogError(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B25;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = CustomProfile.UserCustomProfileResource.ResourceType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileResource>(/* … */);
        if (x20 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;
        goto B25;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        _ = CustomProfile.UserCustomProfileResource.ResourceType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B16:
        if (w8 == 0) goto B22;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B18:
        if (w8 != 0) goto B39;
        goto B40;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B40:
        UnresolvedCall();
        goto B39;

    B25:
        if (x19 == 0) goto B38;
        // cmp w8, #1
        if (x20 == 0) goto B33;
        if (ArmCondition.LT) goto B37;
        goto B30;

    B29:
        // cmp w21, w8
        if (ArmCondition.GE) goto B37;

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B38;
        goto B29;

    B33:
        if (ArmCondition.LT) goto B37;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B38;
        // cmp w21, w8
        if (ArmCondition.LT) goto B35;

    B37:
        return Result();

    B38:
        UnresolvedCall();
    }

    public static Dictionary<int, UserCustomProfileResource> GetValidateRemainCollectionResources(List<UserCustomProfileResource> collectionResources, List<ProfileContentViewBase> placedContents)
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

    B2:
        if (x21 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        if (x20 == 0) goto B33;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileResource>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B8:
        if (x19 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B12;

    B36:

    B11:
        // cmp w21, w8
        if (ArmCondition.GE) goto B32;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B34;
        CallIndirect(x9);
        // cmp w0, #0xa
        if (ArmCondition.NE) goto B11;
        _ = CustomProfile.ProfileContentViewBase.IsValid;
        if (w0 == 0) goto B11;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B19:
        // cmp w9, w11
        if (ArmCondition.LO) goto B21;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B25;

    B21:
        // cmp w9, w11
        if (ArmCondition.LO) goto B23;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B27;

    B23:
        if (x20 != 0) goto B29;
        goto B34;

    B25:
        if (x20 != 0) goto B29;
        goto B34;

    B27:
        if (x8 == 0) goto B34;
        if (x20 == 0) goto B34;

    B29:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B36;
        goto B34;

    B32:
        return Result();

    B33:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.UserCustomProfileResource>(/* … */);
        UnresolvedCall();
    }

    public static CardMemberContentViewBase InstantiateCardMemberContent(GenerateCardMemberData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateCardMemberContentCore);
    }

    private static CardMemberContentViewBase InstantiateCardMemberContentCore(GenerateCardMemberData data, bool isOtherUser, UserCardMemorialization[] otherUserMemorializations)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 == 0) goto B7;
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (w22 == 0) goto B8;

    B5:
        if (x20 == 0) goto B14;
        CustomProfile.CardMemberContentViewBase.SetOtherUserMemorializations(/* … */);
        goto B9;

    B7:
        UnresolvedCall();
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (w22 != 0) goto B5;

    B8:
        if (x20 == 0) goto B14;

    B9:
        CustomProfile.CardMemberContentViewBase.Refresh(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CardUtility.GetMasterCard(/* … */);
        if (x0 == 0) goto B14;
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B14;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public static ProfileContentViewBase InstantiateCollectionContent(GenerateCollectionData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass122_0>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CustomProfile.CustomProfileUtility.InstantiateCollectionContent(/* … */);
        return Result();

    B10:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    public static ProfileContentViewBase InstantiateCollectionContent(GenerateCollectionData data, MasterResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B54;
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

    B54:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass123_0>(/* … */);
        if (x22 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B43;
        _ = CustomProfile.MasterResource.ResourceCollectionType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B26;
        // cmp w0, #1
        if (ArmCondition.NE) goto B38;
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B43;
        CustomProfile.CollectionCustomPrefabContentView.RefreshAsync(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterOmikuji(/* … */);
        if (x0 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.String.ToUpper(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        WordingManager.Get(/* … */);
        _ = LotteryGame.MasterOmikuji.UnitType;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnitUtility.GetName(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        if (w8 == 0) goto B44;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B44;
        UnresolvedCall();
        if (x8 == 0) goto B43;
        // cmp w9, #4
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x21 == 0) goto B43;
        UnityEngine.Object.set_name(/* … */);
        goto B37;

    B26:
        if (x8 == 0) goto B43;
        if (x9 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateImageData>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CustomProfile.CustomProfileUtility.InstantiateImageContent(/* … */);
        if (x0 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Sprite.texture;
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        if (x0 == 0) goto B43;
        CallIndirect(x9);
        if (x0 == 0) goto B43;
        UnityEngine.Material.SetTexture(/* … */);

    B37:
        return Result();

    B38:
        if (x8 == 0) goto B43;
        if (x9 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateImageData>(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateImageContent);

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public static GeneralContentViewBase InstantiateGeneralContent(GenerateGeneralData data, GetAnotherProfileResponse profileData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.IO.Path.Combine(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static GeneralContentViewBase InstantiateGeneralContent(GenerateGeneralData data, GetUserProfileResponse profileData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.IO.Path.Combine(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static HonorContentView InstantiateHonorContent(GenerateHonorData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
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

    B35:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x20 == 0) goto B34;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterHonor(/* … */);
        CallConstructor<HonorCustomize>(/* … */);
        if (x19 == 0) goto B34;
        CustomProfile.HonorContentView.Refresh(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B34;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x19 == 0) goto B34;
        CustomProfile.HonorContentView.Refresh(/* … */);
        if (x21 == 0) goto B34;
        goto B28;

    B19:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B21:
        if (w8 == 0) goto B32;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);
        goto B43;

    B27:
        System.String.Concat(/* … */);

    B28:
        UnityEngine.Object.set_name(/* … */);

    B43:
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B34:
        UnresolvedCall();
    }

    public static IconShapeContentView InstantiateIconShapeContent(GenerateIconShapeData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x19 == 0) goto B17;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CustomProfile.CustomProfileUtility.GetUserInterfaceIconMasterData(/* … */);
        CustomProfile.CustomProfileUtility.LoadIconImage(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x21 == 0) goto B17;
        if (x20 == 0) goto B17;
        CustomProfile.IconShapeContentView.Setup(/* … */);
        goto B12;

    B11:
        if (x21 == 0) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CustomProfile.CustomProfileUtility.BuildIconViewName(/* … */);
        if (x20 == 0) goto B17;
        UnityEngine.Object.set_name(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static ImageContentView InstantiateImageContent(ContentType type, GenerateImageData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x21 == 0) goto B8;
        CustomProfile.ImageContentView.Refresh(/* … */);
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private static CardMemberContentViewBase InstantiateOtherUserCardMemberContent(GenerateCardMemberData data, UserCardMemorialization[] memorializations)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.InstantiateCardMemberContentCore);
    }

    public static ShapeContentView InstantiateShapeContent(GenerateShapeData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x19 == 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CustomProfile.CustomProfileUtility.GetShapeMasterData(/* … */);
        CustomProfile.CustomProfileUtility.LoadShapeImage(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        if (x21 == 0) goto B14;
        if (x20 == 0) goto B14;
        CustomProfile.ColorShapeContentViewBase.Setup(/* … */);
        goto B12;

    B10:
        if (x21 == 0) goto B13;
        if (x20 == 0) goto B14;

    B12:
        UnityEngine.Object.set_name(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public static ImageContentView InstantiateStampContent(GenerateStampData generateStampData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterStamp(/* … */);
        if (x0 == 0) goto B12;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetStampBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x20 == 0) goto B12;
        CustomProfile.ImageContentView.Refresh(/* … */);
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public static TextContentView InstantiateTextContent(GenerateTextData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B7;
        CustomProfile.TextContentView.Refresh(/* … */);
        if (x19 == 0) goto B7;
        UnityEngine.Object.set_name(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsCollectionSufficientForSave(int selectedProfileId, ProfileCardData cardData)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CustomProfile.CustomProfileUtility.GetAllHasResourceUserData(/* … */);
        if (x19 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetAllHasResourceUserData(/* … */);
        if (x19 == 0) goto B15;

    B6:
        CustomProfile.CustomProfileUtility.GetValidateRemainCollectionResources(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        // cmp w19, #1
        if (ArmCondition.LT) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        CustomProfile.CustomProfileUtility.OpenNeedCollectionDialog(/* … */);

    B23:
        // cmp w19, #1
        return Result();

    B15:
        UnresolvedCall();
    }

    private static bool IsMemorialized(Dictionary<int, MasterCardMemorialization> cardMemorializationMap, int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B6;

    B5:
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UserDataManager.GetUserCardMemorialization(/* … */);
        // cmp x0, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    public static Sprite LoadIconImage(MasterCustomProfileUserInterfaceIconResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailCall(Sekai.AssetManager.LoadAssetBundle<object>);

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public static Sprite LoadShapeImage(MasterResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        TailCall(Sekai.AssetManager.LoadAssetBundle<object>);

    B5:
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if (w8 == 0) goto B15;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B17:
        UnresolvedCall();
    }

    public static void OpenCantCopyCardSetDialog()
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

    public static CustomProfileCheckSaveDialog OpenCheckBackScreenDialog(Action<CustomProfileCheckSaveDialog.SelectType> onClosed)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public static CustomProfileCheckDeleteDialog OpenCheckDeleteCardDialog(Texture texture, Action onOk, Action onCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B9;
        CustomProfile.CustomProfileCheckDeleteDialog.Setup(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static Common2ButtonDialog OpenCleanupDialog(Action<bool> callback)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass157_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static Common1ButtonDialog OpenCollectionUseLimitDialog(Action onOk)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return Result();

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static CustomProfileColorPickerSubWindow OpenColorPicker(Action<Color> onSelectColor, string titleKey, int selectedColorId)
    {
        // Generated implementations: 3, 628 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B34;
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

    B34:
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass169_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = MasterDataManager.CustomProfileTextColors;
        if (w8 == 0) goto B11;
        if (x25 != 0) goto B29;
        goto B12;

    B11:
        UnresolvedCall();
        if (x25 != 0) goto B29;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x25 != 0) goto B21;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B28;
        CustomProfileColorPickerSubWindow.Setup(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    public static Common1ButtonDialog OpenConnectionErrorDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpenConnectionErrorDialog);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpenConnectionErrorDialog);
    }

    public static Common1ButtonDialog OpenConnectionErrorDialog(Action onClickOk)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return Result();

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void OpenCopyProfileCardDialog(string profileName, Texture texture, Action onOk)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.GetFormat(/* … */);
        if (x21 == 0) goto B14;
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        TailCall(Sekai.CopyProfileCardDialog.Setup);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static CustomProfileFontSelectorSubWindow OpenFontSelector(Action<MasterFont> onSelectFont, int selectedFontId)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = MasterDataManager.CustomProfileFont;
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x1 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B16;
        CustomProfileFontSelectorSubWindow.Setup(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public static HonorBackgroundAndWordSelectDialog OpenHonorBackgroundAndWordSelectDialog(HonorUtility.HonorGroupData groupData, Action<HonorUtility.HonorCustomizeSelect> onSelected)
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
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        HonorBackgroundAndWordSelectDialog.Setup(/* … */);
        UnresolvedCall();
        HonorBackgroundAndWordSelectDialog.ChangeDecideButtonSE(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static HonorRarityAndSizeSelectDialog OpenHonorRaityAndSizeSelectDialog(HonorUtility.HonorGroupData groupData, Action<HonorUtility.ViewData, HonorSlot> onSelected)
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
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        HonorRarityAndSizeSelectDialog.Setup(/* … */);
        UnresolvedCall();
        HonorRarityAndSizeSelectDialog.ChangeDecideButtonSE(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static void OpenNeedCollectionDialog(List<KeyValuePair<int, UserCustomProfileResource>> remainResources)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        if (x21 == 0) goto B19;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x26 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<ResourceShortageDialogCell.CellData>(/* … */);
        if (x24 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B13:
        // cmp x22, x8
        if (ArmCondition.HS) goto B17;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B15:
        if (x19 == 0) goto B20;
        ResourceShortageDialog.Setup(/* … */);
        ResourceShortageDialog.SetCollectionShortageText(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Deconstruct(/* … */);
        if (x21 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<ResourceShortageDialogCell.CellData>(/* … */);
        UnresolvedCall();
    }

    public static CustomProfileSelectCardTypeDialog OpenSelectMemberCardTypeDialog(int cardId, bool afterSpecialTraining, bool useMemorial, Action<CardMemberType, bool> onSelected)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        CustomProfile.CustomProfileSelectCardTypeDialog.Refresh(/* … */);
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public static void OpenSelectOmikujiDaialog(List<UserOmikuji> omikujis, Action<MasterOmikuji> onSelected, Action onCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B26;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B26;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B26;
        // cmp w8, #1
        if (x28 == 0) goto B20;
        if (ArmCondition.LT) goto B21;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        if (x23 == 0) goto B26;
        MasterDataManager.GetMasterOmikuji(/* … */);
        if (x0 == 0) goto B26;
        _ = LotteryGame.MasterOmikuji.UnitType;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        _ = LotteryGame.MasterOmikuji.UnitType;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        _ = LotteryGame.MasterOmikuji.UnitType;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B26;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B12;
        goto B21;

    B20:
        if (ArmCondition.GE) goto B22;

    B21:
        LotteryGame.SelectOmikujiRarityDialog.Refresh(/* … */);
        return;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        if (x20 == 0) goto B26;
        MasterDataManager.GetMasterOmikuji(/* … */);
        if (x0 == 0) goto B26;
        _ = LotteryGame.MasterOmikuji.UnitType;

    B26:
        UnresolvedCall();
    }

    public static Common1ButtonDialog OpneMaxPlaceContentCountDialog(Action onOk)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return Result();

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static ProfileTemplateLayoutData ReadTemplateLayoutData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.LoadAssetBundle<object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ProfileTemplateLayoutData>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x20 == 0) goto B11;
        _ = UnityEngine.TextAsset.text;
        CP.JsonSerializer.FromJson<__Il2CppFullySharedGenericType>(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        AssetManager.DisposeImmediate(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private static void RefreshCollectionObjectViewTo(ref GameObject gameObject, ResourceCollectionType type, GenerateCollectionData generateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterOmikuji(/* … */);
        if (x20 == 0) goto B9;
        LotteryGame.LotteryResultView.Setup(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public static void RefreshParams()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if (w8 == 0) goto B89;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B90;
        goto B85;

    B89:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B90:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B91;
        goto B85;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B91:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B92;
        goto B85;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B22:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B92:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B93;
        goto B85;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B28:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B93:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if (w8 == 0) goto B34;

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B94;
        goto B85;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B34:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B94:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (w8 == 0) goto B40;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B95;
        goto B85;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B40:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B95:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B46;

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B96;
        goto B85;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B46:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B96:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if (w8 == 0) goto B52;

    B49:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B97;
        goto B85;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B52:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B97:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B57;
        if (w8 == 0) goto B58;

    B55:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B98;
        goto B85;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B58:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B98:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B63;
        if (w8 == 0) goto B64;

    B61:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B99;
        goto B85;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B61;

    B64:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B99:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B69;
        if (w8 == 0) goto B70;

    B67:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B100;
        goto B85;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B67;

    B70:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B100:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B75;
        if (w8 == 0) goto B76;

    B73:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B101;
        goto B85;

    B75:
        UnresolvedCall();
        if (w8 != 0) goto B73;

    B76:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B101:
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B110;
        if (w8 == 0) goto B111;

    B108:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B112;
        goto B85;

    B110:
        UnresolvedCall();
        if (w8 != 0) goto B108;

    B111:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B112:
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B115;
        if (w8 == 0) goto B84;

    B79:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;

    B102:
        MasterDataManager.GetMasterConfigToFloat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        return;

    B115:
        UnresolvedCall();
        if (w8 != 0) goto B79;

    B84:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B102;

    B85:
        UnresolvedCall();
    }

    public static UniTask<bool> ReorderCardAPI(int profileId, List<UserCustomProfileCardOrder> orders)
    {
        // Async MoveNext: 700 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetProfileName x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.SaveProfileAPI x1
        // Generated implementations: 2, 792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<bool> SaveCardAPI(int profileId, int cardId, ProfileCardData cardData, string thumbnailData)
    {
        // Async MoveNext: 2640 bytes, 140 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: Sekai.APIExecutor.get_Instance x2
        // Async call: Sekai.CustomProfile.CustomProfileUtility.GetCardGroupData x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.OpenConnectionErrorDialog x1
        // Async call: Sekai.CustomProfile.PostUserCreateProfileCardAPI..ctor x1
        // Async call: Sekai.CustomProfile.PutUserUpdateProfileCardAPI..ctor x1
        // Async call: Sekai.CustomProfile.UserSaveCustomProfileCardRequest..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x2
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 7, 2840 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<bool> SaveProfileAPI(int profileId, string name, List<UserCustomProfileCardOrder> orders, bool showLoadindicator)
    {
        // Async MoveNext: 2160 bytes, 113 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.OpenConnectionErrorDialog x1
        // Async call: Sekai.CustomProfile.PutUserUpdateProfileAPI..ctor x1
        // Async call: Sekai.CustomProfile.UserSaveCustomProfileRequest..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 5, 2332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void SetFont(TextMeshProUGUI textMeshPro, int fontId)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = MasterDataManager.CustomProfileFont;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = MasterDataManager.CustomProfileFont;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x19 == 0) goto B23;
        TMPro.TMP_Text.set_font(/* … */);
        return;

    B11:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    public static UniTask<bool> SetProfileAPI(int profileId)
    {
        // Async MoveNext: 2160 bytes, 115 blocks, 42 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.CustomProfile.CustomProfileUtility.OpenConnectionErrorDialog x1
        // Async call: Sekai.CustomProfile.PutUserSetProfileAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Object..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 5, 2332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static bool TryTakeOutDeckDataFrom(GetUserProfileResponse response, out UserDeck result)
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        if (x20 == 0) goto B49;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        // cmp x21, x8
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        CallConstructor<CustomProfile.CustomProfileUtility.<>c__DisplayClass92_0>(/* … */);
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x21 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B38;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B16:
        if (w8 == 0) goto B42;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B49;
        if (x9 == 0) goto B38;
        if (w9 == 0) goto B50;
        UnresolvedCall();
        if (x8 == 0) goto B49;
        if (w9 == 0) goto B50;
        if (x8 == 0) goto B49;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B44;
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B29:
        if (w8 == 0) goto B46;

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B31:
        if (w8 == 0) goto B54;

    B53:
        CP.LogUtility.LogError(/* … */);
        goto B38;

    B33:
        goto B39;

    B34:
        if (x8 == 0) goto B49;
        if (x9 == 0) goto B38;
        if (w9 == 0) goto B50;
        UnresolvedCall();

    B38:
        // cmp x8, #0

    B39:
        return Result();

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B54:
        UnresolvedCall();
        goto B53;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
    }

    public static bool UseCustomProfile(GetAnotherProfileResponse response)
    {
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool UseCustomProfile(GetUserProfileResponse response)
    {
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static string get_CacheDirectoryPath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.temporaryCachePath;
        TailCall(System.String.Concat);
    }

    public static float get_CanSnapDeltaMoveValue()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_CanSnapDeltaRotationDeg()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static MasterTextColor get_DefaultTextColorData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = MasterDataManager.CustomProfileTextColors;
        ImprovedLinq.First<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public static float get_DeltaMoveValuePerSnap()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_DragModeLongPressTimeSec()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static bool get_IsSetToCustomProfile()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        // cmp w0, #0
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        _ = CustomProfile.CustomProfileUtility.SettingProfileId;
        // cmp w0, #0
        return Result();
    }

    public static float get_MaxContentScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static int get_MaxPlaceContentCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_MaxTextFontSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static int get_MaxUseCardMemorializationCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_MinContentSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_MinTextFontSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_RotationPerSnapDeg()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_ScaleBaseSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static int get_SettingProfileId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static UIPartsToggleBase.State get_SnapToggleState()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public static float get_TextLineSpacingFactor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_ThumbnailQuarity()
    {
        return Result();
    }

    public static float get_UnsnappedMoveThreshold()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_UnsnappedRotationThresHoldDeg()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    private static void set_CanSnapDeltaMoveValue(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_CanSnapDeltaRotationDeg(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_DeltaMoveValuePerSnap(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_DragModeLongPressTimeSec(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_MaxContentScale(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_MaxPlaceContentCount(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_MaxTextFontSize(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_MaxUseCardMemorializationCount(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_MinContentSize(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_MinTextFontSize(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_RotationPerSnapDeg(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_ScaleBaseSize(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_SnapToggleState(UIPartsToggleBase.State value)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        // cmp w19, #2
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    private static void set_TextLineSpacingFactor(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_UnsnappedMoveThreshold(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private static void set_UnsnappedRotationThresHoldDeg(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    // Generated implementations without a unique parent method: 16.
}
