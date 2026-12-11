// Sekai.HomeMemberIllustConstants
namespace Sekai;

class HomeMemberIllustConstants
{
    private static void AddKeyIfNotExists(List<int> keys, int key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public static void AddNewMemorialIllusts(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        UserDataManager.GetCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterCard(/* … */);
        // cmp x21, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.EQ) goto B22;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B26;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) != 0) goto B14;
        _ = UserCard.DoneSpecialTraining;
        if (w0 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B24:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B26:
        UnresolvedCall();
    }

    public static void ClearNewMemorialIllusts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);

    B8:
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B9:
        return;

    B10:
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B11:
        UnresolvedCall();
    }

    public static int GetMemorialIllustKey(int cardId, bool isTraining, bool isAnimated)
    {
        // cmp w2, #0
        return Result();
    }

    private static int GetMemorialIllustKind(bool isTraining, bool isAnimated)
    {
        // cmp w1, #0
        return Result();
    }

    public static bool HasAfterTrainingIllust(UserCard userCard, MasterCard masterCard)
    {
        if (x1 == 0) goto B5;
        _ = MasterCard.IsOnlyAfterTraining;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return Result();

    B3:
        if (x19 == 0) goto B5;
        TailCall(Sekai.UserCard.get_DoneSpecialTraining);

    B5:
        UnresolvedCall();
    }

    public static bool HasBeforeTrainingIllust(MasterCard masterCard)
    {
        if (x0 == 0) goto B2;
        _ = MasterCard.IsOnlyAfterTraining;
        return Result();

    B2:
        UnresolvedCall();
    }

    public static bool HasNewMemorialIllust()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        TimeUtility.GetCurrentTimestamp(/* … */);
        CardMemorialUtility.IsPublishedMemorializationFeature(/* … */);
        if (w0 != 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        CardMemorialUtility.IsPublishedMemorializationFeature(/* … */);
        if (w0 == 0) goto B4;

    B8:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool IsCardMemorialized(int cardId, IReadOnlyDictionary<int, MasterCardMemorialization> cardMemorializationMap, IReadOnlyDictionary<int, UserCardMemorialization> userMemorializationMap)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B11;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        CallIndirect(x8);
        if (w0 == 0) goto B8;

    B11:
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        return Result();
    }

    public static bool IsHomeMemberIllustPublished()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        TailCall(Sekai.CardMemorialUtility.IsPublishedMemorializationFeature);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        TailCall(Sekai.CardMemorialUtility.IsPublishedMemorializationFeature);
    }

    public static bool IsHomeMemberIllustPublished(long baseTime)
    {
        TailCall(Sekai.CardMemorialUtility.IsPublishedMemorializationFeature);
    }

    public static bool IsNewMemorialIllust(int cardId, bool isTraining, bool isAnimated)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w21, #0
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static void RefreshHeaderMenuBadge()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerHeader.RefreshMenuBadge);

    B12:
        UnresolvedCall();
    }

    public static void RefreshRarityImages(CustomImage[] rarityImages, CardRarityType rarityType, bool isTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        // cmn w8, #5
        if (ArmCondition.HI) goto B7;
        // cmp w21, #5
        if (ArmCondition.NE) goto B23;
        if (w8 != 0) goto B8;
        goto B10;

    B7:
        // cmp w20, #0
        if (w8 == 0) goto B10;

    B8:
        CardUtility.GetActiveRarityIconCount(/* … */);
        // cmp w8, #1
        if (ArmCondition.GE) goto B11;
        goto B23;

    B10:
        UnresolvedCall();
        CardUtility.GetActiveRarityIconCount(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B11:
        goto B14;

    B12:
        AtlasImage.set_SpriteName(/* … */);

    B13:
        // cmp w22, w8
        if (ArmCondition.GE) goto B23;

    B14:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        // cmp w22, w21
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B13;
        // cmp w22, w8
        if (ArmCondition.HS) goto B24;
        if (x0 != 0) goto B12;

    B22:
        UnresolvedCall();

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public static void RemoveNewMemorialIllust(int cardId, bool isTraining, bool isAnimated)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        // cmp w22, #0
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w0 == 0) goto B6;
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
