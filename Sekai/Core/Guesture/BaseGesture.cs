// Sekai.Core.Guesture.BaseGesture
namespace Sekai.Core.Guesture;

class BaseGesture
{
    public BaseGesture(PointerHandler pointerHandler)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public virtual void Bind()
    {
        return;
    }

    public virtual void Unbind()
    {
        return;
    }

}
