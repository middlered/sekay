// Sekai.CustomProfile.TextCommand
namespace Sekai.CustomProfile;

class TextCommand
{
    public TextCommand(TextContentView textContent, GenerateTextData prevTextData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CustomProfile.GenerateTextData>(/* … */);
        TailCall(Unresolved);
    }

    public TextCommand(TextContentView textContent, GenerateTextData prevTextData, GenerateTextData newTextData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public override void Dispose()
    {
        return;
    }

    public override void Execute()
    {
        return;
    }

    public override void Redo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.TextContentView.Refresh);

    B5:
        UnresolvedCall();
    }

    public override void Undo()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CustomProfile.TextContentView.Refresh);

    B5:
        UnresolvedCall();
    }

}
