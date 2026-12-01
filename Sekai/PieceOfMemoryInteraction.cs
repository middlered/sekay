// Sekai.PieceOfMemoryInteraction
namespace Sekai;

class PieceOfMemoryInteraction
{
    public PieceOfMemoryInteraction()
    {
        TailCall(Sekai.UI.ButtonViewInteractionBase..ctor);
    }

    public void Initialize(Action onPress)
    {
        TailCall(Unresolved);
    }

    public override void OnPressed()
    {
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

}
