// Sekai.CharacterArchive.CharacterArchiveVoiceGachaCategoryFilterDialog
namespace Sekai.CharacterArchive;

class CharacterArchiveVoiceGachaCategoryFilterDialog
{
    public CharacterArchiveVoiceGachaCategoryFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private GachaCategorySortFilterData.AcquisitionStatus ConvertAcquisitionStatusIndexToEnum(int index)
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
        if ((w19 & (1UL << 31)) != 0) goto B9;
        if (w8 == 0) goto B25;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B26;

    B24:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B21;

    B8:
        _ = System.Array.Length;
        // cmp w0, w19
        if (ArmCondition.GT) goto B17;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        goto B12;

    B25:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B24;

    B26:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B8;

    B21:
        UnresolvedCall();
    }

    private void InitializeRarityTypeCheckBoxes()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B85:
        if (w8 == 0) goto B89;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B90;

    B87:
        System.Enum.GetValues(/* … */);
        if (x21 != 0) goto B7;
        goto B67;

    B89:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B87;

    B90:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x21 == 0) goto B67;

    B7:
        if (x0 == 0) goto B67;
        _ = System.Array.Length;
        // cmp w0, w8
        if (ArmCondition.NE) goto B33;
        System.Array.GetEnumerator(/* … */);

    B10:
        if (x20 == 0) goto B57;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B59;
        UnresolvedCall();
        if (x21 == 0) goto B61;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
        // cmp x8, x9
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        if (x9 == 0) goto B64;
        // cmp w8, w10
        if (ArmCondition.HS) goto B62;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        UIPartsCheckBox.set_Check(/* … */);
        goto B10;

    B33:
        if (x8 == 0) goto B67;
        UnresolvedCall();
        _ = System.Array.Length;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B36:
        if (w8 == 0) goto B51;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);
        goto B56;

    B42:

    B43:
        UnresolvedCall();
        if (x0 == 0) goto B55;
        if (x9 == 0) goto B92;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B46;

    B92:
        UnresolvedCall();
        goto B93;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B53:

    B93:
        CallIndirect(x9);

    B55:
        if (x19 != 0) goto B68;

    B56:
        return;

    B57:
        UnresolvedCall();
        goto B66;

    B58:
        UnresolvedCall();
        goto B66;

    B59:
        UnresolvedCall();
        goto B66;

    B60:
        UnresolvedCall();
        goto B66;

    B61:
        UnresolvedCall();
        goto B66;

    B62:
        UnresolvedCall();
        goto B66;

    B63:
        UnresolvedCall();
        goto B66;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B43;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnChangeRarityCheckBox(bool isCheck, GachaCategorySortFilterData.RarityType rarityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B12;
        UnresolvedCall();

    B7:
        return;

    B8:
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        Common2ButtonDialog.OnClickOK(/* … */);
        return;
    }

    private void OnSelectAcquisitionStatusToggle(int index)
    {
        CharacterArchive.CharacterArchiveVoiceGachaCategoryFilterDialog.ConvertAcquisitionStatusIndexToEnum(/* … */);
        return;
    }

    public void Setup(List<GachaCategorySortFilterData.RarityType> rarityType, GachaCategorySortFilterData.AcquisitionStatus acquisitionStatus, Action<List<GachaCategorySortFilterData.RarityType>, GachaCategorySortFilterData.AcquisitionStatus> onDecideFilter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CharacterArchive.CharacterArchiveVoiceGachaCategoryFilterDialog.InitializeRarityTypeCheckBoxes(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomIndexToggleGroup.set_SelectedIndex);

    B5:
        UnresolvedCall();
    }

}
