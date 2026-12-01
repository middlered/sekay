// Sekai.Mysekai.MysekaiSoundObject
namespace Sekai.Mysekai;

class MysekaiSoundObject
{
    public MysekaiSoundObject()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public float CalculateSoundVolume(Vector3 playerPosition)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s0, s1
        // fcmp s0, #0.0
        return Result();

    B12:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B7:
        UnresolvedCall();
    }

    public string get_SoundName()
    {
        return Result();
    }

}
