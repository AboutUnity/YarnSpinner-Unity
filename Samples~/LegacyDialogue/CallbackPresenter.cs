using System;
using System.Linq;
using System.Threading;
using Yarn.Unity;

// Adapter for the pinned samples that observe lines but do not choose options.
public abstract class CallbackPresenter : DialoguePresenterBase {
    public virtual void DialogueStarted() {}
    public virtual void DialogueComplete() {}
    public virtual void RunLine(LocalizedLine line,Action done) {done();}
    public virtual void RunOptions(DialogueOption[] options,Action<int> selected) {}
    public virtual void DismissLine(Action done){done();}
    public virtual void InterruptLine(LocalizedLine line,Action done){done();}
    public override YarnTask OnDialogueStartedAsync(CancellationToken ct){DialogueStarted();return YarnTask.CompletedTask;}
    public override YarnTask OnDialogueCompleteAsync(CancellationToken ct){DialogueComplete();return YarnTask.CompletedTask;}
    public override async YarnTask RunLineAsync(LocalizedLine line,LineCancellationToken token){
        var signal=new YarnTaskCompletionSource();
        using(token.NextContentToken.Register(()=>InterruptLine(line,()=>signal.TrySetResult()))){
            RunLine(line,()=>signal.TrySetResult());await signal.Task;
        }
        var dismissed=new YarnTaskCompletionSource();
        DismissLine(()=>dismissed.TrySetResult());await dismissed.Task;
    }
    public override YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] options,LineCancellationToken token){
        RunOptions(options,_=>{});return YarnTask<DialogueOption>.FromResult(null);
    }
}
