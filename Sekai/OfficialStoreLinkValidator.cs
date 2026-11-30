// Sekai.OfficialStoreLinkValidator
namespace Sekai;

class OfficialStoreLinkValidator
{
    public static bool ShouldShowOfficialStoreLink()
    {
        TailCall(Sekai.ClientConfig.Shop.get_IsValidOfficialStoreLinkForiOS);
    }

    public static bool ShouldShowOfficialStoreLinkForHomeBanner()
    {
        TailCall(Sekai.ClientConfig.Shop.get_IsValidOfficialStoreLinkForHomeBanneriOS);
    }

}
