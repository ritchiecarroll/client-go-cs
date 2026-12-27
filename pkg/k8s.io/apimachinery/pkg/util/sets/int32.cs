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

using ꓸꓸꓸint32 = variadic<int32>;

partial class sets_package {

partial struct Int32 /*map[int32, Empty]*/;

public static Int32 NewInt32(params ꓸꓸꓸint32 itemsʗp) {
    var items = itemsʗp;

    return (Int32)(map<int32, Empty>)New<int32>(items.ꓸꓸꓸ);
}

public static Int32 Int32KeySet<T>(map<int32, T> theMap) {
    return ((Int32)(map<int32, Empty>)KeySet<int32, T>(theMap));
}

internal static Int32 Insert⁔(/*this*/ Int32 s, params ꓸꓸꓸint32 itemsʗp) {
    var items = itemsʗp;

    return (Int32)(map<int32, Empty>)cast<int32>(s).Insert(items.ꓸꓸꓸ);
}

internal static Int32 Delete⁔(/*this*/ Int32 s, params ꓸꓸꓸint32 itemsʗp) {
    var items = itemsʗp;

    return (Int32)(map<int32, Empty>)cast<int32>(s).Delete(items.ꓸꓸꓸ);
}

internal static bool Has⁔(/*this*/ Int32 s, int32 item) {
    return cast<int32>(s).Has(item);
}

internal static bool HasAll⁔(/*this*/ Int32 s, params ꓸꓸꓸint32 itemsʗp) {
    var items = itemsʗp;

    return cast<int32>(s).HasAll(items.ꓸꓸꓸ);
}

internal static bool HasAny⁔(/*this*/ Int32 s, params ꓸꓸꓸint32 itemsʗp) {
    var items = itemsʗp;

    return cast<int32>(s).HasAny(items.ꓸꓸꓸ);
}

internal static Int32 Clone⁔(/*this*/ Int32 s) {
    return (Int32)(map<int32, Empty>)cast<int32>(s).Clone();
}

internal static Int32 Difference⁔(/*this*/ Int32 s1, Int32 s2) {
    return (Int32)(map<int32, Empty>)cast<int32>(s1).Difference(cast<int32>(s2));
}

internal static Int32 SymmetricDifference⁔(/*this*/ Int32 s1, Int32 s2) {
    return (Int32)(map<int32, Empty>)cast<int32>(s1).SymmetricDifference(cast<int32>(s2));
}

internal static Int32 Union⁔(/*this*/ Int32 s1, Int32 s2) {
    return (Int32)(map<int32, Empty>)cast<int32>(s1).Union(cast<int32>(s2));
}

internal static Int32 Intersection⁔(/*this*/ Int32 s1, Int32 s2) {
    return (Int32)(map<int32, Empty>)cast<int32>(s1).Intersection(cast<int32>(s2));
}

internal static bool IsSuperset⁔(/*this*/ Int32 s1, Int32 s2) {
    return cast<int32>(s1).IsSuperset(cast<int32>(s2));
}

internal static bool Equal⁔(/*this*/ Int32 s1, Int32 s2) {
    return cast<int32>(s1).Equal(cast<int32>(s2));
}

internal static slice<int32> List⁔(/*this*/ Int32 s) {
    return List(cast<int32>(s));
}

internal static slice<int32> UnsortedList⁔(/*this*/ Int32 s) {
    return cast<int32>(s).UnsortedList();
}

internal static (int32, bool) PopAny⁔(/*this*/ Int32 s) {
    return cast<int32>(s).PopAny();
}

internal static nint Len⁔(/*this*/ Int32 s) {
    return len(s);
}

} // end sets_package
