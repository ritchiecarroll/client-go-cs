/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class fieldpath_package {

public static ж<Set> SetFromValue(value.Value v) {
    var s = NewSet();

        var sʗ1 = s;
    ref var w = ref heap<objectWalker>(new objectWalker(
        path: new Path(new PathElement[]{}.slice()),
        value: v,
        allocator: value.NewFreelistAllocator(),
        @do: [GoFunc("SetFromValue.func1")] (Path p) => {
            sʗ1.Insert(p);
        }
    ), out var Ꮡw);

    Ꮡw.walk();
    return s;
}

partial struct objectWalker {
    internal Path path;
    internal value.Value value;
    internal value.Allocator allocator;
    internal Action<Path> @do;
}

internal static void walk⁔(/*this*/ ж<objectWalker> Ꮡw) { GoFrame ᒐ = default; try {
    ref var w = ref Ꮡw.DerefOrNull();

    switch (ᐧ) {
    case {} when w.value.IsNull(): {
        break;
    }
    case {} when w.value.IsFloat(): {
        break;
    }
    case {} when w.value.IsInt(): {
        break;
    }
    case {} when w.value.IsString(): {
        break;
    }
    case {} when w.value.IsBool(): {
        break;
    }
    case {} when w.value.IsList(): {
        var l = w.value.AsListUsing(w.allocator);
        defer(Ꮡw.Value.allocator.Free, l, ref ᒐ);
        var iter = l.RangeUsing(w.allocator);
        defer(Ꮡw.Value.allocator.Free, iter, ref ᒐ);
        while (iter.Next()) {
            var (i, valueΔ2) = iter.Item();
            ref var w2 = ref heap<objectWalker>(w, out var Ꮡw2);
            var evalᴛ1 = Ꮡw.GuessBestListPathElement(i, valueΔ2);
            w2.path = append(w.path, evalᴛ1);
            w2.value = valueΔ2;
            Ꮡw2.walk();
        }
        return;
    }
    case {} when w.value.IsMap(): {
        var m = w.value.AsMapUsing(w.allocator);
        defer(Ꮡw.Value.allocator.Free, m, ref ᒐ);
        m.IterateUsing(w.allocator, [GoFunc("(*objectWalker).walk.func1")] (@string kʗp, value.Value val) => {
            ref var k = ref heap(kʗp, out var Ꮡk);
            ref var w2 = ref heap<objectWalker>(Ꮡw.Value, out var Ꮡw2);
            w2.path = append(Ꮡw.Value.path, new PathElement(FieldName: Ꮡk));
            w2.value = val;
            Ꮡw2.walk();
            return true;
        });
        return;
    }}

    if (len(w.path) > 0) {
        w.@do(w.path);
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

public static readonly ж<slice<@string>> ᏑAssociativeListCandidateFieldNames = new StaticBox<slice<@string>>([
    "key",
    "id",
    "name"
]);
public static ref slice<@string> AssociativeListCandidateFieldNames => ref ((StaticBox<slice<@string>>)ᏑAssociativeListCandidateFieldNames).ValueSlot;

internal static PathElement GuessBestListPathElement⁔(/*this*/ ж<objectWalker> Ꮡw, nint indexʗp, value.Value item) { GoFrame ᒐ = default; try {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var index = ref heap(indexʗp, out var Ꮡindex);

    if (!item.IsMap()) {
        return new PathElement(Index: Ꮡindex);
    }

    var m = item.AsMapUsing(w.allocator);
    defer(Ꮡw.Value.allocator.Free, m, ref ᒐ);
    ref var keys = ref heap<value.FieldList>(out var Ꮡkeys);
    foreach (var (_, name) in range(AssociativeListCandidateFieldNames)) {
        var (f, ok) = m.Get(name);
        if (!ok) {
            continue;
        }
        if (f.IsNull() || f.IsMap() || f.IsList()) {
            continue;
        }
        keys = append(keys, new value.Field(Name: name, Value: f));
    }
    if (len(keys) > 0) {
        keys.Sort();
        return new PathElement(Key: Ꮡkeys);
    }
    return new PathElement(Index: Ꮡindex);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end fieldpath_package
