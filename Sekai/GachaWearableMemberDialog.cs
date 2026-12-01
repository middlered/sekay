// Sekai.GachaWearableMemberDialog
namespace Sekai;

class GachaWearableMemberDialog
{
    public GachaWearableMemberDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private string GetWearableMemberName(List<int> wearableCharacterIds, MasterCostume3D costume3D)
    {
        // Generated implementations: 1, 432 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;
        if (x20 == 0) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        if (x0 == 0) goto B21;
        TailCall(System.String.TrimEnd);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B21:
        UnresolvedCall();
    }

    public void Setup(int cardId)
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterCostume3D(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (x25 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B12:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (x21 == 0) goto B32;
        _ = MasterGameCharacter.FullName;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B16:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B32;
        if (x25 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B20:
        // cmp w8, #2
        if (ArmCondition.LS) goto B33;
        UnresolvedCall();
        if (x23 == 0) goto B32;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x23 == 0) goto B32;
        CallIndirect(x9);
        Extensions.StringExtensions.AddBreakLine(/* … */);
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CostumeUtility.GetWearableCharacters(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        WordingManager.Get(/* … */);
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        GachaWearableMemberDialog.GetWearableMemberName(/* … */);
        if (x19 == 0) goto B32;
        CallIndirect(x9);
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        CallIndirect(x9);

    B31:
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

}
