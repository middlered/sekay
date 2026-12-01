// Sekai.Core.SekaiGlobalCharacterShadowLight
namespace Sekai.Core;

class SekaiGlobalCharacterShadowLight
{
    public SekaiGlobalCharacterShadowLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Object.set_name);

    B4:
        UnresolvedCall();
    }

}
