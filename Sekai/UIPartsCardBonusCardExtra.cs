// Sekai.UIPartsCardBonusCardExtra
namespace Sekai;

class UIPartsCardBonusCardExtra
{
    public UIPartsCardBonusCardExtra()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private string GetItemName(ResourceBoxDetail resourceBoxDetail)
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        // cmp w8, #0x13
        if (ArmCondition.LE) goto B11;
        // cmp w8, #0x1c
        if (ArmCondition.EQ) goto B26;
        // cmp w8, #0x27
        if (ArmCondition.NE) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B25;
        return Result();

    B11:
        // cmp w8, #0xc
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #0x13
        if (ArmCondition.NE) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterAvatarAccessory(/* … */);
        if (x0 == 0) goto B38;
        return Result();

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B19:
        if (w8 == 0) goto B36;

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
        return Result();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CustomProfile.CustomProfileUtility.GetAllCollectionMasterData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        return Result();

    B30:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterStamp(/* … */);
        if (x0 == 0) goto B38;
        return Result();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B38:
        UnresolvedCall();
    }

    private string GetTitleWordingKey(ResourceType resourceType)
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

    B2:
        // cmp w19, #0x13
        if (ArmCondition.LE) goto B6;
        // cmp w19, #0x1c
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #0x27
        if (ArmCondition.NE) goto B9;
        return Result();

    B6:
        // cmp w19, #0xc
        if (ArmCondition.EQ) goto B18;
        // cmp w19, #0x13
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B11:
        if (w8 == 0) goto B21;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;
    }

    public void Setup(ResourceBoxDetail resourceBoxDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<IconLayout.IconData>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B8;
        IconLayout.SetIcon(/* … */);
        UIPartsCardBonusCardExtra.GetItemName(/* … */);
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        UIPartsCardBonusCardExtra.GetTitleWordingKey(/* … */);
        if (x20 == 0) goto B8;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
