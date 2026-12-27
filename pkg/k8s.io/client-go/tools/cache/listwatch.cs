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

using context = context_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using watchlist = global::go.k8s.io.client_go.util.watchlist_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.util;
using rest = global::go.k8s.io.client_go.rest_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class cache_package {

partial interface Lister {
    (runtime.Object, error) List(metav1.ListOptions options);
}

partial interface ListerWithContext {
    (runtime.Object, error) ListWithContext(context.Context ctx, metav1.ListOptions options);
}

public static ListerWithContext ToListerWithContext(Lister l) {
    var (lΔ1, ok) = l._<ListerWithContext>(ᐧ); if (ok) {
        return lΔ1;
    }
    return new listerWrapper(
        parent: l
    );
}

partial struct listerWrapper {
    internal Lister parent;
}

internal static partial (runtime.Object, error) ListWithContext⁔(/*this*/ listerWrapper l, context.Context ctx, metav1.ListOptions options) {
    return l.parent.List(options);
}

partial interface Watcher {
    (watch.Interface, error) Watch(metav1.ListOptions options);
}

partial interface WatcherWithContext {
    (watch.Interface, error) WatchWithContext(context.Context ctx, metav1.ListOptions options);
}

public static WatcherWithContext ToWatcherWithContext(Watcher w) {
    var (wΔ1, ok) = w._<WatcherWithContext>(ᐧ); if (ok) {
        return wΔ1;
    }
    return new watcherWrapper(
        parent: w
    );
}

partial struct watcherWrapper {
    internal Watcher parent;
}

internal static partial (watch.Interface, error) WatchWithContext⁔(/*this*/ watcherWrapper l, context.Context ctx, metav1.ListOptions options) {
    return l.parent.Watch(options);
}

partial interface ListerWatcher :
    Lister,
    Watcher
{
}

partial interface ListerWatcherWithContext :
    ListerWithContext,
    WatcherWithContext
{
}

public static ListerWatcherWithContext ToListerWatcherWithContext(ListerWatcher lw) {
    var (lwΔ1, ok) = lw._<ListerWatcherWithContext>(ᐧ); if (ok) {
        return lwΔ1;
    }
    return new listerWatcherWrapper(
        ListerWithContext: ToListerWithContext(lw),
        WatcherWithContext: ToWatcherWithContext(lw)
    );
}

partial struct listerWatcherWrapper {
    /*embed*/ public ListerWithContext ListerWithContext;
    /*embed*/ public WatcherWithContext WatcherWithContext;
}
partial struct listWatcherWithWatchListSemanticsWrapper {
    /*embed*/ public ж<ListWatch> ListWatch;
    internal bool unsupportedWatchListSemantics;
}

internal static bool IsWatchListSemanticsUnSupported⁔(/*this*/ ref listWatcherWithWatchListSemanticsWrapper lw) {
    return lw.unsupportedWatchListSemantics;
}

public static ListerWatcher ToListWatcherWithWatchListSemantics(ж<ListWatch> lw, any client) {
    return new listWatcherWithWatchListSemanticsWrapperжListerWatcher(Ꮡ(new listWatcherWithWatchListSemanticsWrapper(
        lw,
        watchlist.DoesClientNotSupportWatchListSemantics(client)
    )));
}

public delegate (runtime.Object, error) ListFunc(metav1.ListOptions options);

public delegate (runtime.Object, error) ListWithContextFunc(context.Context ctx, metav1.ListOptions options);

public delegate (watch.Interface, error) WatchFunc(metav1.ListOptions options);

public delegate (watch.Interface, error) WatchFuncWithContext(context.Context ctx, metav1.ListOptions options);

partial struct ListWatch {
    public ListFunc ListFunc;
    public WatchFunc WatchFunc;
    public ListWithContextFunc ListWithContextFunc;
    public WatchFuncWithContext WatchFuncWithContext;
    public bool DisableChunking;
}

internal static ListerWatcher _ᴛ10ʗ = new ListWatchжListerWatcher(Ꮡ(new ListWatch()));
internal static ListerWatcherWithContext _ᴛ11ʗ = new ListWatchжListerWatcherWithContext(Ꮡ(new ListWatch()));

partial interface Getter {
    ж<restclient.Request> Get();
}

public static ж<ListWatch> NewListWatchFromClient(Getter c, @string resource, @string @namespace, fields.Selector fieldSelector) {
    var optionsModifier = [GoFunc("NewListWatchFromClient.func1")] (ж<metav1.ListOptions> options) => {
        options.FieldSelector = fieldSelector.String();
    };
    return NewFilteredListWatchFromClient(c, resource, @namespace, optionsModifier);
}

public static ж<ListWatch> NewFilteredListWatchFromClient(Getter c, @string resource, @string @namespace, Action<ж<metav1.ListOptions>> optionsModifier) {
    var listFunc = [GoFunc("NewFilteredListWatchFromClient.func1")] (metav1.ListOptions optionsʗp) => {
        ref var options = ref heap(optionsʗp, out var Ꮡoptions);
        optionsModifier(Ꮡoptions);
        return c.Get().Namespace(@namespace).Resource(resource).VersionedParams(new metav1.ListOptionsжObject(Ꮡoptions), metav1.ParameterCodec).Do(context.Background()).Get();
    };
    var watchFunc = [GoFunc("NewFilteredListWatchFromClient.func2")] (metav1.ListOptions optionsʗp) => {
        ref var options = ref heap(optionsʗp, out var Ꮡoptions);
        options.Watch = true;
        optionsModifier(Ꮡoptions);
        return c.Get().Namespace(@namespace).Resource(resource).VersionedParams(new metav1.ListOptionsжObject(Ꮡoptions), metav1.ParameterCodec).Watch(context.Background());
    };
    var listFuncWithContext = [GoFunc("NewFilteredListWatchFromClient.func3")] (context.Context ctx, metav1.ListOptions optionsʗp) => {
        ref var options = ref heap(optionsʗp, out var Ꮡoptions);
        optionsModifier(Ꮡoptions);
        return c.Get().Namespace(@namespace).Resource(resource).VersionedParams(new metav1.ListOptionsжObject(Ꮡoptions), metav1.ParameterCodec).Do(ctx).Get();
    };
    var watchFuncWithContext = [GoFunc("NewFilteredListWatchFromClient.func4")] (context.Context ctx, metav1.ListOptions optionsʗp) => {
        ref var options = ref heap(optionsʗp, out var Ꮡoptions);
        options.Watch = true;
        optionsModifier(Ꮡoptions);
        return c.Get().Namespace(@namespace).Resource(resource).VersionedParams(new metav1.ListOptionsжObject(Ꮡoptions), metav1.ParameterCodec).Watch(ctx);
    };
    return Ꮡ(new ListWatch(
        ListFunc: (listFunc is {} fnᴛ1 ? new ListFunc(fnᴛ1) : null),
        WatchFunc: (watchFunc is {} fnᴛ2 ? new WatchFunc(fnᴛ2) : null),
        ListWithContextFunc: (listFuncWithContext is {} fnᴛ3 ? new ListWithContextFunc(fnᴛ3) : null),
        WatchFuncWithContext: (watchFuncWithContext is {} fnᴛ4 ? new WatchFuncWithContext(fnᴛ4) : null)
    ));
}

internal static partial (runtime.Object, error) List⁔(/*this*/ ref ListWatch lw, metav1.ListOptions options) {
    if (lw.ListFunc != nil) {
        return lw.ListFunc(options);
    }
    return lw.ListWithContextFunc(context.Background(), options);
}

internal static partial (runtime.Object, error) ListWithContext⁔(/*this*/ ref ListWatch lw, context.Context ctx, metav1.ListOptions options) {
    if (lw.ListWithContextFunc != nil) {
        return lw.ListWithContextFunc(ctx, options);
    }
    return lw.ListFunc(options);
}

internal static partial (watch.Interface, error) Watch⁔(/*this*/ ref ListWatch lw, metav1.ListOptions options) {
    if (lw.WatchFunc != nil) {
        return lw.WatchFunc(options);
    }
    return lw.WatchFuncWithContext(context.Background(), options);
}

internal static partial (watch.Interface, error) WatchWithContext⁔(/*this*/ ref ListWatch lw, context.Context ctx, metav1.ListOptions options) {
    if (lw.WatchFuncWithContext != nil) {
        return lw.WatchFuncWithContext(ctx, options);
    }
    return lw.WatchFunc(options);
}

} // end cache_package
