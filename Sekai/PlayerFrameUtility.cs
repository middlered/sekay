// Sekai.PlayerFrameUtility
namespace Sekai;

class PlayerFrameUtility
{
    public static void ClearImages(IReadOnlyList<CustomImage> images)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        goto B6;

    B4:
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);

    B5:

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B13;
        goto B25;

    B12:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B25;

    B13:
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
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B23;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B23:
        if (x21 != 0) goto B4;
        UnresolvedCall();

    B25:
        return;
    }

    public static PlayerFrameModel CreateDisplayModel(PlayerFrameModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = PlayerFrameModel.IsCombination;
        if (w0 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B14;
        // cmp w9, #0
        if (ArmCondition.LE) goto B14;

    B6:
        return Result();

    B14:
        if (x8 == 0) goto B17;

    B15:
        goto B18;

    B16:
        if (x8 != 0) goto B15;

    B17:

    B18:
        PlayerFrameUtility.CreateMainUnitPartsLayout(/* … */);
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static List<PlayerFramePartsLayoutItem> CreateMainUnitPartsLayout(int partsCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        PlayerFrameUtility.GetMainUnitCharacterIds(/* … */);
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B12;
        if (x21 == 0) goto B13;

    B7:
        UnresolvedCall();
        CallConstructor<ApiData.PlayerFramePartsLayoutItem>(/* … */);
        System.Enum.ToString(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();
        // cmp w20, #1
        // cmp w8, w9
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        if (ArmCondition.NE) goto B7;
        goto B12;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
        CallConstructor<ApiData.PlayerFramePartsLayoutItem>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public static int[] GetMainUnitCharacterIds()
    {
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (w8 == 0) goto B30;

    B2:
        DeckUtility.GetMainDeck(/* … */);
        if (x0 == 0) goto B31;

    B3:
        UnresolvedCall();
        if (x0 == 0) goto B54;
        if (w8 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B55;
        // cmp w8, #2
        if (ArmCondition.LS) goto B55;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B55;
        // cmp w8, #4
        if (ArmCondition.LS) goto B55;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        if (x20 == 0) goto B20;
        goto B13;

    B12:
        // cmp x23, x8
        if (ArmCondition.GE) goto B26;

    B13:
        // cmp w21, #1
        if (ArmCondition.LT) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        goto B12;

    B19:
        // cmp x23, x8
        if (ArmCondition.GE) goto B26;

    B20:
        // cmp w21, #1
        if (ArmCondition.LT) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B19;
        goto B54;

    B26:
        if (x20 == 0) goto B54;
        // cmp w8, #0
        if (ArmCondition.LE) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B45;

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    B30:
        UnresolvedCall();
        DeckUtility.GetMainDeck(/* … */);
        if (x0 != 0) goto B3;

    B31:
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B33:
        if (w8 == 0) goto B52;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);

    B39:
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B41:
        if (w8 == 0) goto B48;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        return Result();

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B51:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
    }

    public static int GetMainUnitColorCharacterId(int[] charIds, int partIndex, int partsCount)
    {
        if (x0 == 0) goto B3;
        // cmp w8, w1
        // cmp w8, w9
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public static void RefreshImagesVisibility(IReadOnlyList<CustomImage> images)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        goto B6;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);

    B5:

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B13;
        goto B26;

    B12:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B26;

    B13:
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
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B23;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B23:
        if (x21 == 0) goto B27;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

}
