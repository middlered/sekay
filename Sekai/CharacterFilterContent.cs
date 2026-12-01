// Sekai.CharacterFilterContent
namespace Sekai;

class CharacterFilterContent
{
    public CharacterFilterContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySerializeFieldSettings()
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    private void ChangeCheckSelectedAll(bool check)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        UIPartsCheckBox.set_Check(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B35;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B9:
        if (x0 == 0) goto B27;
        UIPartsCheckBox.set_Check(/* … */);

    B35:
        if (x23 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B38;

    B37:
        // cmp x24, x8
        if (ArmCondition.GE) goto B16;

    B38:
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;
        goto B42;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B42:
        if (x21 == 0) goto B27;
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;
        goto B14;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B37;

    B14:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B37;
        UIPartsCheckBox.set_Check(/* … */);
        goto B37;

    B16:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        CharacterFilterContent.ChangeCheckSelectedCharacter(/* … */);
        goto B18;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        return;

    B27:
        UnresolvedCall();
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B50;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ChangeCheckSelectedCharacter(CardList.FilterUnit filterUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B7;
        UIPartsCheckBox.set_Check(/* … */);
        CharacterFilterContent.IsAllCheck(/* … */);
        if (x20 == 0) goto B7;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void ChangeCheckSelectedCharacter(KeyValuePair<int, UIPartsCharacterIconAndCheckBox> characterIconPair, bool check)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = UIPartsCharacterIconAndCheckBox.IsCheckBoxEnabled;
        if (w0 == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        goto B36;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B36:
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);

    B37:
        return;

    B26:
        UnresolvedCall();
    }

    private void ChangeCheckSelectedUnit(bool check, UnitType unit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CharacterFilterContent.GetUnitType(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B4;
        CharacterFilterContent.ChangeCheckSelectedCharacter(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        CharacterFilterContent.IsAllCheck(/* … */);
        if (x20 == 0) goto B20;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B20:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DisableCharacterCheckboxes(int[] exclusionCharacterIds)
    {
        // Generated implementations: 1, 448 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x22 == 0) goto B57;
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        goto B5;

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (x0 == 0) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B59;
        UIPartsCheckBox.SetEnableToggle(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B60;
        UIPartsCheckBox.set_Check(/* … */);
        goto B27;

    B53:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:
        CharacterFilterContent.IsAllCheck(/* … */);
        if (x20 == 0) goto B62;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        UnresolvedCall();
        goto B61;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B80;
        goto B86;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B54;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        goto B90;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void EnableChecked(UIPartsCharacterIconAndCheckBox[] children)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B4;

    B3:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B4:
        if (x20 == 0) goto B8;
        _ = UIPartsCharacterIconAndCheckBox.IsCheckBoxEnabled;
        if (w0 == 0) goto B3;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public int[] GetCheckedIds()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B42;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B11:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x19 == 0) goto B27;
        UnresolvedCall();
        goto B6;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x19 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B48:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool GetOtherChecked()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x8 == 0) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int[] GetUnCheckedIds()
    {
        // Generated implementations: 2, 56 bytes total.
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
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    private UnitType GetUnitType(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.MasterGameCharacterUnit.get_UnitType);

    B6:
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B9;
        return Result();

    B9:
        UnresolvedCall();
    }

    public void HideUnit()
    {
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B11:
        if (x21 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B14:
        if (x20 == 0) goto B22;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B14;

    B16:
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        if (x19 == 0) goto B22;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B19;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private bool IsAllCheck()
    {
        // Generated implementations: 2, 440 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;

    B10:
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x20 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private bool IsFixedCharacter(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void SetCheckValueByToggleEnabled()
    {
        // Generated implementations: 1, 212 bytes total.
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
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UIPartsCharacterIconAndCheckBox.SetCheckValueByToggleEnabled(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;
        goto B26;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B24:
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B26:
        if (w8 == 0) goto B29;
        if (x21 != 0) goto B33;
        goto B30;

    B29:
        UnresolvedCall();
        if (x21 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        ImprovedLinq.All<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B36;

    B34:
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B35:
        if (x20 != 0) goto B34;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetOtherCheckBox(bool check)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(int[] enableCharacterIds, int[] fixedCharacterIds, bool isOtherChecked = true)
    {
        // Generated implementations: 5, 460 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B53;

    B5:
        // cmp x22, x8
        if (ArmCondition.GE) goto B27;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B53;
        UnresolvedCall();
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x8 == 0) goto B53;
        // cmp x22, x9
        if (ArmCondition.HS) goto B46;
        if (x0 == 0) goto B53;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 == 0) goto B53;
        // cmp x22, x9
        if (ArmCondition.HS) goto B46;
        if (x0 == 0) goto B53;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B53;
        // cmp x22, x9
        if (ArmCondition.HS) goto B46;
        if (x26 == 0) goto B53;
        if (x27 != 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B53;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 == 0) goto B53;
        // cmp x22, x9
        if (ArmCondition.HS) goto B46;
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B53;
        // cmp x10, x9
        if (ArmCondition.HS) goto B46;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B53;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if (x8 != 0) goto B5;

    B53:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CharacterFilterContent.SetupCharacterCheckBox(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;
        goto B35;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B33:
        if (x0 == 0) goto B53;
        UIPartsCheckBox.set_Check(/* … */);

    B35:
        CharacterFilterContent.IsAllCheck(/* … */);
        if (x21 == 0) goto B53;
        UIPartsCheckBox.set_Check(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B53;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (w8 == 0) goto B42;

    B39:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;
        goto B45;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B43:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B53;
        UIPartsCheckBox.set_OnPointerClickAction(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();
    }

    private void SetupCharacterCheckBox(int[] enableCharacterIds)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        goto B5;

    B4:
        if (x8 == 0) goto B27;

    B5:
        // cmp w27, w9
        if (ArmCondition.GE) goto B26;
        if (x0 == 0) goto B27;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B30;

    B10:
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B4;

    B30:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B27;
        UnresolvedCall();
        if (x24 == 0) goto B27;
        UIPartsCharacterIconAndCheckBox.set_OnPointerClickAction(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UIPartsCharacterIconAndCheckBox.ApplySerializeFieldSetting(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B33:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);

    B34:
        UIPartsCharacterIconAndCheckBox.SetEnableCheckBox(/* … */);
        if (x19 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B23:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B10;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B23;
        goto B11;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public void UpdateByFilterUnit(CardList.FilterUnit filterUnit)
    {
        // Generated implementations: 2, 440 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B162;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if ((w9 & (1UL << 0)) != 0) goto B150;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B150:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B151:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B152;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B152:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B28;
        // cmp w23, w8
        if (ArmCondition.EQ) goto B28;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B28;
        if (x22 == 0) goto B106;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B101;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B99;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B100;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B28:
        if (x22 == 0) goto B104;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B105;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B102;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B103;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B108;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B161;
        UnityEngine.GameObject.SetActive(/* … */);
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x0 == 0) goto B107;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B153;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B153:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B154;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B154:
        if ((w9 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w20 == 0) goto B56;
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B69;
        _ = MasterGameCharacterUnit.UnitType;
        // cmp w0, w23
        if (ArmCondition.NE) goto B38;
        goto B59;

    B56:
        if (x0 == 0) goto B69;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B69;
        // cmp w0, w23
        if (ArmCondition.NE) goto B38;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B155;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B155:
        if ((w9 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B70;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B38;

    B66:

    B67:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B160;
        UIPartsCheckBox.set_Check(/* … */);
        goto B4;

    B69:
        UnresolvedCall();
        goto B112;

    B70:
        UnresolvedCall();
        goto B112;
        goto B156;
        goto B156;
        goto B156;
        goto B156;
        goto B156;
        goto B156;

    B156:
        // cmp w1, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        goto B67;

    B79:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B148;

    B80:
        // cmp w21, #9
        if (ArmCondition.EQ) goto B82;
        if (w21 != 0) goto B98;

    B82:
        if (w8 == 0) goto B85;
        if (x21 != 0) goto B89;
        goto B86;

    B85:
        UnresolvedCall();
        if (x21 != 0) goto B89;

    B86:
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B89:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B92;
        if (x21 != 0) goto B96;
        goto B93;

    B92:
        UnresolvedCall();
        if (x21 != 0) goto B96;

    B93:
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B96:
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B162;
        UIPartsCheckBox.set_Check(/* … */);

    B98:
        return;

    B157:

    B158:
        UnresolvedCall();

    B159:
        goto B164;

    B99:
        UnresolvedCall();
        goto B112;

    B100:
        UnresolvedCall();
        goto B112;

    B101:
        UnresolvedCall();
        goto B112;

    B102:
        UnresolvedCall();
        goto B112;

    B103:
        UnresolvedCall();
        goto B112;

    B104:
        UnresolvedCall();
        goto B112;

    B105:
        UnresolvedCall();
        goto B112;

    B106:
        UnresolvedCall();
        goto B112;

    B107:
        UnresolvedCall();
        goto B112;

    B160:
        UnresolvedCall();
        goto B112;

    B108:
        UnresolvedCall();
        goto B112;

    B109:
        UnresolvedCall();
        goto B112;

    B161:
        UnresolvedCall();

    B112:

    B162:
        UnresolvedCall();
        goto B158;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B121;
        goto B164;

    B121:
        goto B159;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;
        goto B164;

    B164:
        // cmp w1, #1
        if (ArmCondition.NE) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B80;

    B148:
        UnresolvedCall();

    B149:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCharacterDisplay(HashSet<UnitType> visibleUnitTypes)
    {
        CharacterFilterContent.UpdateCharacterGroupsDisplay(/* … */);
        TailCall(Sekai.CharacterFilterContent.UpdateUnitCheckBoxesDisplay);
    }

    private void UpdateCharacterDisplayByAllUnit()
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

    B2:
        if (x0 == 0) goto B5;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        CharacterFilterContent.UpdateCharacterGroupsDisplay(/* … */);
        CharacterFilterContent.UpdateUnitCheckBoxesDisplay(/* … */);
        CharacterFilterContent.IsAllCheck(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B5:
        UnresolvedCall();
    }

    public void UpdateCharacterDisplayByFilterUnit(CardList.FilterUnit filterUnit)
    {
        if (w1 == 0) goto B2;
        TailCall(Sekai.CharacterFilterContent.UpdateCharacterDisplayBySpecificUnit);

    B2:
        TailCall(Sekai.CharacterFilterContent.UpdateCharacterDisplayByAllUnit);
    }

    private void UpdateCharacterDisplayBySpecificUnit(CardList.FilterUnit filterUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterUtility.FilterTypeToUnitType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        CharacterFilterContent.UpdateCharacterGroupsDisplay(/* … */);
        CharacterFilterContent.UpdateUnitCheckBoxesDisplay(/* … */);
        CharacterFilterContent.IsAllCheck(/* … */);
        if (x20 == 0) goto B5;
        UIPartsCheckBox.set_Check(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateCharacterGroupsDisplay(HashSet<UnitType> visibleUnitTypes)
    {
        // Generated implementations: 2, 176 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B47;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        if (w8 == 0) goto B38;

    B6:
        CP.LogUtility.LogError(/* … */);

    B7:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B29;
        if (x25 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x22 != 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B43;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B45;
        _ = UnityEngine.GameObject.activeInHierarchy;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B26;

    B25:
        // cmp x23, x8
        if (ArmCondition.GE) goto B7;

    B26:
        if (x22 == 0) goto B41;
        _ = UIPartsCharacterIconAndCheckBox.IsCheckBoxEnabled;
        if (w0 == 0) goto B25;
        UIPartsCharacterIconAndCheckBox.set_Check(/* … */);
        goto B25;

    B29:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B38:
        UnresolvedCall();
        goto B6;

    B39:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        return;

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B40;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateUnitCheckBoxesDisplay(HashSet<UnitType> visibleUnitTypes)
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

    B2:
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B31;
        goto B30;

    B29:
        if (w8 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CharacterUtility.FilterTypeToUnitType(/* … */);
        if (x19 == 0) goto B35;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (x22 != 0) goto B36;
        goto B49;

    B35:
        if (x22 == 0) goto B49;

    B36:
        _ = UnityEngine.GameObject.activeSelf;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Behaviour.enabled;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        UIPartsCheckBox.set_Check(/* … */);
        goto B4;

    B43:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();
        goto B51;

    B46:
        UnresolvedCall();
        goto B51;

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B44;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool get__isExistOther()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    // Generated implementations without a unique parent method: 1.
}
