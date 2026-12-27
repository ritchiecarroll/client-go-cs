/*
Copyright 2020 The Kubernetes Authors.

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

using time = time_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class meta_package {

public static bool /*changed*/ SetStatusCondition(ж<slice<metav1.Condition>> Ꮡconditions, metav1.Condition newConditionʗp) {
    bool changed = default;
    ref var conditions = ref Ꮡconditions.DerefOrNull();
    ref var newCondition = ref heap(newConditionʗp, out var ᏑnewCondition);

    if (Ꮡconditions == nil) {
        return false;
    }
    var existingCondition = FindStatusCondition(conditions, newCondition.Type);
    if (existingCondition == nil) {
        if (ᏑnewCondition.ᏑLastTransitionTime.IsZero()) {
            newCondition.LastTransitionTime = metav1.NewTime(time.Now());
        }
        conditions = append(conditions, newCondition);
        return true;
    }

    if (existingCondition.Status != newCondition.Status) {
        existingCondition.Status = newCondition.Status;
        if (!ᏑnewCondition.ᏑLastTransitionTime.IsZero()) {
            existingCondition.LastTransitionTime = newCondition.LastTransitionTime;
        } else {
            existingCondition.LastTransitionTime = metav1.NewTime(time.Now());
        }
        changed = true;
    }

    if (existingCondition.Reason != newCondition.Reason) {
        existingCondition.Reason = newCondition.Reason;
        changed = true;
    }
    if (existingCondition.Message != newCondition.Message) {
        existingCondition.Message = newCondition.Message;
        changed = true;
    }
    if (existingCondition.ObservedGeneration != newCondition.ObservedGeneration) {
        existingCondition.ObservedGeneration = newCondition.ObservedGeneration;
        changed = true;
    }

    return changed;
}

public static bool /*removed*/ RemoveStatusCondition(ж<slice<metav1.Condition>> Ꮡconditions, @string conditionType) {
    bool removed = default;
    ref var conditions = ref Ꮡconditions.DerefOrNull();

    if (Ꮡconditions == nil || len(conditions) == 0) {
        return false;
    }
    var newConditions = new slice<metav1.Condition>(0, () => new(), len(conditions) - 1);
    foreach (var (_, condition) in range(conditions)) {
        if (condition.Type != conditionType) {
            newConditions = append(newConditions, condition);
        }
    }

    removed = len(conditions) != len(newConditions);
    conditions = newConditions;

    return removed;
}

public static ж<metav1.Condition> FindStatusCondition(slice<metav1.Condition> conditions, @string conditionType) {
    foreach (var i in range(len(conditions))) {
        if (conditions[i].Type == conditionType) {
            return Ꮡ(conditions, i);
        }
    }

    return default;
}

public static bool IsStatusConditionTrue(slice<metav1.Condition> conditions, @string conditionType) {
    return IsStatusConditionPresentAndEqual(conditions, conditionType, metav1.ConditionTrue);
}

public static bool IsStatusConditionFalse(slice<metav1.Condition> conditions, @string conditionType) {
    return IsStatusConditionPresentAndEqual(conditions, conditionType, metav1.ConditionFalse);
}

public static bool IsStatusConditionPresentAndEqual(slice<metav1.Condition> conditions, @string conditionType, metav1.ConditionStatus status) {
    foreach (var (_, condition) in range(conditions)) {
        if (condition.Type == conditionType) {
            return condition.Status == status;
        }
    }
    return false;
}

} // end meta_package
