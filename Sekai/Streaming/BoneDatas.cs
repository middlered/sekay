// Sekai.Streaming.BoneDatas
namespace Sekai.Streaming;

class BoneDatas
{
    public BoneDatas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public BoneDatas Copy(BoneDataOld[] src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x19 != 0) goto B6;
        goto B14;

    B5:
        if (x19 == 0) goto B14;

    B6:
        Streaming.BoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if (x20 == 0) goto B14;

    B9:
        // cmp x21, x8
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x25 == 0) goto B14;
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public BoneDatas Copy(BoneData[] src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x19 != 0) goto B6;
        goto B15;

    B5:
        if (x19 == 0) goto B15;

    B6:
        Streaming.BoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        if (x20 == 0) goto B15;

    B9:
        // cmp w21, w8
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public BoneDatas Copy(BoneDatas src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x19 != 0) goto B6;
        goto B15;

    B5:
        if (x19 == 0) goto B15;

    B6:
        Streaming.BoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        if (x20 == 0) goto B15;

    B9:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public bool ReadValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        if (x20 != 0) goto B6;
        goto B14;

    B5:
        if (x20 == 0) goto B14;

    B6:
        Streaming.BoneDatas.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B8:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (w0 == 0) goto B12;
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool WriteValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Streaming.StreamingData.WriteArray<object>);
    }

    public List<BoneData> get_BoneDataList()
    {
        return Result();
    }

    public int get_Length()
    {
        return Result();
    }

    private void set_BoneDataList(List<BoneData> value)
    {
        TailCall(Unresolved);
    }

    public void set_Length(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (ArmCondition.LE) goto B9;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (ArmCondition.NE) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
