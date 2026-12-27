/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.runtime;

using bytes = bytes_package;
using fmt = fmt_package;
using io = io_package;
using testing = global::go.testing_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class testing_package {

partial struct noncacheableTestObject {
    internal schema.GroupVersionKind gvk;
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ref noncacheableTestObject _) {
    return (slice<byte>("\"json-result\""u8), default);
}

internal static (slice<byte>, error) Marshal⁔(/*this*/ ref noncacheableTestObject _) {
    return (slice<byte>("\"proto-result\""u8), default);
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ref noncacheableTestObject _) {
    throw panic("DeepCopy unimplemented for noncacheableTestObject");
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<noncacheableTestObject> Ꮡo) {
    return new noncacheableTestObjectжObjectKind(Ꮡo);
}

internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref noncacheableTestObject o) {
    return o.gvk;
}

internal static void SetGroupVersionKind⁔(/*this*/ ref noncacheableTestObject o, schema.GroupVersionKind gvk) {
    o.gvk = gvk;
}

internal static runtime.CacheableObject _ᴛ1ʗ = new MockCacheableObjectжCacheableObject(Ꮡ(new MockCacheableObject()));

partial struct MockCacheableObject {
    internal schema.GroupVersionKind gvk;
    internal ж<testing.T> t;
    internal bool runEncode;
    internal bool returnSelf;
    internal @string expectedResult;
    internal error expectedError;
    internal slice<runtime.Identifier> intercepted;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ref MockCacheableObject m) {
    throw panic("DeepCopy unimplemented for MockCacheableObject");
}

internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<MockCacheableObject> Ꮡm) {
    return new MockCacheableObjectжObjectKind(Ꮡm);
}

internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref MockCacheableObject m) {
    return m.gvk;
}

internal static void SetGroupVersionKind⁔(/*this*/ ref MockCacheableObject m, schema.GroupVersionKind gvk) {
    m.gvk = gvk;
}

internal static (slice<byte>, error) Marshal⁔(/*this*/ ref MockCacheableObject _) {
    return (slice<byte>("\"proto-result\""u8), default);
}

internal static partial error CacheEncode⁔(/*this*/ ж<MockCacheableObject> Ꮡm, runtime.Identifier id, Func<runtime.Object, io.Writer, error> encode, io.Writer w) {
    ref var m = ref Ꮡm.DerefOrNull();

    m.intercepted = append(m.intercepted, id);
    if (m.runEncode) {
        return encode(Ꮡm.GetObject(), w);
    }
    var (_, err) = w.Write(slice<byte>(m.expectedResult)); if (err != nil) {
        m.t.Errorf("couldn't write to io.Writer: %v", err);
    }
    return m.expectedError;
}

internal static runtime.Object GetObject⁔(/*this*/ ж<MockCacheableObject> Ꮡm) {
    ref var m = ref Ꮡm.DerefOrNull();

    if (m.returnSelf) {
        return new MockCacheableObjectжObject(Ꮡm);
    }
    ref var gvk = ref heap<schema.GroupVersionKind>(new schema.GroupVersionKind(Group: "group", Version: "version", Kind: "noncacheableTestObject"), out var Ꮡgvk);
    return new noncacheableTestObjectжObject(Ꮡ(new noncacheableTestObject(gvk: gvk)));
}

internal static slice<runtime.Identifier> interceptedCalls⁔(/*this*/ ref MockCacheableObject m) {
    return m.intercepted;
}

partial struct testBuffer {
    internal io.Writer writer;
    internal ж<testing.T> t;
    internal ж<MockCacheableObject> @object;
}

internal static partial (nint, error) Write⁔(/*this*/ ref testBuffer b, slice<byte> p) {
    if (len(b.@object.interceptedCalls()) == 0) {
        b.t.Errorf("writing to buffer without handling MockCacheableObject");
    }
    return b.writer.Write(p);
}

internal partial struct CacheableObjectTest_testCases /*dyn*/ {
    internal @string desc;
    internal bool runEncode;
    internal bool returnSelf;
    internal @string expectedResult;
    internal error expectedError;
}

public static void CacheableObjectTest(ж<testing.T> t, runtime.Encoder e) {
    ref var gvk1 = ref heap<schema.GroupVersionKind>(new schema.GroupVersionKind(Group: "group", Version: "version1", Kind: "MockCacheableObject"), out var Ꮡgvk1);

    var testCases = slice<CacheableObjectTest_testCases>([
        new(
            desc: "delegate",
            runEncode: true
        ),
        new(
            desc: "delegate return self",
            runEncode: true,
            returnSelf: true
        ),
        new(
            desc: "cached success",
            runEncode: false,
            expectedResult: "result",
            expectedError: default
        ),
        new(
            desc: "cached failure",
            runEncode: false,
            expectedResult: "",
            expectedError: fmt.Errorf("encoding error"u8)
        )
    ]);

    foreach (var (_, vᴛ1) in range(testCases)) {
        ref var test = ref heap(new CacheableObjectTest_testCases(), out var Ꮡtest);
        test = vᴛ1;

        var gvk1ʗ1 = gvk1;
        var testʗ1 = test;
        t.Run(test.desc, [GoFunc("CacheableObjectTest.func1")] (ж<testing.T> tΔ1) => {
            var obj = Ꮡ(new MockCacheableObject(
                gvk: gvk1ʗ1,
                t: tΔ1,
                runEncode: testʗ1.runEncode,
                returnSelf: testʗ1.returnSelf,
                expectedResult: testʗ1.expectedResult,
                expectedError: testʗ1.expectedError
            ));
            var buffer = bytes.NewBuffer(default);
            var w = Ꮡ(new testBuffer(
                writer: new bytes_BufferжWriter(buffer),
                t: tΔ1,
                @object: obj
            ));

            var err = e.Encode(new MockCacheableObjectжObject(obj), new testBufferжWriter(w)); if (!AreEqual(err, testʗ1.expectedError)) {
                tΔ1.Errorf("unexpected error: %v, expected: %v", err, testʗ1.expectedError);
            }
            if (!testʗ1.runEncode) {
                @string result = buffer.String(); if (result != testʗ1.expectedResult) {
                    tΔ1.Errorf("unexpected result: %s, expected: %s", result, testʗ1.expectedResult);
                }
            }
            var intercepted = obj.interceptedCalls();
            if (len(intercepted) != 1) {
                tΔ1.Fatalf("unexpected number of intercepted calls: %v", intercepted);
            }
            var evalᴛ1 = e.Identifier();
            if (intercepted[0] != evalᴛ1) {
                tΔ1.Errorf("unexpected intercepted call: %v, expected: %v", intercepted, e.Identifier());
            }
        });
    }
}

} // end testing_package
