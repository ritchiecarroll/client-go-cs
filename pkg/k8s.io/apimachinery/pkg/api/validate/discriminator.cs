/*
Copyright 2025 The Kubernetes Authors.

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

using context = context_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

partial struct DiscriminatedRule<Tfield, Tdisc> {
    public Tdisc Value;
    public ValidateFunc<Tfield> Validation;
}

public static field.ErrorList Discriminated<Tfield, Tdisc, Tstruct>(context.Context ctx, operation.Operation op, ж<field.Path> structPath, ж<Tstruct> obj, ж<Tstruct> oldObj, @string fieldName, Func<ж<Tstruct>, Tfield> getMemberValue, Func<ж<Tstruct>, Tdisc> getDiscriminator, MatchFunc<Tfield> equiv, ValidateFunc<Tfield> defaultValidation, slice<DiscriminatedRule<Tfield, Tdisc>> rules) {
    var value = getMemberValue(obj);
    var discriminator = getDiscriminator(obj);
    Tfield oldValue = builtin.GoZero<Tfield>();
    Tdisc oldDiscriminator = builtin.GoZero<Tdisc>();

    if (oldObj != nil) {
        oldValue = getMemberValue(oldObj);
        oldDiscriminator = getDiscriminator(oldObj);
    }

    if (op.Type == operation.Update && oldObj != nil && AreEqual(discriminator, oldDiscriminator) && equiv(value, oldValue)) {
        return default;
    }

    var fldPath = structPath.Child(fieldName);
    foreach (var (_, vᴛ1) in range(rules)) {
        var rule = vᴛ1.ΔClone();

        if (AreEqual(rule.Value, discriminator)) {
            if (rule.Validation == nil) {
                return default;
            }
            return rule.Validation(ctx, op, fldPath, value, oldValue);
        }
    }

    if (defaultValidation != nil) {
        return defaultValidation(ctx, op, fldPath, value, oldValue);
    }

    return default;
}

} // end validate_package
