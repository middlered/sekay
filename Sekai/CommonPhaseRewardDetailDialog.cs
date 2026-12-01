// Sekai.CommonPhaseRewardDetailDialog
namespace Sekai;

class CommonPhaseRewardDetailDialog
{
    public CommonPhaseRewardDetailDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.DialogBase..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x20 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x19 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B23;
        System.Array.Clear(/* … */);
        goto B23;

    B22:

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void SetFocusCell()
    {
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (w9 == 0) goto B38;

    B36:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 != 0) goto B6;
        goto B26;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B36;

    B38:
        UnresolvedCall();
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B26;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        _ = UIPartsRewardListCell.IsGetEnable;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        _ = UIPartsRewardListCell.CellHeight;
        if (x8 == 0) goto B24;
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = UnityEngine.RectTransform.offsetMin;
        if (x0 == 0) goto B26;
        // fcmp s0, s1
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(CardViewDataBase viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B103:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMasterLesson(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterMasterLessonReward(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B16;
        if (x24 == 0) goto B17;

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;

    B104:
        if (x9 == 0) goto B105;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B13;

    B105:
        UnresolvedCall();
        goto B106;

    B16:
        UnresolvedCall();
        if (x24 != 0) goto B10;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B104;

    B20:
        UnresolvedCall();

    B21:

    B106:
        CallIndirect(x9);

    B23:
        if (x23 == 0) goto B61;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B63;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (x23 == 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B67;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x9 == 0) goto B65;
        if (x8 == 0) goto B66;
        if (x10 == 0) goto B71;
        if (x9 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w21, w22
        CommonPhaseRewardDetailDialog.SetupMasterTrainingRankUpReleaseRewards(/* … */);
        // cmp w21, w22
        CommonPhaseRewardDetailDialog.SetupMasterTrainingRankUpRewards(/* … */);
        if (x8 == 0) goto B68;
        // cmp w21, w22
        CommonPhaseRewardDetailDialog.SetupMasterTrainingAnotherCutInReward(/* … */);
        // cmp w21, w22
        CommonPhaseRewardDetailDialog.SetupMasterTrainingStrengthRewards(/* … */);
        if (x0 == 0) goto B69;
        UnresolvedCall();
        goto B23;

    B48:
        if (x21 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x20 != 0) goto B73;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B59;
        if (w22 != 0) goto B60;

    B59:
        CommonPhaseRewardDetailDialog.SetFocusCell(/* … */);

    B60:
        return;

    B61:
        UnresolvedCall();
        goto B72;

    B62:
        UnresolvedCall();
        goto B72;

    B63:
        UnresolvedCall();
        goto B72;

    B64:
        UnresolvedCall();
        goto B72;

    B65:
        UnresolvedCall();
        goto B72;

    B66:
        UnresolvedCall();
        goto B72;

    B67:
        UnresolvedCall();
        goto B72;

    B68:
        UnresolvedCall();
        goto B72;

    B69:
        UnresolvedCall();
        goto B72;

    B70:
        UnresolvedCall();
        goto B72;

    B71:
        UnresolvedCall();

    B72:

    B73:
        UnresolvedCall();
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;

    B108:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B49;
        goto B56;

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int charaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B58;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterChallengeLiveSlotReleaseLevels(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        UserDataManager.GetCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterCharacterRanks(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B58;
        if (x8 == 0) goto B41;
        if (x9 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B66;

    B21:
        // cmp w8, #0
        if (ArmCondition.GT) goto B58;

    B22:
        if (x0 == 0) goto B58;
        UnresolvedCall();

    B65:
        // cmp w23, w8
        if (ArmCondition.GE) goto B52;

    B66:
        if (x24 == 0) goto B58;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B65;
        if (x0 == 0) goto B58;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B68;
        if (x21 == 0) goto B58;
        // cmp w20, w26
        UIPartsRewardListCell.CreateCell(/* … */);

    B68:
        // cmp w20, w26
        CommonPhaseRewardDetailDialog.SetupCharacterRankAchieveResource(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x24 == 0) goto B58;
        if (x21 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B70:
        // cmp w20, w26
        UIPartsRewardListCell.CreateCell(/* … */);
        // cmp x19, x8
        if (ArmCondition.LT) goto B70;
        goto B22;

    B41:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B71:
        if (x20 == 0) goto B58;
        // cmp w9, #1
        if (ArmCondition.NE) goto B53;
        if (ArmCondition.NE) goto B71;
        goto B52;

    B47:
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B73:
        if (x20 == 0) goto B58;
        // cmp w9, #1
        if (ArmCondition.NE) goto B55;
        if (ArmCondition.NE) goto B73;

    B52:
        CommonPhaseRewardDetailDialog.SetFocusCell(/* … */);
        return;

    B53:
        if (x0 == 0) goto B58;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();

    B55:
        if (x0 == 0) goto B58;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();

    B58:
        UnresolvedCall();
    }

    public void Setup(int gachaId, MasterGachaBonusItemReceivableRewardGroup[] masters)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UserDataManager.GetGachaBonusPoint(/* … */);
        if (x25 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B10:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x25 == 0) goto B29;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B15;

    B14:

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // fcmp s9, s8
        _ = ApiData.MasterGachaBonusItemReceivableRewardGroup.GachaBonusRewardType;
        if (w0 == 0) goto B25;
        if (x24 == 0) goto B29;
        UIPartsRewardListCell.CreateCell(/* … */);
        goto B26;

    B25:
        if (x24 == 0) goto B29;

    B26:
        UIPartsRewardListCell.CreateCell(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B10;

    B28:
        CommonPhaseRewardDetailDialog.SetFocusCell(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void Setup(int mainCharacterId, int partnerCharacterId)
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
        BondsUtility.FindMasterBondPair(/* … */);
        if (x0 == 0) goto B25;
        BondsUtility.GetUserBond(/* … */);
        BondsUtility.GetMasterBondRewards(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        AssetBundleNames.GetInGameVoiceFileName(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x26 != 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x26 == 0) goto B22;

    B15:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;

    B82:
        if (x9 == 0) goto B83;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B18;

    B83:
        UnresolvedCall();
        goto B84;

    B21:
        UnresolvedCall();
        if (x26 != 0) goto B15;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B82;

    B25:
        UnresolvedCall();

    B26:

    B84:
        CallIndirect(x9);

    B28:
        if (x25 == 0) goto B60;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x25 == 0) goto B61;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LO) goto B28;
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        BondsUtility.GetMasterBondRewards(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B47;
        goto B48;

    B47:

    B48:
        // cmp w9, w8
        CommonPhaseRewardDetailDialog.SetupBondsRewards(/* … */);
        if (x0 == 0) goto B63;
        UnresolvedCall();
        goto B28;

    B50:
        if (x21 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x20 != 0) goto B65;
        CommonPhaseRewardDetailDialog.SetFocusCell(/* … */);
        return;

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        UnresolvedCall();
        goto B64;

    B62:
        UnresolvedCall();
        goto B64;

    B63:
        UnresolvedCall();

    B64:

    B65:
        UnresolvedCall();
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B51;
        goto B58;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupBondsRewards(UIPartsRewardListCell rankObj, List<MasterBondsReward> rewards, string assetBundleName, string fileName, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        if (x23 == 0) goto B20;

    B5:
        UIPartsRewardListCell.CreateCell(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B18;
        _ = MasterBondsReward.GetBondsRewardType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B4;
        if (x23 == 0) goto B19;
        UIPartsRewardListCell.CreateCell(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B34;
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
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupChallengeSlotReward(UIPartsRewardListCell rankObj, List<int> slotReleaseLevel, string assetBundleName, string itemName, int characterRank, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x23 == 0) goto B7;
        UIPartsRewardListCell.CreateCell(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupCharacterRankAchieveResource(UIPartsRewardListCell rankObj, CharacterRankAchieveResource[] achieveResources, string title, bool isShowGetIcon)
    {
        if (x2 == 0) goto B18;
        // cmp w8, #1
        if (x1 == 0) goto B11;
        if (ArmCondition.LT) goto B29;
        goto B22;

    B12:

    B21:
        // cmp w24, w8
        if (ArmCondition.GE) goto B29;

    B22:
        if (x9 == 0) goto B18;
        if (x25 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.LT) goto B21;

    B24:
        UIPartsRewardListCell.CreateCell(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B24;
        goto B12;

    B11:
        if (ArmCondition.LT) goto B29;

    B26:
        if (x9 == 0) goto B18;
        if (x9 == 0) goto B18;
        // cmp w9, #0
        if (ArmCondition.GT) goto B18;
        if (ArmCondition.NE) goto B26;

    B29:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupMasterTrainingAnotherCutInReward(UIPartsRewardListCell rankObj, MasterMasterLesson master, int cardId, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetAnother3DMVCutInsByCardId(/* … */);
        if (x0 == 0) goto B8;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B9;

    B8:

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w24 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x21 == 0) goto B19;
        UIPartsRewardListCell.CreateCell(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupMasterTrainingRankUpReleaseRewards(UIPartsRewardListCell rankObj, MasterMasterLessonAchieveResource[] resources, string title, bool isShowGetIcon)
    {
        if (x2 == 0) goto B18;
        // cmp w8, #1
        if (x1 == 0) goto B11;
        if (ArmCondition.LT) goto B29;
        goto B22;

    B12:

    B21:
        // cmp w24, w8
        if (ArmCondition.GE) goto B29;

    B22:
        if (x9 == 0) goto B18;
        if (x25 == 0) goto B18;
        // cmp w9, #1
        if (ArmCondition.LT) goto B21;

    B24:
        UIPartsRewardListCell.CreateCell(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B24;
        goto B12;

    B11:
        if (ArmCondition.LT) goto B29;

    B26:
        if (x9 == 0) goto B18;
        if (x9 == 0) goto B18;
        // cmp w9, #0
        if (ArmCondition.GT) goto B18;
        if (ArmCondition.NE) goto B26;

    B29:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupMasterTrainingRankUpRewards(UIPartsRewardListCell rankObj, MasterMasterLesson master, List<MasterMasterLessonReward> masterRewards, string title, bool isShowGetIcon)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B45;
        UnresolvedCall();
        if (x22 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B45;
        if (x9 == 0) goto B59;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B59:
        UnresolvedCall();
        goto B60;

    B10:

    B60:
        CallIndirect(x9);

    B12:
        if (x22 == 0) goto B40;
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
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x22 == 0) goto B42;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        if (x21 == 0) goto B41;
        UIPartsRewardListCell.CreateCell(/* … */);
        goto B12;

    B30:
        if (x20 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x19 != 0) goto B46;

    B39:
        return;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B31;
        goto B38;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupMasterTrainingStrengthRewards(UIPartsRewardListCell rankObj, MasterMasterLesson master, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        TailCall(Sekai.UIPartsRewardListCell.CreateCell);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupRewardResources(UIPartsRewardListCell rankObj, int[] resourceBoxIds, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B10;
        if (x22 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        UIPartsRewardListCell.CreateCell(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B6;
        goto B9;

    B8:
        // cmp w8, #0
        if (ArmCondition.GT) goto B10;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 7.
}
