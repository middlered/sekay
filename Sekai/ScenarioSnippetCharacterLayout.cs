// Sekai.ScenarioSnippetCharacterLayout
namespace Sekai;

class ScenarioSnippetCharacterLayout
{
    public ScenarioSnippetCharacterLayout()
    {
        TailCall(System.Object..ctor);
    }

    public ScenarioSnippetCharacterLayout(int Character2dId, ScenarioSnippetCharacterLayout.ActionType type, ScenarioCharacterLayout.Side sideFrom, ScenarioCharacterLayout.Side sideTo, ScenarioSnippetCharacterLayout.LayoutMoveSpeedType moveSpeedType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public float get_MoveSpeed()
    {
        // cmp w8, #1
        // cmp w8, #2
        return Result();
    }

}
