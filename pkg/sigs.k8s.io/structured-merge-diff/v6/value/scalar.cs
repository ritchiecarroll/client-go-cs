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

namespace go.sigs.k8s.io.structured_merge_diff.v6;

partial class value_package {

public static nint FloatCompare(float64 lhs, float64 rhs) {
    if (lhs > rhs) {
        return 1;
    } else if (lhs < rhs) {
        return -1;
    }
    return 0;
}

public static nint IntCompare(int64 lhs, int64 rhs) {
    if (lhs > rhs) {
        return 1;
    } else if (lhs < rhs) {
        return -1;
    }
    return 0;
}

public static nint BoolCompare(bool lhs, bool rhs) {
    if (lhs == rhs) {
        return 0;
    } else if (!lhs) {
        return -1;
    }
    return 1;
}

} // end value_package
