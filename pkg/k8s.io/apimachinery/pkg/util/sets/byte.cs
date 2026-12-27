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

using ꓸꓸꓸbyte = variadic<byte>;

partial class sets_package {

partial struct Byte /*map[byte, Empty]*/;

public static Byte NewByte(params ꓸꓸꓸbyte itemsʗp) {
    var items = itemsʗp;

    return (Byte)(map<byte, Empty>)New<byte>(items.ꓸꓸꓸ);
}

public static Byte ByteKeySet<T>(map<byte, T> theMap) {
    return ((Byte)(map<byte, Empty>)KeySet<byte, T>(theMap));
}

internal static Byte Insert⁔(/*this*/ Byte s, params ꓸꓸꓸbyte itemsʗp) {
    var items = itemsʗp;

    return (Byte)(map<byte, Empty>)cast<byte>(s).Insert(items.ꓸꓸꓸ);
}

internal static Byte Delete⁔(/*this*/ Byte s, params ꓸꓸꓸbyte itemsʗp) {
    var items = itemsʗp;

    return (Byte)(map<byte, Empty>)cast<byte>(s).Delete(items.ꓸꓸꓸ);
}

internal static bool Has⁔(/*this*/ Byte s, byte item) {
    return cast<byte>(s).Has(item);
}

internal static bool HasAll⁔(/*this*/ Byte s, params ꓸꓸꓸbyte itemsʗp) {
    var items = itemsʗp;

    return cast<byte>(s).HasAll(items.ꓸꓸꓸ);
}

internal static bool HasAny⁔(/*this*/ Byte s, params ꓸꓸꓸbyte itemsʗp) {
    var items = itemsʗp;

    return cast<byte>(s).HasAny(items.ꓸꓸꓸ);
}

internal static Byte Clone⁔(/*this*/ Byte s) {
    return (Byte)(map<byte, Empty>)cast<byte>(s).Clone();
}

internal static Byte Difference⁔(/*this*/ Byte s1, Byte s2) {
    return (Byte)(map<byte, Empty>)cast<byte>(s1).Difference(cast<byte>(s2));
}

internal static Byte SymmetricDifference⁔(/*this*/ Byte s1, Byte s2) {
    return (Byte)(map<byte, Empty>)cast<byte>(s1).SymmetricDifference(cast<byte>(s2));
}

internal static Byte Union⁔(/*this*/ Byte s1, Byte s2) {
    return (Byte)(map<byte, Empty>)cast<byte>(s1).Union(cast<byte>(s2));
}

internal static Byte Intersection⁔(/*this*/ Byte s1, Byte s2) {
    return (Byte)(map<byte, Empty>)cast<byte>(s1).Intersection(cast<byte>(s2));
}

internal static bool IsSuperset⁔(/*this*/ Byte s1, Byte s2) {
    return cast<byte>(s1).IsSuperset(cast<byte>(s2));
}

internal static bool Equal⁔(/*this*/ Byte s1, Byte s2) {
    return cast<byte>(s1).Equal(cast<byte>(s2));
}

internal static slice<byte> List⁔(/*this*/ Byte s) {
    return List(cast<byte>(s));
}

internal static slice<byte> UnsortedList⁔(/*this*/ Byte s) {
    return cast<byte>(s).UnsortedList();
}

internal static (byte, bool) PopAny⁔(/*this*/ Byte s) {
    return cast<byte>(s).PopAny();
}

internal static nint Len⁔(/*this*/ Byte s) {
    return len(s);
}

} // end sets_package
