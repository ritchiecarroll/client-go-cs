/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using ꓸꓸꓸint64 = variadic<int64>;

partial class sets_package {

partial struct Int64 /*map[int64, Empty]*/;

public static Int64 NewInt64(params ꓸꓸꓸint64 itemsʗp) {
    var items = itemsʗp;

    return (Int64)(map<int64, Empty>)New<int64>(items.ꓸꓸꓸ);
}

public static Int64 Int64KeySet<T>(map<int64, T> theMap) {
    return ((Int64)(map<int64, Empty>)KeySet<int64, T>(theMap));
}

internal static Int64 Insert⁔(/*this*/ Int64 s, params ꓸꓸꓸint64 itemsʗp) {
    var items = itemsʗp;

    return (Int64)(map<int64, Empty>)cast<int64>(s).Insert(items.ꓸꓸꓸ);
}

internal static Int64 Delete⁔(/*this*/ Int64 s, params ꓸꓸꓸint64 itemsʗp) {
    var items = itemsʗp;

    return (Int64)(map<int64, Empty>)cast<int64>(s).Delete(items.ꓸꓸꓸ);
}

internal static bool Has⁔(/*this*/ Int64 s, int64 item) {
    return cast<int64>(s).Has(item);
}

internal static bool HasAll⁔(/*this*/ Int64 s, params ꓸꓸꓸint64 itemsʗp) {
    var items = itemsʗp;

    return cast<int64>(s).HasAll(items.ꓸꓸꓸ);
}

internal static bool HasAny⁔(/*this*/ Int64 s, params ꓸꓸꓸint64 itemsʗp) {
    var items = itemsʗp;

    return cast<int64>(s).HasAny(items.ꓸꓸꓸ);
}

internal static Int64 Clone⁔(/*this*/ Int64 s) {
    return (Int64)(map<int64, Empty>)cast<int64>(s).Clone();
}

internal static Int64 Difference⁔(/*this*/ Int64 s1, Int64 s2) {
    return (Int64)(map<int64, Empty>)cast<int64>(s1).Difference(cast<int64>(s2));
}

internal static Int64 SymmetricDifference⁔(/*this*/ Int64 s1, Int64 s2) {
    return (Int64)(map<int64, Empty>)cast<int64>(s1).SymmetricDifference(cast<int64>(s2));
}

internal static Int64 Union⁔(/*this*/ Int64 s1, Int64 s2) {
    return (Int64)(map<int64, Empty>)cast<int64>(s1).Union(cast<int64>(s2));
}

internal static Int64 Intersection⁔(/*this*/ Int64 s1, Int64 s2) {
    return (Int64)(map<int64, Empty>)cast<int64>(s1).Intersection(cast<int64>(s2));
}

internal static bool IsSuperset⁔(/*this*/ Int64 s1, Int64 s2) {
    return cast<int64>(s1).IsSuperset(cast<int64>(s2));
}

internal static bool Equal⁔(/*this*/ Int64 s1, Int64 s2) {
    return cast<int64>(s1).Equal(cast<int64>(s2));
}

internal static slice<int64> List⁔(/*this*/ Int64 s) {
    return List(cast<int64>(s));
}

internal static slice<int64> UnsortedList⁔(/*this*/ Int64 s) {
    return cast<int64>(s).UnsortedList();
}

internal static (int64, bool) PopAny⁔(/*this*/ Int64 s) {
    return cast<int64>(s).PopAny();
}

internal static nint Len⁔(/*this*/ Int64 s) {
    return len(s);
}

} // end sets_package
