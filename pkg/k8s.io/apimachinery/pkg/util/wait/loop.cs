/*
Copyright 2023 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg.util;

using context = context_package;
using time = time_package;
using runtime = go.k8s.io.apimachinery.pkg.util.runtime_package;
using go.k8s.io.apimachinery.pkg.util;

partial class wait_package {

internal static error loopConditionUntilContext(context.Context ctx, Timer t, bool immediate, bool sliding, ConditionWithContextFunc condition) { GoFrame ᒐ = default; try {
    defer(t.Stop, ref ᒐ);

    /*<-*/channel<time.Time> timeCh = /*<-*/channel<time.Time>.RecvOnly;
    var doneCh = ctx.Done();

    if (!sliding) {
        timeCh = t.C();
    }

    if (immediate) {
        {
            var (ok, err) = func([GoFunc("loopConditionUntilContext.func1")] (bool, error) () => { GoFrame ᒐ = default; try {
                defer(ᴛ1 => runtime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
                return condition(ctx);
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })(); if (err != nil || ok) {
                return err;
            }
        }
    }

    if (sliding) {
        timeCh = t.C();
    }

    for (;;) {
        var doneChᴛ1 = doneCh;
        var timeChᴛ1 = timeCh;
        switch (select(ᐸꟷ(doneChᴛ1, ꓸꓸꓸ), ᐸꟷ(timeChᴛ1, ꓸꓸꓸ))) {
        case 0 when doneChᴛ1.ꟷᐳ(out _): {
            return ctx.Err();
        }
        case 1 when timeChᴛ1.ꟷᐳ(out _): {
            break;
        }}

        {
            var err = ctx.Err(); if (err != nil) {
                return err;
            }
        }

        if (!sliding) {
            t.Next();
        }
        {
            var (ok, err) = func([GoFunc("loopConditionUntilContext.func2")] (bool, error) () => { GoFrame ᒐ = default; try {
                defer(ᴛ1 => runtime.HandleCrashWithContext(ᴛ1), ctx, ref ᒐ);
                return condition(ctx);
            } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } })(); if (err != nil || ok) {
                return err;
            }
        }
        if (sliding) {
            t.Next();
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end wait_package
