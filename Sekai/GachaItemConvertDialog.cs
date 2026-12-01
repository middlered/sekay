// Sekai.GachaItemConvertDialog
namespace Sekai;

class GachaItemConvertDialog
{
    public GachaItemConvertDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(UserConvertedGachaCeilItem data)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x20 == 0) goto B38;
        if (w8 == 0) goto B7;
        if (x24 == 0) goto B8;

    B5:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B11;
        goto B38;

    B7:
        UnresolvedCall();
        if (x24 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B38;

    B11:
        UIPartsNumberChanger.SetUp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x21 == 0) goto B38;
        if (x22 == 0) goto B38;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B38;
        if (w9 == 0) goto B39;
        if (x8 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B31;
        // cmp w8, #0xf
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B25:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B28:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B39;
        UnresolvedCall();
        if (x19 == 0) goto B38;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B38;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B34:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogError(/* … */);
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

}
