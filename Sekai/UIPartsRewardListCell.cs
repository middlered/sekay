// Sekai.UIPartsRewardListCell
namespace Sekai;

class UIPartsRewardListCell
{
    public UIPartsRewardListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AddCell(MasterResourceBox box, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        UIPartsRewardListInfoCell.Setup(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

    private void AddCell(ResourceBoxDetail detail, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        TailCall(Sekai.UIPartsRewardListCell.CreateCell);
    }

    private UIPartsRewardListInfoCell CloneCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.GameObjectUtility.Instantiate<object>);
    }

    public void CreateCell(UserResource resource, string title, bool isShowGetIcon, int quantity = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x22 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x22 == 0) goto B23;

    B6:
        _ = UserResource.ResourceType;
        // cmp w0, #0x21
        if (ArmCondition.EQ) goto B11;
        // cmp w0, #0x20
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        BondsUtility.GetBondHonorRewardName(/* … */);
        if (x23 != 0) goto B13;
        goto B23;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterBondsHonorWord(/* … */);
        BondsUtility.GetBondHonorWordRewardName(/* … */);
        if (x23 == 0) goto B23;

    B13:
        CallIndirect(x9);
        if (x0 != 0) goto B21;
        goto B23;

    B15:
        // cmp w24, #1
        if (ArmCondition.LT) goto B19;
        if (x23 == 0) goto B23;
        UIPartsRewardListInfoCell.Setup(/* … */);
        if (x0 != 0) goto B21;
        goto B23;

    B19:
        if (x23 == 0) goto B23;
        UIPartsRewardListInfoCell.Setup(/* … */);
        if (x0 == 0) goto B23;

    B21:
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B23:
        UnresolvedCall();
    }

    public void CreateCell(string assetBundleName, string fileName, string description, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        UIPartsRewardListInfoCell.Setup(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B6:
        UnresolvedCall();
    }

    public void CreateCell(string purpose, int resourceBoxId, string title, bool isShowGetIcon)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.LT) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B13;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        if (x25 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B11;

    B10:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UIPartsRewardListCell.CreateCell(/* … */);
        // cmp x26, x8
        if (ArmCondition.GE) goto B13;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B13:
        return;

    B14:
        TailCall(Sekai.UIPartsRewardListCell.AddCell);

    B15:
        UnresolvedCall();
    }

    private void InitializeCellView(string title, bool isShowGetIcon)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public float get_CellHeight()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsGetEnable()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B2:
        UnresolvedCall();
    }

}
