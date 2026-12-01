// Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo
namespace Sekai.MusicScoreMaker.Ingame.Models;

class NoteAndComboCountInfo
{
    public static NoteAndComboCountInfo Calculate(MusicScoreMakerData data)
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
        if (x20 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B13;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B8:
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo.CalculateFromNoteList);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B14:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ToMusicScore(/* … */);
        if (x0 == 0) goto B49;
        if (x22 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B20;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        // cmp x23, x8
        if (ArmCondition.GE) goto B51;

    B20:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B25;

    B23:

    B24:

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B25;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        CallIndirect(x9);
        // cmp w0, #0xc
        if (ArmCondition.HI) goto B37;
        // tst w8, #0xf0
        if (ArmCondition.NE) goto B23;
        // tst w8, w28
        if (ArmCondition.NE) goto B41;
        // tst w8, w24
        if (ArmCondition.NE) goto B40;

    B37:
        if (w0 == 0) goto B42;
        // cmp w0, #1
        if (ArmCondition.NE) goto B25;
        goto B24;

    B40:
        goto B24;

    B41:
        goto B24;

    B42:
        goto B24;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B49:

    B50:
        return Result();

    B51:
        goto B53;

    B52:

    B53:
        goto B50;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static NoteAndComboCountInfo CalculateFromNoteList(MusicScoreMakerData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:

    B6:

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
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
        if (x8 == 0) goto B28;
        // cmp w8, #0xc
        if (ArmCondition.HI) goto B18;
        // tst w9, #0xf0
        if (ArmCondition.NE) goto B5;
        // tst w9, w25
        if (ArmCondition.NE) goto B22;
        // tst w9, w26
        if (ArmCondition.NE) goto B21;

    B18:
        if (w8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        goto B6;

    B21:
        goto B6;

    B22:
        goto B6;

    B23:
        goto B6;

    B24:
        goto B27;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:

    B27:
        return Result();

    B28:
        UnresolvedCall();
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void UpdateCountInfo(ref NoteAndComboCountInfo info, NoteCategory category)
    {
        // cmp w1, #0xc
        if (ArmCondition.HI) goto B6;
        // tst w8, #0xf0
        if (ArmCondition.NE) goto B5;
        // tst w8, w9
        if (ArmCondition.NE) goto B9;
        // tst w8, w9
        if (ArmCondition.EQ) goto B6;
        goto B10;

    B5:
        goto B10;

    B6:
        if (w1 == 0) goto B10;
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        goto B10;

    B9:

    B10:

    B11:
        return;
    }

}
