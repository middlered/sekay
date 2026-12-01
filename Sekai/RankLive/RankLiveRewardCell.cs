// Sekai.RankLive.RankLiveRewardCell
namespace Sekai.RankLive;

class RankLiveRewardCell
{
    public RankLiveRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Initialize()
    {
        return;
    }

    public void OnClickButton()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void Setup(RankLiveRewardData.Setting setting, Action<RankLiveRewardData.Setting> onClickAction)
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
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);

    B11:
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        goto B13;

    B25:
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B33;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B13;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B55;
        goto B59;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B63;
        goto B51;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;

    B55:
        // cmp w21, w8
        if (ArmCondition.LT) goto B51;
        if (x0 == 0) goto B59;
        UIPartsRibbon.set_MessageText(/* … */);
        if (x0 == 0) goto B59;
        UIPartsRibbon.set_Enable(/* … */);
        return;

    B59:
        UnresolvedCall();
    }

}
