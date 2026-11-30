// Sekai.LongTapEffectView.EffectPair
namespace Sekai;

class LongTapEffectView.EffectPair
{
    public EffectPair(string bundleName, string genPath, string auraPath, Transform parent)
    {
        CallConstructor<System.Object>(/* … */);
        LongTapEffectView.EffectPair.LoadTapEffect(/* … */);
        UnresolvedCall();
        LongTapEffectView.EffectPair.LoadTapEffect(/* … */);
        UnresolvedCall();
        return Result();
    }

    private ParticleSystemController LoadTapEffect(string bundleName, string name, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadGameObject(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B6:
        UnresolvedCall();
    }

}
