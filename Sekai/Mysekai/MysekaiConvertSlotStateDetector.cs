// Sekai.Mysekai.MysekaiConvertSlotStateDetector
namespace Sekai.Mysekai;

class MysekaiConvertSlotStateDetector
{
    public MysekaiConvertSlotStateDetector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private int CountCompleteSlots()
    {
        // Generated implementations: 1, 36 bytes total.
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
        TailCall(ImprovedLinq.Count<__Il2CppFullySharedGenericType>);
    }

    private void Execute()
    {
        Mysekai.MysekaiConvertSlotStateDetector.CountCompleteSlots(/* … */);
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B11;
        Mysekai.MysekaiConvertFurnitureSlotModel.UpdateSlot(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B3;

    B5:
        Mysekai.MysekaiConvertSlotStateDetector.CountCompleteSlots(/* … */);
        // cmp w19, w0
        if (ArmCondition.GE) goto B7;
        Mysekai.MysekaiConvertSlotStateDetector.PublishCompleteEvent(/* … */);

    B7:
        // cmp w20, w19
        if (ArmCondition.GE) goto B9;
        Mysekai.MysekaiConvertSlotStateDetector.PublishResetEvent(/* … */);
        if (w20 == 0) goto B10;

    B9:
        return;

    B10:
        TailCall(Sekai.Mysekai.MysekaiConvertSlotStateDetector.PublishResetAllEvent);

    B11:
        UnresolvedCall();
    }

    public override bool IsDontDestroy()
    {
        return Result();
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiSingletonMonoBehaviour<object>.OnInitialize(/* … */);
        Mysekai.MysekaiConvertUtility.CreateConvertFurnitureSlotModels(/* … */);
        TailCall(Unresolved);
    }

    private void PublishCompleteEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.ConvertSlotStatusChangedEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.PlaySE);

    B5:
        UnresolvedCall();
    }

    private void PublishEvents(int beforeCompleteCount, int afterCompleteCount)
    {
        // cmp w1, w2
        if (ArmCondition.LT) goto B3;
        // cmp w19, w20
        if (ArmCondition.LT) goto B4;
        goto B5;

    B3:
        Mysekai.MysekaiConvertSlotStateDetector.PublishCompleteEvent(/* … */);
        // cmp w19, w20
        if (ArmCondition.GE) goto B5;

    B4:
        Mysekai.MysekaiConvertSlotStateDetector.PublishResetEvent(/* … */);
        if (w19 == 0) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Mysekai.MysekaiConvertSlotStateDetector.PublishResetAllEvent);
    }

    private void PublishResetAllEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.ConvertSlotStatusChangedEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    private void PublishResetEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.ConvertSlotStatusChangedEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    private void Setup()
    {
        Mysekai.MysekaiConvertUtility.CreateConvertFurnitureSlotModels(/* … */);
        TailCall(Unresolved);
    }

    private void Update()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertSlotStateDetector.Execute);
    }

    private void UpdateSlots()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        Mysekai.MysekaiConvertFurnitureSlotModel.UpdateSlot(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public bool get_HasCompleteSlot()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public bool get_HasProcessingSlot()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

}
