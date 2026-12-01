// Sekai.UI.CostumeSelectReleaseConditionsContent
namespace Sekai.UI;

class CostumeSelectReleaseConditionsContent
{
    public CostumeSelectReleaseConditionsContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void SetConditions(string conditions)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    private void SetName(string name)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    private void SetThumbnail(UserResource[] userResources, UserResourceFactory.ResourceSetting.Setting setting)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x24 == 0) goto B7;

    B3:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B10;
        goto B21;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x24 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B21;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B12:
        if (x8 == 0) goto B21;
        // cmp w24, w9
        if (ArmCondition.HS) goto B22;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B21;
        UIPartsThumbnail.Stretch(/* … */);
        if (x8 == 0) goto B21;
        // cmp w24, w9
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w9, w8
        if (ArmCondition.LT) goto B12;

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void Setup(CostumeSelectReleaseConditionsContent.ShopViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        _ = UI.CostumeSelectReleaseConditionsContent.ShopViewData.UserResources;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UI.CostumeSelectReleaseConditionsContent.SetThumbnail(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B13:
        UnresolvedCall();
    }

    public void Setup(CostumeSelectReleaseConditionsContent.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        if (x22 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B6:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        UI.CostumeSelectReleaseConditionsContent.SetThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UI.CostumeSelectReleaseConditionsContent.ViewData.Conditions;
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B12;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B12;
        goto B15;

    B12:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #1

    B15:
        if (x0 == 0) goto B17;
        UI.CustomButton.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupButton(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    private void Transition()
    {
        TailCall(Sekai.Utility.ScreenUtility.ToCostumeShop);
    }

}
