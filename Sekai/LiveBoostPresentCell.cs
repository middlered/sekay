// Sekai.LiveBoostPresentCell
namespace Sekai;

class LiveBoostPresentCell
{
    public LiveBoostPresentCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void Setup(LiveBoostPresentCell.ViewData data)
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
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Object.Destroy(/* … */);

    B10:
        if (x20 == 0) goto B59;
        if (x8 == 0) goto B59;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B59;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B59;
        CallIndirect(x9);
        if (x0 == 0) goto B59;
        _ = MasterBoostPresentCost.ResourceType;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        // cmp w22, w8
        UIPartsThumbnail.set_Enabled(/* … */);
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        // cmp w22, w8
        goto B58;

    B26:
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B59;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B59;
        UIPartsRibbon.set_Enable(/* … */);
        if (x8 == 0) goto B33;

    B33:
        if (x9 == 0) goto B35;

    B35:
        // cmp w9, #1
        if (ArmCondition.LT) goto B44;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B40;

    B40:
        if (x9 == 0) goto B42;

    B42:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 != 0) goto B47;
        goto B59;

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B59;

    B47:
        UIPartsRibbon.set_MessageText(/* … */);
        if (x8 == 0) goto B49;

    B49:
        if (x9 == 0) goto B51;

    B51:
        if (x0 == 0) goto B59;
        // cmp w8, #0
        UIPartsThumbnail.set_Enabled(/* … */);
        if (x8 == 0) goto B54;

    B54:
        if (x9 == 0) goto B56;

    B56:
        if (x0 == 0) goto B59;
        // cmp w8, #0

    B58:
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B59:
        UnresolvedCall();
    }

    public LiveBoostPresentCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<LiveBoostPresentCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<LiveBoostPresentCell> value)
    {
        TailCall(Unresolved);
    }

}
