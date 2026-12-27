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

namespace go.k8s.io.client_go.tools;

using context = context_package;
using fmt = fmt_package;
using errors = global::go.k8s.io.apimachinery.pkg.api.errors_package;
using meta = global::go.k8s.io.apimachinery.pkg.api.meta_package;
using metainternalversion = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using utilruntime = global::go.k8s.io.apimachinery.pkg.util.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using internalversion = global::go.k8s.io.apimachinery.pkg.apis.meta.internalversion_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class pager_package {

internal static UntypedInt defaultPageSize => 500;
internal static UntypedInt defaultPageBufferSize => 10;

public delegate (runtime.Object, error) ListPageFunc(context.Context ctx, metav1.ListOptions opts);

public static ListPageFunc SimplePageFunc(Func<metav1.ListOptions, (runtime.Object, error)> fn) {
    return [GoFunc("SimplePageFunc.func1")] (context.Context ctx, metav1.ListOptions opts) => fn(opts);
}

partial struct ListPager {
    public int64 PageSize;
    public ListPageFunc PageFn;
    public bool FullListIfExpired;
    public int32 PageBufferSize;
}

public static ж<ListPager> New(ListPageFunc fn) {
    return Ꮡ(new ListPager(
        PageSize: defaultPageSize,
        PageFn: fn,
        FullListIfExpired: true,
        PageBufferSize: defaultPageBufferSize
    ));
}

internal static (runtime.Object, bool, error) List⁔(/*this*/ ref ListPager p, context.Context ctx, metav1.ListOptions options) {
    return p.list(ctx, options, false);
}

internal static (runtime.Object, bool, error) ListWithAlloc⁔(/*this*/ ref ListPager p, context.Context ctx, metav1.ListOptions options) {
    return p.list(ctx, options, true);
}

internal static (runtime.Object, bool, error) list⁔(/*this*/ ref ListPager p, context.Context ctx, metav1.ListOptions options, bool allocNew) {
    if (options.Limit == 0) {
        options.Limit = p.PageSize;
    }
    @string requestedResourceVersion = options.ResourceVersion;
    metav1.ResourceVersionMatch requestedResourceVersionMatch = options.ResourceVersionMatch;
    ref var list = ref heap<ж<metainternalversion.List>>(out var Ꮡlist);
    var paginatedResult = false;

    for (;;) {
        var selᴛ1 = ctx.Done();
        switch (builtin.trySelect(ᐸꟷ(selᴛ1, ꓸꓸꓸ))) {
        case 0 when selᴛ1.ꟷᐳ(out _): {
            return (default, paginatedResult, ctx.Err());
        }
        default: {
            break;
        }}

        var (obj, err) = p.PageFn(ctx, options);
        if (err != nil) {
            if (!errors.IsResourceExpired(err) || !p.FullListIfExpired || options.Continue == ""u8) {
                return (default, paginatedResult, err);
            }
            options.Limit = 0;
            options.Continue = "";
            options.ResourceVersion = requestedResourceVersion;
            options.ResourceVersionMatch = requestedResourceVersionMatch;
            var (result, errΔ1) = p.PageFn(ctx, options);
            return (result, paginatedResult, errΔ1);
        }
        (var m, err) = meta.ListAccessor(obj);
        if (err != nil) {
            return (default, paginatedResult, fmt.Errorf("returned object must be a list: %v"u8, err));
        }

        if (len(m.GetContinue()) == 0 && list == nil) {
            return (obj, paginatedResult, default);
        }

        if (list == nil) {
            list = Ꮡ(new metainternalversion.List(Items: new slice<runtime.Object>(0, (nint)(options.Limit + 1))));
            var evalᴛ1 = m.GetResourceVersion();
            list.ResourceVersion = evalᴛ1;
            var evalᴛ2 = m.GetSelfLink();
            list.SelfLink = evalᴛ2;
        }
        var eachListItemFunc = meta.EachListItem;
        if (allocNew) {
            eachListItemFunc = meta.EachListItemWithAlloc;
        }
        {
            var errΔ2 = eachListItemFunc(obj, [GoFunc("(*ListPager).list.func1")] (runtime.Object objΔ1) => {
                Ꮡlist.ValueSlot.Items = append(Ꮡlist.ValueSlot.Items, objΔ1);
                return default;
            }); if (errΔ2 != nil) {
                return (default, paginatedResult, errΔ2);
            }
        }

        if (len(m.GetContinue()) == 0) {
            return (new metainternalversion.ListжObject(list), paginatedResult, default);
        }

        options.Continue = m.GetContinue();
        options.ResourceVersion = "";
        options.ResourceVersionMatch = ""u8;
        paginatedResult = true;
    }
}

internal static error EachListItem⁔(/*this*/ ж<ListPager> Ꮡp, context.Context ctx, metav1.ListOptions options, Func<runtime.Object, error> fn) {
    return Ꮡp.eachListChunkBuffered(ctx, options, [GoFunc("(*ListPager).EachListItem.func1")] (runtime.Object obj) => meta.EachListItem(obj, fn));
}

internal static error EachListItemWithAlloc⁔(/*this*/ ж<ListPager> Ꮡp, context.Context ctx, metav1.ListOptions options, Func<runtime.Object, error> fn) {
    return Ꮡp.eachListChunkBuffered(ctx, options, [GoFunc("(*ListPager).EachListItemWithAlloc.func1")] (runtime.Object obj) => meta.EachListItemWithAlloc(obj, fn));
}

internal static partial error eachListChunkBuffered⁔(/*this*/ ж<ListPager> Ꮡp, context.Context ctx, metav1.ListOptions options, Func<runtime.Object, error> fn) { GoFrame ᒐ = default; try {
    ref var p = ref Ꮡp.DerefOrNull();

    if (p.PageBufferSize < 0) {
        return fmt.Errorf("ListPager.PageBufferSize must be >= 0, got %d"u8, p.PageBufferSize);
    }

    (ctx, var cancel) = context.WithCancel(ctx);
    var cancelʗ1 = cancel;
    defer(() => cancelʗ1(), ref ᒐ);

    var chunkC = new channel<runtime.Object>(p.PageBufferSize);
    var bgResultC = new channel<error>(1);
    var bgResultCʗ1 = bgResultC;
    var chunkCʗ1 = chunkC;
    var ctxʗ1 = ctx;
    var optionsʗ1 = options;
    goǃ([GoFunc("(*ListPager).eachListChunkBuffered.func1")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => utilruntime.HandleCrashWithContext(ᴛ1), ctxʗ1, ref ᒐ);

        ref var err = ref heap<error>(out var Ꮡerr);
        var bgResultCʗ2 = bgResultCʗ1;
        var chunkCʗ2 = chunkCʗ1;
        defer([GoFunc("(*ListPager).eachListChunkBuffered.func1.1")] () => {
            close(chunkCʗ2);
            bgResultCʗ2.ᐸꟷ(Ꮡerr.ValueSlot);
        }, ref ᒐ);
        var chunkCʗ3 = chunkCʗ1;
        var ctxʗ2 = ctxʗ1;
        Ꮡerr.ValueSlot = Ꮡp.Value.eachListChunk(ctxʗ1, optionsʗ1, [GoFunc("(*ListPager).eachListChunkBuffered.func1.2")] error (runtime.Object chunk) => {
            var chunkCᴛ1 = chunkCʗ3.ᐸꟷ(chunk, ꓸꓸꓸ);
            var selᴛ3 = ctxʗ2.Done();
            switch (select(chunkCᴛ1, ᐸꟷ(selᴛ3, ꓸꓸꓸ))) {
            case 0: {
                break;
            }
            case 1 when selᴛ3.ꟷᐳ(out _): {
                return ctxʗ2.Err();
            }}
            return default;
        });
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    foreach (var o in chunkC) {
        var selᴛ4 = ctx.Done();
        switch (builtin.trySelect(ᐸꟷ(selᴛ4, ꓸꓸꓸ))) {
        case 0 when selᴛ4.ꟷᐳ(out _): {
            return ctx.Err();
        }
        default: {
            break;
        }}
        var err = fn(o);
        if (err != nil) {
            return err;
        }
    }
    return ᐸꟷ(bgResultC);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static error eachListChunk⁔(/*this*/ ref ListPager p, context.Context ctx, metav1.ListOptions options, Func<runtime.Object, error> fn) {
    if (options.Limit == 0) {
        options.Limit = p.PageSize;
    }
    for (;;) {
        var selᴛ5 = ctx.Done();
        switch (builtin.trySelect(ᐸꟷ(selᴛ5, ꓸꓸꓸ))) {
        case 0 when selᴛ5.ꟷᐳ(out _): {
            return ctx.Err();
        }
        default: {
            break;
        }}

        var (obj, err) = p.PageFn(ctx, options);
        if (err != nil) {
            return err;
        }
        (var m, err) = meta.ListAccessor(obj);
        if (err != nil) {
            return fmt.Errorf("returned object must be a list: %v"u8, err);
        }
        var errΔ1 = fn(obj); if (errΔ1 != nil) {
            return errΔ1;
        }
        if (len(m.GetContinue()) == 0) {
            return default;
        }
        options.Continue = m.GetContinue();
    }
}

} // end pager_package
