// Sekai.CustomProfile.TextScaleCommand
namespace Sekai.CustomProfile;

class TextScaleCommand
{
    public TextScaleCommand(TextContentView text, float prevFontSize)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B2;
        _ = CustomProfile.TextContentView.FontSize;
        return Result();

    B2:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        return;
    }

    public override void Execute()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.TextContentView.set_FontSize);

    B2:
        UnresolvedCall();
    }

    public override void Redo()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.TextContentView.set_FontSize);

    B2:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CustomProfile.TextContentView.set_FontSize);

    B2:
        UnresolvedCall();
    }

}
