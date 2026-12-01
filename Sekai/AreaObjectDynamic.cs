// Sekai.AreaObjectDynamic
namespace Sekai;

class AreaObjectDynamic
{
    public AreaObjectDynamic()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.AreaObjectBase..ctor);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.AreaObjectBase..ctor);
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
        TailCall(Sekai.AreaObjectBase.UpdateViewPosition);
    }

    protected override void Start()
    {
        TailCall(Sekai.AreaObjectBase.Start);
    }

    protected virtual void Update()
    {
        return;
    }

}
