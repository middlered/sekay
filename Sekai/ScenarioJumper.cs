// Sekai.ScenarioJumper
namespace Sekai;

class ScenarioJumper
{
    public ScenarioJumper()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioJumper.SnippetActionHandler>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private void AddScenarioEffect(ScenarioSnippetSpecialEffect sEff, int sequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        goto B6;

    B5:
        if (x8 == 0) goto B21;

    B6:
        if (x9 == 0) goto B21;
        // cmp w23, w10
        if (ArmCondition.GE) goto B20;
        if (ArmCondition.HS) goto B22;
        if (x9 == 0) goto B21;
        // cmp w10, #6
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        if (x24 == 0) goto B21;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B5;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B21;
        TailCall(Unresolved);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private ScenarioCueElementCharacterModel GetCurrentCharacterLayoutModel(int character2dId)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 == 0) goto B26;
        if (x1 != 0) goto B30;
        goto B27;

    B17:
        return Result();

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B30;

    B27:
        if (w10 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    public void Initialize(ScenarioSceneData scenarioData)
    {
        TailCall(Unresolved);
    }

    public ScenarioCueData Jump(int sequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        CallConstructor<ScenarioCueData>(/* … */);
        UnresolvedCall();
        ScenarioJumper.SetupFirstLayout(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B14;

    B7:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w22, w9
        if (ArmCondition.HS) goto B17;
        if (x21 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        CallIndirect(x9);
        // cmp w23, w22
        if (ArmCondition.NE) goto B7;

    B14:

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void LayoutCharacter(ScenarioCharacterLayout layout, int sequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScenarioSnippetCharacterLayout>(/* … */);
        if (x21 == 0) goto B5;
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.ScenarioJumper.LayoutCharacter);

    B5:
        UnresolvedCall();
    }

    private void LayoutCharacter(ScenarioSnippetCharacterLayout layout, int sequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B66;
        // cmp w8, #2
        if (ArmCondition.GT) goto B73;
        if (w8 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #2
        if (ArmCondition.NE) goto B30;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<ScenarioCueElementCharacter>(/* … */);
        if (x22 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        if (x8 != 0) goto B31;
        goto B66;

    B73:
        // cmp w9, #2
        if (ArmCondition.LO) goto B24;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B88;
        // cmp w8, #6
        if (ArmCondition.NE) goto B30;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        if (x8 != 0) goto B31;
        goto B66;

    B24:
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x8 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<ScenarioCueElementCharacter>(/* … */);
        if (x22 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B30:
        if (x8 == 0) goto B66;

    B31:
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B66;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (x0 == 0) goto B66;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w9 == 0) goto B83;
        if (x1 != 0) goto B87;
        goto B84;

    B46:
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        CallConstructor<ScenarioCueElementCharacterModel>(/* … */);
        if (x21 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B56;

    B83:
        UnresolvedCall();
        if (x1 != 0) goto B87;

    B84:
        if (w10 != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B87:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B62;

    B56:
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B66;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;

    B60:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        return;

    B63:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B60;

    B64:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B88:
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B94;
        if (x8 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<ScenarioCueElementCharacter>(/* … */);
        if (x22 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B94:
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        if (x8 != 0) goto B31;

    B66:
        UnresolvedCall();
    }

    private void RemoveScenarioEffect(ScenarioSnippetSpecialEffect sEff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x20 == 0) goto B13;

    B5:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x8 != 0) goto B5;

    B12:
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.GE) goto B21;

    B16:
        return;

    B26:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        return;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
    }

    private void SetupFirstLayout()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B26;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        System.Single.Parse(/* … */);
        if (x20 == 0) goto B26;

    B19:
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B24:
        ScenarioJumper.LayoutCharacter(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B24;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void SnippetActionChangeMotion(ScenarioSnippet snippet, int sequenceId)
    {
        if (x8 == 0) goto B11;
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        if (x20 == 0) goto B11;
        ScenarioJumper.GetCurrentCharacterLayoutModel(/* … */);
        if (x0 == 0) goto B9;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return;

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void SnippetActionCharacterLayout(ScenarioSnippet snippet, int sequenceId)
    {
        if (x8 == 0) goto B5;
        if (x1 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w9, w10
        if (ArmCondition.HS) goto B6;
        TailCall(Sekai.ScenarioJumper.LayoutCharacter);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    private void SnippetActionCharacterLayoutMode(ScenarioSnippet snippet, int sequenceId)
    {
        if (x8 == 0) goto B7;
        if (x1 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void SnippetActionInputName(ScenarioSnippet snippet, int sequenceId)
    {
        return;
    }

    private void SnippetActionNone(ScenarioSnippet snippet, int sequenceId)
    {
        return;
    }

    private void SnippetActionSound(ScenarioSnippet snippet, int sequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B40;
        if (x20 == 0) goto B40;
        if (x8 == 0) goto B40;
        // cmp w9, w10
        if (ArmCondition.HS) goto B41;
        if (x20 == 0) goto B40;
        // cmp w8, #3
        if (ArmCondition.LE) goto B47;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #6
        if (ArmCondition.NE) goto B55;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;

    B17:
        return;

    B47:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B49;
        // cmp w8, #3
        if (ArmCondition.NE) goto B55;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        TailCall(Unresolved);

    B31:
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        return;

    B34:
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        return;

    B49:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        return;

    B55:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        return;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    private void SnippetActionSpecialEffect(ScenarioSnippet snippet, int sequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B125:
        if (x8 == 0) goto B93;
        if (x21 == 0) goto B93;
        if (x8 == 0) goto B93;
        // cmp w9, w10
        if (ArmCondition.HS) goto B94;
        if (x1 == 0) goto B93;
        // cmp w8, #0x2c
        if (ArmCondition.HI) goto B34;
        TailJumpIndirect(x10);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;

    B11:
        TailCall(Unresolved);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        TailCall(Unresolved);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        TailCall(Unresolved);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        TailCall(Unresolved);
        if (x0 == 0) goto B93;
        System.String.Split(/* … */);
        if (x0 == 0) goto B93;
        // cmp x8, #2
        if (ArmCondition.EQ) goto B64;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnityEngine.Debug.LogError(/* … */);

    B64:
        if (w8 == 0) goto B94;
        System.Single.TryParse(/* … */);
        if (w0 == 0) goto B81;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B94;
        System.Single.TryParse(/* … */);
        if (w0 == 0) goto B81;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        return;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;

    B34:
        return;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        System.Boolean.TryParse(/* … */);
        if (w0 == 0) goto B84;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        return;
        System.Single.TryParse(/* … */);
        if (w0 == 0) goto B87;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        return;
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        return;
        CallConstructor<ScenarioSnippetSpecialEffect.DollyZoomParams>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (x8 == 0) goto B93;
        if (x19 == 0) goto B93;
        // tst w8, #1
        ScenarioSnippetSpecialEffect.DollyZoomParams.CalcDistortionStrength(/* … */);
        return;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B34;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        TailCall(Unresolved);
        // fcmp s0, s1
        if (ArmCondition.LT) goto B34;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        TailCall(Unresolved);
        TailCall(Sekai.ScenarioJumper.AddScenarioEffect);
        TailCall(Sekai.ScenarioJumper.RemoveScenarioEffect);
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        return;
        if (x0 == 0) goto B93;
        UnresolvedCall();
        if (x8 == 0) goto B93;
        UnresolvedCall();
        CallConstructor<ScenarioSnippetSpecialEffect>(/* … */);
        if (x20 == 0) goto B93;
        if (x19 == 0) goto B93;
        TailCall(Unresolved);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        TailCall(Unresolved);
        ScenarioJumper.GetCurrentCharacterLayoutModel(/* … */);
        if (x0 == 0) goto B34;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B145;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B145;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B91;

    B145:
        if (x0 == 0) goto B93;
        TailCall(Unresolved);
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        return;

    B81:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        goto B90;

    B84:
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        goto B90;

    B87:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:

    B90:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B91:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x0 != 0) goto B11;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
    }

    private void SnippetActionTalk(ScenarioSnippet snippet, int sequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (x21 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w9, w10
        if (ArmCondition.HS) goto B26;
        if (x10 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x23 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B19;

    B18:
        // cmp w24, w8
        if (ArmCondition.GE) goto B28;

    B19:
        if (x26 == 0) goto B25;
        ScenarioJumper.GetCurrentCharacterLayoutModel(/* … */);
        if (x0 == 0) goto B18;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w9, w10
        if (ArmCondition.HS) goto B26;
        TailCall(Sekai.ScenarioJumper.AddScenarioEffect);

    B16:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
