// Sekai.Mysekai.SiteMapBirthdayPlantIconCell
namespace Sekai.Mysekai;

class SiteMapBirthdayPlantIconCell
{
    public SiteMapBirthdayPlantIconCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterBirthdayParty birthdayParty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B18;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        ColorUtility.GetCharacterColor(/* … */);
        if (x23 == 0) goto B19;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B19;

    B13:
        if (x0 == 0) goto B19;
        UIPartsCircleCharacterSDIcon.Setup(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

}
