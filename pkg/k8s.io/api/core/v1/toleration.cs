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

namespace go.k8s.io.api.core;

using errors = errors_package;
using strconv = strconv_package;
using strings = strings_package;
using content = global::go.k8s.io.apimachinery.pkg.api.validate.content_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using github.com.go_logr;
using global::go.k8s.io.apimachinery.pkg.api.validate;
using global::go.k8s.io.klog.v2;
using logr = github.com.go_logr.logr_package;

partial class v1_package {

internal static bool MatchToleration⁔(/*this*/ ref Toleration t, ж<Toleration> ᏑtolerationToMatch) {
    ref var tolerationToMatch = ref ᏑtolerationToMatch.DerefOrNull();

    return t.Key == tolerationToMatch.Key && t.Effect == tolerationToMatch.Effect && t.Operator == tolerationToMatch.Operator && t.Value == tolerationToMatch.Value;
}

internal static bool ToleratesTaint⁔(/*this*/ ref Toleration t, logr.Logger logger, ж<Taint> Ꮡtaint, bool enableComparisonOperators) {
    ref var taint = ref Ꮡtaint.DerefOrNull();

    if (len(t.Effect) > 0 && t.Effect != taint.Effect) {
        return false;
    }

    if (len(t.Key) > 0 && t.Key != taint.Key) {
        return false;
    }

    var exprᴛ1 = t.Operator;
    switch (ᐧ) {
    case {} when exprᴛ1 == (TolerationOperator)(""u8) || exprᴛ1 == TolerationOpEqual: {
        return t.Value == taint.Value;
    }
    case {} when exprᴛ1 == TolerationOpExists: {
        return true;
    }
    case {} when exprᴛ1 == TolerationOpLt || exprᴛ1 == TolerationOpGt: {
        if (!enableComparisonOperators) {
            return false;
        }
        return compareNumericValues(logger, t.Value, taint.Value, t.Operator);
    }
    default: {
        return false;
    }}

}

internal static bool compareNumericValues(logr.Logger logger, @string tolerationVal, @string taintVal, TolerationOperator op) {
    var errorMsgs = content.IsDecimalInteger(tolerationVal);
    if (len(errorMsgs) > 0) {
        logger.Error(errors.New(strings.Join(errorMsgs, ",")), "failed to parse toleration value as int64", "toleration", tolerationVal);
        return false;
    }
    var (tVal, err) = strconv.ParseInt(tolerationVal, 10, 64);
    if (err != nil) {
        logger.Error(err, "failed to parse toleration value as int64", "toleration", tolerationVal);
        return false;
    }

    errorMsgs = content.IsDecimalInteger(taintVal);
    if (len(errorMsgs) > 0) {
        logger.Error(errors.New(strings.Join(errorMsgs, ",")), "failed to parse taint value as int64", "taint", taintVal);
        return false;
    }
    (var tntVal, err) = strconv.ParseInt(taintVal, 10, 64);
    if (err != nil) {
        logger.Error(err, "failed to parse taint value as int64", "taint", taintVal);
        return false;
    }

    switch (ᐧ) {
    case {} when op == TolerationOpLt: {
        return tntVal < tVal;
    }
    case {} when op == TolerationOpGt: {
        return tntVal > tVal;
    }
    default: {
        return false;
    }}

}

} // end v1_package
