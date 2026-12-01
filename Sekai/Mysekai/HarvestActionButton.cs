// Sekai.Mysekai.HarvestActionButton
namespace Sekai.Mysekai;

class HarvestActionButton
{
    public HarvestActionButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiCustomButton..ctor);
    }

    private string GetActionButtonName(MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0xa
        if (ArmCondition.HS) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetActionButtonEnable(bool isEnable)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B5:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        UnresolvedCall();
    }

    public void SetCover(bool isShow)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public UniTask UpdateToolIcon(MysekaiSiteHarvestFixtureType materialType, CancellationToken ct)
    {
        // Async MoveNext: 1620 bytes, 88 blocks, 31 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.Mysekai.HarvestActionButton.GetActionButtonName x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 2, 1632 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public HarvestButtonInteraction get_HarvestButtonInteraction()
    {
        return Result();
    }

    public bool get_IsLongTap()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
