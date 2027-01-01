/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using math = math_package;
using big = go.math.big_package;
using sync = sync_package;
using go.math;

partial class resource_package {

internal static readonly ж<sync.Pool> ᏑintPool = new StaticBox<sync.Pool>(default(sync.Pool));
internal static ref sync.Pool intPool => ref ((StaticBox<sync.Pool>)ᏑintPool).ValueSlot;
internal static ж<big.Int> maxInt64;
internal static void initᴛmaxInt64() { maxInt64 = big.NewInt(math.MaxInt64); }

internal static void init() {
    intPool.New = [GoFunc("init.0.func1")] () => Ꮡ(new big.Int());
}

internal static int64 scaledValue(ж<big.Int> Ꮡunscaled, nint scale, nint newScale) { GoFrame ᒐ = default; try {
    ref var unscaled = ref Ꮡunscaled.DerefOrNull();

    nint dif = scale - newScale;
    if (dif == 0) {
        return unscaled.Int64();
    }

    if (dif < 0) {
        return unscaled.Int64() * trunc<int64>(math.Pow10(-dif));
    }

    const nint log10MaxInt64 = 19;
    if (Ꮡunscaled.Cmp(maxInt64) < 0 && dif < log10MaxInt64) {
        var divide = trunc<int64>(math.Pow10(dif));
        var resultΔ1 = quo(unscaled.Int64(), divide);
        var mod = rem(unscaled.Int64(), divide);
        if (mod != 0) {
            return resultΔ1 + 1;
        }
        return resultΔ1;
    }

    var divisor = ᏑintPool.Get()._<ж<big.Int>>();
    var exp = ᏑintPool.Get()._<ж<big.Int>>();
    var result = ᏑintPool.Get()._<ж<big.Int>>();
    var divisorʗ1 = divisor;
    var expʗ1 = exp;
    var resultʗ1 = result;
    defer([GoFunc("scaledValue.func1")] () => {
        ᏑintPool.Put(divisorʗ1.OrTypedNil());
        ᏑintPool.Put(expʗ1.OrTypedNil());
        ᏑintPool.Put(resultʗ1.OrTypedNil());
    }, ref ᒐ);

    var evalᴛ1 = exp.SetInt64((int64)dif);
    divisor.Exp(bigTen, evalᴛ1, nil);
    var remainder = exp;

    result.DivMod(Ꮡunscaled, divisor, remainder);
    if (remainder.Sign() != 0) {
        return result.Int64() + 1;
    }

    return result.Int64();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end resource_package
