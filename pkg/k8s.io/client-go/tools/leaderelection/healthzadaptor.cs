/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using http = net.http_package;
using sync = sync_package;
using time = time_package;
using net;

partial class leaderelection_package {

partial struct HealthzAdaptor {
    internal sync.Mutex pointerLock;
    internal ж<LeaderElector> le;
    internal time.Duration timeout;
}

internal static @string Name⁔(/*this*/ ref HealthzAdaptor l) {
    return "leaderElection";
}

internal static error Check⁔(/*this*/ ж<HealthzAdaptor> Ꮡl, ж<http.Request> req) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var l = ref Ꮡl.DerefOrNull();

    l.pointerLock.Lock();
    /* defer l.pointerLock.Unlock() */ ᒐd1 = true;
    if (l.le == nil) {
        return default;
    }
    return l.le.Check(l.timeout);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡl.DerefOrNull().pointerLock.Unlock(); ᒐ.Run(); } }

internal static void SetLeaderElection⁔(/*this*/ ж<HealthzAdaptor> Ꮡl, ж<LeaderElector> Ꮡle) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var l = ref Ꮡl.DerefOrNull();
    ref var le = ref Ꮡle.DerefOrNull();

    l.pointerLock.Lock();
    /* defer l.pointerLock.Unlock() */ ᒐd1 = true;
    l.le = Ꮡle;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡl.DerefOrNull().pointerLock.Unlock(); ᒐ.Run(); } }

public static ж<HealthzAdaptor> NewLeaderHealthzAdaptor(time.Duration timeout) {
    var result = Ꮡ(new HealthzAdaptor(
        timeout: timeout
    ));
    return result;
}

} // end leaderelection_package
