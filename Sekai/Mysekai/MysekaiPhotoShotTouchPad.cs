// Sekai.Mysekai.MysekaiPhotoShotTouchPad
namespace Sekai.Mysekai;

class MysekaiPhotoShotTouchPad
{
    public MysekaiPhotoShotTouchPad()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Enable(bool enable)
    {
        if (x0 == 0) goto B2;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<Mysekai.TouchData>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.Event.OnDragTouchPadEventData>(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
