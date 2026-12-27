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

using ꓸꓸꓸstring = variadic<@string>;

partial class sets_package {

partial struct String /*map[@string, Empty]*/;

public static String NewString(params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp;

    return (String)(map<@string, Empty>)New<@string>(items.ꓸꓸꓸ);
}

public static String StringKeySet<T>(map<@string, T> theMap) {
    return ((String)(map<@string, Empty>)KeySet<@string, T>(theMap));
}

internal static String Insert⁔(/*this*/ String s, params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp;

    return (String)(map<@string, Empty>)cast<@string>(s).Insert(items.ꓸꓸꓸ);
}

internal static String Delete⁔(/*this*/ String s, params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp;

    return (String)(map<@string, Empty>)cast<@string>(s).Delete(items.ꓸꓸꓸ);
}

internal static bool Has⁔(/*this*/ String s, @string item) {
    return cast<@string>(s).Has(item);
}

internal static bool HasAll⁔(/*this*/ String s, params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp;

    return cast<@string>(s).HasAll(items.ꓸꓸꓸ);
}

internal static bool HasAny⁔(/*this*/ String s, params ꓸꓸꓸstring itemsʗp) {
    var items = itemsʗp;

    return cast<@string>(s).HasAny(items.ꓸꓸꓸ);
}

internal static String Clone⁔(/*this*/ String s) {
    return (String)(map<@string, Empty>)cast<@string>(s).Clone();
}

internal static String Difference⁔(/*this*/ String s1, String s2) {
    return (String)(map<@string, Empty>)cast<@string>(s1).Difference(cast<@string>(s2));
}

internal static String SymmetricDifference⁔(/*this*/ String s1, String s2) {
    return (String)(map<@string, Empty>)cast<@string>(s1).SymmetricDifference(cast<@string>(s2));
}

internal static String Union⁔(/*this*/ String s1, String s2) {
    return (String)(map<@string, Empty>)cast<@string>(s1).Union(cast<@string>(s2));
}

internal static String Intersection⁔(/*this*/ String s1, String s2) {
    return (String)(map<@string, Empty>)cast<@string>(s1).Intersection(cast<@string>(s2));
}

internal static bool IsSuperset⁔(/*this*/ String s1, String s2) {
    return cast<@string>(s1).IsSuperset(cast<@string>(s2));
}

internal static bool Equal⁔(/*this*/ String s1, String s2) {
    return cast<@string>(s1).Equal(cast<@string>(s2));
}

internal static slice<@string> List⁔(/*this*/ String s) {
    return List(cast<@string>(s));
}

internal static slice<@string> UnsortedList⁔(/*this*/ String s) {
    return cast<@string>(s).UnsortedList();
}

internal static (@string, bool) PopAny⁔(/*this*/ String s) {
    return cast<@string>(s).PopAny();
}

internal static nint Len⁔(/*this*/ String s) {
    return len(s);
}

} // end sets_package
