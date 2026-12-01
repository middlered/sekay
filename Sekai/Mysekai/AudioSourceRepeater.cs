// Sekai.Mysekai.AudioSourceRepeater
namespace Sekai.Mysekai;

class AudioSourceRepeater
{
    public AudioSourceRepeater()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.InvokeRepeating);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour.CancelInvoke);
    }

    private void PlaySound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B8;
        TailCall(Sekai.SoundManager.Play3DSE);

    B8:
        UnresolvedCall();
    }

}
