// Sekai.UIPartsGroupCardBonusDetail
namespace Sekai;

class UIPartsGroupCardBonusDetail
{
    public UIPartsGroupCardBonusDetail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int cardId, Action<int> onClickAnotherColorInfo, Action<int, MasterCostume3D> onClickHairPartInfo, Action<int> onClickWearableMemberInfo, Action<MasterAnother3dmvCutIn> onClickAnotherCut, ResourceBoxDetail[] cardExtraResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B31;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetAnother3DMVCutInsByCardId(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B10;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w28 & (1UL << 0)) == 0) goto B11;
        goto B15;

    B10:
        if ((w28 & (1UL << 0)) != 0) goto B15;

    B11:
        if (x19 != 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B30;

    B15:
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x24 == 0) goto B31;
        _ = MasterGameCharacter.FullName;
        if (x21 == 0) goto B31;
        CallIndirect(x9);
        _ = MasterGameCharacter.FullName;
        UIPartsGroupCardBonusDetail.SetupAnotherCutInUIParts(/* … */);
        UIPartsGroupCardBonusDetail.SetupAvatarAccessoryUIParts(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w28 == 0) goto B30;
        if (x0 == 0) goto B31;
        UIPartsCardBonusCostume.Setup(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UIPartsCardBonusAnotherColor.Setup(/* … */);
        if (x0 == 0) goto B31;
        UIPartsCardBonusWearableMember.Setup(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void SetupAnotherCutInUIParts(MasterAnother3dmvCutIn anotherCutInMaster, string fullName, Action<MasterAnother3dmvCutIn> onClickAnotherCut)
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B8;
        UIPartsCardBonusAnotherCut.Setup(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void SetupAvatarAccessoryUIParts(ResourceBoxDetail[] cardExtraResources)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B5;

    B8:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        if (x9 == 0) goto B27;
        // cmp w8, w9
        // cmp w10, #1
        if (ArmCondition.LT) goto B26;
        // cmp x9, x8

    B20:
        if (x8 == 0) goto B27;
        // cmp w22, w9
        if (ArmCondition.HS) goto B28;
        // cmp w22, w9
        if (ArmCondition.HS) goto B28;
        if (x21 == 0) goto B27;
        UIPartsCardBonusCardExtra.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w23, w22
        if (ArmCondition.NE) goto B20;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

}
