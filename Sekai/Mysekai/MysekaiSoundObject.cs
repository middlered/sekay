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
        if (x0 == 0) goto B6;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B4;
        if (w8 == 0) goto B5;

    B3:
        // fcmp s0, s1
        // fcmp s0, #0.0
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B5:
        UnresolvedCall();
        goto B3;

    B6:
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
