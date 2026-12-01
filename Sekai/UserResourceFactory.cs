// Sekai.UserResourceFactory
namespace Sekai;

class UserResourceFactory
{
    public UserResourceFactory()
    {
        TailCall(System.Object..ctor);
    }

    private static void AddHonor(List<UserResource> userResources, Dictionary<int, MasterHonor> masterHonors, UserHonor honor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B9;
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private static bool CheckEnableBluePrint(MasterMysekaiBlueprint masterBlueprint, ContentListType contentListType)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        UserResourceFactory.GetCraftTargetType(/* … */);
        // cmp w0, w22
        if (ArmCondition.EQ) goto B7;
        // cmp w19, #9
        if (ArmCondition.EQ) goto B15;
        // cmp w22, #2
        if (ArmCondition.NE) goto B15;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.HasMysekaiBlueprintTerm(/* … */);
        // cmp w19, #0x15
        // cmp w8, w0
        if (ArmCondition.EQ) goto B16;
        // cmp w19, #0x15
        if (ArmCondition.NE) goto B12;
        UserResourceFactory.CheckEnableLimitedBluePrint(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B15:
        return Result();

    B16:
        return Result();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B19:
        UnresolvedCall();
    }

    private static bool CheckEnableLimitedBluePrint(MasterMysekaiBlueprint masterBlueprint, ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0x15
        if (ArmCondition.NE) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMysekaiBlueprintTermByBlueprintId(/* … */);
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B28:
        if (w8 == 0) goto B36;

    B29:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B32;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;

    B12:
        return Result();

    B32:
        // cmp x19, x20
        if (ArmCondition.GE) goto B38;

    B33:
        return Result();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B36:
        UnresolvedCall();
        goto B29;

    B37:
        // cmp x8, x19
        return Result();

    B38:
        // cmp x8, x19
        return Result();

    B23:
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateThumbnail(MasterResourceBox box, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UIPartsItemThumbnail.Setup(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateThumbnail(ResourceBoxDetail detail, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        TailCall(Sekai.UserResourceFactory.CreateThumbnail);

    B4:
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateThumbnail(UserResource resource, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4, UserResourceFactory.ResourceSetting.Setting resourceSetting)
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

    B2:
        if (x20 == 0) goto B37;
        _ = UserResource.ResourceType;
        // cmp w0, #0x2c
        if (ArmCondition.HI) goto B24;
        TailJumpIndirect(x10);

    B5:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B40;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B11;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B11:
        if (x21 == 0) goto B41;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B17;

    B13:
        if (x21 == 0) goto B39;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B17;

    B24:
        // cmp w8, #6
        if (ArmCondition.HI) goto B18;
        // cmp w8, #5
        if (ArmCondition.NE) goto B5;
        goto B18;

    B15:
        if (x21 == 0) goto B42;
        UIPartsItemThumbnail.Setup(/* … */);

    B17:
        UIPartsItemThumbnail.set_Interactable(/* … */);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (x21 == 0) goto B38;
        UIPartsThumbnail.SetSize(/* … */);

    B23:
        return Result();
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B43;
        Mysekai.UIPartsBlueprintThumbnail.Setup(/* … */);
        goto B18;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B44;
        Mysekai.UIPartsRecordThumbnail.Setup(/* … */);
        goto B18;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x21 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B47;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B48;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        goto B18;
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        UIPartsCardThumbnail.set_Interactable(/* … */);
        goto B18;

    B37:
        UnresolvedCall();
        goto B85;

    B38:
        UnresolvedCall();
        goto B85;

    B39:
        UnresolvedCall();
        goto B85;

    B40:
        UnresolvedCall();
        goto B85;

    B41:
        UnresolvedCall();
        goto B85;

    B42:
        UnresolvedCall();
        goto B85;

    B43:
        UnresolvedCall();
        goto B85;

    B44:
        UnresolvedCall();
        goto B85;

    B45:
        UnresolvedCall();
        goto B85;

    B46:
        UnresolvedCall();
        goto B85;

    B47:
        UnresolvedCall();
        goto B85;

    B48:
        UnresolvedCall();
        goto B85;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        CP.LogUtility.LogException(/* … */);
        goto B23;

    B84:
        UnresolvedCall();
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UIPartsThumbnail CreateThumbnail(string assetBundleName, string fileName, Transform transform, UIPartsThumbnail.Size thumbnailSize = (UIPartsThumbnail.Size)4)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B4;
        UIPartsItemThumbnail.Setup(/* … */);
        UIPartsItemThumbnail.set_Interactable(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private static MysekaiCraftType GetCraftTargetType(ContentListType contentListType)
    {
        // cmp w0, #9
        if (ArmCondition.LE) goto B3;
        // cmp w8, #0x14
        if (ArmCondition.EQ) goto B6;
        goto B7;

    B3:
        // cmp w0, #6
        if (ArmCondition.EQ) goto B6;
        // cmp w0, #9
        if (ArmCondition.NE) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<MasterMysekaiBlueprint> GetTutorialUserBluePrints(ContentListType contentListType)
    {
        // Generated implementations: 2, 284 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterMysekaiTutorialUseResource(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UserResourceFactory.GetUserBluePrints(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B8:
        UnresolvedCall();
    }

    public static List<MasterMysekaiBlueprint> GetUserBluePrints(ContentListType contentListType)
    {
        // Generated implementations: 1, 16 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMysekaiBlueprints(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static List<UserResource> GetUserResources(ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #0x15
        if (ArmCondition.HI) goto B37;
        TailJumpIndirect(x10);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UserResourceFactory.UserResourceAddHonor(/* … */);
        UserResourceFactory.UserResourceAddBondsHonor(/* … */);

    B37:
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        TailCall(Sekai.UserResourceFactory.ToUserResources);

    B32:
        UnresolvedCall();
    }

    private static bool IsTargetCraftType(MysekaiCraftType craftType, ContentListType contentListType)
    {
        UserResourceFactory.GetCraftTargetType(/* … */);
        // cmp w20, #2
        // ccmp w19, #9, #4, eq
        // cmp w0, w20
        return Result();
    }

    public static List<UserResource> ToUserResources(Dictionary<int, UserHonor> userHonors, Dictionary<int, UserBondsHonor> userBondsHonors)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UserResourceFactory.UserResourceAddHonor(/* … */);
        UserResourceFactory.UserResourceAddBondsHonor(/* … */);
        return Result();
    }

    public static List<UserResource> ToUserResources(IEnumerable<UserCustomProfileResource> userResources)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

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
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(IEnumerable<UserPenlight> userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(UserAvatarAccessory[] userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(UserAvatarCoordinate[] userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(UserAvatarCostume[] userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(UserCardList userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    public static List<UserResource> ToUserResources(UserMysekaiFixture[] userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(UserMysekaiItem[] userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(UserMysekaiMaterial[] userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public static List<UserResource> ToUserResources(UserMysekaiMusicRecord[] userResources)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x19 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B51;

    B48:

    B49:
        CP.LogUtility.LogError(/* … */);

    B50:
        // cmp w27, w8
        if (ArmCondition.GE) goto B46;

    B51:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B47;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        if (x0 == 0) goto B56;
        if (w8 != 0) goto B50;
        if (x22 == 0) goto B47;
        if (x28 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x8 == 0) goto B47;
        if (w8 == 0) goto B69;
        if (x1 != 0) goto B71;
        goto B33;

    B56:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B23:
        if (w8 == 0) goto B30;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B48;
        UnresolvedCall();
        goto B48;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B57:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B65;
        if ((w8 & (1UL << 0)) == 0) goto B66;

    B59:
        if (w8 == 0) goto B67;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        goto B49;

    B65:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B69:
        UnresolvedCall();
        if (x1 != 0) goto B71;

    B33:
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B71:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x21 == 0) goto B47;
        UnresolvedCall();
        if (w8 == 0) goto B75;
        if (x1 != 0) goto B76;
        goto B42;

    B75:
        UnresolvedCall();
        if (x1 != 0) goto B76;

    B42:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B76:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B50;

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    public static List<UserResource> ToUserResources(UserMysekaiTool[] userResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private static void UserResourceAddBondsHonor(Dictionary<int, UserBondsHonor> userBondsHonors, List<UserResource> userResources)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        _ = MasterDataManager.bondsHonors;
        if (x22 == 0) goto B61;
        UnresolvedCall();
        if (x21 == 0) goto B61;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x21 != 0) goto B85;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B61;
        if (x9 == 0) goto B87;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B10;

    B87:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B15;
        goto B54;

    B89:
        CallIndirect(x9);
        if (x0 == 0) goto B54;

    B15:
        goto B17;

    B16:
        if (x21 == 0) goto B54;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x21 == 0) goto B55;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (w8 == 0) goto B34;
        if (x22 != 0) goto B38;
        goto B35;

    B34:
        UnresolvedCall();
        if (x22 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B58;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B56;
        if (x21 == 0) goto B59;
        UnresolvedCall();
        if (x19 == 0) goto B57;
        UnresolvedCall();
        goto B16;

    B44:
        if (x20 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x19 != 0) goto B62;
        return;

    B54:
        UnresolvedCall();
        goto B60;

    B55:
        UnresolvedCall();
        goto B60;

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B45;
        goto B52;

    B92:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void UserResourceAddHonor(Dictionary<int, UserHonor> userHonors, List<UserResource> userResources)
    {
        // Generated implementations: 3, 740 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        MasterDataManager.GetMasterHonorMap(/* … */);
        if (x21 == 0) goto B84;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B84;
        MasterDataManager.GetMasterHonorGroupAll(/* … */);
        if (x0 == 0) goto B84;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B118:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B75;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B82;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;

    B19:
        if (x20 == 0) goto B76;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B77;
        if (x9 == 0) goto B120;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B120:
        UnresolvedCall();
        goto B121;

    B26:

    B121:
        CallIndirect(x9);
        if (x0 == 0) goto B44;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x24 == 0) goto B62;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x8 == 0) goto B61;
        UserResourceFactory.AddHonor(/* … */);
        if (x24 != 0) goto B28;

    B44:
        UnresolvedCall();
        goto B83;

    B45:
        if (x25 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x24 != 0) goto B78;
        if (w27 == 0) goto B8;

    B55:
        if (x20 == 0) goto B80;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B79;
        if (x23 != 0) goto B126;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B126:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B81;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UserResourceFactory.AddHonor(/* … */);
        goto B8;

    B61:
        UnresolvedCall();
        goto B83;

    B62:
        UnresolvedCall();
        goto B83;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w24, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B46;
        goto B53;

    B71:

    B72:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B85;
        return;

    B74:
        UnresolvedCall();
        goto B83;

    B75:
        UnresolvedCall();
        goto B83;

    B76:
        UnresolvedCall();
        goto B83;

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        goto B114;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;

    B113:

    B114:
        // cmp w24, #1
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        goto B72;

    B117:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 15.
}
