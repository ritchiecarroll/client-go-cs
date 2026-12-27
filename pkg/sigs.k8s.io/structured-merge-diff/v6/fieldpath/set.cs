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
using sort = sort_package;
using strings = strings_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using schema = global::go.sigs.k8s.io.structured_merge_diff.v6.schema_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;
using ꓸꓸꓸPath = variadic<fieldpath_package.Path>;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸжSetMatcher = variadic<ж<fieldpath_package.SetMatcher>>;
using ꓸꓸꓸжSetMemberMatcher = variadic<ж<fieldpath_package.SetMemberMatcher>>;

partial class fieldpath_package {

partial struct Set {
    public PathElementSet Members;
    public SetNodeMap Children;
}

public static ж<Set> NewSet(params ꓸꓸꓸPath pathsʗp) {
    var paths = pathsʗp.sslice();

    var s = Ꮡ(new Set());
    foreach (var (_, p) in range(paths)) {
        s.Insert(p);
    }
    return s;
}

internal static ж<Set> Copy⁔(/*this*/ ref Set s) {
    return Ꮡ(new Set(
        Members: s.Members.Copy(),
        Children: s.Children.Copy()
    ));
}

internal static void Insert⁔(/*this*/ ж<Set> Ꮡs, Path p) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (len(p) == 0) {
        return;
    }
    for (;;) {
        if (len(p) == 1) {
            s.Members.Insert(p[0]);
            return;
        }
        Ꮡs = s.Children.Descend(p[0]); s = ref Ꮡs.DerefOrNull();
        p = p[1..];
    }
}

internal static ж<Set> Union⁔(/*this*/ ref Set s, ж<Set> s2) {
    var evalᴛ1 = s.Members.Union(s2.ᏑMembers);
    var evalᴛ2 = s.Children.Union(s2.ᏑChildren);
    return Ꮡ(new Set(
        Members: evalᴛ1.Value,
        Children: evalᴛ2.Value
    ));
}

internal static ж<Set> Intersection⁔(/*this*/ ref Set s, ж<Set> s2) {
    var evalᴛ1 = s.Members.Intersection(s2.ᏑMembers);
    var evalᴛ2 = s.Children.Intersection(s2.ᏑChildren);
    return Ꮡ(new Set(
        Members: evalᴛ1.Value,
        Children: evalᴛ2.Value
    ));
}

internal static ж<Set> Difference⁔(/*this*/ ref Set s, ж<Set> s2) {
    var evalᴛ1 = s.Members.Difference(s2.ᏑMembers);
    var evalᴛ2 = s.Children.Difference(s2);
    return Ꮡ(new Set(
        Members: evalᴛ1.Value,
        Children: evalᴛ2.Value
    ));
}

internal static ж<Set> RecursiveDifference⁔(/*this*/ ref Set s, ж<Set> s2) {
    var evalᴛ1 = s.Members.Difference(s2.ᏑMembers);
    var evalᴛ2 = s.Children.RecursiveDifference(s2);
    return Ꮡ(new Set(
        Members: evalᴛ1.Value,
        Children: evalᴛ2.Value
    ));
}

internal static ж<Set> EnsureNamedFieldsAreMembers⁔(/*this*/ ref Set s, ж<schema.Schema> sc, schema.TypeRef tr) {
    var members = new PathElementSet(
        members: new sortedPathElements(0, s.Members.Size() + len(s.Children.members))
    );
    var (atom, _) = sc.Resolve(tr);
    members.members = appendꓸꓸꓸ(members.members, s.Members.members);
    foreach (var (_, node) in range<setNode>(s.Children.members)) {
        if (node.pathElement.FieldName != nil && atom.Map != nil) {
            var (_, has) = atom.Map.FindField(node.pathElement.FieldName.Value); if (has) {
                members.Insert(node.pathElement);
            }
        }
    }
    var evalᴛ1 = s.Children.EnsureNamedFieldsAreMembers(sc, tr);
    return Ꮡ(new Set(
        Members: members,
        Children: evalᴛ1.Value
    ));
}

public static ж<SetMatcher> MakePrefixMatcherOrDie(params ꓸꓸꓸany partsʗp) {
    var parts = partsʗp;

    var (result, err) = PrefixMatcher(parts.ꓸꓸꓸ);
    if (err != nil) {
        throw panic(err);
    }
    return result;
}

public static (ж<SetMatcher>, error) PrefixMatcher(params ꓸꓸꓸany partsʗp) {
    var parts = partsʗp.sslice();

    var current = MatchAnySet();
    for (nint i = len(parts) - 1; i >= 0; i--) {
        var part = parts[i];
        PathElementMatcher pattern = new(nil);
        switch (part.type()) {
        case PathElementMatcher t: {
            pattern = t;
            break;
        }
        case PathElement t: {
            pattern = new PathElementMatcher(PathElement: t);
            break;
        }
        case ж<value.FieldList> t: {
            if (len(t.ValueSlot) == 0) {
                return (default, fmt.Errorf("associative list key type path elements must have at least one key (got zero)"u8));
            }
            pattern = new PathElementMatcher(PathElement: new PathElement(Key: t));
            break;
        }
        case {} Δtᴛ4 when Δtᴛ4._<value.Value>(out var tᴛ4): {
            ref var t = ref heap(tᴛ4, out var Ꮡt);
            pattern = new PathElementMatcher(PathElement: new PathElement(Value: Ꮡt));
            break;
        }
        case @string tᴛ5: {
            ref var t = ref heap(tᴛ5, out var Ꮡt);
            pattern = new PathElementMatcher(PathElement: new PathElement(FieldName: Ꮡt));
            break;
        }
        case nint tᴛ6: {
            ref var t = ref heap(tᴛ6, out var Ꮡt);
            pattern = new PathElementMatcher(PathElement: new PathElement(Index: Ꮡt));
            break;
        }
        default: {
            var t = part;
            return (default, fmt.Errorf("unexpected type %T"u8, t));
        }}
        current = Ꮡ(new SetMatcher(
            members: slice<ж<SetMemberMatcher>>([Ꮡ(new SetMemberMatcher(
                Path: pattern,
                Child: current))
            ])
        ));
    }
    return (current, default);
}

public static PathElementMatcher MatchAnyPathElement() {
    return new PathElementMatcher(Wildcard: true);
}

public static ж<SetMatcher> MatchAnySet() {
    return Ꮡ(new SetMatcher(wildcard: true));
}

public static ж<SetMatcher> NewSetMatcher(bool wildcard, params ꓸꓸꓸжSetMemberMatcher membersʗp) {
    var members = membersʗp.slice();

    sort.Sort((sortedMemberMatcher)members);
    return Ꮡ(new SetMatcher(wildcard: wildcard, members: members));
}

partial struct SetMatcher {
    internal bool wildcard;
    internal sortedMemberMatcher members;
}

partial struct sortedMemberMatcher /*[]ж<SetMemberMatcher>*/;

internal static nint Len⁔(/*this*/ sortedMemberMatcher s) { return len(s); }
internal static bool Less⁔(/*this*/ sortedMemberMatcher s, nint i, nint j) { return s[i].Path.Less(s[j].Path); }
internal static void Swap⁔(/*this*/ sortedMemberMatcher s, nint i, nint j) { (s[i], s[j]) = (s[j], s[i]); }
internal static (nint location, bool ok) Find⁔(/*this*/ sortedMemberMatcher s, PathElementMatcher p) {
    var pʗ1 = p;
    var sʗ1 = s;
    return sort.Find(len(s), [GoFunc("sortedMemberMatcher.Find.func1")] (nint i) => sʗ1[i].Path.Compare(pʗ1));
}

internal static ж<SetMatcher> Merge⁔(/*this*/ ref SetMatcher s, ж<SetMatcher> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    if (s.wildcard || s2.wildcard) {
        return NewSetMatcher(true);
    }
    var merged = new sortedMemberMatcher(len(s.members), len(s.members) + len(s2.members));
    copy(merged, s.members);
    foreach (var (_, m) in range<ж<SetMemberMatcher>>(s2.members)) {
        var (i, ok) = s.members.Find(m.Path); if (ok) {
            var evalᴛ1 = merged[i].Child.Merge(m.Child);
            merged[i] = Ꮡ(new SetMemberMatcher(
                Path: merged[i].Path,
                Child: evalᴛ1
            ));
        } else {
            merged = append(merged, m);
        }
    }
    return NewSetMatcher(false, merged.ꓸꓸꓸ);
}

partial struct SetMemberMatcher {
    public PathElementMatcher Path;
    public ж<SetMatcher> Child;
}

partial struct PathElementMatcher {
    public bool Wildcard;
    /*embed*/ public PathElement PathElement;
}

internal static bool ΔEquals⁔(/*this*/ PathElementMatcher p, PathElementMatcher p2) {
    return p.Wildcard != p2.Wildcard && p.PathElement.ΔEquals(p2.PathElement);
}

internal static bool Less⁔(/*this*/ PathElementMatcher p, PathElementMatcher p2) {
    if (p.Wildcard && !p2.Wildcard) {
        return true;
    } else if (p2.Wildcard) {
        return false;
    }
    return p.PathElement.Less(p2.PathElement);
}

internal static nint Compare⁔(/*this*/ PathElementMatcher p, PathElementMatcher p2) {
    if (p.Wildcard && !p2.Wildcard) {
        return -1;
    } else if (p2.Wildcard) {
        return 1;
    }
    return p.PathElement.Compare(p2.PathElement);
}

internal static ж<Set> FilterIncludeMatches⁔(/*this*/ ж<Set> Ꮡs, ж<SetMatcher> Ꮡpattern) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var pattern = ref Ꮡpattern.DerefOrNull();

    if (pattern.wildcard) {
        return Ꮡs;
    }

    var members = new PathElementSet();
    foreach (var (_, m) in range<PathElement>(s.Members.members)) {
        foreach (var (_, pm) in range<ж<SetMemberMatcher>>(pattern.members)) {
            if (pm.Path.Wildcard || pm.Path.PathElement.ΔEquals(m)) {
                members.Insert(m);
                break;
            }
        }
    }
    var evalᴛ1 = Ꮡs.ᏑChildren.FilterIncludeMatches(Ꮡpattern);
    return Ꮡ(new Set(
        Members: members,
        Children: evalᴛ1.Value
    ));
}

internal static nint Size⁔(/*this*/ ref Set s) {
    return s.Members.Size() + s.Children.Size();
}

internal static bool Empty⁔(/*this*/ ref Set s) {
    if (s.Members.Size() > 0) {
        return false;
    }
    return s.Children.Empty();
}

internal static bool Has⁔(/*this*/ ж<Set> Ꮡs, Path p) {
    ref var s = ref Ꮡs.DerefOrNull();

    if (len(p) == 0) {
        return false;
    }
    for (;;) {
        if (len(p) == 1) {
            return s.Members.Has(p[0]);
        }
        bool ok = default;
        (Ꮡs, ok) = s.Children.Get(p[0]); s = ref Ꮡs.DerefOrNull();
        if (!ok) {
            return false;
        }
        p = p[1..];
    }
}

internal static bool ΔEquals⁔(/*this*/ ref Set s, ж<Set> s2) {
    return s.Members.ΔEquals(s2.ᏑMembers) && s.Children.ΔEquals(s2.ᏑChildren);
}

internal static @string String⁔(/*this*/ ref Set s) {
    ref var elements = ref heap<slice<@string>>(slice<@string>([]), out var Ꮡelements);
    s.Iterate([GoFunc("(*Set).String.func1")] (Path p) => {
        var evalᴛ1 = p.String();
        Ꮡelements.ValueSlot = append(Ꮡelements.ValueSlot, evalᴛ1);
    });
    return strings.Join(elements, "\n");
}

internal static void Iterate⁔(/*this*/ ref Set s, Action<Path> f) {
    s.iteratePrefix(new Path(new PathElement[]{}.slice()), f);
}

internal static iter.Seq<Path> All⁔(/*this*/ ж<Set> Ꮡs) {
    return [GoFunc("(*Set).All.func1")] (Func<Path, bool> yield) => {
        Ꮡs.Value.Iterate([GoFunc("(*Set).All.func1.1")] (Path p) => {
            yield(p);
        });
    };
}

internal static void iteratePrefix⁔(/*this*/ ref Set s, Path prefix, Action<Path> f) {
    var prefixʗ1 = prefix;
    s.Members.Iterate([GoFunc("(*Set).iteratePrefix.func1")] (PathElement pe) => {
        f(append(prefixʗ1, pe));
    });
    s.Children.iteratePrefix(prefix, f);
}

internal static ж<Set> WithPrefix⁔(/*this*/ ref Set s, PathElement pe) {
    var (subset, ok) = s.Children.Get(pe);
    if (!ok) {
        return NewSet();
    }
    return subset;
}

internal static ж<Set> Leaves⁔(/*this*/ ref Set s) {
    ref var leaves = ref heap<PathElementSet>(new PathElementSet(), out var Ꮡleaves);
    nint im = 0;
    nint ic = 0;

outer:
    while (im < len(s.Members.members)) {
        var member = s.Members.members[im];

        while (ic < len(s.Children.members)) {
            nint d = member.Compare(s.Children.members[ic].pathElement);
            if (d == 0) {
                ic++;
                im++;
                goto continue_outer;
            } else if (d < 0) {
                break;
            } else {
                ic++;
            }
        }
        leaves.members = append(leaves.members, member);
        im++;
continue_outer:;
    }
break_outer:;

    return Ꮡ(new Set(
        Members: leaves,
        Children: s.Children.Leaves().Value
    ));
}

partial struct setNode {
    internal PathElement pathElement;
    internal ж<Set> set;
}

partial struct SetNodeMap {
    internal sortedSetNode members;
}

partial struct sortedSetNode /*[]setNode*/;

internal static nint Len⁔(/*this*/ sortedSetNode s) { return len(s); }
internal static bool Less⁔(/*this*/ sortedSetNode s, nint i, nint j) { return s[i].pathElement.Less(s[j].pathElement); }
internal static void Swap⁔(/*this*/ sortedSetNode s, nint i, nint j) { (s[i], s[j]) = (s[j], s[i]); }

internal static SetNodeMap Copy⁔(/*this*/ ref SetNodeMap s) {
    var @out = new sortedSetNode(len(s.members));
    foreach (var (i, v) in range<setNode>(s.members)) {
        @out[i] = new setNode(pathElement: v.pathElement.Copy(), set: v.set.Copy());
    }
    return new SetNodeMap(members: @out);
}

internal static ж<Set> Descend⁔(/*this*/ ref SetNodeMap s, PathElement pe) {
    var (loc, found) = slices.BinarySearchFunc(s.members, pe, [GoFunc("(*SetNodeMap).Descend.func1")] (setNode a, PathElement b) => a.pathElement.Compare(b));
    if (found) {
        return s.members[loc].set;
    }
    s.members = slices.Insert(s.members, loc, new setNode(pathElement: pe, set: Ꮡ(new Set())));
    return s.members[loc].set;
}

internal static nint Size⁔(/*this*/ ref SetNodeMap s) {
    nint count = 0;
    foreach (var (_, v) in range<setNode>(s.members)) {
        count += v.set.Size();
    }
    return count;
}

internal static bool Empty⁔(/*this*/ ref SetNodeMap s) {
    foreach (var (_, n) in range<setNode>(s.members)) {
        if (!n.set.Empty()) {
            return false;
        }
    }
    return true;
}

internal static (ж<Set>, bool) Get⁔(/*this*/ ref SetNodeMap s, PathElement pe) {
    var (loc, found) = slices.BinarySearchFunc(s.members, pe, [GoFunc("(*SetNodeMap).Get.func1")] (setNode a, PathElement b) => a.pathElement.Compare(b));
    if (found) {
        return (s.members[loc].set, true);
    }
    return (default, false);
}

internal static bool ΔEquals⁔(/*this*/ ref SetNodeMap s, ж<SetNodeMap> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    if (len(s.members) != len(s2.members)) {
        return false;
    }
    foreach (var i in range(len(s.members))) {
        if (!s.members[i].pathElement.ΔEquals(s2.members[i].pathElement)) {
            return false;
        }
        if (!s.members[i].set.ΔEquals(s2.members[i].set)) {
            return false;
        }
    }
    return true;
}

internal static ж<SetNodeMap> Union⁔(/*this*/ ref SetNodeMap s, ж<SetNodeMap> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    var @out = Ꮡ(new SetNodeMap());

    nint i = 0;
    nint j = 0;
    while (i < len(s.members) && j < len(s2.members)) {
        if (s.members[i].pathElement.Less(s2.members[j].pathElement)) {
            @out.members = append(@out.members, s.members[i]);
            i++;
        } else {
            if (!s2.members[j].pathElement.Less(s.members[i].pathElement)) {
                var evalᴛ1 = s.members[i].set.Union(s2.members[j].set);
                @out.members = append(@out.members, new setNode(pathElement: s.members[i].pathElement, set: evalᴛ1));
                i++;
            } else {
                @out.members = append(@out.members, s2.members[j]);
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

internal static ж<SetNodeMap> Intersection⁔(/*this*/ ref SetNodeMap s, ж<SetNodeMap> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    var @out = Ꮡ(new SetNodeMap());

    nint i = 0;
    nint j = 0;
    while (i < len(s.members) && j < len(s2.members)) {
        if (s.members[i].pathElement.Less(s2.members[j].pathElement)) {
            i++;
        } else {
            if (!s2.members[j].pathElement.Less(s.members[i].pathElement)) {
                var res = s.members[i].set.Intersection(s2.members[j].set);
                if (!res.Empty()) {
                    @out.members = append(@out.members, new setNode(pathElement: s.members[i].pathElement, set: res));
                }
                i++;
            }
            j++;
        }
    }
    return @out;
}

internal static ж<SetNodeMap> Difference⁔(/*this*/ ref SetNodeMap s, ж<Set> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    var @out = Ꮡ(new SetNodeMap());

    nint i = 0;
    nint j = 0;
    while (i < len(s.members) && j < len(s2.Children.members)) {
        if (s.members[i].pathElement.Less(s2.Children.members[j].pathElement)) {
            @out.members = append(@out.members, new setNode(pathElement: s.members[i].pathElement, set: s.members[i].set));
            i++;
        } else {
            if (!s2.Children.members[j].pathElement.Less(s.members[i].pathElement)) {
                var diff = s.members[i].set.Difference(s2.Children.members[j].set);
                if (!diff.Empty()) {
                    @out.members = append(@out.members, new setNode(pathElement: s.members[i].pathElement, set: diff));
                }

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

internal static ж<SetNodeMap> RecursiveDifference⁔(/*this*/ ref SetNodeMap s, ж<Set> Ꮡs2) {
    ref var s2 = ref Ꮡs2.DerefOrNull();

    var @out = Ꮡ(new SetNodeMap());

    nint i = 0;
    nint j = 0;
    while (i < len(s.members) && j < len(s2.Children.members)) {
        if (s.members[i].pathElement.Less(s2.Children.members[j].pathElement)) {
            if (!s2.Members.Has(s.members[i].pathElement)) {
                @out.members = append(@out.members, new setNode(pathElement: s.members[i].pathElement, set: s.members[i].set));
            }
            i++;
        } else {
            if (!s2.Children.members[j].pathElement.Less(s.members[i].pathElement)) {
                if (!s2.Members.Has(s.members[i].pathElement)) {
                    var diff = s.members[i].set.RecursiveDifference(s2.Children.members[j].set);
                    if (!diff.Empty()) {
                        @out.members = append(@out.members, new setNode(pathElement: s.members[i].pathElement, set: diff));
                    }
                }
                i++;
            }
            j++;
        }
    }

    if (i < len(s.members)) {
        foreach (var (_, c) in range<setNode>(s.members.slice(i))) {
            if (!s2.Members.Has(c.pathElement)) {
                @out.members = append(@out.members, c);
            }
        }
    }

    return @out;
}

internal static ж<SetNodeMap> EnsureNamedFieldsAreMembers⁔(/*this*/ ref SetNodeMap s, ж<schema.Schema> sc, schema.TypeRef tr) {
    var @out = new sortedSetNode(0, s.Size());
    var (atom, _) = sc.Resolve(tr);
    foreach (var (_, member) in range<setNode>(s.members)) {
        var trΔ1 = new schema.TypeRef();
        if (member.pathElement.FieldName != nil && atom.Map != nil) {
            trΔ1 = atom.Map.ElementType;
            var (sf, ok) = atom.Map.FindField(member.pathElement.FieldName.Value); if (ok) {
                trΔ1 = sf.Type;
            }
        } else if (member.pathElement.Key != nil && atom.List != nil) {
            trΔ1 = atom.List.ElementType;
        }
        @out = append(@out, new setNode(
            pathElement: member.pathElement,
            set: member.set.EnsureNamedFieldsAreMembers(sc, trΔ1)
        ));
    }

    return Ꮡ(new SetNodeMap(
        members: @out
    ));
}

internal static ж<SetNodeMap> FilterIncludeMatches⁔(/*this*/ ж<SetNodeMap> Ꮡs, ж<SetMatcher> Ꮡpattern) {
    ref var s = ref Ꮡs.DerefOrNull();
    ref var pattern = ref Ꮡpattern.DerefOrNull();

    if (pattern.wildcard) {
        return Ꮡs;
    }

    sortedSetNode @out = default;
    foreach (var (_, member) in range<setNode>(s.members)) {
        foreach (var (_, c) in range<ж<SetMemberMatcher>>(pattern.members)) {
            if (c.Path.Wildcard || c.Path.PathElement.ΔEquals(member.pathElement)) {
                var childSet = member.set.FilterIncludeMatches(c.Child);
                if (childSet.Size() > 0) {
                    @out = append(@out, new setNode(
                        pathElement: member.pathElement,
                        set: childSet
                    ));
                }
                break;
            }
        }
    }

    return Ꮡ(new SetNodeMap(
        members: @out
    ));
}

internal static void Iterate⁔(/*this*/ ref SetNodeMap s, Action<PathElement> f) {
    foreach (var (_, n) in range<setNode>(s.members)) {
        f(n.pathElement);
    }
}

internal static iter.Seq<PathElement> All⁔(/*this*/ ж<SetNodeMap> Ꮡs) {
    return [GoFunc("(*SetNodeMap).All.func1")] (Func<PathElement, bool> yield) => {
        Ꮡs.Value.Iterate([GoFunc("(*SetNodeMap).All.func1.1")] (PathElement pe) => {
            yield(pe);
        });
    };
}

internal static void iteratePrefix⁔(/*this*/ ref SetNodeMap s, Path prefix, Action<Path> f) {
    foreach (var (_, n) in range<setNode>(s.members)) {
        var pe = n.pathElement;
        n.set.iteratePrefix(append(prefix, pe), f);
    }
}

internal static ж<SetNodeMap> Leaves⁔(/*this*/ ref SetNodeMap s) {
    var @out = Ꮡ(new SetNodeMap());
    @out.members = new sortedSetNode(len(s.members));
    foreach (var (i, n) in range<setNode>(s.members)) {
        var evalᴛ1 = n.set.Leaves();
        @out.members[i] = new setNode(
            pathElement: n.pathElement,
            set: evalᴛ1
        );
    }
    return @out;
}

partial interface Filter {
    ж<Set> Filter(ж<Set> _);
}

public static Filter NewExcludeSetFilter(ж<Set> exclude) {
    return new excludeFilter(exclude);
}

public static map<APIVersion, Filter> NewExcludeFilterSetMap(map<APIVersion, ж<Set>> resetFields) {
    var result = new map<APIVersion, Filter>();
    foreach (var (k, v) in resetFields) {
        result[k] = new excludeFilter(v);
    }
    return result;
}

partial struct excludeFilter {
    internal ж<Set> excludeSet;
}

internal static ж<Set> Filter⁔(/*this*/ excludeFilter t, ж<Set> Ꮡset) {
    ref var set = ref Ꮡset.DerefOrNull();

    return set.RecursiveDifference(t.excludeSet);
}

public static Filter NewIncludeMatcherFilter(params ꓸꓸꓸжSetMatcher matchersʗp) {
    var matchers = matchersʗp.sslice();

    if (len(matchers) == 0) {
        return new includeMatcherFilter(Ꮡ(new SetMatcher(wildcard: true)));
    }
    var matcher = matchers[0];
    for (nint i = 1; i < len(matchers); i++) {
        matcher = matcher.Merge(matchers[i]);
    }

    return new includeMatcherFilter(matcher);
}

partial struct includeMatcherFilter {
    internal ж<SetMatcher> matcher;
}

internal static ж<Set> Filter⁔(/*this*/ includeMatcherFilter pf, ж<Set> set) {
    return set.FilterIncludeMatches(pf.matcher);
}

} // end fieldpath_package
