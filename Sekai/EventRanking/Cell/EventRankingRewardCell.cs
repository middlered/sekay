// Sekai.EventRanking.Cell.EventRankingRewardCell
namespace Sekai.EventRanking.Cell;

class EventRankingRewardCell
{
    public EventRankingRewardCell()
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

    public void Setup(EventRankingRewardData.Setting setting, Action<EventRankingRewardData.Setting> onClickAction)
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
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B98:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B99:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x22 == 0) goto B53;
        UIPartsHonorImage.Refresh(/* … */);
        goto B17;

    B27:
        if (x0 == 0) goto B54;
        // cmp w8, w21
        if (ArmCondition.LE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B57;
        _ = UserResource.ResourceType;
        if (x23 == 0) goto B58;
        // cmp w0, #0x25
        UIPartsItemThumbnail.Setup(/* … */);
        _ = UserResource.ResourceType;
        // cmp w0, #0x25
        if (ArmCondition.NE) goto B38;
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B61;
        UIPartsItemThumbnail.SetSeName(/* … */);

    B38:
        goto B17;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B100:
        if ((w9 & (1UL << 0)) == 0) goto B45;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 != 0) goto B48;
        goto B55;

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B55;

    B48:
        UIPartsRibbon.set_MessageText(/* … */);
        if (x0 == 0) goto B55;
        UIPartsRibbon.set_Enable(/* … */);
        return;

    B50:
        UnresolvedCall();
        goto B63;

    B51:
        UnresolvedCall();
        goto B63;

    B52:
        UnresolvedCall();
        goto B63;

    B53:
        UnresolvedCall();
        goto B63;

    B54:
        UnresolvedCall();
        goto B63;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B63;

    B57:
        UnresolvedCall();
        goto B63;

    B58:
        UnresolvedCall();
        goto B63;

    B59:
        UnresolvedCall();
        goto B63;

    B60:
        UnresolvedCall();
        goto B63;

    B61:
        UnresolvedCall();
        goto B63;

    B62:
        UnresolvedCall();

    B63:
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B104;
        goto B104;
        goto B101;
        goto B104;

    B101:
        // cmp w1, #1
        if (ArmCondition.NE) goto B103;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B100;
        goto B96;

    B103:
        UnresolvedCall();
        goto B97;
        goto B104;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;

    B96:
        UnresolvedCall();

    B95:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

}
