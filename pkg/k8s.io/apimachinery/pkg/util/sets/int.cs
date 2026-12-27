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

using ꓸꓸꓸnint = variadic<nint>;

partial class sets_package {

partial struct Int /*map[nint, Empty]*/;

public static Int NewInt(params ꓸꓸꓸnint itemsʗp) {
    var items = itemsʗp;

    return (Int)(map<nint, Empty>)New<nint>(items.ꓸꓸꓸ);
}

public static Int IntKeySet<T>(map<nint, T> theMap) {
    return ((Int)(map<nint, Empty>)KeySet<nint, T>(theMap));
}

internal static Int Insert⁔(/*this*/ Int s, params ꓸꓸꓸnint itemsʗp) {
    var items = itemsʗp;

    return (Int)(map<nint, Empty>)cast<nint>(s).Insert(items.ꓸꓸꓸ);
}

internal static Int Delete⁔(/*this*/ Int s, params ꓸꓸꓸnint itemsʗp) {
    var items = itemsʗp;

    return (Int)(map<nint, Empty>)cast<nint>(s).Delete(items.ꓸꓸꓸ);
}

internal static bool Has⁔(/*this*/ Int s, nint item) {
    return cast<nint>(s).Has(item);
}

internal static bool HasAll⁔(/*this*/ Int s, params ꓸꓸꓸnint itemsʗp) {
    var items = itemsʗp;

    return cast<nint>(s).HasAll(items.ꓸꓸꓸ);
}

internal static bool HasAny⁔(/*this*/ Int s, params ꓸꓸꓸnint itemsʗp) {
    var items = itemsʗp;

    return cast<nint>(s).HasAny(items.ꓸꓸꓸ);
}

internal static Int Clone⁔(/*this*/ Int s) {
    return (Int)(map<nint, Empty>)cast<nint>(s).Clone();
}

internal static Int Difference⁔(/*this*/ Int s1, Int s2) {
    return (Int)(map<nint, Empty>)cast<nint>(s1).Difference(cast<nint>(s2));
}

internal static Int SymmetricDifference⁔(/*this*/ Int s1, Int s2) {
    return (Int)(map<nint, Empty>)cast<nint>(s1).SymmetricDifference(cast<nint>(s2));
}

internal static Int Union⁔(/*this*/ Int s1, Int s2) {
    return (Int)(map<nint, Empty>)cast<nint>(s1).Union(cast<nint>(s2));
}

internal static Int Intersection⁔(/*this*/ Int s1, Int s2) {
    return (Int)(map<nint, Empty>)cast<nint>(s1).Intersection(cast<nint>(s2));
}

internal static bool IsSuperset⁔(/*this*/ Int s1, Int s2) {
    return cast<nint>(s1).IsSuperset(cast<nint>(s2));
}

internal static bool Equal⁔(/*this*/ Int s1, Int s2) {
    return cast<nint>(s1).Equal(cast<nint>(s2));
}

internal static slice<nint> List⁔(/*this*/ Int s) {
    return List(cast<nint>(s));
}

internal static slice<nint> UnsortedList⁔(/*this*/ Int s) {
    return cast<nint>(s).UnsortedList();
}

internal static (nint, bool) PopAny⁔(/*this*/ Int s) {
    return cast<nint>(s).PopAny();
}

internal static nint Len⁔(/*this*/ Int s) {
    return len(s);
}

} // end sets_package
