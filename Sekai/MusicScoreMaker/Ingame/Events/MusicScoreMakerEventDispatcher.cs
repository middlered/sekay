// Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher
namespace Sekai.MusicScoreMaker.Ingame.Events;

class MusicScoreMakerEventDispatcher
{
    public MusicScoreMakerEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private void CheckAutoSave()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveEnabled;
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveEnabled;
        if (w0 == 0) goto B8;

    B6:
        _ = UnityEngine.Time.time;
        if (w8 == 0) goto B9;
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveInterval;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.AutoSaveInterval;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B8;

    B10:
        _ = UnityEngine.Time.time;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B12:
        UnresolvedCall();
    }

    public void ClearSavedUndoRedoStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    public void ClearSavedUndoRedoStackIfNotTestPlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();

    B4:
        return;
    }

    public void ClearUndoRedoStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.NotifyUndoRedoStackChanged);

    B5:
        UnresolvedCall();
    }

    private void DestroyAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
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
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B4;
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        System.Array.Clear(/* … */);
        goto B5;

    B20:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.DestroyAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.NotifyUndoRedoStackChanged(/* … */);
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B9:
        UnresolvedCall();
    }

    private string GetEventName(string className)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TailCall(System.String.Concat);
    }

    public bool HasSavedUndoRedoStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B4;
        return Result();

    B4:
        // cmp x8, #0
        return Result();
    }

    private void InitActionList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    private static bool IsFocusTicksWithinVisibleRange(long focusTicks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        // cmp x20, x19
        // ccmp x0, x19, #8, le
        return Result();
    }

    private void NotifyUndoRedoStackChanged()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        // cmp w8, #0
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B10;
        // cmp w8, #0
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B10:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public void Publish(string className)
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

    B2:
        System.String.Concat(/* … */);
        Mysekai.CheckGCAllocScope.Create(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        System.Activator.CreateInstance(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B44;
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B47;

    B22:
        if (w8 == 0) goto B45;
        UnresolvedCall();
        if (x22 == 0) goto B44;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        System.Type.GetMethod(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B48;
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B30:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        System.Reflection.MethodBase.Invoke(/* … */);
        goto B11;

    B32:

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B54;

    B34:
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x0 != 0) goto B51;
        return;

    B44:
        UnresolvedCall();
        goto B55;

    B45:
        UnresolvedCall();
        goto B55;

    B46:
        UnresolvedCall();
        goto B55;

    B47:
        UnresolvedCall();
        UnresolvedCall();
        goto B55;

    B48:
        UnresolvedCall();
        goto B55;

    B49:
        UnresolvedCall();
        goto B55;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        goto B55;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        goto B82;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w19, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B81:
        UnresolvedCall();

    B82:
        // cmp w19, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        goto B34;

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    System_Collections_Generic_List_TResult__o* Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher__Publish_object____Il2CppFullySharedGenericType_ (Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher_o* __this, Il2CppObject* eventData, const MethodInfo_46C8DF4* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B13;

    B12:
        UnresolvedCall();

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x21 == 0) goto B31;
        if ((w9 & (1UL << 31)) != 0) goto B12;
        goto B12;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B29;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        return Result();

    B31:
        UnresolvedCall();
        goto B42;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        goto B42;

    B35:
        UnresolvedCall();
        goto B42;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B46;
        if (w1 == 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    void Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher__Publish_object_ (Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher_o* __this, Il2CppObject* eventData, const MethodInfo_46C8A00* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        Mysekai.CheckGCAllocScope.Create(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        goto B12;

    B22:

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B38;

    B24:
        if (x19 == 0) goto B32;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);

    B32:
        if (x0 != 0) goto B35;
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        goto B52;
        goto B48;
        goto B48;

    B48:
        // cmp w20, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B51:
        UnresolvedCall();

    B52:
        // cmp w20, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public TResult PublishFirst<T, TResult>(T eventData)
    {
        if (x26 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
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
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        UnresolvedCall();
        goto B21;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        UnresolvedCall();

    B21:
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B31;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B35;
        if (w1 == 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public void PublishToAssemblyQualifiedName(string assemblyQualifiedName)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B31;
        System.Activator.CreateInstance(/* … */);
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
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
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B20:
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (x22 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        System.Type.GetMethod(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B36;
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B28:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        System.Reflection.MethodBase.Invoke(/* … */);
        goto B9;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B39;

    B33:
        UnresolvedCall();
        goto B39;

    B34:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PushUndoableActionAndDoAction(Action undoAction, Action redoAction, long focusTicksAfterUndo = -1, long focusTicksAfterRedo = -1, bool skipEditGuard = false)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w24 & (1UL << 0)) != 0) goto B7;
        if (x24 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PushUndoableActionAndDoActionCore(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void PushUndoableActionAndDoActionCore(Action undoAction, Action redoAction, long focusTicksAfterUndo, long focusTicksAfterRedo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.UndoStackLimit;
        if (x0 == 0) goto B18;
        // cmp w8, w22
        if (ArmCondition.LE) goto B15;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (ArmCondition.MI) goto B15;
        if (x21 == 0) goto B18;

    B12:
        // cmp x22, x8
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        // cmp x22, #0
        if (ArmCondition.GT) goto B12;

    B15:
        if (x20 == 0) goto B20;
        CallIndirect(x8);

    B17:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.NotifyUndoRedoStackChanged(/* … */);
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.CheckAutoSave(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B27;
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        goto B17;

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Redo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B18;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        if (x21 == 0) goto B7;
        CallIndirect(x8);

    B7:
        // cmn x20, #1
        if (ArmCondition.EQ) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        // cmp x21, x20
        if (ArmCondition.GT) goto B14;
        // cmp x0, x20
        if (ArmCondition.GE) goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(/* … */);

    B17:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.NotifyUndoRedoStackChanged(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        // cmn x20, #1
        if (ArmCondition.NE) goto B8;
        goto B17;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Register(string eventClassName, Action action)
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B11:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    void Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher__Register_object____Il2CppFullySharedGenericType_ (Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher_o* __this, System_Func_T__TResult__o* func, const MethodInfo_46C9678* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B9:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    void Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher__Register_object_ (Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher_o* __this, System_Action_T__o* action, const MethodInfo_46C94F8* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B9:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    public void RegisterWithEventData(string eventClassName, Action action)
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B48;
        CallIndirect(x9);
        if (x0 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B12;

    B11:
        // cmp w25, w8
        if (ArmCondition.GE) goto B21;

    B12:
        if (x22 == 0) goto B48;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        CallIndirect(x9);
        if (w0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        System.Reflection.MethodInfo.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B20:
        return;

    B21:
        System.Reflection.MethodInfo.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B48;
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B25:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x22 == 0) goto B48;
        CallIndirect(x9);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B32:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x23 == 0) goto B48;
        CallIndirect(x9);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.Linq.Expressions.Expression.Parameter(/* … */);
        if (x20 == 0) goto B48;
        System.Linq.Expressions.Expression.Constant(/* … */);
        _ = System.Delegate.Method;
        System.Linq.Expressions.Expression.Call(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;
        if (x21 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B40:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        System.Linq.Expressions.Expression.Lambda(/* … */);
        if (x0 == 0) goto B48;
        System.Linq.Expressions.LambdaExpression.Compile(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B48;
        if (x21 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B45:
        if (w8 == 0) goto B49;
        UnresolvedCall();
        if (x22 == 0) goto B48;
        TailCall(System.Reflection.MethodBase.Invoke);

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Remove(string eventClassName, Action openAnimation)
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B26;
        if (x19 == 0) goto B21;
        goto B13;

    B12:
        if (x0 == 0) goto B26;

    B13:
        // cmp w20, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        // cmp x8, x9
        if (ArmCondition.NE) goto B12;
        _ = System.Delegate.Method;
        _ = System.Delegate.Method;
        System.Reflection.MethodInfo.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B20:
        return;

    B21:
        goto B23;

    B22:
        if (x0 == 0) goto B26;

    B23:
        // cmp w19, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B22;
        // cmp x8, x9
        if (ArmCondition.NE) goto B22;

    B26:
        UnresolvedCall();
    }

    void Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher__Remove_object____Il2CppFullySharedGenericType_ (Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher_o* __this, System_Func_T__TResult__o* func, const MethodInfo_46C9A0C* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B26;
        if (x20 == 0) goto B20;
        goto B11;

    B10:
        if (x0 == 0) goto B26;

    B11:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        // cmp x8, x9
        if (ArmCondition.NE) goto B10;
        _ = System.Delegate.Method;
        _ = System.Delegate.Method;
        System.Reflection.MethodInfo.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B19:
        return;

    B20:

    B21:
        // cmp w20, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (x0 != 0) goto B26;
        if (x0 != 0) goto B21;

    B26:
        UnresolvedCall();
    }

    void Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher__Remove_object_ (Sekai_MusicScoreMaker_Ingame_Events_MusicScoreMakerEventDispatcher_o* __this, System_Action_T__o* action, const MethodInfo_46C97F8* method) // Native signature
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B26;
        if (x20 == 0) goto B20;
        goto B11;

    B10:
        if (x0 == 0) goto B26;

    B11:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        // cmp x8, x9
        if (ArmCondition.NE) goto B10;
        _ = System.Delegate.Method;
        _ = System.Delegate.Method;
        System.Reflection.MethodInfo.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B19:
        return;

    B20:

    B21:
        // cmp w20, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        if (x0 != 0) goto B26;
        if (x0 != 0) goto B21;

    B26:
        UnresolvedCall();
    }

    public void RemoveWithEventData(string eventClassName, Action action)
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x0 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B43;
        if (ArmCondition.MI) goto B44;
        if (x19 == 0) goto B30;
        goto B15;

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B14:
        // cmp w20, #0
        if (ArmCondition.LE) goto B44;

    B15:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B43;
        if (x0 == 0) goto B14;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B43;
        CallIndirect(x9);
        if (x0 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B23;

    B22:
        // cmp w27, w8
        if (ArmCondition.GE) goto B14;

    B23:
        if (x0 == 0) goto B43;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        // cmp x8, x9
        if (ArmCondition.NE) goto B22;
        _ = System.Delegate.Method;
        _ = System.Delegate.Method;
        System.Reflection.MethodInfo.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        if (x0 != 0) goto B13;
        goto B43;

    B30:
        goto B32;

    B31:
        // cmp w20, #0
        if (ArmCondition.LE) goto B44;

    B32:
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B43;
        if (x0 == 0) goto B31;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B43;
        CallIndirect(x9);
        if (x0 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B40;

    B39:
        // cmp w24, w8
        if (ArmCondition.GE) goto B31;

    B40:
        if (x0 == 0) goto B43;
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        // cmp x9, x8
        if (ArmCondition.NE) goto B39;

    B43:
        UnresolvedCall();

    B44:
        return;
    }

    public void ResetAutoSaveTimer()
    {
        _ = UnityEngine.Time.time;
        return;
    }

    public void RestoreUndoRedoStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B21;
        if (ArmCondition.MI) goto B10;

    B7:
        // cmp x24, x8
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        // cmp x24, #0
        if (ArmCondition.GT) goto B7;

    B10:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B21;
        if (ArmCondition.MI) goto B19;

    B16:
        // cmp x22, x8
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        // cmp x22, #0
        if (ArmCondition.GT) goto B16;

    B19:
        UnresolvedCall();

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void SaveUndoRedoStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (ArmCondition.MI) goto B9;

    B6:
        // cmp x21, x8
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        // cmp x21, #0
        if (ArmCondition.GT) goto B6;

    B9:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (ArmCondition.MI) goto B16;

    B13:
        // cmp x21, x8
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        // cmp x21, #0
        if (ArmCondition.GT) goto B13;

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public void Undo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B18;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        // cmn x20, #1
        if (ArmCondition.EQ) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetPreviewEndTicks(/* … */);
        // cmp x21, x20
        if (ArmCondition.GT) goto B14;
        // cmp x0, x20
        if (ArmCondition.GE) goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SetFocusTicks(/* … */);

    B17:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.NotifyUndoRedoStackChanged(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        // cmn x20, #1
        if (ArmCondition.NE) goto B8;
        goto B17;

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Dictionary<Type, List<Delegate>> get_ActionList()
    {
        return Result();
    }

    public bool get_CanRedo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_CanUndo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public Func<Action, bool> get_EditGuard()
    {
        return Result();
    }

    public void set_EditGuard(Func<Action, bool> value)
    {
        TailCall(Unresolved);
    }

}
