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

namespace go.k8s.io.apimachinery.pkg.apis.testapigroup;

using fmt = fmt_package;
using randfill = sigs.k8s.io.randfill_package;
using apitesting = global::go.k8s.io.apimachinery.pkg.api.apitesting_package;
using fuzzer = global::go.k8s.io.apimachinery.pkg.api.apitesting.fuzzer_package;
using testapigroup = global::go.k8s.io.apimachinery.pkg.apis.testapigroup_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.testapigroup.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using runtimeserializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api.apitesting;
using global::go.k8s.io.apimachinery.pkg.apis;
using math;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using sigs.k8s.io;

partial class fuzzer_package {

internal static slice<any> overrideMetaFuncs(runtimeserializer.CodecFactory codecs) {
        var codecsʗ1 = codecs;
    return new any[]{
        [GoFunc("overrideMetaFuncs.func1")] (ж<runtime.Object> j, randfill.Continue c) => {
            if (true) {
                j.ValueSlot = new runtime.UnknownжObject(Ꮡ(new runtime.Unknown(
                    Raw: slice<byte>(@"{""apiVersion"":""unknown.group/unknown"",""kind"":""Something"",""someKey"":""someValue""}"u8),
                    ContentType: runtime.ContentTypeJSON
                )));
            } else {
                var types = slice<runtime.Object>([new testapigroup.CarpжObject(Ꮡ(new testapigroup.Carp()))]);
                var t = types[c.Rand.Intn(len(types))];
                c.Fill(t);
                j.ValueSlot = t;
            }
        },
        [GoFunc("overrideMetaFuncs.func2")] (ж<runtime.RawExtension> r, randfill.Continue c) => {
            var types = slice<runtime.Object>([new testapigroup.CarpжObject(Ꮡ(new testapigroup.Carp()))]);
            var obj = types[c.Rand.Intn(len(types))];
            c.Fill(obj);

            var (bytes, err) = runtime.Encode(apitesting.TestCodec(codecsʗ1, v1.SchemeGroupVersion), obj);
            if (err != nil) {
                throw panic(fmt.Sprintf("Failed to encode object: %v"u8, err));
            }

            r.Raw = bytes;
        }
    }.slice();
}

internal static slice<any> testapigroupFuncs(runtimeserializer.CodecFactory codecs) {
    return new any[]{
        [GoFunc("testapigroupFuncs.func1")] (ж<testapigroup.CarpSpec> s, randfill.Continue c) => {
            c.FillNoCustom(s.OrTypedNil());
            ref var ttl = ref heap<int64>((int64)30, out var Ꮡttl);
            if (c.Bool()) {
                ttl = (int64)c.Rand.Uint32();
            }
            s.TerminationGracePeriodSeconds = Ꮡttl;

            if (s.SchedulerName == ""u8) {
                s.SchedulerName = "default-scheduler";
            }
        },
        [GoFunc("testapigroupFuncs.func2")] (ж<testapigroup.CarpPhase> j, randfill.Continue c) => {
            var statuses = slice<testapigroup.CarpPhase>([(@string)"Pending", (@string)"Running", (@string)"Succeeded", (@string)"Failed", (@string)"Unknown"]);
            j.Value = statuses[c.Rand.Intn(len(statuses))];
        },
        [GoFunc("testapigroupFuncs.func3")] (ж<testapigroup.RestartPolicy> rp, randfill.Continue c) => {
            var policies = slice<testapigroup.RestartPolicy>([(@string)"Always", (@string)"Never", (@string)"OnFailure"]);
            rp.Value = policies[c.Rand.Intn(len(policies))];
        }
    }.slice();
}

public static readonly ж<fuzzer.FuzzerFuncs> ᏑFuncs = new StaticBox<fuzzer.FuzzerFuncs>(default(fuzzer.FuzzerFuncs));
public static ref fuzzer.FuzzerFuncs Funcs => ref ((StaticBox<fuzzer.FuzzerFuncs>)ᏑFuncs).ValueSlot;
internal static void initᴛFuncs() { Funcs = fuzzer.MergeFuzzerFuncs(
    new fuzzer.FuzzerFuncs(overrideMetaFuncs),
    new fuzzer.FuzzerFuncs(testapigroupFuncs)); }

} // end fuzzer_package
