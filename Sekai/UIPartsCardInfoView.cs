// Sekai.UIPartsCardInfoView
namespace Sekai;

class UIPartsCardInfoView
{
    public UIPartsCardInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static string GetRaritySuffixName(CardRarityType rarityType, bool isSpecialTraining)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmn w8, #5
        if (ArmCondition.HI) goto B5;
        // cmp w20, #5
        if (ArmCondition.NE) goto B6;
        return Result();

    B5:
        // cmp w19, #0
        return Result();

    B6:
        return Result();
    }

    public void Refresh(MasterCard masterCardInfo, bool isSpecialTraining)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B16;
        if (x20 == 0) goto B16;
        CardFrameView.RefreshFrame(/* … */);
        goto B9;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x20 == 0) goto B16;

    B9:
        UIPartsCardInfoView.RefreshRarity(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B15;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B13:
        if (x0 == 0) goto B16;
        UIPartsCardAttributeView.Setup(/* … */);

    B15:
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        TailCall(Sekai.UIPartsCardInfoView.SetActiveParamText);

    B16:
        UnresolvedCall();
    }

    public void Refresh(MasterCard masterCardInfo, bool isSpecialTraining, UIPartsMasterLevel.Size masterLvViewSize, int masterLvValue)
    {
        UIPartsCardInfoView.Refresh(/* … */);
        UIPartsCardInfoView.SetActiveMasterLv(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsMasterLevel.Setup);

    B8:
        UnresolvedCall();
    }

    public void Refresh(MasterCard masterCardInfo, bool isSpecialTraining, UIPartsMasterLevel.Size masterLvViewSize, int masterLvValue, string paramText)
    {
        UIPartsCardInfoView.Refresh(/* … */);
        UIPartsCardInfoView.SetActiveParamText(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public void Refresh(int cardId, bool isSpecialTraining, UIPartsMasterLevel.Size masterLvViewSize, int masterLvValue, int cardLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCard(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UIPartsCardInfoView.Refresh(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void RefreshMasterLv(UIPartsMasterLevel.Size size, int lv)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsMasterLevel.Setup);

    B8:
        UnresolvedCall();
    }

    public void RefreshParamText(string value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public void RefreshRarity(CardRarityType rarity, bool isSpecialTrainig)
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
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B19;
        if (w21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x20 == 0) goto B43;
        System.Text.StringBuilder.Append(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        // cmn w8, #5
        if (ArmCondition.HI) goto B20;
        // cmp w21, #5
        if (ArmCondition.NE) goto B21;
        goto B22;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B13:
        if (w8 == 0) goto B41;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        return;

    B20:
        // cmp w22, #0
        goto B22;

    B21:

    B22:
        System.Text.StringBuilder.Append(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CardUtility.GetActiveRarityIconCount(/* … */);
        if (x8 == 0) goto B43;
        goto B27;

    B26:
        if (x8 == 0) goto B43;

    B27:
        // cmp w23, w9
        if (ArmCondition.GE) goto B19;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        // cmp w23, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B43;
        // cmp w23, w9
        if (ArmCondition.HS) goto B44;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B43;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B43;
        // cmp w23, w9
        if (ArmCondition.HS) goto B44;
        CallIndirect(x9);
        if (x22 == 0) goto B43;
        AtlasImage.set_SpriteName(/* … */);
        goto B26;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public void SetActiveAttribute(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B13;
        if (w19 == 0) goto B14;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        return;

    B14:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();
    }

    public void SetActiveCostume(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetActiveFrame(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardFrameView.SetActiveFrame);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetActiveMasterLv(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetActiveParamText(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetActiveRarity(bool active)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetThumbnails(DeckCostumeCell.CellData cellData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.DeckCostumeCell.Setup);

    B2:
        UnresolvedCall();
    }

    public UIPartsMasterLevel get_MasterLvView()
    {
        return Result();
    }

    public RectTransform get_RarityParent()
    {
        return Result();
    }

}
