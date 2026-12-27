/*
Copyright 2016 The Kubernetes Authors.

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

partial class v1_package {

public static ж<LabelSelector> CloneSelectorAndAddLabel(ж<LabelSelector> selector, @string labelKey, @string labelValue) {
    if (labelKey == ""u8) {
        return selector;
    }

    var newSelector = selector.DeepCopy();

    if (newSelector.MatchLabels == nil) {
        newSelector.MatchLabels = new map<@string, @string>();
    }

    newSelector.MatchLabels[labelKey] = labelValue;

    return newSelector;
}

public static ж<LabelSelector> AddLabelToSelector(ж<LabelSelector> Ꮡselector, @string labelKey, @string labelValue) {
    ref var selector = ref Ꮡselector.DerefOrNull();

    if (labelKey == ""u8) {
        return Ꮡselector;
    }
    if (selector.MatchLabels == nil) {
        selector.MatchLabels = new map<@string, @string>();
    }
    selector.MatchLabels[labelKey] = labelValue;
    return Ꮡselector;
}

public static bool SelectorHasLabel(ж<LabelSelector> Ꮡselector, @string labelKey) {
    ref var selector = ref Ꮡselector.DerefOrNull();

    return len(selector.MatchLabels[labelKey]) > 0;
}

} // end v1_package
