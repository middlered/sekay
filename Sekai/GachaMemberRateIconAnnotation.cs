// Sekai.GachaMemberRateIconAnnotation
namespace Sekai;

class GachaMemberRateIconAnnotation
{
    public GachaMemberRateIconAnnotation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        _ = ClientConfig.Gacha.ShowsCustomProfileCollectionAnnotation;
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
