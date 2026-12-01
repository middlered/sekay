// Sekai.SoloVirtualLiveRewardDetailDialog
namespace Sekai;

class SoloVirtualLiveRewardDetailDialog
{
    public SoloVirtualLiveRewardDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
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
        if (x21 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B9:
        if (w8 == 0) goto B22;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B23;
        UIPartsThumbnailRewardListCell.Setup(/* … */);
        return;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        goto B10;

    B23:
        UnresolvedCall();
    }

    public void Setup(MasterVirtualLiveTotalCheerPointReward reward, bool isReceived, string overrideCostAssetbundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B6;
        goto B28;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B28;

    B6:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UIPartsVirtualLiveOverrideCostIcon.Setup(/* … */);
        Utility.ResourceBoxUtility.GetResources(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        // cmp w8, #0
        if (ArmCondition.GT) goto B19;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B13:
        if (w8 == 0) goto B26;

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
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UI.ListView.CreateViewItem(/* … */);
        if (x0 == 0) goto B28;
        UI.ListView.SetContentFirstIndex(/* … */);
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B28:
        UnresolvedCall();
    }

}
