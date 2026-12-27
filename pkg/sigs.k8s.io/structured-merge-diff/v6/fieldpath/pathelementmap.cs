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

using slices = slices_package;
using value = global::go.sigs.k8s.io.structured_merge_diff.v6.value_package;
using global::go.sigs.k8s.io.structured_merge_diff.v6;

partial class fieldpath_package {

partial struct PathElementValueMap {
    internal PathElementMap valueMap;
}

public static PathElementValueMap MakePathElementValueMap(nint size) {
    return new PathElementValueMap(
        valueMap: MakePathElementMap(size)
    );
}

partial struct sortedPathElementValues /*[]pathElementValue*/;

internal static nint Len⁔(/*this*/ sortedPathElementValues spev) { return len(spev); }
internal static bool Less⁔(/*this*/ sortedPathElementValues spev, nint i, nint j) {
    return spev[i].PathElement.Less(spev[j].PathElement);
}
internal static void Swap⁔(/*this*/ sortedPathElementValues spev, nint i, nint j) { (spev[i], spev[j]) = (spev[j], spev[i]); }

internal static void Insert⁔(/*this*/ ref PathElementValueMap s, PathElement pe, value.Value v) {
    s.valueMap.Insert(pe, v);
}

internal static (value.Value, bool) Get⁔(/*this*/ ref PathElementValueMap s, PathElement pe) {
    var (v, ok) = s.valueMap.Get(pe);
    if (!ok) {
        return (default, false);
    }
    return (v._<value.Value>(), true);
}

partial struct PathElementMap {
    internal sortedPathElementValues members;
}

partial struct pathElementValue {
    public PathElement PathElement;
    public any Value;
}

public static PathElementMap MakePathElementMap(nint size) {
    return new PathElementMap(
        members: new sortedPathElementValues(0, size)
    );
}

internal static void Insert⁔(/*this*/ ref PathElementMap s, PathElement pe, any v) {
    var (loc, found) = slices.BinarySearchFunc(s.members, pe, [GoFunc("(*PathElementMap).Insert.func1")] (pathElementValue a, PathElement b) => a.PathElement.Compare(b));
    if (found) {
        s.members[loc].Value = v;
        return;
    }
    s.members = slices.Insert(s.members, loc, new pathElementValue(PathElement: pe, Value: v));
}

internal static (any, bool) Get⁔(/*this*/ ref PathElementMap s, PathElement pe) {
    var (loc, found) = slices.BinarySearchFunc(s.members, pe, [GoFunc("(*PathElementMap).Get.func1")] (pathElementValue a, PathElement b) => a.PathElement.Compare(b));
    if (found) {
        return (s.members[loc].Value, true);
    }
    return (default, false);
}

} // end fieldpath_package
