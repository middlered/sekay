// Sekai.CharacterMissionInformationWebPage
namespace Sekai;

class CharacterMissionInformationWebPage
{
    public CharacterMissionInformationWebPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UniWebView.set_ReferenceRectTransform(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.SetShowToolbar(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.SetBouncesEnabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x20 == 0) goto B13;
        UniWebView.SetHeaderField(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.Hide(/* … */);
        if (x0 == 0) goto B13;
        UniWebView.Show(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = EnvironmentConfig.SekaiWebDomain;
        System.String.Concat(/* … */);
        if (x19 == 0) goto B13;
        TailCall(UniWebView.Load);

    B13:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
