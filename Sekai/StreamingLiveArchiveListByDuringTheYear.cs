// Sekai.StreamingLiveArchiveListByDuringTheYear
namespace Sekai;

class StreamingLiveArchiveListByDuringTheYear
{
    public StreamingLiveArchiveListByDuringTheYear()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterPaidVirtualLive[] paidVirtualLivesByGroup, Action<MasterPaidVirtualLive> onTapListItem, int categoryId)
    {
        // Generated implementations: 3, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B55;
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

    B55:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B68;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        MasterDataManager.GetMasterStreamingLiveCategory(/* … */);
        if (x0 == 0) goto B68;
        if (x8 == 0) goto B68;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x22 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        if (x8 == 0) goto B68;
        // cmp w21, #0xb
        if (ArmCondition.GE) goto B17;
        // cmp w21, #1
        if (ArmCondition.GE) goto B57;

    B48:
        return;

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B19:
        if (w8 == 0) goto B51;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);

    B57:
        goto B27;

    B58:
        UnityEngine.GameObject.SetActive(/* … */);
        StreamingLiveArchiveListItem.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        // cmp x28, x22
        if (ArmCondition.EQ) goto B48;

    B27:
        if (x8 == 0) goto B68;
        // cmp x22, x9
        if (ArmCondition.HS) goto B53;
        // cmp x22, x19
        if (ArmCondition.GE) goto B34;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B68;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B63;
        if (x1 != 0) goto B66;
        goto B64;

    B34:
        if (x23 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x28, x22
        if (ArmCondition.NE) goto B27;
        goto B48;

    B63:
        UnresolvedCall();
        if (x1 != 0) goto B66;

    B64:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        if (w8 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        if (x23 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B58;

    B68:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B53:
        UnresolvedCall();
    }

}
