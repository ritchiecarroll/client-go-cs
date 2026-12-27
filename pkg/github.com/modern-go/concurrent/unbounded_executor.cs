namespace go.github.com.modern_go;

using context = context_package;
using fmt = fmt_package;
using runtime = runtime_package;
using debug = go.runtime.debug_package;
using sync = sync_package;
using time = time_package;
using reflect = reflect_package;
using System.Runtime.CompilerServices;
using go.runtime;

partial class concurrent_package {

[GoLazy] partial class lazyᴛHandlePanic { public static readonly ж<Action<any, @string>> ᏑHandlePanic = new StaticBox<Action<any, @string>>([MethodImpl(MethodImplOptions.NoInlining), GoFunc("init.func1")] (any recovered, @string funcName) => {
    var evalᴛ1 = fmt.Sprintf("%s panic: %v"u8, funcName, recovered);
    ErrorLogger.Println(evalᴛ1);
    var evalᴛ2 = debug.Stack();
    ErrorLogger.Println((@string)evalᴛ2);
}); }
public static ref Action<any, @string> HandlePanic => ref ((StaticBox<Action<any, @string>>)ᏑHandlePanic).ValueSlot;

partial struct UnboundedExecutor {
    internal context.Context ctx;
    internal context.CancelFunc cancel;
    internal ж<sync.Mutex> activeGoroutinesMutex;
    internal map<@string, nint> activeGoroutines;
    public Action<any, @string> HandlePanic;
}

public static ж<UnboundedExecutor> GlobalUnboundedExecutor;
internal static void initᴛGlobalUnboundedExecutor() { GlobalUnboundedExecutor = NewUnboundedExecutor(); }

public static ж<UnboundedExecutor> NewUnboundedExecutor() {
    var (ctx, cancel) = context.WithCancel(context.TODO());
    return Ꮡ(new UnboundedExecutor(
        ctx: ctx,
        cancel: cancel,
        activeGoroutinesMutex: Ꮡ(new sync.Mutex()),
        activeGoroutines: new map<@string, nint>{}
    ));
}

internal static partial void Go⁔(/*this*/ ж<UnboundedExecutor> Ꮡexecutor, Action<context.Context> handler) { GoFrame ᒐ = default; try {
    ref var executor = ref Ꮡexecutor.DerefOrNull();

    var pc = reflect.ValueOf((handler).OrTypedNilFunc()).Pointer();
    var f = runtime.FuncForPC(pc);
    @string funcName = f.Name();
    var (@file, line) = f.FileLine(pc);
    executor.activeGoroutinesMutex.Lock();
    defer(Ꮡexecutor.Value.activeGoroutinesMutex.Unlock, ref ᒐ);
    @string startFrom = fmt.Sprintf("%s:%d"u8, @file, line);
    executor.activeGoroutines[startFrom] += 1;
    goǃ([GoFunc("(*UnboundedExecutor).Go.func1")] () => { GoFrame ᒐ = default; try {
        defer([GoFunc("(*UnboundedExecutor).Go.func1.1")] () => {
            var recovered = recover();
            if (recovered != nil) {
                if (Ꮡexecutor.Value.HandlePanic == nil) {
                    HandlePanic(recovered, funcName);
                } else {
                    Ꮡexecutor.Value.HandlePanic(recovered, funcName);
                }
            }
            Ꮡexecutor.Value.activeGoroutinesMutex.Lock();
            Ꮡexecutor.Value.activeGoroutines[startFrom] -= 1;
            Ꮡexecutor.Value.activeGoroutinesMutex.Unlock();
        }, ref ᒐ);
        handler(Ꮡexecutor.Value.ctx);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

internal static partial void Stop⁔(/*this*/ ref UnboundedExecutor executor) {
    executor.cancel();
}

internal static void StopAndWaitForever⁔(/*this*/ ж<UnboundedExecutor> Ꮡexecutor) {
    Ꮡexecutor.StopAndWait(context.Background());
}

internal static void StopAndWait⁔(/*this*/ ж<UnboundedExecutor> Ꮡexecutor, context.Context ctx) {
    ref var executor = ref Ꮡexecutor.DerefOrNull();

    executor.cancel();
    for (;;) {
        var oneHundredMilliseconds = time.NewTimer(time.Millisecond * 100);
        var selᴛ1 = oneHundredMilliseconds.C;
        var selᴛ2 = ctx.Done();
        switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(selᴛ2, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            if (Ꮡexecutor.checkNoActiveGoroutines()) {
                return;
            }
            break;
        }
        case 1 when selᴛ2.ꟷᐳ(out _): {
            return;
        }}
    }
}

internal static bool checkNoActiveGoroutines⁔(/*this*/ ж<UnboundedExecutor> Ꮡexecutor) { GoFrame ᒐ = default; try {
    ref var executor = ref Ꮡexecutor.DerefOrNull();

    executor.activeGoroutinesMutex.Lock();
    defer(Ꮡexecutor.Value.activeGoroutinesMutex.Unlock, ref ᒐ);
    foreach (var (startFrom, count) in executor.activeGoroutines) {
        if (count > 0) {
            InfoLogger.Println("UnboundedExecutor is still waiting goroutines to quit",
                "startFrom", startFrom,
                "count", count);
            return false;
        }
    }
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end concurrent_package
