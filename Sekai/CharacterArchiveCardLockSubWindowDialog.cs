// Sekai.CharacterArchiveCardLockSubWindowDialog
namespace Sekai;

class CharacterArchiveCardLockSubWindowDialog
{
    public CharacterArchiveCardLockSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(MasterCard masterCard, bool isAfterTraining)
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

    B2:
        if (x20 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (w21 == 0) goto B9;
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;
        UIPartsCardThumbnail.SetTraining(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (x25 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B13:
        if (w8 == 0) goto B29;
        UnresolvedCall();
        if (x22 == 0) goto B28;
        _ = MasterGameCharacter.FullName;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.GetFormat(/* … */);
        if (x23 == 0) goto B28;
        CallIndirect(x9);
        // cmp w21, #0
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        _ = TMPro.TMP_Text.rectTransform;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

}
