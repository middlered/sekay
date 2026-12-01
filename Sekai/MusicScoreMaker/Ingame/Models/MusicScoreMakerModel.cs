// Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel
namespace Sekai.MusicScoreMaker.Ingame.Models;

class MusicScoreMakerModel
{
    static MusicScoreMakerModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MusicScoreMakerModel(string baseMusicScoreId, int baseMusicDifficultyId = -1)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private static float CalculateMinNormalizedChangeRate(Dictionary<NoteShapeFingerprint, List<long>> currentShapeMap, Dictionary<NoteShapeFingerprint, List<long>> currentMirroredShapeMap, int currentNoteCount, Dictionary<NoteShapeFingerprint, List<long>> baseShapeMap, int baseNoteCount, int ticksTolerance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.EstimateTicksOffset(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        // fcmp s0, s8

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        // fcmp s0, s8
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.EstimateTicksOffset(/* … */);
        if (x0 == 0) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        // fcmp s0, s8

    B16:
        return Result();
    }

    public UniTask<Nullable<float>> CalculateMinNoteChangeRateAsync(CancellationToken ct)
    {
        // Async MoveNext: 1180 bytes, 52 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.RunOnThreadPool<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ClientConfig.MusicScoreMaker.get_NoteTicksTolerance x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CreateOfficialNoteListForComparison x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ResolveDifficultyForOfficialComparison x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 3, 1452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<Nullable<float>> CalculateMinNoteChangeRateFromBaseAsync(List<MusicScoreNoteBase> baseNoteList, CancellationToken ct)
    {
        // Async MoveNext: 1092 bytes, 48 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.RunOnThreadPool<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ClientConfig.MusicScoreMaker.get_NoteTicksTolerance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static float CalculateNoteChangeRateFromShapeMaps(Dictionary<NoteShapeFingerprint, List<long>> currentShapeMap, int currentNoteCount, Dictionary<NoteShapeFingerprint, List<long>> baseShapeMap, int baseNoteCount, int ticksTolerance, long ticksOffset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MatchShapeMaps(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ConvertToPositionOnlyShapeMap(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ConvertToPositionOnlyShapeMap(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.MatchShapeMaps(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        return Result();

    B8:
        return Result();
    }

    public string ComputeCurrentDataHash()
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeDataExcludingMetadata(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash);
    }

    public string ComputeFullComboHash()
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeNotesAndEventsForFullComboHash(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash);
    }

    private string ComputeHash(string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B4:
        System.Security.Cryptography.MD5.Create(/* … */);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        System.Security.Cryptography.HashAlgorithm.ComputeHash(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x19 == 0) goto B24;
        // cmp w8, #1
        if (x20 == 0) goto B25;
        if (ArmCondition.LT) goto B11;

    B10:
        System.Byte.ToString(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B10;

    B11:
        CallIndirect(x9);
        if (x19 == 0) goto B19;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);

    B19:
        if (x8 != 0) goto B21;
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B28;

    B23:
        UnresolvedCall();
        goto B28;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        if (ArmCondition.LT) goto B27;
        System.Byte.ToString(/* … */);
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B12;
        goto B19;

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private long ComputeMaxTicksBasedOnAudioDuration()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime);

    B8:
        return Result();
    }

    public void ConfirmEditAfterFullCombo()
    {
        return;
    }

    private static Dictionary<NoteShapeFingerprint, List<long>> ConvertToPositionOnlyShapeMap(Dictionary<NoteShapeFingerprint, List<long>> shapeMap)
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
        if (x22 == 0) goto B52;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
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
        if (x19 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B4;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B31;
        goto B32;

    B31:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B54;

    B32:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B4;

    B33:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B85;

    B34:
        // cmp w20, #6
        if (ArmCondition.EQ) goto B36;
        if (w20 != 0) goto B49;

    B36:
        if (x22 == 0) goto B49;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B47;

    B39:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        goto B39;

    B47:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B55;

    B48:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        return Result();

    B50:
        UnresolvedCall();
        goto B61;

    B51:
        UnresolvedCall();
        goto B61;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B61;

    B54:
        UnresolvedCall();
        goto B61;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B61:
        goto B72;
        goto B72;
        goto B72;
        goto B83;
        goto B83;
        goto B82;
        goto B82;
        goto B82;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B49;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        goto B87;
        goto B83;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B34;

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static int CountNotesInShapeMap(Dictionary<NoteShapeFingerprint, List<long>> shapeMap)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if (x8 == 0) goto B19;
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static Dictionary<NoteShapeFingerprint, List<long>> CreateMirroredNoteShapeMap(Dictionary<NoteShapeFingerprint, List<long>> shapeMap)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B54;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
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
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w21, #2
        // cmp w21, #1
        if (x22 == 0) goto B51;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B4;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B4;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x22 == 0) goto B54;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        goto B35;

    B48:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        return Result();

    B50:
        UnresolvedCall();
        goto B53;

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:

    B54:
        UnresolvedCall();
        goto B64;
        goto B63;
        goto B63;
        goto B64;
        goto B63;
        goto B71;
        goto B66;
        goto B71;
        goto B66;

    B63:

    B64:
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        goto B73;

    B69:
        UnresolvedCall();
        goto B75;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B49;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static Dictionary<NoteShapeFingerprint, List<long>> CreateNoteShapeMap(List<MusicScoreNoteBase> noteList)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        if (x8 == 0) goto B16;
        goto B7;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B22;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B39;
        if (w9 == 0) goto B11;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsExcludedFromChangeRateCheck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B12;

    B11:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsExcludedFromChangeRateCheck(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B12:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B14:
        if (x0 == 0) goto B39;
        UnresolvedCall();
        goto B6;

    B16:

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B39;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsExcludedFromChangeRateCheck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        // cmp w21, w8
        if (ArmCondition.LT) goto B17;

    B22:
        if (x26 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B24:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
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
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        goto B24;

    B37:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        return Result();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<MusicScoreNoteBase> CreateOfficialNoteListForComparison(string difficultyForComparison)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;
        goto B5;

    B4:

    B5:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(/* … */);
        if (x19 == 0) goto B11;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.RemoveOverlappingTraceGuideSingleNotes(/* … */);
        if (x8 == 0) goto B10;
        // cmp w9, #0

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public void DisableEventSettingMode()
    {
        return;
    }

    public void Dispose()
    {
        return;
    }

    public void EnableEventSettingMode(MusicScoreEventType eventType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return;
    }

    private static long EstimateTicksOffset(Dictionary<NoteShapeFingerprint, List<long>> currentShapeMap, Dictionary<NoteShapeFingerprint, List<long>> baseShapeMap)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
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
        if (x20 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B39;
        if (x8 == 0) goto B40;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B4;
        if (x19 == 0) goto B41;

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp w22, w23
        if (ArmCondition.NE) goto B29;
        goto B4;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        if (x19 == 0) goto B45;
        if (w8 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B37;

    B36:

    B37:
        return Result();

    B38:
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B43;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetAutoSavedDataHash()
    {
        return Result();
    }

    public string GetFullComboDataHash()
    {
        return Result();
    }

    private static float GetNoteChangeRateThreshold()
    {
        _ = ClientConfig.MusicScoreMaker.NoteChangeRateThreshold;
        // fcmp s0, #0.0
        return Result();
    }

    public static float GetNoteChangeRateThresholdValue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ClientConfig.MusicScoreMaker.NoteChangeRateThreshold;
        // fcmp s0, #0.0
        return Result();
    }

    private static int GetNoteTicksTolerance()
    {
        _ = ClientConfig.MusicScoreMaker.NoteTicksTolerance;
        // cmp w0, #0
        return Result();
    }

    private int GetOfficialEasyTotalNoteCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B12;

    B6:
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B9;
        MasterMusicAll.GetMasterMusicDifficulty(/* … */);
        if (x0 == 0) goto B9;

    B9:
        return Result();

    B10:
        return Result();

    B11:
        if (x0 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    public string GetSavedDataHash()
    {
        return Result();
    }

    public bool HasChangesFromLastAutoSave()
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeDataExcludingMetadata(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash(/* … */);
        TailCall(System.String.op_Inequality);
    }

    public bool HasUnsavedChanges()
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeDataExcludingMetadata(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash(/* … */);
        TailCall(System.String.op_Inequality);
    }

    private static bool IsAnyNormalizedChangeRateBelowThreshold(Dictionary<NoteShapeFingerprint, List<long>> currentShapeMap, Dictionary<NoteShapeFingerprint, List<long>> currentMirroredShapeMap, int currentNoteCount, Dictionary<NoteShapeFingerprint, List<long>> baseShapeMap, int baseNoteCount, int ticksTolerance, float threshold)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        if (w8 == 0) goto B7;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B32;

    B7:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B8:
        if (w8 == 0) goto B11;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.EstimateTicksOffset(/* … */);
        if (x0 != 0) goto B12;
        goto B18;

    B11:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.EstimateTicksOffset(/* … */);
        if (x0 == 0) goto B18;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        if (w8 == 0) goto B17;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        goto B18;

    B17:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        if (w8 == 0) goto B23;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        goto B24;

    B23:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B24:
        if (w8 == 0) goto B27;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.EstimateTicksOffset(/* … */);
        if (x0 != 0) goto B28;
        goto B35;

    B27:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.EstimateTicksOffset(/* … */);
        if (x0 == 0) goto B35;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CalculateNoteChangeRateFromShapeMaps(/* … */);
        if (w8 == 0) goto B34;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B32:

    B33:
        return Result();

    B34:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;

    B35:
        goto B33;
    }

    public UniTask<bool> IsNotesInsufficientlyChangedAsync(CancellationToken ct)
    {
        // Async MoveNext: 1152 bytes, 53 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.RunOnThreadPool<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ClientConfig.MusicScoreMaker.get_NoteChangeRateThreshold x1
        // Async call: Sekai.ClientConfig.MusicScoreMaker.get_NoteTicksTolerance x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.CreateOfficialNoteListForComparison x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ResolveDifficultyForOfficialComparison x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 3, 1428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> IsNotesInsufficientlyChangedFromBaseAsync(List<MusicScoreNoteBase> baseNoteList, CancellationToken ct)
    {
        // Async MoveNext: 1076 bytes, 47 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.RunOnThreadPool<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ClientConfig.MusicScoreMaker.get_NoteChangeRateThreshold x1
        // Async call: Sekai.ClientConfig.MusicScoreMaker.get_NoteTicksTolerance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static int MatchShapeMaps(Dictionary<NoteShapeFingerprint, List<long>> currentShapeMap, Dictionary<NoteShapeFingerprint, List<long>> baseShapeMap, int ticksTolerance, long ticksOffset)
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
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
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
        if (x21 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B26:
        if (x8 == 0) goto B41;
        // cmp w23, w8
        if (ArmCondition.GE) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, x9
        if (ArmCondition.LE) goto B35;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x19, x9
        if (ArmCondition.GE) goto B36;

    B33:
        // cmp w24, w8
        if (ArmCondition.LT) goto B26;
        goto B4;

    B35:
        goto B33;

    B36:
        goto B33;

    B37:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        return Result();

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B58;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string ResolveDifficultyForOfficialComparison()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        if (x0 == 0) goto B8;

    B7:

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private string SerializeDataExcludingMetadata()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;

    B6:
        UnresolvedCall();
        if (x19 != 0) goto B9;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
        goto B11;
        goto B11;

    B11:
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string SerializeNotesAndEventsForFullComboHash()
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

    B2:
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        if (x21 == 0) goto B16;
        goto B9;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B22;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B13;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsGuideCategory(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B14;

    B13:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsGuideCategory(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        goto B8;

    B15:
        goto B26;

    B16:

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsGuideCategory(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        // cmp w22, w8
        if (ArmCondition.LT) goto B17;

    B22:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<<>f__AnonymousType0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString<__Il2CppFullySharedGenericType>(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    public void SetAutoSavedDataHash(string hash)
    {
        TailCall(Unresolved);
    }

    public void SetFullComboDataHash(string hash, bool enableEditConfirmation)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public void SetMusicScoreMakerDataAndUpdateHash(MusicScoreMakerData data)
    {
        UnresolvedCall();
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeDataExcludingMetadata(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash(/* … */);
        TailCall(Unresolved);
    }

    public void SetQuantizeDivision(int division)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateQuantizeTicks(/* … */);
        return;
    }

    public void SetSavedDataHash(string hash)
    {
        TailCall(Unresolved);
    }

    private void SyncFullComboDataHashToData()
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        return;
    }

    public MusicScore ToMusicScore(Nullable<long> filterBeforeTicks)
    {
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ToMusicScore);

    B3:
        UnresolvedCall();
    }

    public void UpdateAutoSavedDataHash()
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeDataExcludingMetadata(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash(/* … */);
        TailCall(Unresolved);
    }

    public void UpdateComboCountMinimum(int durationSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Common.MusicScoreDifficultyEstimator.CalculateComboCountMinimum(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.GetOfficialEasyTotalNoteCount(/* … */);
        // cmp w0, w20
        // cmp w0, #0
        return;
    }

    public void UpdateFullComboDataHash(bool enableEditConfirmation = true)
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeNotesAndEventsForFullComboHash(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B3;
        UnresolvedCall();

    B3:

    B4:
        return;
    }

    public void UpdateSavedDataHash()
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeDataExcludingMetadata(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash(/* … */);
        TailCall(Unresolved);
    }

    public bool get_AreaSelectMode()
    {
        return Result();
    }

    public string get_AssetbundleName()
    {
        return Result();
    }

    public int get_BaseMusicDifficultyId()
    {
        return Result();
    }

    public string get_BaseMusicScoreId()
    {
        return Result();
    }

    public int get_ComboCountMinimum()
    {
        return Result();
    }

    public bool get_CriticalFilterEnabled()
    {
        return Result();
    }

    public Nullable<MusicScoreEventType> get_CurrentEventSettingType()
    {
        return Result();
    }

    public float get_CurrentMusicTime()
    {
        return Result();
    }

    public string get_Difficulty()
    {
        return Result();
    }

    public float get_FillerSec()
    {
        return Result();
    }

    public long get_FocusTicks()
    {
        return Result();
    }

    public bool get_HasBaseScore()
    {
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B2;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ResolveDifficultyForOfficialComparison(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B2:
        return Result();
    }

    public bool get_HasConfirmedEditAfterFullCombo()
    {
        return Result();
    }

    public long get_InputStartTicks()
    {
        return Result();
    }

    public bool get_IsBasedOnCustomScore()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public bool get_IsBasedOnOfficialScore()
    {
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ResolveDifficultyForOfficialComparison(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public bool get_IsEditRestricted()
    {
        return Result();
    }

    public bool get_IsEventSettingMode()
    {
        return Result();
    }

    public bool get_IsFullComboCleared()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.SerializeNotesAndEventsForFullComboHash(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerModel.ComputeHash(/* … */);
        TailCall(System.String.op_Equality);
    }

    public bool get_IsMusicPlaying()
    {
        return Result();
    }

    public UserCustomMusicScoreDraft get_LastSavedDraft()
    {
        return Result();
    }

    public int get_LastSavedDraftSlotNo()
    {
        return Result();
    }

    public string get_LastSelectFile()
    {
        return Result();
    }

    public LiveSettingData get_LiveSettings()
    {
        return Result();
    }

    public int get_MasterMusicSec()
    {
        return Result();
    }

    public int get_MusicId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public long get_MusicLength()
    {
        return Result();
    }

    public long get_MusicScoreTicksMax()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if (x0 == 0) goto B11;

    B3:
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        if (x0 != 0) goto B15;
        goto B12;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B11:

    B12:
        if (w8 != 0) goto B17;
        goto B16;

    B14:

    B15:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetMaxTicks(/* … */);
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        System.Math.Max(/* … */);
        return Result();
    }

    public int get_QuantizeDivision()
    {
        return Result();
    }

    public float get_QuantizeStrength()
    {
        return Result();
    }

    public long get_QuantizeTicks()
    {
        return Result();
    }

    public QuantizeSettings.QuantizeType get_QuantizeType()
    {
        return Result();
    }

    public bool get_RemoveMode()
    {
        return Result();
    }

    public Nullable<MusicScoreEventType> get_SelectedEventSettingModeType()
    {
        return Result();
    }

    public float get_TimingAdjust()
    {
        return Result();
    }

    public int get_VocalId()
    {
        return Result();
    }

    public void set_AreaSelectMode(bool value)
    {
        return;
    }

    public void set_AssetbundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_BaseMusicDifficultyId(int value)
    {
        return;
    }

    public void set_BaseMusicScoreId(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ComboCountMinimum(int value)
    {
        return;
    }

    public void set_CriticalFilterEnabled(bool value)
    {
        return;
    }

    public void set_CurrentEventSettingType(Nullable<MusicScoreEventType> value)
    {
        return;
    }

    public void set_CurrentMusicTime(float value)
    {
        return;
    }

    public void set_Difficulty(string value)
    {
        TailCall(Unresolved);
    }

    public void set_FillerSec(float value)
    {
        return;
    }

    public void set_FocusTicks(long value)
    {
        return;
    }

    public void set_InputStartTicks(long value)
    {
        return;
    }

    public void set_IsEditRestricted(bool value)
    {
        return;
    }

    public void set_IsEventSettingMode(bool value)
    {
        return;
    }

    public void set_IsMusicPlaying(bool value)
    {
        return;
    }

    public void set_LastSavedDraft(UserCustomMusicScoreDraft value)
    {
        TailCall(Unresolved);
    }

    public void set_LastSavedDraftSlotNo(int value)
    {
        return;
    }

    public void set_LastSelectFile(string value)
    {
        TailCall(Unresolved);
    }

    public void set_LiveSettings(LiveSettingData value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterMusicSec(int value)
    {
        return;
    }

    public void set_MusicId(int value)
    {
        if (x8 == 0) goto B2;

    B2:
        return;
    }

    public void set_MusicLength(long value)
    {
        return;
    }

    private void set_QuantizeDivision(int value)
    {
        return;
    }

    public void set_QuantizeStrength(float value)
    {
        return;
    }

    public void set_QuantizeTicks(long value)
    {
        return;
    }

    public void set_QuantizeType(QuantizeSettings.QuantizeType value)
    {
        return;
    }

    public void set_RemoveMode(bool value)
    {
        return;
    }

    public void set_SelectedEventSettingModeType(Nullable<MusicScoreEventType> value)
    {
        return;
    }

    public void set_TimingAdjust(float value)
    {
        return;
    }

    public void set_VocalId(int value)
    {
        return;
    }

}
