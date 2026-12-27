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

using fmt = fmt_package;
using iter = iter_package;
using slices = slices_package;
using strings = strings_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸvalueꓸField = variadic<global::go.sigs.k8s.io.structured_merge_diff.v6.value_package.Field>;

partial class fieldpath_package {

partial struct PathElement {
    public ж<@string> FieldName;
    public ж<value.FieldList> Key;
    public ж<value.Value> Value;
    public ж<nint> Index;
}

public static PathElement FieldNameElement(@string nameʗp) {
    ref var name = ref heap(nameʗp, out var Ꮡname);

    return new PathElement(FieldName: Ꮡname);
}

public static PathElement KeyElement(params ꓸꓸꓸvalueꓸField fieldsʗp) {
    var fields = fieldsʗp.slice();

    ref var l = ref heap<value.FieldList>((value.FieldList)fields, out var Ꮡl);
    return new PathElement(Key: Ꮡl);
}

public static PathElement KeyElementByFields(params ꓸꓸꓸany nameValuesʗp) {
    var nameValues = nameValuesʗp;

    return new PathElement(Key: KeyByFields(nameValues.ꓸꓸꓸ));
}

public static PathElement ValueElement(value.Value valueʗp) {
    ref var valueΔ1 = ref heap(valueʗp, out var ᏑvalueΔ1);

    return new PathElement(Value: ᏑvalueΔ1);
}

public static PathElement IndexElement(nint indexʗp) {
    ref var index = ref heap(indexʗp, out var Ꮡindex);

    return new PathElement(Index: Ꮡindex);
}

internal static bool Less⁔(/*this*/ PathElement e, PathElement rhs) {
    return e.Compare(rhs) < 0;
}

internal static nint Compare⁔(/*this*/ PathElement e, PathElement rhs) {
    if (e.FieldName != nil) {
        if (rhs.FieldName == nil) {
            return -1;
        }
        return strings.Compare(e.FieldName.Value, rhs.FieldName.Value);
    } else if (rhs.FieldName != nil) {
        return 1;
    }

    if (e.Key != nil) {
        if (rhs.Key == nil) {
            return -1;
        }
        return e.Key.Compare(rhs.Key.ValueSlot);
    } else if (rhs.Key != nil) {
        return 1;
    }

    if (e.Value != nil) {
        if (rhs.Value == nil) {
            return -1;
        }
        return value.Compare(e.Value.ValueSlot, rhs.Value.ValueSlot);
    } else if (rhs.Value != nil) {
        return 1;
    }

    if (e.Index != nil) {
        if (rhs.Index == nil) {
            return -1;
        }
        if (e.Index.Value < rhs.Index.Value) {
            return -1;
        } else if (e.Index.Value == rhs.Index.Value) {
            return 0;
        }
        return 1;
    } else if (rhs.Index != nil) {
        return 1;
    }

    return 0;
}

internal static bool ΔEquals⁔(/*this*/ PathElement e, PathElement rhs) {
    if (e.FieldName != nil) {
        if (rhs.FieldName == nil) {
            return false;
        }
        return e.FieldName.Value == rhs.FieldName.Value;
    } else if (rhs.FieldName != nil) {
        return false;
    }
    if (e.Key != nil) {
        if (rhs.Key == nil) {
            return false;
        }
        return e.Key.ΔEquals(rhs.Key.ValueSlot);
    } else if (rhs.Key != nil) {
        return false;
    }
    if (e.Value != nil) {
        if (rhs.Value == nil) {
            return false;
        }
        return value.ΔEquals(e.Value.ValueSlot, rhs.Value.ValueSlot);
    } else if (rhs.Value != nil) {
        return false;
    }
    if (e.Index != nil) {
        if (rhs.Index == nil) {
            return false;
        }
        return e.Index.Value == rhs.Index.Value;
    } else if (rhs.Index != nil) {
        return false;
    }
    return true;
}

internal static @string String⁔(/*this*/ PathElement e) {
    switch (ᐧ) {
    case {} when e.FieldName != nil: {
        return "."u8 + e.FieldName.Value;
    }
    case {} when e.Key != nil: {
        var strs = new slice<@string>(len(e.Key.ValueSlot));
        foreach (var (i, k) in range<value.Field>(e.Key.ValueSlot)) {
            strs[i] = fmt.Sprintf("%v=%v"u8, k.Name, value.ΔToString(k.Value));
        }
        return "["u8 + strings.Join(strs, ",") + "]"u8;
    }
    case {} when e.Value != nil: {
        return fmt.Sprintf("[=%v]"u8, value.ΔToString(e.Value.ValueSlot));
    }
    case {} when e.Index != nil: {
        return fmt.Sprintf("[%v]"u8, e.Index.Value);
    }
    default: {
        return "{{invalid path element}}";
    }}

}

internal static PathElement Copy⁔(/*this*/ PathElement e) {
    if (e.FieldName != nil) {
        return new PathElement(FieldName: e.FieldName);
    }
    if (e.Key != nil) {
        ref var c = ref heap<value.FieldList>(e.Key.Copy(), out var Ꮡc);
        return new PathElement(Key: Ꮡc);
    }
    if (e.Value != nil) {
        return new PathElement(Value: e.Value);
    }
    if (e.Index != nil) {
        return new PathElement(Index: e.Index);
    }
    return e;
}

public static ж<value.FieldList> KeyByFields(params ꓸꓸꓸany nameValuesʗp) {
    var nameValues = nameValuesʗp.sslice();

    if (len(nameValues) % 2 != 0) {
        throw panic("must have a value for every name");
    }
    ref var @out = ref heap<value.FieldList>(new value.FieldList(new value.Field[]{}.slice()), out var Ꮡout);
    for (nint i = 0; i < len(nameValues) - 1; i += 2) {
        var evalᴛ1 = nameValues[i]._<@string>();
        var evalᴛ2 = value.NewValueInterface(nameValues[i + 1]);
        @out = append(@out, new value.Field(Name: evalᴛ1, Value: evalᴛ2));
    }
    @out.Sort();
    return Ꮡout;
}

partial struct PathElementSet {
    internal sortedPathElements members;
}

public static PathElementSet MakePathElementSet(nint size) {
    return new PathElementSet(
        members: new sortedPathElements(0, size)
    );
}

partial struct sortedPathElements /*[]PathElement*/;

internal static nint Len⁔(/*this*/ sortedPathElements spe) { return len(spe); }
internal static bool Less⁔(/*this*/ sortedPathElements spe, nint i, nint j) { return spe[i].Less(spe[j]); }
internal static void Swap⁔(/*this*/ sortedPathElements spe, nint i, nint j) { (spe[i], spe[j]) = (spe[j], spe[i]); }

internal static PathElementSet Copy⁔(/*this*/ PathElementSet s) {
    var @out = new sortedPathElements(len(s.members));
    foreach (var i in range(len(s.members))) {
        @out[i] = s.members[i].Copy();
    }
    return new PathElementSet(members: @out);
}

internal static void Insert⁔(/*this*/ ref PathElementSet s, PathElement pe) {
    var (loc, found) = slices.BinarySearchFunc(s.members, pe, [GoFunc("(*PathElementSet).Insert.func1")] (PathElement a, PathElement b) => a.Compare(b));
    if (found) {
        return;
    }
    s.members = slices.Insert(s.members, loc, pe);
}

internal static ж<PathElementSet> Union⁔(/*this*/ ref PathElementSet s, ж<PathElementSet> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    var @out = Ꮡ(new PathElementSet());

    nint i = 0;
    nint j = 0;
    while (i < len(s.members) && j < len(s2.members)) {
        if (s.members[i].Less(s2.members[j])) {
            @out.members = append(@out.members, s.members[i]);
            i++;
        } else {
            @out.members = append(@out.members, s2.members[j]);
            if (!s2.members[j].Less(s.members[i])) {
                i++;
            }
            j++;
        }
    }

    if (i < len(s.members)) {
        @out.members = appendꓸꓸꓸ(@out.members, s.members.slice(i));
    }
    if (j < len(s2.members)) {
        @out.members = appendꓸꓸꓸ(@out.members, s2.members.slice(j));
    }
    return @out;
}

internal static ж<PathElementSet> Intersection⁔(/*this*/ ref PathElementSet s, ж<PathElementSet> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    var @out = Ꮡ(new PathElementSet());

    nint i = 0;
    nint j = 0;
    while (i < len(s.members) && j < len(s2.members)) {
        if (s.members[i].Less(s2.members[j])) {
            i++;
        } else {
            if (!s2.members[j].Less(s.members[i])) {
                @out.members = append(@out.members, s.members[i]);
                i++;
            }
            j++;
        }
    }

    return @out;
}

internal static ж<PathElementSet> Difference⁔(/*this*/ ref PathElementSet s, ж<PathElementSet> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    var @out = Ꮡ(new PathElementSet());

    nint i = 0;
    nint j = 0;
    while (i < len(s.members) && j < len(s2.members)) {
        if (s.members[i].Less(s2.members[j])) {
            @out.members = append(@out.members, s.members[i]);
            i++;
        } else {
            if (!s2.members[j].Less(s.members[i])) {
                i++;
            }
            j++;
        }
    }
    if (i < len(s.members)) {
        @out.members = appendꓸꓸꓸ(@out.members, s.members.slice(i));
    }
    return @out;
}

internal static nint Size⁔(/*this*/ ref PathElementSet s) { return len(s.members); }

internal static bool Has⁔(/*this*/ ref PathElementSet s, PathElement pe) {
    var (_, found) = slices.BinarySearchFunc(s.members, pe, [GoFunc("(*PathElementSet).Has.func1")] (PathElement a, PathElement b) => a.Compare(b));
    return found;
}

internal static bool ΔEquals⁔(/*this*/ ref PathElementSet s, ж<PathElementSet> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    if (len(s.members) != len(s2.members)) {
        return false;
    }
    foreach (var k in range(len(s.members))) {
        if (!s.members[k].ΔEquals(s2.members[k])) {
            return false;
        }
    }
    return true;
}

internal static void Iterate⁔(/*this*/ ref PathElementSet s, Action<PathElement> f) {
    foreach (var (_, pe) in range<PathElement>(s.members)) {
        f(pe);
    }
}

internal static iter.Seq<PathElement> All⁔(/*this*/ ж<PathElementSet> Ꮡs) {
    return [GoFunc("(*PathElementSet).All.func1")] (Func<PathElement, bool> yield) => {
        foreach (var (_, pe) in range<PathElement>(Ꮡs.Value.members)) {
            if (!yield(pe)) {
                return;
            }
        }
    };
}

} // end fieldpath_package
