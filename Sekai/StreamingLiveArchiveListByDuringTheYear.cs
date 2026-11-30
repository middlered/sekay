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
        // Generated implementations: 3, 116 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B53;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterStreamingLiveCategory(/* … */);
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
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
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        // cmp w21, #0xb
        if (ArmCondition.GE) goto B17;
        // cmp w21, #1
        if (ArmCondition.GE) goto B25;
        goto B48;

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

    B25:
        goto B27;

    B26:
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x28, x22
        if (ArmCondition.EQ) goto B48;

    B27:
        if (x8 == 0) goto B53;
        // cmp x22, x9
        if (ArmCondition.HS) goto B54;
        // cmp x22, x24
        if (ArmCondition.GE) goto B34;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B53;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B37;
        if (x26 != 0) goto B41;
        goto B38;

    B34:
        if (x23 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B26;
        goto B53;

    B37:
        UnresolvedCall();
        if (x26 != 0) goto B41;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B53;
        if (w8 == 0) goto B54;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        if (x23 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        StreamingLiveArchiveListItem.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        // cmp x28, x22
        if (ArmCondition.NE) goto B27;

    B48:
        return;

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

    B54:
        UnresolvedCall();
    }

}
