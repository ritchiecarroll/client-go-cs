/*
Copyright 2020 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util.managedfields;

using sync = sync_package;
using time = time_package;

partial class internal_package {

partial struct AtMostEvery {
    internal time.Duration delay;
    internal time.Time lastCall;
    internal sync.Mutex mutex;
}

public static ж<AtMostEvery> NewAtMostEvery(time.Duration delay) {
    return Ꮡ(new AtMostEvery(
        delay: delay
    ));
}

internal static bool updateLastCall⁔(/*this*/ ж<AtMostEvery> Ꮡs) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.mutex.Lock();
    /* defer s.mutex.Unlock() */ ᒐd1 = true;
    if (time.Since(s.lastCall) < s.delay) {
        return false;
    }
    s.lastCall = time.Now();
    return true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡs.DerefOrNull().mutex.Unlock(); ᒐ.Run(); } }

internal static partial bool Do⁔(/*this*/ ж<AtMostEvery> Ꮡs, Action fn) {
    if (!Ꮡs.updateLastCall()) {
        return false;
    }
    fn();
    return true;
}

} // end internal_package
