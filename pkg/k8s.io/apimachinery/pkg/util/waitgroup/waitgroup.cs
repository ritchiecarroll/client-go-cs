/*
Copyright 2017 The Kubernetes Authors.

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

using fmt = fmt_package;
using sync = sync_package;

partial class waitgroup_package {

partial struct SafeWaitGroup {
    internal sync.WaitGroup wg;
    internal sync.RWMutex mu;
    internal bool wait;
}

internal static error Add⁔(/*this*/ ж<SafeWaitGroup> Ꮡwg, nint delta) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var wg = ref Ꮡwg.DerefOrNull();

    Ꮡwg.Ꮡmu.RLock();
    /* defer wg.mu.RUnlock() */ ᒐd1 = true;
    if (wg.wait && delta > 0) {
        return fmt.Errorf("add with positive delta after Wait is forbidden"u8);
    }
    Ꮡwg.Ꮡwg.Add(delta);
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡwg.Ꮡmu.RUnlock(); ᒐ.Run(); } }

internal static void Done⁔(/*this*/ ж<SafeWaitGroup> Ꮡwg) {
    Ꮡwg.Ꮡwg.Done();
}

internal static void Wait⁔(/*this*/ ж<SafeWaitGroup> Ꮡwg) {
    ref var wg = ref Ꮡwg.DerefOrNull();

    Ꮡwg.Ꮡmu.Lock();
    wg.wait = true;
    Ꮡwg.Ꮡmu.Unlock();
    Ꮡwg.Ꮡwg.Wait();
}

} // end waitgroup_package
