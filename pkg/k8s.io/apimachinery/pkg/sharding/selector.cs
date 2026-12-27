/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg;

using fmt = fmt_package;
using strings = strings_package;
using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using ꓸꓸꓸShardRangeRequirement = variadic<sharding_package.ShardRangeRequirement>;

partial class sharding_package {

partial interface Selector :
    fmt.Stringer
{
    (bool, error) Matches(Δruntime.Object obj);
    bool Empty();
    slice<ShardRangeRequirement> Requirements();
    Selector DeepCopySelector();
}

public static Selector Everything() {
    return new everythingSelectorжSelector(Ꮡ(new everythingSelector()));
}

partial struct everythingSelector {
}

internal static (bool, error) Matches⁔(/*this*/ ref everythingSelector s, Δruntime.Object _) { return (true, default); }
internal static bool Empty⁔(/*this*/ ref everythingSelector s) { return true; }
internal static @string String⁔(/*this*/ ref everythingSelector s) { return ""; }
internal static slice<ShardRangeRequirement> Requirements⁔(/*this*/ ref everythingSelector s) { return default; }
internal static Selector DeepCopySelector⁔(/*this*/ ref everythingSelector s) { return new everythingSelectorжSelector(Ꮡ(new everythingSelector())); }

partial struct shardSelector {
    internal slice<ShardRangeRequirement> requirements;
}

internal static (bool, error) Matches⁔(/*this*/ ref shardSelector s, Δruntime.Object obj) {
    if (len(s.requirements) == 0) {
        return (true, default);
    }
    @string key = s.requirements[0].Key;
    foreach (var (_, req) in range(s.requirements[1..])) {
        if (req.Key != key) {
            return (false, fmt.Errorf("inconsistent shard keys: %q vs %q"u8, key, req.Key));
        }
    }

    var (value, err) = ResolveFieldValue(obj, key);
    if (err != nil) {
        return (false, err);
    }
    @string hash = "0x"u8 + HashField(value);

    foreach (var (_, req) in range(s.requirements)) {
        if (!HexLess(hash, req.Start) && HexLess(hash, req.End)) {
            return (true, default);
        }
    }
    return (false, default);
}

public static bool HexLess(@string a, @string b) {
    if (len(a) != len(b)) {
        return len(a) < len(b);
    }
    return a < b;
}

internal static bool Empty⁔(/*this*/ ref shardSelector s) {
    return len(s.requirements) == 0;
}

internal static @string String⁔(/*this*/ ref shardSelector s) {
    var parts = new slice<@string>(0, len(s.requirements));
    foreach (var (_, req) in range(s.requirements)) {
        parts = append(parts, fmt.Sprintf("shardRange(%s, '%s', '%s')"u8, req.Key, req.Start, req.End));
    }
    return strings.Join(parts, " || ");
}

internal static slice<ShardRangeRequirement> Requirements⁔(/*this*/ ref shardSelector s) {
    var result = new slice<ShardRangeRequirement>(len(s.requirements));
    copy(result, s.requirements);
    return result;
}

internal static Selector DeepCopySelector⁔(/*this*/ ref shardSelector s) {
    var reqs = new slice<ShardRangeRequirement>(len(s.requirements));
    copy(reqs, s.requirements);
    return new shardSelectorжSelector(Ꮡ(new shardSelector(requirements: reqs)));
}

public static Selector NewSelector(params ꓸꓸꓸShardRangeRequirement reqsʗp) {
    var reqs = reqsʗp.slice();

    if (len(reqs) == 0) {
        return Everything();
    }
    return new shardSelectorжSelector(Ꮡ(new shardSelector(
        requirements: reqs
    )));
}

} // end sharding_package
