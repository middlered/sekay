// Sekai.AreaObjectDynamic
namespace Sekai;

class AreaObjectDynamic
{
    public AreaObjectDynamic()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B10;

    B9:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        AreaObjectBase.Awake(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    protected virtual void LateUpdate()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Transform.set_localPosition);

    B7:
        UnresolvedCall();
    }

    protected override void Start()
    {
        return;
    }

    protected virtual void Update()
    {
        return;
    }

}
