// Sekai.VirtualLive.Info.Cell.SoloVirtualLiveRewardCell
namespace Sekai.VirtualLive.Info.Cell;

class SoloVirtualLiveRewardCell
{
    public SoloVirtualLiveRewardCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterVirtualLiveTotalCheerPointReward reward, string overrideCostAssetbundleName, bool isReceived, Action<MasterVirtualLiveTotalCheerPointReward, bool> onClick)
    {
        // Generated implementations: 1, 64 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        UIPartsVirtualLiveOverrideCostIcon.Setup(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B50;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B50;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B51;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B52;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B12;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (x8 == 0) goto B50;
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B50;
        // cmp w8, w9
        if (ArmCondition.LE) goto B36;
        if (x8 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B50;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B30:
        if (w8 == 0) goto B48;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);

    B36:
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;

    B38:
        if (x0 == 0) goto B50;
        // cmp w20, w8
        if (ArmCondition.GE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B50;
        UIPartsItemThumbnail.Setup(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B38;

    B45:
        return;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
