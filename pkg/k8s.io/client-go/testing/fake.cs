/*
Copyright 2016 The Kubernetes Authors.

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

namespace go.k8s.io.client_go;

using fmt = fmt_package;
using sync = sync_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using global::go.k8s.io.apimachinery.pkg;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using Δrest = global::go.k8s.io.client_go.rest_package;

partial class testing_package {

partial struct Fake {
    /*embed*/ public sync_package.RWMutex RWMutex;
    internal slice<Action> actions;
    public slice<Reactor> ReactionChain;
    public slice<WatchReactor> WatchReactionChain;
    public slice<ProxyReactor> ProxyReactionChain;
    public slice<ж<metav1.APIResourceList>> Resources;
}

partial interface Reactor {
    bool Handles(Action action);
    (bool handled, runtime.Object ret, error err) React(Action action);
}

partial interface WatchReactor {
    bool Handles(Action action);
    (bool handled, watch.Interface ret, error err) React(Action action);
}

partial interface ProxyReactor {
    bool Handles(Action action);
    (bool handled, restclient.ResponseWrapper ret, error err) React(Action action);
}

public delegate (bool handled, runtime.Object ret, error err) ReactionFunc(Action action);

public delegate (bool handled, watch.Interface ret, error err) WatchReactionFunc(Action action);

public delegate (bool handled, restclient.ResponseWrapper ret, error err) ProxyReactionFunc(Action action);

internal static void AddReactor⁔(/*this*/ ref Fake c, @string verb, @string resource, ReactionFunc reaction) {
    c.ReactionChain = append(c.ReactionChain, (Reactor)(new SimpleReactorжReactor(Ꮡ(new SimpleReactor(verb, resource, reaction)))));
}

internal static void PrependReactor⁔(/*this*/ ref Fake c, @string verb, @string resource, ReactionFunc reaction) {
    c.ReactionChain = appendꓸꓸꓸ(slice<Reactor>([new SimpleReactorжReactor(Ꮡ(new SimpleReactor(verb, resource, reaction)))]), c.ReactionChain);
}

internal static void AddWatchReactor⁔(/*this*/ ж<Fake> Ꮡc, @string resource, WatchReactionFunc reaction) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.of(Fake.ᏑRWMutex).Lock();
    /* defer c.Unlock() */ ᒐd1 = true;
    c.WatchReactionChain = append(c.WatchReactionChain, (WatchReactor)(new SimpleWatchReactorжWatchReactor(Ꮡ(new SimpleWatchReactor(resource, reaction)))));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.of(Fake.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void PrependWatchReactor⁔(/*this*/ ж<Fake> Ꮡc, @string resource, WatchReactionFunc reaction) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.of(Fake.ᏑRWMutex).Lock();
    /* defer c.Unlock() */ ᒐd1 = true;
    c.WatchReactionChain = appendꓸꓸꓸ(slice<WatchReactor>([new SimpleWatchReactorжWatchReactor(Ꮡ(new SimpleWatchReactor(resource, reaction)))]), c.WatchReactionChain);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.of(Fake.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void AddProxyReactor⁔(/*this*/ ref Fake c, @string resource, ProxyReactionFunc reaction) {
    c.ProxyReactionChain = append(c.ProxyReactionChain, (ProxyReactor)(new SimpleProxyReactorжProxyReactor(Ꮡ(new SimpleProxyReactor(resource, reaction)))));
}

internal static void PrependProxyReactor⁔(/*this*/ ref Fake c, @string resource, ProxyReactionFunc reaction) {
    c.ProxyReactionChain = appendꓸꓸꓸ(slice<ProxyReactor>([new SimpleProxyReactorжProxyReactor(Ꮡ(new SimpleProxyReactor(resource, reaction)))]), c.ProxyReactionChain);
}

internal static (runtime.Object, error) Invokes⁔(/*this*/ ж<Fake> Ꮡc, Action action, runtime.Object defaultReturnObj) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.of(Fake.ᏑRWMutex).Lock();
    /* defer c.Unlock() */ ᒐd1 = true;

    var actionCopy = action.DeepCopy();
    var evalᴛ1 = action.DeepCopy();
    c.actions = append(c.actions, evalᴛ1);
    foreach (var (_, reactor) in range(c.ReactionChain)) {
        if (!reactor.Handles(actionCopy)) {
            continue;
        }

        var (handled, ret, err) = reactor.React(actionCopy);
        if (!handled) {
            continue;
        }

        return (ret, err);
    }

    return (defaultReturnObj, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.of(Fake.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static (watch.Interface, error) InvokesWatch⁔(/*this*/ ж<Fake> Ꮡc, Action action) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.of(Fake.ᏑRWMutex).Lock();
    /* defer c.Unlock() */ ᒐd1 = true;

    var actionCopy = action.DeepCopy();
    var evalᴛ1 = action.DeepCopy();
    c.actions = append(c.actions, evalᴛ1);
    foreach (var (_, reactor) in range(c.WatchReactionChain)) {
        if (!reactor.Handles(actionCopy)) {
            continue;
        }

        var (handled, ret, err) = reactor.React(actionCopy);
        if (!handled) {
            continue;
        }

        return (ret, err);
    }

    return (default, fmt.Errorf("unhandled watch: %#v"u8, action));
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.of(Fake.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static restclient.ResponseWrapper InvokesProxy⁔(/*this*/ ж<Fake> Ꮡc, Action action) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.of(Fake.ᏑRWMutex).Lock();
    /* defer c.Unlock() */ ᒐd1 = true;

    var actionCopy = action.DeepCopy();
    var evalᴛ1 = action.DeepCopy();
    c.actions = append(c.actions, evalᴛ1);
    foreach (var (_, reactor) in range(c.ProxyReactionChain)) {
        if (!reactor.Handles(actionCopy)) {
            continue;
        }

        var (handled, ret, err) = reactor.React(actionCopy);
        if (!handled || err != nil) {
            continue;
        }

        return ret;
    }

    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.of(Fake.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void ClearActions⁔(/*this*/ ж<Fake> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.of(Fake.ᏑRWMutex).Lock();
    /* defer c.Unlock() */ ᒐd1 = true;

    c.actions = new slice<Action>(0);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡc.of(Fake.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static slice<Action> Actions⁔(/*this*/ ж<Fake> Ꮡc) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    Ꮡc.of(Fake.ᏑRWMutex).RLock();
    /* defer c.RUnlock() */ ᒐd1 = true;
    var fa = new slice<Action>(len(c.actions));
    copy(fa, c.actions);
    return fa;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.of(Fake.ᏑRWMutex).RUnlock(); ᒐ.Run(); } }

} // end testing_package
