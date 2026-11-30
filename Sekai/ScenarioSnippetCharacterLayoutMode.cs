// Sekai.ScenarioSnippetCharacterLayoutMode
namespace Sekai;

class ScenarioSnippetCharacterLayoutMode
{
    public ScenarioSnippetCharacterLayoutMode()
    {
        TailCall(System.Object..ctor);
    }

    public static ScenarioSnippetCharacterLayoutMode.ScenarioCharacterLayoutMode ConvertFrom(string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

}
