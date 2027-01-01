/*
Copyright 2017 The Kubernetes Authors.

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

global using RingGrowing = go.k8s.io.utils.buffer_package.TypedRingGrowing<object>;

namespace go.k8s.io.utils;

partial class buffer_package {

internal static UntypedInt defaultRingSize => 16;

partial struct RingGrowingOptions {
    public nint InitialSize;
}

public static ж<RingGrowing> NewRingGrowing(nint initialSize) {
    return NewTypedRingGrowing<any>(new RingGrowingOptions(InitialSize: initialSize));
}

partial struct TypedRingGrowing<T> {
    internal slice<T> data;
    internal nint n;
    internal nint beg;
    internal nint readable;
}

public static ж<TypedRingGrowing<T>> NewTypedRingGrowing<T>(RingGrowingOptions opts) {
    return Ꮡ(new TypedRingGrowing<T>(
        data: new slice<T>(opts.InitialSize),
        n: opts.InitialSize
    ));
}

internal static (T data, bool ok) ReadOne⁔<T>(/*this*/ ref TypedRingGrowing<T> r) {
    T data = builtin.GoZero<T>();
    bool ok = default;

    if (r.readable == 0) {
        return (data, ok);
    }
    r.readable--;
    var element = r.data[r.beg].ΔCopy();
    T zero = builtin.GoZero<T>();
    assign(ref r.data[r.beg], zero);
    if (r.beg == r.n - 1) {
        r.beg = 0;
    } else {
        r.beg++;
    }
    return (element, true);
}

internal static void WriteOne⁔<T>(/*this*/ ref TypedRingGrowing<T> r, T data) {
    data = data.ΔCopy();

    if (r.readable == r.n) {
        nint newN = r.n * 2;
        if (newN == 0) {
            newN = defaultRingSize;
        }
        var newData = new slice<T>(newN);
        nint to = r.beg + r.readable;
        if (to <= r.n) {
            copy(newData, r.data.slice(r.beg, to));
        } else {
            nint copied = copy(newData, r.data.slice(r.beg));
            copy(newData.slice(copied), r.data.slice(0, (rem(to, r.n))));
        }
        r.beg = 0;
        r.data = newData;
        r.n = newN;
    }
    assign(ref r.data[rem((r.readable + r.beg), r.n)], data);
    r.readable++;
}

internal static nint Len⁔<T>(/*this*/ ref TypedRingGrowing<T> r) {
    return r.readable;
}

internal static nint Cap⁔<T>(/*this*/ ref TypedRingGrowing<T> r) {
    return r.n;
}

partial struct RingOptions {
    public nint InitialSize;
    public nint NormalSize;
}

partial struct Ring<T> {
    internal TypedRingGrowing<T> growing;
    internal nint normalSize;
}

public static ж<Ring<T>> NewRing<T>(RingOptions opts) {
    return Ꮡ(new Ring<T>(
        growing: NewTypedRingGrowing<T>(new RingGrowingOptions(InitialSize: opts.InitialSize)).Value,
        normalSize: opts.NormalSize
    ));
}

internal static (T data, bool ok) ReadOne⁔<T>(/*this*/ ref Ring<T> r) {
    bool ok = default;

    (var element, ok) = r.growing.ReadOne();

    if (r.growing.readable == 0 && r.growing.n > r.normalSize) {
        r.growing.data = new slice<T>(r.normalSize);
        r.growing.n = r.normalSize;
        r.growing.beg = 0;
    }

    return (element, ok);
}

internal static void WriteOne⁔<T>(/*this*/ ref Ring<T> r, T data) {
    r.growing.WriteOne(data);
}

internal static nint Len⁔<T>(/*this*/ ref Ring<T> r) {
    return r.growing.Len();
}

internal static nint Cap⁔<T>(/*this*/ ref Ring<T> r) {
    return r.growing.Cap();
}

} // end buffer_package
