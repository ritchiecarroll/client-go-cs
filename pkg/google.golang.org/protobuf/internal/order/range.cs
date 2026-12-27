// Copyright 2020 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

global using VisitField = System.Func<go.google.golang.org.protobuf.reflect.protoreflect_package.FieldDescriptor, go.google.golang.org.protobuf.reflect.protoreflect_package.Value, bool>;
global using VisitEntry = System.Func<go.google.golang.org.protobuf.reflect.protoreflect_package.MapKey, go.google.golang.org.protobuf.reflect.protoreflect_package.Value, bool>;

namespace go.google.golang.org.protobuf.@internal;

using sort = sort_package;
using sync = sync_package;
using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using go.google.golang.org.protobuf.reflect;

partial class order_package {

partial struct messageField {
    internal protoreflect.FieldDescriptor fd;
    internal protoreflect.Value v;
}

internal static readonly ж<sync.Pool> ᏑmessageFieldPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func5")] () => @new<slice<messageField>>()
));
internal static ref sync.Pool messageFieldPool => ref ((StaticBox<sync.Pool>)ᏑmessageFieldPool).ValueSlot;

partial interface FieldRanger {
    void Range(VisitField _);
}

public static void RangeFields(FieldRanger fs, FieldOrder less, VisitField fn) { GoFrame ᒐ = default; try {
    if (less == nil) {
        fs.Range(fn);
        return;
    }

    var p = ᏑmessageFieldPool.Get()._<ж<slice<messageField>>>();
    ref var fields = ref heap<slice<messageField>>((p.ValueSlot)[..0], out var Ꮡfields);
    var pʗ1 = p;
    defer([GoFunc("RangeFields.func1")] () => {
        if (cap(Ꮡfields.ValueSlot) < 1024) {
            pʗ1.ValueSlot = Ꮡfields.ValueSlot;
            ᏑmessageFieldPool.Put(pʗ1.OrTypedNil());
        }
    }, ref ᒐ);

    fs.Range([GoFunc("RangeFields.func2")] (protoreflect.FieldDescriptor fd, protoreflect.Value v) => {
        Ꮡfields.ValueSlot = append(Ꮡfields.ValueSlot, new messageField(fd, v));
        return true;
    });
    sort.Slice(fields, [GoFunc("RangeFields.func3")] (nint i, nint j) => less(Ꮡfields.ValueSlot[i].fd, Ꮡfields.ValueSlot[j].fd));

    foreach (var (_, f) in range(fields)) {
        if (!fn(f.fd, f.v)) {
            return;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

partial struct mapEntry {
    internal protoreflect.MapKey k;
    internal protoreflect.Value v;
}

internal static readonly ж<sync.Pool> ᏑmapEntryPool = new StaticBox<sync.Pool>(new sync.Pool(
    New: [GoFunc("init.func6")] () => @new<slice<mapEntry>>()
));
internal static ref sync.Pool mapEntryPool => ref ((StaticBox<sync.Pool>)ᏑmapEntryPool).ValueSlot;

partial interface EntryRanger {
    void Range(VisitEntry _);
}

public static void RangeEntries(EntryRanger es, KeyOrder less, VisitEntry fn) { GoFrame ᒐ = default; try {
    if (less == nil) {
        es.Range(fn);
        return;
    }

    var p = ᏑmapEntryPool.Get()._<ж<slice<mapEntry>>>();
    ref var entries = ref heap<slice<mapEntry>>((p.ValueSlot)[..0], out var Ꮡentries);
    var pʗ1 = p;
    defer([GoFunc("RangeEntries.func1")] () => {
        if (cap(Ꮡentries.ValueSlot) < 1024) {
            pʗ1.ValueSlot = Ꮡentries.ValueSlot;
            ᏑmapEntryPool.Put(pʗ1.OrTypedNil());
        }
    }, ref ᒐ);

    es.Range([GoFunc("RangeEntries.func2")] (protoreflect.MapKey k, protoreflect.Value v) => {
        Ꮡentries.ValueSlot = append(Ꮡentries.ValueSlot, new mapEntry(k, v));
        return true;
    });
    sort.Slice(entries, [GoFunc("RangeEntries.func3")] (nint i, nint j) => less(Ꮡentries.ValueSlot[i].k, Ꮡentries.ValueSlot[j].k));

    foreach (var (_, e) in range(entries)) {
        if (!fn(e.k, e.v)) {
            return;
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

} // end order_package
