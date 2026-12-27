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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using fmt = fmt_package;
using rand = math.rand_package;
using sort = sort_package;
using strconv = strconv_package;
using strings = strings_package;
using randfill = sigs.k8s.io.randfill_package;
using apitesting = global::go.k8s.io.apimachinery.pkg.api.apitesting_package;
using fuzzer = global::go.k8s.io.apimachinery.pkg.api.apitesting.fuzzer_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using metav1beta1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1beta1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using runtimeserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.api.apitesting;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using math;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using sigs.k8s.io;
using Δv1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class fuzzer_package {

internal static slice<any> genericFuzzerFuncs(runtimeserializer.CodecFactory codecs) {
        var codecsʗ1 = codecs;
    return new any[]{
        [GoFunc("genericFuzzerFuncs.func1")] (ж<resource.Quantity> q, randfill.Continue c) => {
            q.Value = resource.NewQuantity(c.Rand.Int63n(1000), resource.DecimalExponent).Value;
        },
        [GoFunc("genericFuzzerFuncs.func2")] (ж<nint> j, randfill.Continue c) => {
            j.Value = (nint)c.Rand.Int31();
        },
        [GoFunc("genericFuzzerFuncs.func3")] (ж<ж<nint>> j, randfill.Continue c) => {
            if (c.Bool()) {
                ref var i = ref heap<nint>((nint)c.Rand.Int31(), out var Ꮡi);
                j.ValueSlot = Ꮡi;
            } else {
                j.ValueSlot = default;
            }
        },
        [GoFunc("genericFuzzerFuncs.func4")] (ж<runtime.TypeMeta> j, randfill.Continue c) => {
            j.APIVersion = "";
            j.Kind = "";
        },
        [GoFunc("genericFuzzerFuncs.func5")] (ж<runtime.Object> j, randfill.Continue c) => {
            if (true) {
                j.ValueSlot = new runtime.UnknownжObject(Ꮡ(new runtime.Unknown(
                    Raw: slice<byte>(@"{""apiVersion"":""unknown.group/unknown"",""kind"":""Something"",""someKey"":""someValue""}"u8),
                    ContentType: runtime.ContentTypeJSON
                )));
            } else {
                var types = slice<runtime.Object>([new metav1.StatusжObject(Ꮡ(new metav1.Status())), new metav1.APIGroupжObject(Ꮡ(new metav1.APIGroup()))]);
                var t = types[c.Rand.Intn(len(types))];
                c.Fill(t);
                j.ValueSlot = t;
            }
        },
        [GoFunc("genericFuzzerFuncs.func6")] (ж<runtime.RawExtension> r, randfill.Continue c) => {
            var types = slice<runtime.Object>([new metav1.StatusжObject(Ꮡ(new metav1.Status())), new metav1.APIGroupжObject(Ꮡ(new metav1.APIGroup()))]);
            var obj = types[c.Rand.Intn(len(types))];
            c.Fill(obj);

            runtimeꓸCodec codec = apitesting.TestCodec(codecsʗ1, metav1.SchemeGroupVersion);

            var (bytes, err) = runtime.Encode(codec, obj);
            if (err != nil) {
                throw panic(fmt.Sprintf("Failed to encode object: %v"u8, err));
            }

            while (len(bytes) >= 1 && bytes[len(bytes) - 1] == 10) {
                bytes = bytes.slice(0, len(bytes) - 1);
            }

            r.Raw = bytes;
        }
    }.slice();
}

partial struct charRange {
    internal rune first, last;
}

internal static rune choose⁔(/*this*/ ref charRange c, ж<rand.Rand> Ꮡr) {
    ref var r = ref Ꮡr.DerefOrNull();

    var count = (int64)(c.last - c.first + 1);
    var evalᴛ1 = r.Int63n(count);
    var ch = c.first + (rune)evalᴛ1;

    return ch;
}

internal static @string randomLabelPart(randfill.Continue c, bool canBeEmpty) {
    var validStartEnd = slice<charRange>([new('0', '9'), new('a', 'z'), new('A', 'Z')]);
    var validMiddle = slice<charRange>([new('0', '9'), new('a', 'z'), new('A', 'Z'),
        new('.', '.'), new('-', '-'), new('_', '_')]);

    nint partLen = c.Rand.Intn(64);
    if (!canBeEmpty) {
        partLen = c.Rand.Intn(63) + 1;
    }

    var runes = new slice<rune>(partLen);
    if (partLen == 0) {
        return (@string)runes;
    }

    runes[0] = validStartEnd[c.Rand.Intn(len(validStartEnd))].choose(c.Rand);
    foreach (var i in range(len(runes[1..]))) {
        runes[i + 1] = validMiddle[c.Rand.Intn(len(validMiddle))].choose(c.Rand);
    }
    runes[len(runes) - 1] = validStartEnd[c.Rand.Intn(len(validStartEnd))].choose(c.Rand);

    return (@string)runes;
}

internal static @string randomDNSLabel(randfill.Continue c) {
    var validStartEnd = slice<charRange>([new('0', '9'), new('a', 'z')]);
    var validMiddle = slice<charRange>([new('0', '9'), new('a', 'z'), new('-', '-')]);

    nint partLen = c.Rand.Intn(63) + 1;
    var runes = new slice<rune>(partLen);

    runes[0] = validStartEnd[c.Rand.Intn(len(validStartEnd))].choose(c.Rand);
    foreach (var i in range(len(runes[1..]))) {
        runes[i + 1] = validMiddle[c.Rand.Intn(len(validMiddle))].choose(c.Rand);
    }
    runes[len(runes) - 1] = validStartEnd[c.Rand.Intn(len(validStartEnd))].choose(c.Rand);

    return (@string)runes;
}

internal static @string randomLabelKey(randfill.Continue c) {
    @string namePart = randomLabelPart(c, false);
    @string prefixPart = "";

    var usePrefix = c.Bool();
    if (usePrefix) {
        nint prefixPartsLen = c.Rand.Intn(2) + 1;
        var prefixParts = new slice<@string>(prefixPartsLen);
        foreach (var i in range(len(prefixParts))) {
            prefixParts[i] = randomDNSLabel(c);
        }
        prefixPart = strings.Join(prefixParts, ".") + "/"u8;
    }

    return prefixPart + namePart;
}

internal static slice<any> v1FuzzerFuncs(runtimeserializer.CodecFactory codecs) {
    return new any[]{
        [GoFunc("v1FuzzerFuncs.func1")] (ж<metav1.TypeMeta> j, randfill.Continue c) => {
            j.APIVersion = "";
            j.Kind = "";
        },
        [GoFunc("v1FuzzerFuncs.func2")] (ж<metav1.ObjectMeta> j, randfill.Continue c) => {
            c.FillNoCustom(j.OrTypedNil());

            j.ResourceVersion = strconv.FormatUint(c.Uint64(), 10);
            j.UID = (types.UID)c.String(0);

            ref var sec = ref heap(new uint32(), out var Ꮡsec);
            ref var nsec = ref heap(new uint32(), out var Ꮡnsec);
            c.Fill(Ꮡsec);
            c.Fill(Ꮡnsec);
            j.CreationTimestamp = metav1.Unix((int64)sec, (int64)nsec).Rfc3339Copy();

            if (j.DeletionTimestamp != nil) {
                c.Fill(Ꮡsec);
                c.Fill(Ꮡnsec);
                ref var t = ref heap<metav1.Time>(metav1.Unix((int64)sec, (int64)nsec).Rfc3339Copy(), out var Ꮡt);
                j.DeletionTimestamp = Ꮡt;
            }

            if (len(j.Labels) == 0) {
                j.Labels = default;
            } else {
                delete(j.Labels, ""u8);
            }
            if (len(j.Annotations) == 0) {
                j.Annotations = default;
            } else {
                delete(j.Annotations, ""u8);
            }
            if (len(j.OwnerReferences) == 0) {
                j.OwnerReferences = default;
            }
            if (len(j.Finalizers) == 0) {
                j.Finalizers = default;
            }
        },
        [GoFunc("v1FuzzerFuncs.func3")] (ж<metav1.ResourceVersionMatch> j, randfill.Continue c) => {
            var matches = slice<metav1.ResourceVersionMatch>([""u8, metav1.ResourceVersionMatchExact, metav1.ResourceVersionMatchNotOlderThan]);
            j.Value = matches[c.Rand.Intn(len(matches))];
        },
        [GoFunc("v1FuzzerFuncs.func4")] (ж<metav1.ListMeta> j, randfill.Continue c) => {
            j.ResourceVersion = strconv.FormatUint(c.Uint64(), 10);
            j.SelfLink = c.String(0);
        },
        [GoFunc("v1FuzzerFuncs.func5")] (ж<metav1.LabelSelector> j, randfill.Continue c) => {
            c.FillNoCustom(j.OrTypedNil());
            if (len(j.MatchLabels) == 0 && len(j.MatchExpressions) == 0) {
                j.MatchExpressions = new slice<metav1.LabelSelectorRequirement>(c.Rand.Intn(2) + 1);
            }

            if (j.MatchLabels != nil) {
                var fuzzedMatchLabels = new map<@string, @string>(len(j.MatchLabels));
                for (nint i = 0; i < len(j.MatchLabels); i++) {
                    fuzzedMatchLabels[randomLabelKey(c)] = randomLabelPart(c, true);
                }
                j.MatchLabels = fuzzedMatchLabels;
            }

            var validOperators = slice<metav1.LabelSelectorOperator>([
                metav1.LabelSelectorOpIn,
                metav1.LabelSelectorOpNotIn,
                metav1.LabelSelectorOpExists,
                metav1.LabelSelectorOpDoesNotExist
            ]);

            if (j.MatchExpressions != nil) {
                foreach (var i in range(len(j.MatchExpressions))) {
                    ref var req = ref heap<metav1.LabelSelectorRequirement>(new metav1.LabelSelectorRequirement(), out var Ꮡreq);
                    c.Fill(Ꮡreq);
                    req.Key = randomLabelKey(c);
                    req.Operator = validOperators[c.Rand.Intn(len(validOperators))];
                    if (req.Operator == metav1.LabelSelectorOpIn || req.Operator == metav1.LabelSelectorOpNotIn) {
                        if (len(req.Values) == 0) {
                            req.Values = new slice<@string>(c.Rand.Intn(2) + 1);
                        }
                        foreach (var iΔ1 in range(len(req.Values))) {
                            var evalᴛ1 = randomLabelPart(c, true);
                            req.Values[iΔ1] = evalᴛ1;
                        }
                        req.Values = sets.List(sets.New<@string>(req.Values.ꓸꓸꓸ));
                    } else {
                        req.Values = default;
                    }
                    j.MatchExpressions[i] = req;
                }

                sort.Slice(j.MatchExpressions, [GoFunc("v1FuzzerFuncs.func5.1")] (nint a, nint b) => j.MatchExpressions[a].Key < j.MatchExpressions[b].Key);
            }
        },
        [GoFunc("v1FuzzerFuncs.func6")] (ж<metav1.ManagedFieldsEntry> j, randfill.Continue c) => {
            c.FillNoCustom(j.OrTypedNil());
            j.FieldsV1 = default;
        }
    }.slice();
}

internal static slice<any> v1beta1FuzzerFuncs(runtimeserializer.CodecFactory codecs) {
    return new any[]{
        [GoFunc("v1beta1FuzzerFuncs.func1")] (ж<metav1.TableOptions> r, randfill.Continue c) => {
            c.FillNoCustom(r.OrTypedNil());
            r.NoHeaders = false;
        },
        [GoFunc("v1beta1FuzzerFuncs.func2")] (ж<metav1.TableRow> r, randfill.Continue c) => {
            c.Fill(r.ᏑObject);
            c.Fill(r.ᏑConditions);
            if (len(r.Conditions) == 0) {
                r.Conditions = default;
            }
            nint n = c.Rand.Intn(10);
            if (n > 0) {
                r.Cells = new slice<any>(n);
            }
            foreach (var i in range(len(r.Cells))) {
                nint t = c.Rand.Intn(6);
                switch (t) {
                case 0: {
                    var evalᴛ1 = c.String(0);
                    r.Cells[i] = evalᴛ1;
                    break;
                }
                case 1: {
                    var evalᴛ2 = c.Rand.Int63();
                    r.Cells[i] = evalᴛ2;
                    break;
                }
                case 2: {
                    var evalᴛ3 = c.Bool();
                    r.Cells[i] = evalᴛ3;
                    break;
                }
                case 3: {
                    var x = new map<@string, any>{};
                    for (nint j = c.Rand.Intn(10) + 1; j >= 0; j--) {
                        x[c.String(0)] = c.String(0);
                    }
                    r.Cells[i] = x;
                    break;
                }
                case 4: {
                    var x = new slice<any>(c.Rand.Intn(10));
                    foreach (var iΔ2 in range(len(x))) {
                        x[iΔ2] = c.Rand.Int63();
                    }
                    r.Cells[i] = x;
                    break;
                }
                default: {
                    r.Cells[i] = default;
                    break;
                }}

            }
        }
    }.slice();
}

public static readonly ж<fuzzer.FuzzerFuncs> ᏑFuncs = new StaticBox<fuzzer.FuzzerFuncs>(default(fuzzer.FuzzerFuncs));
public static ref fuzzer.FuzzerFuncs Funcs => ref ((StaticBox<fuzzer.FuzzerFuncs>)ᏑFuncs).ValueSlot;
internal static void initᴛFuncs() { Funcs = fuzzer.MergeFuzzerFuncs(
    new fuzzer.FuzzerFuncs(genericFuzzerFuncs),
    new fuzzer.FuzzerFuncs(v1FuzzerFuncs),
    new fuzzer.FuzzerFuncs(v1beta1FuzzerFuncs)); }

} // end fuzzer_package
