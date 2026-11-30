// Sekai.ScreenInOutAnimBase
namespace Sekai;

class ScreenInOutAnimBase
{
    protected ScreenInOutAnimBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Destory()
    {
        return;
    }

    protected void OnFinished()
    {
        TailCall(CP.SystemUtility.SafeCallback);
    }

    public virtual UniTask Play(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public virtual void Play(Action callback)
    {
        return;
    }

    public virtual void SetValue(float start, float end)
    {
        return;
    }

    public virtual void SetVector(Vector3 start, Vector3 end)
    {
        return;
    }

    public virtual void Setup(GameObject obj)
    {
        return;
    }

}
